
using Godot;

public partial class Main : Node2D
{
	private enum DoorSide
	{
		Top,
		Bottom,
		Left,
		Right
	}

	private Sprite2D background;
	private Player player;
	private RoomCollision roomCollision;

	private int currentRoom = 0;
	private bool transitionStarted = false;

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

	private readonly Vector2[] RoomSizes =
	{
		new Vector2(400, 406),
		new Vector2(588, 470),
		new Vector2(482, 406),
		new Vector2(446, 468),
		new Vector2(584, 470),
		new Vector2(398, 432)
	};

	public override void _Ready()
	{
		background = GetNode<Sprite2D>("Background");
		player = GetNode<Player>("Player");
		roomCollision = GetNode<RoomCollision>("RoomCollision");

		LoadRoom(0);

		// Начинаем внутри первой комнаты, а не за дверью.
		player.GlobalPosition = SourceToScreen(200, 320);

		CreateDoorTriggers();
	}

	private void LoadRoom(int roomIndex)
	{
		currentRoom = roomIndex;

		Texture2D texture = GD.Load<Texture2D>(RoomPaths[currentRoom]);

		if (texture == null)
		{
			GD.PushError("Не удалось загрузить комнату " + (currentRoom + 1));
			return;
		}

		background.Texture = texture;
		background.Position = RoomCenter;
		background.Scale = new Vector2(RoomScale, RoomScale);

		roomCollision.ConfigureRoom(currentRoom, RoomCenter);

		GD.Print("Загружена комната " + (currentRoom + 1));
	}

	private Vector2 SourceToScreen(float x, float y)
	{
		Vector2 roomSize = RoomSizes[currentRoom];

		return new Vector2(
			RoomCenter.X + (x - roomSize.X / 2.0f) * RoomScale,
			RoomCenter.Y + (y - roomSize.Y / 2.0f) * RoomScale
		);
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
		door.Monitoring = true;

		CollisionShape2D shape = new CollisionShape2D();
		RectangleShape2D rectangle = new RectangleShape2D();

		if (side == DoorSide.Top || side == DoorSide.Bottom)
		{
			rectangle.Size = new Vector2(110, 75);
		}
		else
		{
			rectangle.Size = new Vector2(75, 110);
		}

		shape.Shape = rectangle;
		door.AddChild(shape);

		AddChild(door);

		door.BodyEntered += body => OnDoorEntered(body, side);

		GD.Print("Создана дверь: " + doorName);
	}

	private void OnDoorEntered(Node2D body, DoorSide side)
	{
		if (body != player || transitionStarted)
			return;

		int nextRoom = currentRoom;
		DoorSide destinationSide = side;

		switch (side)
		{
			case DoorSide.Bottom:
				nextRoom = currentRoom + 1;
				destinationSide = DoorSide.Top;
				break;

			case DoorSide.Top:
				nextRoom = currentRoom - 1;
				destinationSide = DoorSide.Bottom;
				break;

			case DoorSide.Right:
				nextRoom = currentRoom + 1;
				destinationSide = DoorSide.Left;
				break;

			case DoorSide.Left:
				nextRoom = currentRoom - 1;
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

	private void ApplyTransition(int nextRoom, int destinationSideValue)
	{
		DoorSide destinationSide = (DoorSide)destinationSideValue;

		LoadRoom(nextRoom);

		Vector2 spawnPosition;

		switch (destinationSide)
		{
			case DoorSide.Top:
				spawnPosition = SourceToScreen(
					RoomSizes[currentRoom].X / 2.0f,
					30
				);
				spawnPosition.Y += 90;
				break;

			case DoorSide.Bottom:
				spawnPosition = SourceToScreen(
					RoomSizes[currentRoom].X / 2.0f,
					RoomSizes[currentRoom].Y - 30
				);
				spawnPosition.Y -= 90;
				break;

			case DoorSide.Left:
				spawnPosition = SourceToScreen(
					25,
					RoomSizes[currentRoom].Y / 2.0f
				);
				spawnPosition.X += 90;
				break;

			default:
				spawnPosition = SourceToScreen(
					RoomSizes[currentRoom].X - 25,
					RoomSizes[currentRoom].Y / 2.0f
				);
				spawnPosition.X -= 90;
				break;
		}

		player.GlobalPosition = spawnPosition;

		CreateDoorTriggers();

		transitionStarted = false;

		GD.Print("Переход в комнату " + (currentRoom + 1));
	}

	private void ClearDoorTriggers()
	{
		foreach (Node child in GetChildren())
		{
			if (child is Area2D &&
				child.Name.ToString().StartsWith("RoomDoor"))
			{
				RemoveChild(child);
				child.QueueFree();
			}
		}
	}
}
