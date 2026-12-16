
using Godot;

public partial class Hud : CanvasLayer
{
	[Signal]
	public delegate void StartPressedEventHandler();

	private Label _scoreLabel;
	private Label _messageLabel;
	private Button _startButton;

	private int _score;

	public override void _Ready()
	{
		_scoreLabel = GetNode<Label>("ScoreLabel");
		_messageLabel = GetNode<Label>("MessageLabel");
		_startButton = GetNode<Button>("StartButton");

		_startButton.Pressed += () =>
			EmitSignal(SignalName.StartPressed);
	}

	public void AddScore(int amount)
	{
		_score += amount;
		_scoreLabel.Text = $"Счёт: {_score}";
	}

	public void SetState(GameState state)
	{
		switch (state)
		{
			case GameState.Menu:

				_score = 0;
				_scoreLabel.Text = "Счёт: 0";

				_messageLabel.Text = "Dodge the Creeps";
				_messageLabel.Show();

				_startButton.Text = "Start";
				_startButton.Show();

				break;

			case GameState.Playing:

				_score = 0;
				_scoreLabel.Text = "Счёт: 0";

				_messageLabel.Hide();
				_startButton.Hide();

				break;

			case GameState.GameOver:

				_messageLabel.Text =
					$"Game Over\nСчёт: {_score}";

				_messageLabel.Show();

				_startButton.Text = "Retry";
				_startButton.Show();

				break;
		}
	}
}
