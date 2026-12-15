using Godot;

public partial class Dog : Area2D
{
	[Export] public int Speed { get; set; } = 400;

	private AnimatedSprite2D _anim;
	private Vector2 _screenSize;

	public override void _Ready()
	{
		_anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_screenSize = GetViewportRect().Size;

		Position = _screenSize / 2;
		_anim.Play("idle");
	}

	public override void _Process(double delta)
	{
		Vector2 input = Input.GetVector(
			"move_left", "move_right",
			"move_up", "move_down");

		if (input != Vector2.Zero)
		{
			_anim.Play("run");

			if (input.X != 0)
				_anim.FlipH = input.X < 0;
		}
		else
		{
			_anim.Play("idle");
		}

		Position += input * Speed * (float)delta;

		Position = new Vector2(
			Mathf.Clamp(Position.X, 0, _screenSize.X),
			Mathf.Clamp(Position.Y, 0, _screenSize.Y));
	}
}
