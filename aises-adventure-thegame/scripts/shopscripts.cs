using Godot;
using System;


public partial class shopscripts : Node
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
	private void _go_home()
	{
		
	}
	private void _onclick(string name){
		// shops
		switch(name)
		{
			case "bank":
				GetTree().ChangeSceneToFile("res://scenes//shops/bank.tscn");
				break;
			case "gas_station": 
				GetTree().ChangeSceneToFile("res://scenes/shops/gas_station.tscn");
				break;
			case "casino":
				GetTree().ChangeSceneToFile("res://scenes/shops/casino.tscn");
				break;
			case "childcare":
				GetTree().ChangeSceneToFile("res://scenes/shops/childcare.tscn");
				break;
			case "furniture":
				GetTree().ChangeSceneToFile("res://scenes/shops/furniture.tscn");
				break;
			case "hospital": 
				GetTree().ChangeSceneToFile("res://scenes/shops/hospital.tscn");
				break;
			case "mechanic":
				GetTree().ChangeSceneToFile("res://scenes/shops/mechanic.tscn");
				break;
			case "taxes":
				GetTree().ChangeSceneToFile("res://scenes/shops/taxes.tscn");
				break;
			case "utilities":
				GetTree().ChangeSceneToFile("res://scenes/shops/utilities.tscn");
				break;
			case "vermillion": 
				GetTree().ChangeSceneToFile("res://scenes/shops/vermillion.tscn");
				break;
			case "rezzycuts":
				GetTree().ChangeSceneToFile("res://scenes/shops/rezzycuts.tscn");
				break;
			case "groceries":
				GetTree().ChangeSceneToFile("res://scenes/shops/groceries.tscn");
				break;
			default:
				GD.Print("Scene Match Error");
				break;
		}
	}
}
// Proccess shop here and pass to new instance...? 
//class shop { 
	//
//}
