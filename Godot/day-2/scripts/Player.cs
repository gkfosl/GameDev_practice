using Godot;

public partial class Player : CharacterBody2D
{
	[Export] public int Speed { get; set; } = 400;

	[Signal] public delegate void HitEventHandler();

	private Vector2 _screenSize;
	private AnimatedSprite2D _anim;

	public override void _Ready()
	{
		_screenSize = GetViewportRect().Size;
		_anim = GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");
		Hide();
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!Visible) return;

		var dir = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		Velocity = dir * Speed;
		MoveAndSlide();

		if (_anim != null)
		{
			if (Velocity.Length() > 0)
			{
				_anim.Play();
				if (Mathf.Abs(Velocity.X) > Mathf.Abs(Velocity.Y))
				{
					_anim.Animation = "walk";
					_anim.FlipV = false;
					_anim.FlipH = Velocity.X < 0;
				}
				else
				{
					bool down = Velocity.Y > 0;
					_anim.FlipH = false;
					if (down && _anim.SpriteFrames.HasAnimation("down"))
					{
						_anim.Animation = "down";
						_anim.FlipV = false;
					}
					else
					{
						_anim.Animation = "up";
						_anim.FlipV = down;
					}
				}
			}
			else _anim.Stop();
		}

		Position = new Vector2(
			Mathf.Clamp(Position.X, 0, _screenSize.X),
			Mathf.Clamp(Position.Y, 0, _screenSize.Y));

		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			if (GetSlideCollision(i).GetCollider() is Enemy)
			{
				OnHit();
				break;
			}
		}
	}

	public void Start(Vector2 pos)
	{
		Position = pos;
		Velocity = Vector2.Zero;
		Show();
		GetNode<CollisionShape2D>("CollisionShape2D")
			.SetDeferred(CollisionShape2D.PropertyName.Disabled, false);
	}

	private void OnHit()
	{
		Hide();
		EmitSignal(SignalName.Hit);
		GetNode<CollisionShape2D>("CollisionShape2D")
			.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
	}
}
