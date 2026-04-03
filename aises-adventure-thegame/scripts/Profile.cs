using Godot;
using System;

public partial class Profile : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//playerStats = 
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
	public void _go_back_cancel()
	{
		GetTree().ChangeSceneToFile("res://scenes/main_menu.tscn");
	}
	
	public void tab_select(int index)
	{
		//var stats = GetNode<Control>("Stats");
		//var scores = GetNode<Control>("Scores"); 
		//var awards = GetNode<Control>("Awards"); 
		//var settings = GetNode<Control>("Setting"); 
		//
		//scores.visible = false; 
		//awards.visible = false; 
		//settings.visible = false; 
		//stats.visible = false; 
		//
		//
		//switch(index)
		//{ 
			//case 0: 
				//stats.visible = true; 
				//break; 
			//
			//case 1: 
				//scores.visible = true;
				//break; 
		//
			//case 2: 
				//awards.visible = true;
				//break; 
		//
			//case 3: 
				//settings.visible = true;
				//break; 
		//}
	}
	
}
