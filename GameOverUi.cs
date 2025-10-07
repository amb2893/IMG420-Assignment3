using Godot;
using System;

public partial class GameOverUi : Control 
{
	public override void _Ready()
{
	GD.Print("GameOverUi ready");

	var button = GetNode<Button>("RestartButton");

	if (button != null)
	{
		button.Pressed += OnRestartButtonPressed; 
		GD.Print("Connected restart button signal!");
	}
	else
	{
		GD.PrintErr("RestartButton not found!");
	}

	Visible = false; 
}

private void OnRestartButtonPressed()
{
	GD.Print("Restart button clicked!");

	var flock = GetParent() as Flock;
	if (flock != null)
	{
		GetTree().Paused = false;

		flock.RestartGame();
	}
	else
	{
		GD.PrintErr("Flock parent not found!");
	}
}

}
