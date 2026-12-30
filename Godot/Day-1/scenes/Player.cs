using Godot;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 300f;

	private AnimatedSprite2D _anim;

	public override void _Ready()
	{
		_anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		Show();
		_anim.Play("idle");
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 direction = Input.GetVector(
			"move_left",
			"move_right",
			"move_up",
            "move_down"
		);

		Velocity = direction * Speed;
		MoveAndSlide();

		if (direction != Vector2.Zero)
		{
			if (direction.X != 0)
			{
				_anim.FlipH = direction.X < 0;
			}

			_anim.Play("run");
		}
		else
		{
			_anim.Play("idle");
		}
	}
}
