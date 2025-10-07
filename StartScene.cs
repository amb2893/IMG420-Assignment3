using Godot;
using System;

public partial class StartScene : CanvasLayer
{
	[Export] private PackedScene FlockScene;
	private Label _titleLabel;
	private Button _startButton;

	public override void _Ready()
	{
		_titleLabel = GetNode<Label>("TitleLabel");
		_startButton = GetNode<Button>("StartButton");

		// Connect the button signal
		_startButton.Pressed += OnStartButtonPressed;

		// Pause the game until the player starts
		//GetTree().Paused = true;
	}

	private void OnStartButtonPressed()
	{
		// Hide UI
		_titleLabel.Hide();
		_startButton.Hide();
		//GetTree().Paused = false;
		// Instantiate the game scene
		if (FlockScene != null)
		{
			Node2D flock = FlockScene.Instantiate<Node2D>();
			
			AddChild(flock);
		}

		// Unpause the game
		
	}
}
