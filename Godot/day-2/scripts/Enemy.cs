
using Godot;

public partial class Enemy : RigidBody2D
{
	[Export] public float ChaseSpeed { get; set; } = 190f;

	// Чем больше число, тем дальше собака отстаёт
	[Export] public int FollowDelay { get; set; } = 35;

	private AnimatedSprite2D _anim;
	private Player _target;

	private bool _sitting = false;
	private string _current = "";

	public override void _Ready()
	{
		AddToGroup("enemies");

		// Собака не падает под действием гравитации
		GravityScale = 0;
		LockRotation = true;
		LinearVelocity = Vector2.Zero;

		CollisionLayer = 2;
		CollisionMask = 1;

		ContactMonitor = true;
		MaxContactsReported = 8;

		BodyEntered += OnBodyEntered;

		_anim = GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");
	}

	public void SetTarget(Player target)
	{
		_target = target;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_sitting)
		{
			LinearVelocity = Vector2.Zero;
			Play("sit");
			return;
		}

		if (_target == null || !_target.Visible)
		{
			LinearVelocity = Vector2.Zero;
			Play("idle");
			return;
		}

		// Берём старую точку из пути кота
		Vector2 targetPosition =
			_target.GetTrailPosition(FollowDelay);

		// Двигаемся именно к ней, а не напрямую к коту
		Vector2 direction =
			targetPosition - GlobalPosition;

		if (direction.Length() > 8)
		{
			LinearVelocity = direction.Normalized() * ChaseSpeed;
			UpdateAnimation();
		}
		else
		{
			LinearVelocity = Vector2.Zero;
			Play("idle");
		}
	}

	private void OnBodyEntered(Node body)
	{
		if (body is Player player)
			player.TakeHit();
	}

	public void StopAndSit()
	{
		_sitting = true;
		LinearVelocity = Vector2.Zero;
		Play("sit");
	}

	private void UpdateAnimation()
	{
		if (_anim == null) return;

		if (Mathf.Abs(LinearVelocity.X) >
			Mathf.Abs(LinearVelocity.Y))
		{
			_anim.FlipH = LinearVelocity.X < 0;
			Play("walk");
		}
		else
		{
			_anim.FlipH = false;

			if (LinearVelocity.Y > 0)
				Play("down");
			else
				Play("up");
		}
	}

	private void Play(string name)
	{
		if (_anim == null) return;
		if (!_anim.SpriteFrames.HasAnimation(name)) return;
		if (_current == name) return;

		_current = name;
		_anim.Play(name);
	}
}
