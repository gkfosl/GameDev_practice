using Godot;

public partial class Enemy : CharacterBody2D
{
	public Player Target { get; set; }

	[Export] public float Speed = 42f;

	private float stunTimer = 0f;

	public bool IsStunned => stunTimer > 0f;

	public override void _Ready()
	{
		CollisionLayer = 2;
		CollisionMask = 1;

		CircleShape2D circle = new CircleShape2D();
		circle.Radius = 12;

		CollisionShape2D shape = new CollisionShape2D();
		shape.Shape = circle;

		AddChild(shape);
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!GodotObject.IsInstanceValid(Target))
			return;

		if (stunTimer > 0)
		{
			stunTimer -= (float)delta;
			Velocity = Vector2.Zero;
			MoveAndSlide();
			return;
		}

		Vector2 direction = Target.GlobalPosition - GlobalPosition;

		if (direction.Length() > 25)
			Velocity = direction.Normalized() * Speed;
		else
			Velocity = Vector2.Zero;

		MoveAndSlide();
	}

	public void Stun(float seconds = 10f)
	{
		stunTimer = seconds;
		Velocity = Vector2.Zero;
		QueueRedraw();
	}

	public override void _Draw()
	{
		Color shadow = new Color("#100719");
		Color green = new Color("#20e600");

		// Тело и голова.
		DrawRect(new Rect2(-14, -5, 28, 38), shadow);
		DrawRect(new Rect2(-18, 4, 36, 24), shadow);

		// Длинные уши.
		DrawPolygon(
			new Vector2[]
			{
				new Vector2(-14, 3),
				new Vector2(-18, -35),
				new Vector2(-5, -17),
				new Vector2(-3, 5)
			},
			new Color[] { shadow }
		);

		DrawPolygon(
			new Vector2[]
			{
				new Vector2(5, 3),
				new Vector2(18, -35),
				new Vector2(17, -8),
				new Vector2(12, 8)
			},
			new Color[] { shadow }
		);

		// Зелёные внутренние части ушей.
		DrawRect(new Rect2(-15, -27, 4, 15), green);
		DrawRect(new Rect2(11, -25, 4, 15), green);

		// Большой зелёный глаз.
		DrawCircle(new Vector2(0, 3), 9, green);
		DrawCircle(new Vector2(0, 3), 5, shadow);
		DrawCircle(new Vector2(0, 3), 2, green);

		// Зелёные отметины на теле.
		DrawRect(new Rect2(-9, 17, 5, 3), green);
		DrawRect(new Rect2(2, 20, 5, 3), green);
		DrawRect(new Rect2(10, 13, 3, 5), green);
		DrawRect(new Rect2(-4, 30, 5, 3), green);

		// Небольшой хвост.
		DrawRect(new Rect2(5, 34, 4, 13), shadow);
	}
}
