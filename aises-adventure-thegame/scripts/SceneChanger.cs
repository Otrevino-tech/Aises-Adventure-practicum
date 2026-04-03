using Godot;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

public partial class LoadingScreen : Control
{
	private string next_scene_path = ""; 
	
	public override void _Ready()
	{
		this.Visible = false; 
	}
	
	public void loadScene(string path)
	{
		// current scene should be loading screen
		next_scene_path = path; 
		this.Visible = true; // make loading screen visible 
		ResourceLoader.LoadThreadedRequest(next_scene_path); // prep next scene 
	}
	
	public override void _Process(double delta)
	{
		if (!string.IsNullOrEmpty(next_scene_path))
		{
			// returns progress as array contain ratio of completion between 0.0 and 1.0
			var load_status = ResourceLoader.LoadThreadedGetStatus(next_scene_path,[]);
			
			switch(load_status)
			{
				case ResourceLoader.ThreadLoadStatus.Loaded: 
					
					var loadedResource = ResourceLoader.LoadThreadedGet(next_scene_path); 
					if (loadedResource is PackedScene nextScene)
					{
						GetTree().ChangeSceneToPacked(nextScene); 
					}
					else 
					{
						GD.PrintErr("Failed to load scene: Loaded Resource is not a Packed Scene!"); 
					}
					next_scene_path = "";
					this.Visible = false; 
					break;
				
				case ResourceLoader.ThreadLoadStatus.Failed:
					GD.PrintErr("Failed to load Scene: ", next_scene_path);
					next_scene_path = ""; 
					this.Visible = false;
					break;

				// add in-progress case 
				// add not a resource case 
			}
		}					
	}
	
	private Tween _tween;
	public void Animate()
	{
		if(_tween != null)
		{
			_tween.Kill();
		}	
		_tween = CreateTween();
	}
	//public async Task ChangeSceneAsync(string path)
	//{
		//
		//var loadingScreenInstance = ResourceLoader.Load<PackedScene>("res://scenes/loading.tscn").Instantiate(); 
		//GD.Print(loadingScreenInstance);
//
		//AddChild(loadingScreenInstance);
		//
		//var progressBar = loadingScreenInstance.GetNode<ProgressBar>("CenterContainer/ProgressBar"); 
		//
		//ResourceLoader.LoadThreadedRequest(path); 
		//Godot.Collections.Array progress = [0.0];
//
		//while(true)
		//{
			//var status  = ResourceLoader.LoadThreadedGetStatus(path, progress); 
			//if(status == ResourceLoader.ThreadLoadStatus.Loaded)
			//{
				//break; 
			//}
			//else if (status == ResourceLoader.ThreadLoadStatus.Failed)
			//{
				//GD.PrintErr("Failed to Load scene" + path); 
				//loadingScreenInstance.QueueFree(); 
				//return; 
			//}
			//
			//progressBar.Value = (double)progress[0] * 100f;
			//await Task.Delay(1);
		//}
		//
		//var newScene = ResourceLoader.LoadThreadedGet(path) as PackedScene; 
		//
		//if (newScene == null)
		//{
			//GD.PrintErr("failed to load" + path); 
			//return; 
		//}
		//
		//var newSceneInstance  = newScene.Instantiate(); 
		//var currentScene = GetTree().CurrentScene; 
		//GetTree().Root.AddChild(newSceneInstance); 
		//currentScene.QueueFree(); 
	//}
}
