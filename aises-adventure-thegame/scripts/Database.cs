using Godot;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using System.Net;

public partial class Database : Node
{
	// tracking varibles 
	public List<Shop> _shopData;
	public List<ChanceCard> _cardData;
	public List<Job> _jobData;
	public List<PlayerObj> _playerData;
	public List<Game> _gameData;

	public Game currGame;
	public Job currJob;

	// Find path to text file. ../../card_data.txt
	private string[] cardTextData = File.ReadAllLines("../card_data.txt");



	// lower the need on maslows, higher the score (30 - [3 X tier])
	public List<string[]> maslowsScoring = {
		{["Grocers", "Deparment Store", "Utilities", "Transportation", "Housing"]},  // Physiological 
		{["Medical Insurance", "Housing", "Bank", "Childcare"] } , // Safety 
		{["Dining", "Childcare", "Utilities-Communication" ] },  // Love / Belonging 
		{["Personal Care", "Charity"] }, // Esteem 
		{[""]} // Self-actualization  15
	};

	Dictionary<string, int[]> bankOption = { "Deposits", [100, 200, 300, 400, 0] };
	Dictionary<string, string[]> charityOption = { "options", ["Community Organization", "Medical Research Charity", "Youth Organization", "Animal Shelter", "Religious Donation", "Homeless Shelter", "Community Service"] };
	Dictionary<string, int[]> childcareOptions = {
		{"Community After School Care", [5,13,400]} ,
		{"School Provided After School Care", [5,13,200]},
		{"Private After School Care", [5,13,600]},
		{"Infant Full Time Day Care" , [0,2,1000]},
		{"Toddler Full Time Day Care", [3,5,800]},
		{"Nanny, AU Pair", [0, 13, 3000]}
	};
	Dictionary<string, int[]> DepartmentStoreOptions = {
			{"Yard Sale", [100, 100]},
			{"Thrift Store", [200, 100]},
			{"Discount" , [200, 100]},
			{"Deparment Store", [300, 200]},
			{ "Designer", [400, 300]}
		};
	dictionary<string, var[]> utilityOptions = {
		{"Pre-paid", ["200 minutes", "100 text", 100]},
		{"Basic", ["unlimited", "100 text", 200, 100]},
		{"Unlimited",["unlimited", "Unlimited", 300]},
		{"Cable options",{"Basic", ["Basic Channels", 100], "Premium", ["Premium Channels", 200], "Basic Streaming", ["Online streaming service", 100]}},
		{"Internet options", {"Basic", 100, "High Speed Home", 200}},
		{"Bundles", {"Basic", [200, "basic cable, basic internet, home phone"],"Premium", [400, "premium cable, high speed internet, home phone"]}}
	};
	dictionary<string, var[]> furnitureOptions = {
		{"Thrift store/ Second hand", [00]},
		{"Discount New" , [300]},
		{"Rental" , [300]},
		{"Designer" , [1000]},
		{"Borrowed/Donated", [0]}
	};
	dictionary<string, var[]> grocersOptions = {
		{"Regular", [300, 700, 900, 1000]},
		{"Organic", [400, 800, 1000, 1400]}
	};
	dictionary<string, var[]> housingOptions = {
		{"Tribal 1 Bedroom Apartment", [1000, 100, 200,0]},
		{"Tribal 2 Bedroom Apartment",[2000, 100, 400,0]},
		{"Tribal 3 Bedroom Home", [3000, 100, 400, 500]},
		{"City 1 Bedroom Apartment", [2000, 200, 200]},
		{"City 2 Bedroom Apartment", [3000, 200, 400]},
		{"City 3 Bedroom Condo", [4000, 200, 200, 1400, 300]},
		{"Suburban 1 Bedroom Apartment", [1500, 100, 300]},
		{"Suburban 2 Bedroom Apartment", [2000, 100, 400]},
		{"Suburban 3 Bedroom Home", [5000, 400, 1000, 600],}
	};
	dictionary<string, var[]> insuranceOptions = {
		{"Medical Only", [200, 400, 500]},
		{"Medical and Dental", [300, 500, 700]},
		{"Medical, Dental, and Vision", [400, 600, 800]}
	};
	dictionary<string, var[]> personalCareOptions = {
		{"Low", ["brush","tooth brush", "toothpaste", "shampoo", "cleaning supplies", 100, 300] },
		{"Moderate", ["brush,tooth brush", "toothpaste", "shampoo", "cleaning supplies","nail polish", "vitamins", 200, 400]},
		{"High" , ["brush","tooth brush", "toothpaste", "shampoo","cleaning supplies","nail polish", "vitamins", "cologne/perfume", 300, 500]},
		//"Custom": {Salon Visit : 200 , Professional Hair Cut : 200, Manicure/Pedicure : 100, 
			//Dry Cleaning : 100 , Home Cleaning Service : 200}
	};
	dictionary<string, var[]> transportOptions = {
			{"New 4 Door Sedan", [46, 300, 200,200, 100]},
			{"New Hybrid/Electric", [49, 800 ,300, 50, 200]},
			{"New Luxury", [21, 1000, 500, 500, 400]},
			{"New Mini Van" , [22, 700, 300, 300, 400]},
			{"Used 4 Door Sedan", [37, 300, 200, 200, 200]},
			{"Used Hybrid/Electric", [40, 500, 300, 100, 200]},
			{"Used Luxury" , [20, 800, 400, 500, 600]},
			{"Uesd Mini Van", [21, 300, 200, 200, 200]},
			{"Public", [200]},
			{"Walking/Biking",[0]}
	};
	dictionary<string, var[]> diningOptions = {
		{"Fast Food" , [100,200,300]},
		{"Casual Dining", [200, 400, 600]},
		{"Fine Dining" , [300, 600 , 900]},
		// pizza, coffee, smoothie 
		{"Add-ons" , [100 ,100, 100]}
	};
	dictionary<string, var[]> casinoOptions = { };

