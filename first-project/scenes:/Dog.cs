using Godot;

public partial class Dog : CharacterBody2D
{
	[Export] public float Speed = 300f;

	private AnimatedSprite2D _anim;
	private Vector2 _screenSize;

	public override void _Ready()
	{
		_anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_screenSize = GetViewportRect().Size;
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 input = Input.GetVector(
			"move_left", "move_right",
			"move_up", "move_down");

		Velocity = input * Speed;
		MoveAndSlide();

		// не выходим за пределы экрана
		Position = new Vector2(
			Mathf.Clamp(Position.X, 0, _screenSize.X),
			Mathf.Clamp(Position.Y, 0, _screenSize.Y));

		if (input != Vector2.Zero)
		{
			_anim.Play("run");
			if (input.X != 0)
				_anim.FlipH = input.X < 0; // кадры нарисованы вправо
		}
		else
		{
			_anim.Play("idle");
		}
	}
}
