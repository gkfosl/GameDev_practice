using Godot;
using System.Collections.Generic;
using System.Linq;

public partial class Main : Node2D
{
	private enum DoorSide { Top, Bottom, Left, Right }

	private Sprite2D background;
	private Player player;
	private RoomCollision roomCollision;
	private AudioStreamPlayer music;

	private Label hud;
	private Label message;
	private CanvasLayer uiLayer;

	private int currentRoom = 0;
	private int hearts = 5;

	private bool gameEnded = false;
	private bool transitionStarted = false;

	private bool interactWasPressed = false;
	private float damageCooldown = 0f;

	private const float RoomScale = 1.3f;
	private readonly Vector2 RoomCenter = new Vector2(450, 450);

	private readonly string[] RoomPaths =
	{
		"res://assets/backgrounds/01_start_blue_chamber.png",
		"res://assets/backgrounds/02_crossing_dark_hall.png",
		"res://assets/backgrounds/03_red_carpet_gallery.png",
		"res://assets/backgrounds/04_dark_red_corridor.png",
		"res://assets/backgrounds/05_black_floor_red_carpet_maze.png",
        "res://assets/backgrounds/06_final_room_plain_door.png"
	};

	private readonly string[] MusicPaths =
	{
		"res://assets/audio/01_start_and_first_room.mp3",
		"res://assets/audio/02_first_corridors_and_rooms.mp3",
		"res://assets/audio/03_torch_corridor.mp3",
		"res://assets/audio/04_torch_and_door_sequence.mp3",
		"res://assets/audio/05_key_and_corridor.mp3",
        "res://assets/audio/07_final_room_and_encounter.mp3"
	};

	private readonly Vector2[] RoomSizes =
	{
		new Vector2(400, 406),
		new Vector2(588, 470),
		new Vector2(482, 406),
		new Vector2(446, 468),
		new Vector2(584, 470),
		new Vector2(398, 432)
	};

	private readonly List<Torch> torches = new();
	private readonly List<Enemy> enemies = new();

	// Координаты настоящих факелов на фоновых изображениях.
	// Формат: X, Y относительно исходной картинки комнаты.
	private readonly Vector2[][] TorchPositions =
{
	// Комната 1
	new Vector2[]
	{
		new Vector2(97, 80),
		new Vector2(296, 80)
	},

	// Комната 2
	new Vector2[]
	{
		new Vector2(124, 67),
		new Vector2(526, 67)
	},

	// Комната 3
	new Vector2[]
	{
		new Vector2(123, 64),
		new Vector2(336, 64),
		new Vector2(123, 337),
		new Vector2(336, 337)
	},

	// Комната 4
	new Vector2[]
	{
		new Vector2(103, 75),
		new Vector2(324, 75),
		new Vector2(60, 380),
		new Vector2(365, 380)
	},

	// Комната 5
	new Vector2[]
	{
		new Vector2(105, 66),
		new Vector2(464, 66),
		new Vector2(110, 390),
		new Vector2(464, 390)
	},

	// Комната 6
	new Vector2[]
	{
		new Vector2(96, 80),
		new Vector2(296, 80)
	}
};
	public override void _Ready()
	{
		background = GetNode<Sprite2D>("Background");
		player = GetNode<Player>("Player");
		roomCollision = GetNode<RoomCollision>("RoomCollision");

		player.AttackStarted += OnPlayerAttack;
		player.DiedAnimationFinished += OnDeathAnimationFinished;

		music = new AudioStreamPlayer();
		AddChild(music);
		music.VolumeDb = -8;

		CreateInterface();

		LoadRoom(0);

		player.GlobalPosition = SourceToScreen(200, 320);

		CreateRoomObjects();
		CreateDoorTriggers();
		UpdateHud();
	}

	public override void _Process(double delta)
	{
		if (gameEnded)
		{
			if (Input.IsKeyPressed(Key.R))
				GetTree().ReloadCurrentScene();

			return;
		}

		if (damageCooldown > 0)
			damageCooldown -= (float)delta;

		HandleInteraction();
		HandleEnemyDamage();
	}

