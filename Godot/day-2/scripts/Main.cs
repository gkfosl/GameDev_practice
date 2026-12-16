using Godot;

public partial class Main : Node
{
	private PackedScene _enemyScene;
	private PackedScene _coinScene;

	private Player _player;
	private Hud _hud;
	private BulletPool _bulletPool;
	private Timer _scoreTimer;
	private Timer _enemyTimer;
	private Timer _coinTimer;

	private GameState _state = GameState.Menu;
	private double _shootCooldown;
	private readonly RandomNumberGenerator _rng = new();

	public override void _Ready()
	{
		_enemyScene = GD.Load<PackedScene>("res://scenes/enemy.tscn");
		_coinScene  = GD.Load<PackedScene>("res://scenes/coin.tscn");

		_player     = GetNode<Player>("Player");
		_hud        = GetNode<Hud>("HUD");
		_bulletPool = GetNode<BulletPool>("BulletPool");
		_scoreTimer = GetNode<Timer>("ScoreTimer");
		_enemyTimer = GetNode<Timer>("EnemyTimer");
		_coinTimer  = GetNode<Timer>("CoinTimer");

		_scoreTimer.WaitTime = 1.0;
		_enemyTimer.WaitTime = 0.8;
		_coinTimer.WaitTime  = 2.0;
		_rng.Randomize();

		_player.Hit         += OnPlayerHit;
		_hud.StartPressed   += NewGame;
		_scoreTimer.Timeout += () => _hud.AddScore(1);
		_enemyTimer.Timeout += SpawnEnemy;
		_coinTimer.Timeout  += SpawnCoin;

		SetState(GameState.Menu);
	}

	public override void _Process(double delta)
	{
		if (_state != GameState.Playing) return;

		_shootCooldown -= delta;
		if (Input.IsActionPressed("shoot") && _shootCooldown <= 0)
		{
			_bulletPool.Get(_player.Position + new Vector2(0, -30), Vector2.Up);
			_shootCooldown = 0.25;
		}
	}

	private void NewGame()
	{
		GetTree().CallGroup("enemies", Node.MethodName.QueueFree);
		GetTree().CallGroup("coins",   Node.MethodName.QueueFree);

		SetState(GameState.Playing);
		_player.Start(new Vector2(240, 450));
		_scoreTimer.Start();
		_enemyTimer.Start();
		_coinTimer.Start();
	}

	private void OnPlayerHit()
	{
		_scoreTimer.Stop();
		_enemyTimer.Stop();
		_coinTimer.Stop();
		SetState(GameState.GameOver);
	}

	private void SetState(GameState s)
	{
		_state = s;
		_hud.SetState(s);
	}

	private void SpawnEnemy()
	{
		var enemy = _enemyScene.Instantiate<Enemy>();
		enemy.Position = new Vector2(_rng.RandfRange(30, 450), -50);
		AddChild(enemy);
	}

	private void SpawnCoin()
	{
		var coin = _coinScene.Instantiate<Coin>();
		coin.Position = new Vector2(_rng.RandfRange(40, 440), _rng.RandfRange(120, 650));
		coin.Collected += _hud.AddScore;
		AddChild(coin);
	}
}
