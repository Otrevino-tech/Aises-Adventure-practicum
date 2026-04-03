using Godot;
using System;
[Tool]
public partial class Settings : Control
{
	// store settings here 


	
	public override void _Ready()
	{
	
	}
	

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
	
	public void _go_back_cancel()
	{
		GetTree().ChangeSceneToFile("res://scenes/main_menu.tscn");
	}
	
	public void _go_back_in_game()
	{
		GetTree().ChangeSceneToFile("res://scenes/town.tscn");
	}

	
	//public void _power_saving_toggle(float val)
	//{
		//
	//}
	//
	public void _performance_toggle(int val)
	{
		if (val == 1){
			_overall_graphics_quality(0);
			_texture_quality(0);
			GetNode<OptionButton>("../HBoxContainer5/OptionButton").Disabled = false;
			GetNode<OptionButton>("../HBoxContainer6/OptionButton").Disabled = false;
			//GetNode("../HBoxContainer7/OptionButton").set_editable(false);\
		}
		if (val == 0){
			GetNode<OptionButton>("../HBoxContainer5/OptionButton").Disabled = true;
			GetNode<OptionButton>("../HBoxContainer6/OptionButton").Disabled = true;
			//GetNode("../HBoxContainer7/OptionButton").set_editable(true);
		}
			
	}
	
	public void _overall_graphics_quality(int quality)
	{
		ProjectSettings.SetSetting("rendering/anti_aliasing/quality/msaa_2d", quality); 
	}
	
	public void _texture_quality(int quality)
	{
		switch(quality) {
			 case 0 :
				ProjectSettings.SetSetting("rendering/textures/canvas_textures/default_texture_filter", 1);
				break; 
			case 1 : 
				ProjectSettings.SetSetting("rendering/textures/canvas_textures/default_texture_filter", 3);
				break;
			case 2 : 
				ProjectSettings.SetSetting("rendering/textures/canvas_textures/default_texture_filter", 5); 
				break; 
			case 3: 
				ProjectSettings.SetSetting("rendering/textures/canvas_textures/default_texture_filter", 7);
				break;
				
		}
	}
	//
	//public void _animations(string quality)
	//{
		//
	//}
}