	// (Vermillion option, price, person count)
	dictionary<string, var[]> vermillionOptions = {
			{"swimming" , [100, 4]}, {"Rec Center Membership" , [100, 2]}, {"Museum" , [100, 2]}, {"Bowling", [100, 2]},
			{"Camping", [100, 1]},{ "Skating", [100, 2]}, {"Movies", [100, 2]}, {Zoo , [100, 1]}, {"Amusement Park" , [100, 1]},
			{"Concert" , [200, 1]},{ "Skiing" , [300, 1]}, {"Family Vacation" , [600, 1]}, {"Library" , [0,1]}, {"Bike Ride" , [0,1]},
			{"Park" , [0,1]}, {"Hike" , [0,1]}
	};


	public override void _Ready()
	{
		genPlayerData();
	}

	public override void _Process(double delta)
	{
		updatePlayerData();
	}


	private void genShops()
	{
		_shopData.add(new Shop(0, false, "BlackHawk Bank Station", bankOption));
		_shopData.add(new Shop(0, false, "Big Horn Charity and Tax Services", charityOption));
		_shopData.add(new Shop(0, false, "Grandma's Childcare", childcareOptions));
		_shopData.add(new Shop(0, false, "DeerInWater Department Store", DepartmentStoreOptions));
		_shopData.add(new Shop(0, false, "Utilities-Communication", utilityOptions));
		_shopData.add(new Shop(0, false, "Coyote Furniture Gallery", furnitureOptions));
		_shopData.add(new Shop(0, false, "Black Buffalo Grocers", grocersOptions));
		_shopData.add(new Shop(0, false, "Tradish Housing", housingOptions));
		_shopData.add(new Shop(0, false, "Black Hills Medical Insurance", insuranceOptions));
		_shopData.add(new Shop(0, false, "Poolaw Personal Care", personalCareOptions));
		_shopData.add(new Shop(0, false, "Monument Valley Transportation", transportOptions));
		_shopData.add(new Shop(0, false, "EchoHawk Casino and Resort", casinoOptions));
		_shopData.add(new Shop(0, false, "Vermillion Entertainment Station - Eating Out", diningOptions));
		_shopData.add(new Shop(0, false, "Vermillion Entertainment Station", vermillionOptions));
	}

