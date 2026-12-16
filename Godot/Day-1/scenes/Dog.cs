using Godot;

// Игрок — CharacterBody2D: движение кодом через Velocity + MoveAndSlide.
// В Day 1 это был Area2D с ручным Position += velocity*delta;
// перешли на CharacterBody2D ради корректных столкновений со стенами.
public partial class Player : CharacterBody2D
{
	[Export] public int Speed { get; set; } = 400;   // px/sec, виден в Inspector
	public Vector2 ScreenSize;                       // размер окна

	[Signal] public delegate void HitEventHandler();        // "в меня попали"

	private AnimatedSprite2D _anim;

	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size;
		_anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		Hide();                                         // прячем до нажатия Start
	}

	public override void _PhysicsProcess(double delta)
	{
		// 1. Ввод — нормализованный вектор направления (-1..1 по каждой оси).
		//    GetVector уже нормализует по диагонали, не надо делать это вручную.
		var dir = Input.GetVector(
			"move_left", "move_right", "move_up", "move_down");

		// 2. Скорость + движение. MoveAndSlide САМ использует физический
		//    delta — НЕ умножаем Velocity на delta ещё раз (как в Day 1).
		Velocity = dir * Speed;
		MoveAndSlide();

		// 3. Анимация: идём или стоим + выбор спрайта и отражение.
		if (Velocity.Length() > 0)
		{
			_anim.Play();
			if (Mathf.Abs(Velocity.X) > Mathf.Abs(Velocity.Y))
			{
				_anim.Animation = "walk";      // горизонтальное движение
				_anim.FlipV = false;
				_anim.FlipH = Velocity.X < 0;   // смотрит влево
			}
			else
			{
				_anim.Animation = "up";        // вертикальное движение
				_anim.FlipV = Velocity.Y > 0;    // смотрит вниз
			}
		}
		else _anim.Stop();

		// 4. Держим игрока в пределах экрана (границ уровня нет).
		Position = new Vector2(
			x: Mathf.Clamp(Position.X, 0, ScreenSize.X),
			y: Mathf.Clamp(Position.Y, 0, ScreenSize.Y));

		// 5. Проверяем столкновения с врагами ПОСЛЕ движения.
		//    CharacterBody2D не эмитит body_entered — перебираем слайды.
		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			var collider = GetSlideCollision(i).GetCollider();
			if (collider is Enemy)
			{
				OnHit();
				break;
			}
		}
	}

	// Вызывается из Main.NewGame: ставит игрока на старт,
	// обнуляет скорость и снова включает коллизию.
	public void Start(Vector2 pos)
	{
		Position = pos;
		Show();
		Velocity = Vector2.Zero;
		GetNode<CollisionShape2D>("CollisionShape2D")
			.SetDeferred(CollisionShape2D.PropertyName.Disabled, false);
	}

	private void OnHit()
	{
		Hide();                                                // спрятали спрайт
		EmitSignal(SignalName.Hit);                        // сообщили Main -> GameOver
		GetNode<CollisionShape2D>("CollisionShape2D")
			.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
	}
}
