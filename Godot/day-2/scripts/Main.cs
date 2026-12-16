
using Godot;

public partial class Main : Node2D
{
	private Player _player;
	private Enemy _dog;
	private Coin _coin;

	private RandomNumberGenerator _rng =
		new RandomNumberGenerator();

	public override void _Ready()
	{
		_rng.Randomize();

		_player = GetNode<Player>("Background/Player");

		Vector2 screen = GetViewport().GetVisibleRect().Size;

		// Создаём кота
		_player.Start(new Vector2(
			screen.X * 0.5f,
			screen.Y * 0.75f
		));

		// Создаём собаку
		PackedScene dogScene =
			GD.Load<PackedScene>("res://scenes/Enemy.tscn");

		if (dogScene == null)
		{
			GD.PrintErr("Не найдена Enemy.tscn");
			return;
		}

		_dog = dogScene.Instantiate<Enemy>();
		AddChild(_dog);

		// Собака появляется дальше от кота
		float leftSpace = _player.GlobalPosition.X - 40;
		float rightSpace = screen.X - 40 - _player.GlobalPosition.X;

		float dogX = leftSpace >= rightSpace
			? _player.GlobalPosition.X - 200
			: _player.GlobalPosition.X + 200;

		dogX = Mathf.Clamp(dogX, 40, screen.X - 40);

		_dog.GlobalPosition = new Vector2(
			dogX,
			_player.GlobalPosition.Y
		);

		_dog.SetTarget(_player);

		// Создаём монету
		SpawnCoin(screen);
	}

	private void SpawnCoin(Vector2 screen)
	{
		PackedScene coinScene =
			GD.Load<PackedScene>("res://scenes/coin.tscn");

		if (coinScene == null)
		{
			GD.PrintErr("Не найдена coin.tscn");
			return;
		}

		_coin = coinScene.Instantiate<Coin>();

		// Уменьшаем монетку и её область столкновения
		_coin.Scale = new Vector2(0.65f, 0.65f);

		AddChild(_coin);

		Vector2 randomPosition = Vector2.Zero;

		// Выбираем случайное место
		for (int i = 0; i < 100; i++)
		{
			randomPosition = new Vector2(
				_rng.RandfRange(40, screen.X - 40),
				_rng.RandfRange(40, screen.Y - 40)
			);

			if (randomPosition.DistanceTo(
				_player.GlobalPosition) > 150)
			{
				break;
			}
		}

		_coin.GlobalPosition = randomPosition;

		_coin.Collected += OnCoinCollected;

		GD.Print("Монета появилась в новом месте!");
	}

	private void OnCoinCollected(int value)
	{
		GD.Print("Монета собрана! Счёт: ", value);

		if (_dog != null && IsInstanceValid(_dog))
		{
			_dog.StopAndSit();
		}
	}
}
