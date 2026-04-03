using Godot;
using System;
using System.Collections.Generic; 

public partial class VolumeSetting : HBoxContainer
{
	private static Dictionary<int, double> _volumePercentageByBusIndex = new Dictionary<int, double>();

	private string _busName = "<Bus Name>"; 

	private Label _busNameLabel; 
	private HSlider _volumeSlider; 
	private Label _volumePercLabel; 
	
	[Export]
	public int BusIndex{get; set;}
	[Export]
	public string busName
	{
		get
		{
			return _busName; 
		}
		set
		{
			_busName = value; 
			UpdateBusNameLabel(); 
		}
	}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_busNameLabel = GetNode<Label>("bus_label"); 
		UpdateBusNameLabel(); 
		
		_volumeSlider = GetNode<HSlider>("vol_slider");
		_volumeSlider.ValueChanged +=  _volumeSlider_ValueChanged; 
		
		_volumePercLabel = GetNode<Label>("vol_perc_label");
		UpdateVolumePercentagelabel();
		
		if(_volumePercentageByBusIndex.ContainsKey(BusIndex))
		{
			_volumeSlider.Value = _volumePercentageByBusIndex[BusIndex]; 
		}
		else
		{
			_volumeSlider.Value = 50.0; 
		}
	}
	
	
	private void _volumeSlider_ValueChanged(double value)
	{
		UpdateVolumePercentagelabel(); 
		if(value == 0)
		{
			AudioServer.SetBusMute(BusIndex, true);
			return;	
		}
		
		if(AudioServer.IsBusMute(BusIndex))
		{
			AudioServer.SetBusMute(BusIndex, false); 
		}
		
		float decibels = ConverPercentageToDecibels(value); 
		AudioServer.SetBusVolumeDb(BusIndex, decibels); 
	}

	
	private void UpdateBusNameLabel()
	{
		if (_busNameLabel == null)
		{
			return; 
		}
		_busNameLabel.Text = _busName; 
	}
	
	private void UpdateVolumePercentagelabel()
	{
		double volume = _volumeSlider.Value; 
		string volumePercentage = $"{Mathf.Floor(volume)}%" ; 
		_volumePercLabel.Text = volumePercentage; 
	}
	
	private float ConverPercentageToDecibels(double percentage)
	{
		float scale = 20.0f;
		float divisor = 50.0f; 
		return scale * (float)Math.Log10(percentage/divisor);
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
