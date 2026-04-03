using Godot;
using System;

public partial class splashscreenanimator : AnimationPlayer
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
			
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
	
	public void _on_animation_finished(string fade)
	{
		//GetTree().ChangeSceneToFile("res://scenes/transition.tscn");
		GetTree().ChangeSceneToFile("res://scenes/player.tscn");
	}
	
	public void _on_transition_animation_finished(string fire_transition)
	{
		GetTree().ChangeSceneToFile("");
	}
}
