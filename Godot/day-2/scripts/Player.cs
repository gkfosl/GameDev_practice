
using Godot;
using System.Collections.Generic;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 300f;
	[Export] public float SprintMultiplier { get; set; } = 1.6f;

	[Signal]
	public delegate void HitEventHandler();

	private AnimatedSprite2D _anim;
	private readonly List<Vector2> _pathHistory = new();

	public override void _Ready()
	{
		_anim = GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");
		Hide();
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!Visible) return;

		Vector2 direction = Vector2.Zero;

		if (Input.IsKeyPressed(Key.W)) direction.Y -= 1;
		if (Input.IsKeyPressed(Key.S)) direction.Y += 1;
		if (Input.IsKeyPressed(Key.A)) direction.X -= 1;
		if (Input.IsKeyPressed(Key.D)) direction.X += 1;

		direction = direction.Normalized();

		float currentSpeed = Speed;

		if (Input.IsKeyPressed(Key.Space))
			currentSpeed *= SprintMultiplier;

		Velocity = direction * currentSpeed;

		MoveAndSlide();

		// Запоминаем путь кота
		_pathHistory.Add(GlobalPosition);

		if (_pathHistory.Count > 600)
			_pathHistory.RemoveAt(0);

		UpdateAnimation();
	}

	// Собака получает точку из следа кота
	public Vector2 GetTrailPosition(int framesBehind)
	{
		if (_pathHistory.Count == 0)
			return GlobalPosition;

		int index = Mathf.Max(
			0,
			_pathHistory.Count - 1 - framesBehind
		);

		return _pathHistory[index];
	}

	private void UpdateAnimation()
	{
		if (_anim == null) return;

		if (Velocity.Length() < 1)
		{
			_anim.Stop();
			return;
		}

		_anim.Play();

		if (Mathf.Abs(Velocity.X) > Mathf.Abs(Velocity.Y))
		{
			_anim.Animation = "walk";
			_anim.FlipH = Velocity.X < 0;
			_anim.FlipV = false;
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

	public void Start(Vector2 pos)
	{
		Position = pos;
		Velocity = Vector2.Zero;

		_pathHistory.Clear();
		_pathHistory.Add(GlobalPosition);

		Show();

		GetNode<CollisionShape2D>("CollisionShape2D")
			.SetDeferred(CollisionShape2D.PropertyName.Disabled, false);
	}

	public void TakeHit()
	{
		if (!Visible) return;

		Velocity = Vector2.Zero;
		Hide();

		GetNode<CollisionShape2D>("CollisionShape2D")
			.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);

		EmitSignal(SignalName.Hit);
	}
}
