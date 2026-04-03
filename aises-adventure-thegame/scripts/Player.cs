using Godot;
using System;
using System.Collections.Generic;

public partial class Player : Node
{	
	// gui variables 
	private AudioStreamPlayer2D audioStream; 
	private Label balance; 
	private Database db; // how we do this? 
	
	// game loop player variables 
	private int Id{get;}
	public string Name{get;set;}	
	public int score{get;set;}
	public bool isMarried{get;set;}
	public bool hasChildren{get;set;}
	

	public Job playerWorksheet; 	
	public List<string> children = new List<string>(); 
	public string[] spouse; 
	
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// each time a game generates, generate new data; 
		score = 0; 
		isMarried = false; 
		hasChildren = false; 
		int jobRNG = (int)GD.Randi()% 39;
		playerWorksheet = db.getJob(jobRNG);
		generateGameData(); 
	}
	
	public void generateGameData()
	{
		// 1 = yes 0 = no
		int marriageRNG = (int)GD.Randi() % 2;
		int childRNG = (int)GD.Randi() % 2;  
		int childNumRNG = (int)GD.Randi() % 5 + 1 ; // 1- 4 
		
		if (marriageRNG == 1)
		{ 
			// assign a spouse to player data
			int jobRNG = (int)GD.Randi()%39;
			Job spouseData = db.getJob(jobRNG); 	
			isMarried = true; 
		}
		if (childRNG == 1) 
		{
			// add child(s)
			for(int i = 1 ; i <= childNumRNG; i++)
			{
				string tmp = String.Concat("Child", i); 
				children.Add(tmp);
			}
			hasChildren = (true); 
		} 
	}
	
	public float getChildDifficulty()
	{ 
		if (!this.hasChildren){
			return 0;
		}
		else if (this.hasChildren){
			// score from station
			float dayCare = Game.choiceTrack["Childcare"]["score"]; 
			float food = Game.choiceTrack["Dining"]["options"];
			float clothing = Game.choiceTrack["Deparment Store"]["price"];
			float insurance = Game.choiceTrack["Insurance"]["price"]; // double check this
			float personalcare = Game.choiceTrack["Personal Care"]["price"]; // double check this
			return (dayCare + food + clothing + insurance + personalcare) * len(this.children);  
		}
	}
	
	public float getStationScores()
	{
		float tmp = 0.0 ; 
		// assume needs and wants are calculated during game choice proccessing 
		for(i = 0 ; i < len(Game.choiceTrack) ; i ++){
			// this can be negative ; score = tier
			tmp += Game.choiceTrack[i]["score"] * 5 ; 
		}
		return tmp; 
	}
	
	public void calculateScore()
	{ 		
		float income = playerWorksheet.monthlyTakeHome + playerWorksheet.monthlyLoanPay ;
		float child = getChildDifficulty(); 
		float y = (income + child ) - this.spouse.monthlyTakeHome; 
		float difficulty = 5 - (y /1000) ;
		
		// needs + wants
		float choiceScoring = this.getStationScores() + Game.getWants(); // TODO: WHAT IS GAME!?
		this.score = choiceScoring + difficulty; 
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		// check if score change
		calculateScore(); 
		
	}
}
