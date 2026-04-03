using Godot;
using System;
using System.Threading.Tasks;

public partial class mainmenu : Node
{
	[Export] public PackedScene LoadingScreen {get; set; }
	
	// Called when the node enters the scene trzee for the first time.
	public override void _Ready()
	{	
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
	//
	//private void addLoadingScreen(string pathtoNext)
	//{
		//if(LoadingScreen == null)
		//{
			//GD.PrintErr("LoadingScreen is not assigned in the editor"); 
			//return; 
		//}
		//var LoadingScreenInstance = LoadingScreen.Instantiate<LoadingScreen>(); 
		//if (LoadingScreenInstance == null)
		//{
			//GD.PrintErr("Failed to instantiate loading screen");
			//return; 
		//}
		//AddChild(LoadingScreenInstance);
		//LoadingScreenInstance.loadScene(pathtoNext);
	//}
	
	// Honestly should load fast enough to not need a loading screen; 
	private async void _on_start_pressed()
	{
	
		//current working method 
		GetTree().ChangeSceneToFile("res://scenes/town.tscn");
		
		// async method with loading screen
		//addLoadingScreen("res://scenes/town.tscn");
		
	}
	
	private void _on_load_pressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/savefiles.tscn");
	}	
	private void _on_settings_pressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/settings.tscn");
	}
	
	private void _on_credits_pressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/credits.tscn");
		//var credits = ResourceLoader.Load<PackedScene>().Instantiate();
		//GetTree().Root.AddChild(credits);

	}
	private void _on_profile_pressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/profile.tscn");

	}
	
	// Check if profile logged into ONLOAD
}
