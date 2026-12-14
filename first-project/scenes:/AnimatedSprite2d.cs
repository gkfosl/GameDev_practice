
using Godot;
using System;

public partial class AnimatedSprite2D : Godot.AnimatedSprite2D
{
	// Скорость движения собаки
	[Export] public float Speed = 150f;

	// Высота прыжка
	[Export] public float JumpHeight = 120f;

	// Продолжительность прыжка
	[Export] public float JumpDuration = 0.6f;

	private Vector2 startPosition;
	private float timer = 0f;

	public override void _Ready()
	{
		startPosition = Position;

		// Запускаем анимацию собаки
		Play("default");
	}

	public override void _Process(double delta)
	{
		timer += (float)delta;

		// Движение вправо
		Position += new Vector2(Speed * (float)delta, 0);

		// Делаем прыжок
		float progress = (timer % JumpDuration) / JumpDuration;

		// Плавная дуга прыжка
		float jump = Mathf.Sin(progress * Mathf.Pi) * JumpHeight;

		Position = new Vector2(
			Position.X,
			startPosition.Y - jump
		);
	}
}
