
using Godot;
using System.Collections.Generic;

public partial class BulletPool : Node2D
{
	[Export] private PackedScene _bulletScene;
	[Export] private int _initialSize = 20;

	private readonly Queue<Bullet> _pool = new();

	public override void _Ready()
	{
		_bulletScene ??=
			GD.Load<PackedScene>("res://scenes/bullet.tscn");

		for (int i = 0; i < _initialSize; i++)
			_pool.Enqueue(CreateBullet());
	}

	public Bullet Get(Vector2 pos, Vector2 dir)
	{
		var bullet = _pool.Count > 0
			? _pool.Dequeue()
			: CreateBullet();

		bullet.Reset(pos, dir);

		return bullet;
	}

	public void Return(Bullet bullet)
	{
		bullet.Deactivate();
		_pool.Enqueue(bullet);
	}

	private Bullet CreateBullet()
	{
		var bullet = _bulletScene.Instantiate<Bullet>();

		bullet.Deactivate();
		bullet.Expired += Return;

		AddChild(bullet);

		return bullet;
	}
}
