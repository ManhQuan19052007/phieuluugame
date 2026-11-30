using Godot;
using System;

public partial class Slime : CharacterBody2D
{
	public const float Speed = 100.0f;
	public const float JumpVelocity = -400.0f;
	public const int Knockback_force = 100;
	public const float DROP_CHANCE = 1.0f;
	private static readonly PackedScene health_pickup_scene = GD.Load<PackedScene>("res://scenes/health_pickup.tscn");

	[Export] public Area2D area2d_Sight;
	[Export] public Area2D area2d_hitbox;
	[Export] public AnimatedSprite2D animation_slime;
	[Export] public AudioStreamPlayer2D take_dmgslime_audio;

	[Export] public Timer AttackTimer;

	[Export] public HealthBar HealthBar;

	private Node2D _target = null;

	public bool target_in_range = false;

	public int health = 100;

	public int strength = 10;

	public bool is_enemy_alive = true;
	public override void _Ready()
	{
		if (animation_slime == null)
		{
			animation_slime = GetNodeOrNull<AnimatedSprite2D>("AnimatedSlime");
		}

		if (HealthBar == null)
		{
			HealthBar = GetNodeOrNull<HealthBar>("HealthBar");
		}

		if (take_dmgslime_audio == null)
		{
			take_dmgslime_audio = GetNodeOrNull<AudioStreamPlayer2D>("TakeDamageSlime");
		}

			
		if (area2d_Sight == null)
		{
			area2d_Sight = GetNodeOrNull<Area2D>("Sight");
		}
		if (area2d_Sight != null)
		{
			area2d_Sight.BodyEntered += _on_sight_body_entered;
			area2d_Sight.BodyExited += _on_sight_body_exited;
		}

		if (AttackTimer == null)
		{
			AttackTimer = GetNodeOrNull<Timer>("AttackTimer");
		}

		if (AttackTimer != null)
		{
			AttackTimer.Timeout += () => OnAttackTimerTimeout(null);
		}

		if (area2d_hitbox == null)
		{
			area2d_hitbox = GetNodeOrNull<Area2D>("HitBox");
		}

		if (area2d_hitbox != null)
		{
			area2d_hitbox.BodyEntered += OnHitBoxBodyEntered;
			area2d_hitbox.BodyExited += OnHitBoxBodyExited;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!is_enemy_alive)
		{
			return;
		}

		if (_target == null)
		{
			return;
		}

		if (_target != null)
		{
			_Attack(delta);
		} 

		MoveAndSlide();
	}
	public void _Attack(double delta)
	{
		Vector2 direction = (_target.Position - Position).Normalized();
		Position += direction * Speed * (float)delta;
		animation_slime.Play("attack");
	}

	public void take_damage(int damage, Vector2 attacker_position)
	{
		health -= damage;
		if (HealthBar != null)
		{
			HealthBar.UpdateHealth(health);
		}

		if (health <= 0) 
		{
			_die();
		}
		else {
			take_dmgslime_audio.Play();
			GD.Print(health);
			Vector2 knockback_direction = (Position - attacker_position).Normalized();
			Vector2 targetPosition = Position + knockback_direction * Knockback_force;

			Tween tween = CreateTween();
			tween.SetEase(Tween.EaseType.Out);
			tween.SetTrans(Tween.TransitionType.Cubic);
			tween.TweenProperty(this, "position", targetPosition, 0.5f);
		}

	}

	public async void _die() 
	{
		is_enemy_alive = false;
		animation_slime.Play("die");
		
		await ToSignal(animation_slime, AnimatedSprite2D.SignalName.AnimationFinished);
		QueueFree();
		GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred("disabled", true);
		GetNode<CollisionShape2D>("Sight/CollisionShape2D").SetDeferred("disabled", true);
		GetNode<CollisionShape2D>("HitBox/CollisionShape2D").SetDeferred("disabled", true);
		if (GD.Randf() <= DROP_CHANCE)
		{
			drop_item();
		}
	}

	public void drop_item()
	{
		if (health_pickup_scene == null)
		{
			GD.PrintErr("health_pickup_scene is null");
			return;
		}
		var drop = (Node2D)health_pickup_scene.Instantiate();
		drop.GlobalPosition = GlobalPosition;

		var levelRoot = GetParent();
		var itemsNode = levelRoot.GetNode("Items");
		itemsNode.CallDeferred(Node.MethodName.AddChild, drop);
	}

	public void _on_sight_body_entered(Node2D body)
	{
		if (body.Name == "Player")
		{
			_target = body;
		}
	}
	public void _on_sight_body_exited(Node2D body)
	{
		if (body.Name == "Player" && is_enemy_alive)
		{
			_target = null;
			animation_slime.Play("idle");
		}
	}
	private void OnHitBoxBodyEntered(Node2D body)
	{
		if (body is Player player)
		{
			target_in_range = true;
			player.take_damage(strength);
			AttackTimer.Start();
		}
	}

	private void OnHitBoxBodyExited(Node2D body)
	{
		if (body is Player player)
		{
			target_in_range = false;
			AttackTimer.Stop();
		}
	}

	private void OnAttackTimerTimeout(Node2D body)
	{
		if (_target != null && target_in_range)
		{
			if (_target is Player player)
			{
				player.take_damage(strength);
			}
		}
	}	
}
