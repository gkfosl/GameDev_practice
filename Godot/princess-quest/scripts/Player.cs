using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed = 100f;

	private AnimatedSprite2D sprite;

	public bool IsDead { get; private set; }
	public bool IsAttacking { get; private set; }

	public event Action AttackStarted;
	public event Action DiedAnimationFinished;

	private bool attackWasPressed;
	private Vector2 lastDirection = Vector2.Down;

	public override void _Ready()
	{
		sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		sprite.AnimationFinished += OnAnimationFinished;
		PlayAnimation("walk_lantern");
	}

	public override void _PhysicsProcess(double delta)
	{
		if (IsDead)
			return;

		bool attackPressed = Input.IsKeyPressed(Key.Space);

		if (attackPressed && !attackWasPressed && !IsAttacking)
		{
			attackWasPressed = true;
			Attack();
		}

		if (!attackPressed)
			attackWasPressed = false;

		if (IsAttacking)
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
		else if (sprite.Animation == "walk_lantern")
		{
			sprite.Stop();
		}
	}

	private void Attack()
	{
		IsAttacking = true;
		Velocity = Vector2.Zero;

		PlayAnimation("sword_attack", false);
		AttackStarted?.Invoke();
	}

	public void Die()
	{
		if (IsDead)
			return;

		IsDead = true;
		IsAttacking = false;
		Velocity = Vector2.Zero;

		sprite.Stop();
		PlayAnimation("death", false);
	}

	private void OnAnimationFinished()
	{
		if (IsDead)
		{
			DiedAnimationFinished?.Invoke();
			return;
		}

		if (IsAttacking)
		{
			IsAttacking = false;
			PlayAnimation("walk_lantern");
		}
	}

	private void PlayAnimation(string animationName, bool loop = true)
	{
		if (sprite.SpriteFrames == null)
			return;

		if (!sprite.SpriteFrames.HasAnimation(animationName))
		{
			GD.PushWarning("Не найдена анимация: " + animationName);
			return;
		}

		sprite.Play(animationName);
	}
}