	private void CreateInterface()
	{
		uiLayer = new CanvasLayer();
		AddChild(uiLayer);

		hud = new Label();
		hud.Position = new Vector2(20, 15);
		hud.AddThemeFontSizeOverride("font_size", 25);
		hud.AddThemeColorOverride("font_color", Colors.White);
		uiLayer.AddChild(hud);

		message = new Label();
		message.Position = new Vector2(100, 815);
		message.Size = new Vector2(700, 45);
		message.HorizontalAlignment = HorizontalAlignment.Center;
		message.AddThemeFontSizeOverride("font_size", 22);
		message.AddThemeColorOverride("font_color", Colors.White);
		uiLayer.AddChild(message);
	}

	private Vector2 SourceToScreen(float x, float y)
	{
		Vector2 size = RoomSizes[currentRoom];

		return new Vector2(
			RoomCenter.X + (x - size.X / 2f) * RoomScale,
			RoomCenter.Y + (y - size.Y / 2f) * RoomScale
		);
	}

	private void LoadRoom(int roomIndex)
	{
		currentRoom = roomIndex;

		Texture2D texture = GD.Load<Texture2D>(RoomPaths[currentRoom]);

		if (texture == null)
		{
			GD.PushError("Не найден фон комнаты: " + RoomPaths[currentRoom]);
			return;
		}

		background.Texture = texture;
		background.Position = RoomCenter;
		background.Scale = new Vector2(RoomScale, RoomScale);

		roomCollision.ConfigureRoom(currentRoom, RoomCenter);

		PlayRoomMusic();
	}

	private void PlayRoomMusic()
	{
		AudioStreamMP3 stream =
			GD.Load<AudioStreamMP3>(MusicPaths[currentRoom]);

		if (stream == null)
		{
			GD.PushWarning("Не найдена музыка: " + MusicPaths[currentRoom]);
			return;
		}

		stream.Loop = true;
		music.Stream = stream;
		music.Play();
	}

	private void CreateRoomObjects()
	{
		ClearRoomObjects();

		// Свечение появляется только поверх факелов на фоне.
		foreach (Vector2 point in TorchPositions[currentRoom])
		{
			Torch torch = new Torch();
			AddChild(torch);

			torch.GlobalPosition = SourceToScreen(point.X, point.Y);
			torches.Add(torch);
		}

		float width = RoomSizes[currentRoom].X;
		float height = RoomSizes[currentRoom].Y;

		Vector2[] enemyPositions =
		{
			new Vector2(width * 0.28f, height * 0.48f),
			new Vector2(width * 0.72f, height * 0.58f)
		};

		foreach (Vector2 point in enemyPositions)
		{
			Enemy enemy = new Enemy();
			enemy.Target = player;

			AddChild(enemy);
			enemy.GlobalPosition = SourceToScreen(point.X, point.Y);

			enemies.Add(enemy);
		}
	}

	private void ClearRoomObjects()
	{
		foreach (Torch torch in torches)
		{
			if (GodotObject.IsInstanceValid(torch))
				torch.QueueFree();
		}

		foreach (Enemy enemy in enemies)
		{
			if (GodotObject.IsInstanceValid(enemy))
				enemy.QueueFree();
		}

		torches.Clear();
		enemies.Clear();
	}

	private void HandleInteraction()
	{
		bool pressed = Input.IsKeyPressed(Key.E);

		if (pressed && !interactWasPressed)
		{
			Torch nearest = null;
			float nearestDistance = 100f;

			foreach (Torch torch in torches)
			{
				if (torch.IsLit)
					continue;

				float distance =
					player.GlobalPosition.DistanceTo(torch.GlobalPosition);

				if (distance < nearestDistance)
				{
					nearestDistance = distance;
					nearest = torch;
				}
			}

			if (nearest != null)
			{
				nearest.Light();
				UpdateHud();
			}
			else
			{
				message.Text = "Подойди ближе к факелу и нажми E.";
			}
		}

		interactWasPressed = pressed;
	}

