
using Godot;

public partial class Main : Node2D
{
	private Player _player;
	private Enemy _dog;
	private Coin _coin;

	public override void _Ready()
	{
		_player = GetNode<Player>("Background/Player");

		Vector2 screen = GetViewport().GetVisibleRect().Size;

		// Кот появляется на земле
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

		// Собака появляется рядом с котом
	_dog.GlobalPosition =
	_player.GlobalPosition + new Vector2(-220, 0);

		_dog.SetTarget(_player);

		// Создаём монету
		PackedScene coinScene =
			GD.Load<PackedScene>("res://scenes/coin.tscn");

		if (coinScene == null)
		{
			GD.PrintErr("Не найдена coin.tscn");
			return;
		}

		_coin = coinScene.Instantiate<Coin>();
		AddChild(_coin);

		_coin.GlobalPosition = new Vector2(
			screen.X * 0.75f,
			screen.Y * 0.5f
		);

		_coin.Collected += OnCoinCollected;
	}

	private void OnCoinCollected(int value)
	{
		GD.Print("Монета собрана!");

		if (_dog != null && IsInstanceValid(_dog))
			_dog.StopAndSit();
	}
}
