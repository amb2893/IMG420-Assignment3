using Godot;
using System;

public partial class Bullet : Area2D
{
	[Export] public int Speed = 500;
	public Vector2 Direction = new Vector2(0, -1); // Default up
		public override void _Ready()
		{
			AddToGroup("bee");
		}
	public override void _PhysicsProcess(double delta)
	{
		Position += Direction.Normalized() * Speed * (float)delta;

		// Remove bullet if it leaves the screen
		if (Position.X < -10 || Position.X > 2000 || Position.Y < -10 || Position.Y > 2000)
			QueueFree();
	}


	private void _on_body_entered(Node body)
	{

		if (body is Boid)
			QueueFree();
		
	}

}
