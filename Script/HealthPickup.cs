using Godot;
using System;

public partial class HealthPickup : Area2D
{
	[Export] public Area2D healthpickup;
	[Export] public CollisionShape2D colision_shape_2d;
	[Export] public AudioStreamPlayer2D heal_audio;
	public int HEALTH_EFFECT = 10;
	public override void _Ready()
	{
		// if (healthpickup == null)
		// {
		// 	healthpickup = GetNodeOrNull<Area2D>("HealthPickup");
		// }
		// if (healthpickup != null)
		// {
		// 	healthpickup.BodyEntered += _on_body_entered;
		// }
		if (colision_shape_2d == null)
		{
			colision_shape_2d = GetNodeOrNull<CollisionShape2D>("CollisionShape2D");
		}

		if (heal_audio == null)
		{
			heal_audio = GetNodeOrNull<AudioStreamPlayer2D>("HealSound");
		}
	}

	public async void _on_body_entered(Node2D body)
	{
		if (body is Player player)
		{
			player.heal(HEALTH_EFFECT);
			colision_shape_2d.SetDeferred("disabled", true);
			heal_audio.Play();
			await ToSignal(heal_audio, AudioStreamPlayer2D.SignalName.Finished);
			QueueFree();
		}
	}
}
