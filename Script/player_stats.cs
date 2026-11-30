using Godot;
using System;

public partial class player_stats : Node
{
	public int health = 100;
	public int max_health = 100;

	public static player_stats Instance { get; private set; }
	public override void _Ready()
	{
		Instance = this;
	}

	public void reset()
	{
		health = max_health;
	}
}