	// Вызывается в момент начала анимации удара.
	private void OnPlayerAttack()
	{
		Enemy nearest = null;
		float nearestDistance = 90f;

		foreach (Enemy enemy in enemies)
		{
			if (!GodotObject.IsInstanceValid(enemy))
				continue;

			float distance =
				player.GlobalPosition.DistanceTo(enemy.GlobalPosition);

			if (distance < nearestDistance)
			{
				nearestDistance = distance;
				nearest = enemy;
			}
		}

		if (nearest != null)
		{
			nearest.Stun(10f);
			message.Text = "Монстр оглушён на 10 секунд!";
		}
	}

	private void HandleEnemyDamage()
	{
		if (damageCooldown > 0 || player.IsDead)
			return;

		foreach (Enemy enemy in enemies)
		{
			if (!GodotObject.IsInstanceValid(enemy))
				continue;

			float distance =
				player.GlobalPosition.DistanceTo(enemy.GlobalPosition);

			if (distance < 27f)
			{
				hearts--;
				damageCooldown = 1.2f;

				UpdateHud();

				if (hearts <= 0)
					player.Die();

				return;
			}
		}
	}

	private bool AllTorchesLit()
	{
		foreach (Torch torch in torches)
		{
			if (!torch.IsLit)
				return false;
		}

		return true;
	}

	private void UpdateHud()
	{
		int litCount = 0;

		foreach (Torch torch in torches)
		{
			if (torch.IsLit)
				litCount++;
		}

		hud.Text =
			"Комната: " + (currentRoom + 1) + "/6" +
			"     Сердца: " + new string('♥', hearts) +
			"     Факелы: " + litCount + "/" + torches.Count;

		if (AllTorchesLit())
			message.Text = "Все факелы зажжены! Дверь открыта.";
		else
			message.Text = "Найди факелы и нажми E, чтобы зажечь их.";
	}

	private void CreateDoorTriggers()
	{
		ClearDoorTriggers();

		switch (currentRoom)
		{
			case 0:
				CreateDoor("RoomDoorBottom", DoorSide.Bottom, 200, 380);
				break;

			case 1:
				CreateDoor("RoomDoorTop", DoorSide.Top, 294, 25);
				CreateDoor("RoomDoorBottom", DoorSide.Bottom, 294, 445);
				break;

			case 2:
				CreateDoor("RoomDoorTop", DoorSide.Top, 241, 25);
				CreateDoor("RoomDoorBottom", DoorSide.Bottom, 241, 381);
				break;

			case 3:
				CreateDoor("RoomDoorTop", DoorSide.Top, 223, 25);
				CreateDoor("RoomDoorBottom", DoorSide.Bottom, 223, 443);
				break;

			case 4:
				CreateDoor("RoomDoorTop", DoorSide.Top, 292, 25);
				CreateDoor("RoomDoorRight", DoorSide.Right, 565, 235);
				break;

			case 5:
				CreateDoor("RoomDoorLeft", DoorSide.Left, 20, 216);
				CreateDoor("RoomDoorFinal", DoorSide.Top, 199, 25);
				break;
		}
	}

	private void CreateDoor(
		string doorName,
		DoorSide side,
		float sourceX,
		float sourceY)
	{
		Area2D door = new Area2D();
		door.Name = doorName;
		door.Position = SourceToScreen(sourceX, sourceY);
		door.CollisionLayer = 0;
		door.CollisionMask = 1;

		CollisionShape2D shape = new CollisionShape2D();
		RectangleShape2D rectangle = new RectangleShape2D();

		if (side == DoorSide.Top || side == DoorSide.Bottom)
			rectangle.Size = new Vector2(110, 75);
		else
			rectangle.Size = new Vector2(75, 110);

		shape.Shape = rectangle;
		door.AddChild(shape);

		AddChild(door);

		door.BodyEntered += body =>
			OnDoorEntered(body, side, doorName);
	}

