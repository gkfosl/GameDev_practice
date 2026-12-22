
using Godot;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed = 100.0f;

	private AnimatedSprite2D sprite;

	private bool isAttacking = false;
	private bool isDead = false;
	private bool attackWasPressed = false;
	private bool deathWasPressed = false;

	private Vector2 lastDirection = Vector2.Down;

	public override void _Ready()
	{
		sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		sprite.AnimationFinished += OnAnimationFinished;

		PlayAnimation("walk_lantern");
	}

	public override void _PhysicsProcess(double delta)
	{
		if (isDead)
			return;

		if (Input.IsKeyPressed(Key.K) && !deathWasPressed)
		{
			deathWasPressed = true;
			Die();
			return;
		}

		if (!Input.IsKeyPressed(Key.K))
			deathWasPressed = false;

		bool attackPressed = Input.IsKeyPressed(Key.Space);

		if (attackPressed && !attackWasPressed && !isAttacking)
		{
			attackWasPressed = true;
			Attack();
		}

		if (!attackPressed)
			attackWasPressed = false;

		if (isAttacking)
		{
			Velocity = Vector2.Zero;
			MoveAndSlide();
			return;
		}

		Vector2 direction = Vector2.Zero;

		if (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left))
			direction.X -= 1;

		if (Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right))
			direction.X += 1;

		if (Input.IsKeyPressed(Key.W) || Input.IsKeyPressed(Key.Up))
			direction.Y -= 1;

		if (Input.IsKeyPressed(Key.S) || Input.IsKeyPressed(Key.Down))
			direction.Y += 1;

		direction = direction.Normalized();

		Velocity = direction * Speed;
		MoveAndSlide();

		if (direction != Vector2.Zero)
		{
			lastDirection = direction;

			if (direction.X < 0)
				sprite.FlipH = true;
			else if (direction.X > 0)
				sprite.FlipH = false;

			PlayAnimation("walk_lantern");
		}
		else
		{
			sprite.Stop();
		}
	}

	private void Attack()
	{
		isAttacking = true;
		Velocity = Vector2.Zero;
		PlayAnimation("sword_attack", false);
	}

	private void Die()
	{
		isDead = true;
		Velocity = Vector2.Zero;
		PlayAnimation("death", false);
	}

	private void OnAnimationFinished()
	{
		if (isDead)
			return;

		if (isAttacking)
		{
			isAttacking = false;
			PlayAnimation("walk_lantern");
		}
	}

	private void PlayAnimation(string animationName, bool loop = true)
	{
		if (sprite.SpriteFrames == null)
			return;

		if (!sprite.SpriteFrames.HasAnimation(animationName))
			return;

		sprite.Play(animationName);
	}
}