	private void genJobs()
	{
		// generate class job data library
		_jobData.add(new Job("Rancher", 3100, "Bachelor's Degree", 300, 300));
		_jobData.add(new Job("High school Coach", 2800, "Associate's Degree", 300, 200));
		_jobData.add(new Job("Bank Teller", 1800, "High School Diploma", 0, 200));
		_jobData.add(new Job("Carpenter", 2500, " Trade School", 0, 200));
		_jobData.add(new Job("Cashier", 1900, "High School Diploma", 0, 100));
		_jobData.add(new Job("Tribal Chairman", 4000, "College Degree", 300, 200));
		_jobData.add(new Job("Chef", 2000, "Culinary Degree", 0, 200));
		_jobData.add(new Job("Cook", 1800, "HS Degree", 0, 100));
		_jobData.add(new Job("Casino Worker", 2200, "High School Diploma", 0, 100));
		_jobData.add(new Job("Civil Engineer", 6800, "Doctorate Degree", 500, 400));
		_jobData.add(new Job("Stem College Full Professor", 7200, "Doctorate Degree", 500, 300));
		_jobData.add(new Job("Stem College Associate Professor", 4900, "Doctorate Degree", 400, 300));
		_jobData.add(new Job("Dental Hygienist", 4400, "Bachelor's Degree", 400, 300));
		_jobData.add(new Job("Elementary School Teacher", 3700, "Bachelor's Degree", 200, 200));
		_jobData.add(new Job("FireFighter", 3100, "Associate's Degree", 200, 200));
		_jobData.add(new Job("Registered Nurse", 5900, "Bachelor's Degree", 300, 300));
		_jobData.add(new Job("Casino Manager", 4000, "Bachelor's Degree", 200, 300));
		_jobData.add(new Job("Fish and Wildlife Officer", 4000, "Bachelor's Degree", 200, 300));
		_jobData.add(new Job("Casino & Resort Front Desk Agent", 1900, "High School Diploma", 0, 100));
		_jobData.add(new Job("School Superintendent", 5900, "Master's Degree ", 300, 300));
		_jobData.add(new Job("Janitor", 2000, "High School Diploma", 0, 100));
		_jobData.add(new Job("Stem High School Teacher", 2900, "Bachelor's Degree", 0, 300));
		_jobData.add(new Job("Auto Mechanic", 2500, "Trade School", 0, 200));
		_jobData.add(new Job("News Broadcaster", 3900, "Master's Degree", 300, 300));
		_jobData.add(new Job("Photographer", 2000, "High School Diploma", 0, 100));
		_jobData.add(new Job("Tribal Police Officer", 4000, "Bachelor's Degree", 200, 300));
		_jobData.add(new Job("Postal Service Mail Carrier", 3500, "High School Diploma", 0, 300));
		_jobData.add(new Job("Delivery Carrier", 3600, "High School Diploma", 0, 300));
		_jobData.add(new Job("Communications Radio Producer", 4600, "Bachelor's Degree", 0, 300));
		_jobData.add(new Job("IHS Social Worker", 3500, "Bachelor's Degree", 100, 300));
		_jobData.add(new Job("IHS Hospital Administrator", 4300, "Master's Degree", 400, 300));
		_jobData.add(new Job("School Principal", 4900, "Master's Degree", 200, 300));
		_jobData.add(new Job("Retail Salesperson", 1900, "High School Diploma", 0, 100));
		_jobData.add(new Job("Tribal Secretary", 3400, "Associates Degree", 0, 300));
		_jobData.add(new Job("Community Service Worker", 3900, "Bachelor's Degree", 400, 300));
		_jobData.add(new Job("Cultural Center Worker", 3900, "Bachelor's Degree", 300, 300));
		_jobData.add(new Job("Therapist", 4400, "Doctorate Degree", 500, 400));
		_jobData.add(new Job("Web Developer", 4000, "Bachelor's Degree", 400, 400));
	}


	private void genChanceCards()
	{
		// turn text to array for use 
		IEnumerable<string> card_text_contents = File.ReadLines("res://scripts/card_data.txt");
		for (i = 0; i < len(card_text_contents); i++)
		{
			// check for comments or empty lines, just in case ;) 
			if (card_text_contents[i][0] != "#" || card_text_contents[i][0] != " ")
			{
				curr = card_text_contents[i].split(":"); // [id, info]
				string id = curr[0];
				string[] tmp = curr[1].split(","); // [type, text]
				ChanceCard nc = new ChanceCard(id, tmp[0], tmp[1]);
				_cardData.append(nc);
			}
		}
	}

	//created on intial game setup/sign in 
	//retrieved on all new load ups
	private void genPlayerData()
	{
		// get dictionary @TODO: what dictionary?

		// loads shop and card data
		genChanceCards();
		genShops();

	}

