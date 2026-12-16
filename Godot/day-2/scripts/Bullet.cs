
using Godot;

public partial class Bullet : Area2D
{
	[Signal]
	public delegate void ExpiredEventHandler(Bullet bullet);

	public Vector2 Velocity;

	private const float Speed = 600f;
	private bool _active;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	public void Reset(Vector2 pos, Vector2 dir)
	{
		Position = pos;
		Velocity = dir.Normalized() * Speed;
		_active = true;

		Show();
		SetPhysicsProcess(true);

		SetDeferred(Area2D.PropertyName.Monitoring, true);
	}

	public void Deactivate()
	{
		_active = false;
		Velocity = Vector2.Zero;

		Hide();
		SetPhysicsProcess(false);

		SetDeferred(Area2D.PropertyName.Monitoring, false);
	}

	public override void _PhysicsProcess(double delta)
	{
		Position += Velocity * (float)delta;

		if (Position.Y < -50f ||
			Position.Y > 1000f ||
			Position.X < -50f ||
			Position.X > 600f)
		{
			Expire();
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		if (!_active) return;

		if (body is Enemy)
			body.QueueFree();

		Expire();
	}

	private void Expire()
	{
		if (!_active) return;

		_active = false;
		EmitSignal(SignalName.Expired, this);
	}
}
