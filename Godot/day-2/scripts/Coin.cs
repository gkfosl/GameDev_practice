
using Godot;

public partial class Coin : Area2D
{
	[Signal]
	public delegate void CollectedEventHandler(int value);

	[Export] public int Value { get; set; } = 10;
	[Export] public float SpinSpeed { get; set; } = 4f;

	public override void _Ready()
	{
		AddToGroup("coins");

		CollisionLayer = 4;
		CollisionMask = 1;

		Monitoring = true;
		Monitorable = true;

		BodyEntered += OnBodyEntered;
	}

	public override void _Process(double delta)
	{
		Rotation += SpinSpeed * (float)delta;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player)
		{
			EmitSignal(SignalName.Collected, Value);
			QueueFree();
		}
	}
}
