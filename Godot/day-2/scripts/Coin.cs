using Godot;

public partial class Coin : Area2D
{
	[Signal] public delegate void CollectedEventHandler(int value);

	[Export] public int Value { get; set; } = 10;

	public override void _Ready()
	{
		AddToGroup("coins");
		BodyEntered += OnBodyEntered;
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
