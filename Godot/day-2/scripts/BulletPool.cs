using Godot;
using System.Collections.Generic;

public partial class BulletPool : Node2D
{
	[Export] private PackedScene _bulletScene;
	[Export] private int _initialSize = 20;

	private readonly Queue<Bullet> _pool = new();

	public override void _Ready()
	{
		_bulletScene ??= GD.Load<PackedScene>("res://scenes/bullet.tscn");
		for (int i = 0; i < _initialSize; i++)
			_pool.Enqueue(CreateBullet());
	}

	public Bullet Get(Vector2 pos, Vector2 dir)
	{
		var b = _pool.Count > 0 ? _pool.Dequeue() : CreateBullet();
		b.Reset(pos, dir);
		return b;
	}

	public void Return(Bullet b)
	{
		b.Deactivate();
		_pool.Enqueue(b);
	}

	private Bullet CreateBullet()
	{
		var b = _bulletScene.Instantiate<Bullet>();
		b.Deactivate();
		b.Expired += Return;
		AddChild(b);
		return b;
	}
}