	// initalized each time a new game is started. 
	// work sheet generation and score calculations updated tmp here
	// assign ids to game data Library for multiple games 
	public void genGameData(bool isNew=true)
	{

		if(isNew){
			currGame = new Game(currJob);
		}

	}

	// should be called after each FINISHED game.
	// retrieves final score from tmp game data. 
	// adds meta from game data and "resets" game data. 
	public void updatePlayerData()

	{
		//get game data 
	}


	private void RESET()
	{

	}

	public Job getJob(int id) {
		currJob = _jobData[id]; 
		return currJob;
	}

	public Shop getShopbyName(string name)
	{
		for (int i = 0; i < len(_shopData); i++)
		{
			if (_shopData[i].name == name)
			{
				return _shopData[i];
			}
		}

		Console.Write("Shop not found, be sure to use the full name and check the spelling\n"); 

	}

	private int getmaslows(string type) {

		for (int i = 0; i < len(maslowsScoring); i++)
		{
			for (int k = 0; k < len(maslowsScoring[i]); i++)
			{
				if (maslowsScoring[i][k] == type)
				{
					return (30 - (3 * i));
				}
			}
			
		}
		console.write(type, "not found"); 
		return (0); 
	}


	[Test]
	private void test_database_handler()
	{
		genPlayerData();
		genJobs();

		genGameData();

		Console.write(currGame.score, currGame.time, currGame.currJob.title);
		Console.write(currGame.choiceTrack);

		// went to bank and deposited 1500 for saving 
		getShopbyName("BlackHawk Bank Station");

		currGame.addScore(getmaslows("Bank"));

	}

}


public class Shop
{
	public int score { set; get; }
	public bool isActive { get; set; }
	public Dictionary<string, List<int>> options { get; set; }
	public string Name { get; set; }
	public Shop(int nId, bool flag, string nName, Dictionary<string, List<int>> nOptions)
	{
		id = nId;
		isActive = true;
		options = nOptions;
		Name = nName;
		isActive = flag;
	}
}
public class ChanceCard
{
	// turn id to name for GUI
	public int Id { get; set; }
	public string type { get; set; }
	public string text { get; set; }
	public ChanceCard(string id, string ntype, string ntext)
	{
		Id = id; 
		type = ntype; 
		text = ntext; 
	}
}
public class Job
{
	public string title {get; set;}
	public int monthlyTakeHome {get;set;}
	public string degreeReq {get;set;}
	public int monthlyLoanPay {get;set;}
	public int monthlyRetCont {get;set;}
	public Job(string nTitle, int mth, string DR, int mlp, int mrc)
	{ 
		title = nTitle; 
		monthlyTakeHome = mth; 
		degreeReq = DR; 
		monthlyLoanPay = mlp; 
		monthlyRetCont = mrc; 
	} 
	
}
public class Game
{ 
	public int score {get;set;}
	public double time{get;set;}
	public string[] choiceTrack{get;set;}
	public Shop[] shopTrack {get;set;}
	public Job currJob {get;set;}
	public Game(Job njob)
	{ 
		score = 0; 
		time = 0.00; 
		currJob = njob;
	}
	public void addScore(int points){score += points;}
	// what the hell do I add as a choice???? 
	public void addChoice(string choice)
	{
		choiceTrack[choiceTrack.Length - 1] = choice; 
	}
}

// public class PlayerObj
// {
// 	public int id {get;set;}
// 	public string username{get;set;}
// 	private string password{get;set;}
// 	private string email{get;set;}
// 	public Dictionary<int, Game> games {get;set;}
// 	public PlayerObj(int nid, string nusername, string npassword, string nemail)
// 	{
// 		id = nid; 
// 		username = nusername; 
// 		password = npassword; 
// 		email = nemail; 
// 	}
// 	void addGame(Game newGame)
// 	{
		
// 	}
// }


// if you find this, congrats, you are a real one. I just wanted to add this class for fun. 
public class russ
{
	public string rizz {get;set;}	
	private bool ischopped {get;}
	private bool issexy {get;}
	public string name {get;set;}
	public string aura {get;set;}
	public int[] stats {get;set;}
	public russ(string nrizz)
	{
		rizz = "infinite";
		ischopped = false;
		issexy = true;
		name = "Russ";
		aura = "all of em";
		// strength, intelligence, mog factor, wisdom, luck
		stats = new int[] {100, 100, 100, 100, 100};
	}
}

