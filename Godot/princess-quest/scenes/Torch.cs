using Godot;

public partial class Torch : Node2D
{
	public bool IsLit { get; private set; }

	public void Light()
	{
		if (IsLit)
			return;

		IsLit = true;
		QueueRedraw();
	}

	public override void _Draw()
	{
		if (!IsLit)
			return;

		Color glow = new Color(1f, 0.55f, 0.05f, 0.22f);
		Color orange = new Color("#ff8b16");
		Color yellow = new Color("#ffe45c");
		Color white = new Color("#fff5c4");

		DrawCircle(Vector2.Zero, 27, glow);

		DrawPolygon(
			new Vector2[]
			{
				new Vector2(-9, 7),
				new Vector2(-7, -5),
				new Vector2(-2, -15),
				new Vector2(0, -25),
				new Vector2(5, -12),
				new Vector2(9, -3),
				new Vector2(7, 7)
			},
			new Color[] { orange }
		);

		DrawCircle(new Vector2(0, -7), 5, yellow);
		DrawCircle(new Vector2(0, -10), 2, white);
	}
}
