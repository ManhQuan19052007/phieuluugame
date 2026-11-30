using Godot;
using System;
using System.Security.Cryptography.X509Certificates;

public partial class Main : Node2D
{
	private int level = 1;
	private Node _currentLevelRoot = null;
	public override void _Ready()
	{
		_currentLevelRoot = GetNode("LevelRoot");
		LoadLevel(level);
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void LoadLevel(int levelNumber)
	{
		if (_currentLevelRoot != null)
		{
			_currentLevelRoot.QueueFree();
		}

		string levelPath = $"res://scenes/levels/level_{levelNumber}.tscn";

		var levelScene = GD.Load<PackedScene>(levelPath);
		if (levelScene != null)
		{
			_currentLevelRoot = levelScene.Instantiate();
			AddChild(_currentLevelRoot);
			_currentLevelRoot.Name = "LevelRoot";
		}
		_setup_level(_currentLevelRoot);
	}

	private void _setup_level(Node levelRoot)
	{
		//connect player
		var player = _currentLevelRoot.GetNodeOrNull<Player>("Player");

		var hudNode = GetNodeOrNull<Hud>("HUD"); 

		if (hudNode != null)
		{
			hudNode.SetPlayer(player);
		}
		if (player != null)
		{
			player.Died += _on_player_die;
		}

		//connect exit
		var exit = _currentLevelRoot.GetNodeOrNull<Area2D>("Exit");
		
		if (exit != null)
		{
			exit.BodyEntered += OnExitBodyEntered;
		}
	}

	private async void _on_player_die()
	{
		await ToSignal(GetTree().CreateTimer(1.5f), SceneTreeTimer.SignalName.Timeout);
		level = 1;
		player_stats.Instance.reset();
		LoadLevel(level);
	}
	
	private void OnExitBodyEntered(Node body)
	{
		if (body.Name == "Player")
		{
			if (AreAllEnemiesDefeated())
			{
				level += 1;
				CallDeferred("LoadLevel", level);
			}
			else
			{
				GD.Print("You must defeat all enemies before proceeding!");
			}
		}
	}

	private bool AreAllEnemiesDefeated()
	{
		if (_currentLevelRoot == null) return true;

		foreach (Node child in _currentLevelRoot.GetChildren())
		{
			if (child is Slime slime)
			{
				if (slime.is_enemy_alive)
				{
					return false;
				}
			}
		}
		return true;
	}
}
