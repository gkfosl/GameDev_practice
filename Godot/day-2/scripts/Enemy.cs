using Godot;

public partial class Enemy : RigidBody2D
{
	private AnimatedSprite2D _anim;
	private string _current = "";

	public override void _Ready()
	{
		AddToGroup("enemies");
		PhysicsMaterialOverride = new PhysicsMaterial { Bounce = 0.8f, Friction = 0.2f };
		LockRotation = true;

		_anim = GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");
		UpdateAnimation();
	}

	public override void _PhysicsProcess(double delta)
	{
		UpdateAnimation();

		if (GlobalPosition.Y > 1200f)
			QueueFree();
	}

	private void UpdateAnimation()
	{
		if (_anim == null || _anim.SpriteFrames == null) return;

		var v = LinearVelocity;
		string name;

		if (v.Length() < 20f)
		{
			name = "idle";
			_anim.FlipH = false;
		}
		else if (Mathf.Abs(v.X) > Mathf.Abs(v.Y))
		{
			name = "walk";
			_anim.FlipH = v.X < 0;
		}
		else
		{
			name = v.Y > 0 ? "down" : "up";
			_anim.FlipH = false;
		}

		Play(name);
	}

	private void Play(string name)
	{
		if (name == _current || !_anim.SpriteFrames.HasAnimation(name)) return;
		_current = name;
		_anim.Play(name);
	}
}