	private void OnDoorEntered(
		Node2D body,
		DoorSide side,
		string doorName)
	{
		if (body != player || transitionStarted || gameEnded)
			return;

		if (!AllTorchesLit())
		{
			message.Text = "Сначала зажги все факелы в комнате!";
			return;
		}

		if (currentRoom == 5 && doorName == "RoomDoorFinal")
		{
			ShowEndScreen("ПОБЕДА!");
			return;
		}

		int nextRoom = currentRoom;
		DoorSide destinationSide = side;

		switch (side)
		{
			case DoorSide.Bottom:
				nextRoom++;
				destinationSide = DoorSide.Top;
				break;

			case DoorSide.Top:
				nextRoom--;
				destinationSide = DoorSide.Bottom;
				break;

			case DoorSide.Right:
				nextRoom++;
				destinationSide = DoorSide.Left;
				break;

			case DoorSide.Left:
				nextRoom--;
				destinationSide = DoorSide.Right;
				break;
		}

		if (nextRoom < 0 || nextRoom >= RoomPaths.Length)
			return;

		transitionStarted = true;

		CallDeferred(
			nameof(ApplyTransition),
			nextRoom,
			(int)destinationSide
		);
	}

	private void ApplyTransition(
		int nextRoom,
		int destinationSideValue)
	{
		DoorSide destinationSide = (DoorSide)destinationSideValue;

		LoadRoom(nextRoom);

		Vector2 spawnPosition;

		switch (destinationSide)
		{
			case DoorSide.Top:
				spawnPosition = SourceToScreen(
					RoomSizes[currentRoom].X / 2f, 30);
				spawnPosition.Y += 90;
				break;

			case DoorSide.Bottom:
				spawnPosition = SourceToScreen(
					RoomSizes[currentRoom].X / 2f,
					RoomSizes[currentRoom].Y - 30);
				spawnPosition.Y -= 90;
				break;

			case DoorSide.Left:
				spawnPosition = SourceToScreen(
					25, RoomSizes[currentRoom].Y / 2f);
				spawnPosition.X += 90;
				break;

			default:
				spawnPosition = SourceToScreen(
					RoomSizes[currentRoom].X - 25,
					RoomSizes[currentRoom].Y / 2f);
				spawnPosition.X -= 90;
				break;
		}

		player.GlobalPosition = spawnPosition;

		CreateRoomObjects();
		CreateDoorTriggers();
		UpdateHud();

		transitionStarted = false;
	}

	private void ClearDoorTriggers()
	{
		foreach (Node child in GetChildren().ToArray())
		{
			if (child is Area2D &&
				child.Name.ToString().StartsWith("RoomDoor"))
			{
				RemoveChild(child);
				child.QueueFree();
			}
		}
	}

	private void OnDeathAnimationFinished()
	{
		ShowEndScreen("КОНЕЦ ИГРЫ");
	}

	private void ShowEndScreen(string title)
	{
		if (gameEnded)
			return;

		gameEnded = true;
		music.Stop();

		ColorRect overlay = new ColorRect();
		overlay.Color = new Color(0, 0, 0, 0.88f);
		overlay.Position = Vector2.Zero;
		overlay.Size = new Vector2(900, 900);
		uiLayer.AddChild(overlay);

		Label result = new Label();
		result.Text = title + "\n\nНажми R, чтобы начать заново";
		result.Position = new Vector2(80, 350);
		result.Size = new Vector2(740, 200);
		result.HorizontalAlignment = HorizontalAlignment.Center;
		result.VerticalAlignment = VerticalAlignment.Center;
		result.AddThemeFontSizeOverride("font_size", 42);
		result.AddThemeColorOverride("font_color", Colors.White);

		uiLayer.AddChild(result);
	}
}
