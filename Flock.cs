using Godot;
using System;

public partial class Flock : Node2D
{
	[Export] public int NumberOfBoids = 10;
	[Export] public PackedScene BoidScene;
	
	[Export] public NodePath TargetPath;       // Reference to Target
	[Export] public NodePath GameOverUIPath;   // Reference to GameOverUI

	private RigidBody2D _target;
	private Control _gameOverUI;

	private float elapsedTime = 0f;
	private Label scoreLabel;
	private Timer _spawnTimer;

	public override void _Ready()
	{
		// Get nodes
		scoreLabel = GetNode<Label>("ScoreLabel");
		UpdateScoreLabel();

		_target = GetNode<RigidBody2D>(TargetPath);
		_gameOverUI = GetNode<Control>(GameOverUIPath);

		// Pass GameOverUI reference to Target
		if (_target is Target t)
			t.SetGameOverUI(_gameOverUI);

		if (BoidScene == null)
		{
			GD.PrintErr("BoidScene not set.");
			return;
		}

		// Spawn initial boids
		for (int i = 0; i < NumberOfBoids; i++)
			SpawnBoid();

		// Spawn timer
		_spawnTimer = new Timer();
		_spawnTimer.WaitTime = 2.5f;
		_spawnTimer.OneShot = false;
		_spawnTimer.Autostart = true;
		_spawnTimer.Timeout += OnSpawnTimerTimeout;
		AddChild(_spawnTimer);
	}

	public override void _Process(double delta)
	{
		elapsedTime += (float)delta;
		UpdateScoreLabel();
	}

	private void OnSpawnTimerTimeout()
	{
		SpawnBoid();
	}

	private void SpawnBoid()
	{
		if (BoidScene == null) return;

		Boid boid = BoidScene.Instantiate<Boid>();
		boid.SetTarget(_target); // Use reference
		AddChild(boid);
	}

	private void UpdateScoreLabel()
	{
		int seconds = (int)(elapsedTime % 60);
		scoreLabel.Text = $"Score: {seconds}";
	}

	public void RestartGame()
	{
		GD.Print("Restarting scene...");
		GetTree().ReloadCurrentScene();
	}
}
