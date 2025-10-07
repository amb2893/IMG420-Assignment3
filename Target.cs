using Godot;
using System;

public partial class Target : RigidBody2D
{
	[Export] public int Speed = 200;
	[Export] public PackedScene BulletScene;
	private Control _gameOverUI;
	private Sprite2D sprite;

	private Vector2 _facingDirection = new Vector2(0, -1);
	public override void _Ready()
	{
			sprite = GetNode<Sprite2D>("Sprite2D");

   	 	var area = GetNode<Area2D>("DetectionArea");
		area.BodyEntered += OnBodyEntered;
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 input = Vector2.Zero;

		if (Input.IsActionPressed("up"))
			input.Y -= 1;
		if (Input.IsActionPressed("down"))
			input.Y += 1;
		if (Input.IsActionPressed("left"))
			input.X -= 1;
		if (Input.IsActionPressed("right"))
			input.X += 1;

		if (input != Vector2.Zero)
		{
			_facingDirection = input.Normalized();
			LinearVelocity = input.Normalized() * Speed; // Move the rigidbody
		}
		else
		{
			LinearVelocity = Vector2.Zero;
		}

		if (Input.IsActionJustPressed("shoot"))
			Shoot();
	}

	private void Shoot()
	{
		if (BulletScene == null) return;

		var bullet = (Bullet)BulletScene.Instantiate();
		bullet.Position = GlobalPosition;
		bullet.Direction = _facingDirection;
		GetParent().AddChild(bullet);
	}
	public void SetGameOverUI(Control gameOverUI)
	{
		_gameOverUI = gameOverUI;
	}
	
	private void OnBodyEntered(Node body)
	{
		sprite.Hide();

		if (_gameOverUI != null)
			_gameOverUI.Visible = true;

		GetTree().Paused = true;
	}


}
