using Godot;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

public partial class Player : CharacterBody2D
{
	[Export] public AnimatedSprite2D animation_player;
	[Export] public AudioStreamPlayer2D swing_sword;
	[Export] public Sprite2D sprite;
	[Export] public Area2D area2d_hitbox;
	[Export] public AudioStreamPlayer2D take_dmgplayer_audio;
	[Export] public Timer damagecooldown;

	public const float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;

	public int strength = 20;
	public int health;

	public bool isAlive = true;

	public int max_health;

	public bool is_attack = false;

	[Signal]
	public delegate void HealthChangedEventHandler(int newHealth);

	[Signal] public delegate void DiedEventHandler();
	Vector2 hitbox_offset;

	Vector2 last_direction = Vector2.Right;
	public override void _Ready()
	{
		health = player_stats.Instance.health;
		max_health = player_stats.Instance.max_health;
		if (animation_player == null)
		{
			animation_player = GetNode<AnimatedSprite2D>("AnimationPlayer");
		}
		if (swing_sword == null)
		{
			swing_sword = GetNodeOrNull<AudioStreamPlayer2D>("SwingSword");
		}

		if (take_dmgplayer_audio == null)
		{
			take_dmgplayer_audio = GetNodeOrNull<AudioStreamPlayer2D>("TakeDamagePlayer");
		}
		if (damagecooldown == null)
		{
			damagecooldown = GetNodeOrNull<Timer>("DamageCooldown");
		}

		if (area2d_hitbox == null)
		{
			area2d_hitbox = GetNodeOrNull<Area2D>("HitBox");
		}

		if (area2d_hitbox != null)
		{
			area2d_hitbox.BodyEntered += _on_hit_box_body_entered;
			hitbox_offset = area2d_hitbox.Position;
		}

		animation_player.AnimationFinished += _on_animation_player_animation_finished;
	}

	public override void _PhysicsProcess(double delta)
	{
		if(isAlive == true)
		{
			area2d_hitbox.Monitoring = false;

			if (Input.IsActionJustPressed("attack"))
			{
				Attack();
			}

			ProcessMovement();
			ProcessAnimation();
			MoveAndSlide();
		}
	}

	public void ProcessMovement()
	{
		if(isAlive == true)
		{
			if (is_attack) 
			{ Velocity = Vector2.Zero; return; }

			Vector2 velocity = Velocity;

			Vector2 direction = Input.GetVector("left", "right", "up", "down");
			if (direction != Vector2.Zero)
			{
				Velocity = direction * Speed;
				last_direction = direction;
				UpdateHitboxOffset();
			}
			else
			{
				Velocity = Vector2.Zero;
			}
		}	
	}

	public void ProcessAnimation()
	{
		if (is_attack)
			return;

		if (Velocity != Vector2.Zero)
		{
			PlayAnimation("run", last_direction);
		}
		else
		{
			PlayAnimation("idle", last_direction);
		}
	}
	public void PlayAnimation(string prefix, Vector2 dir)
	{
		if (animation_player == null) return;

		if (dir == Vector2.Zero)
		{
			animation_player.Play(prefix + "_right"); 
		}
		else if (dir.X != 0)
		{
			animation_player.FlipH = dir.X < 0;
			animation_player.Play(prefix + "_right");
		}
		else if (dir.Y > 0)
		{
			animation_player.Play(prefix + "_down");
		}
		else if (dir.Y < 0)
		{
			animation_player.Play(prefix + "_up");
		}
	}

	public void Attack()
	{
		is_attack = true;
		area2d_hitbox.Monitoring = true;
		swing_sword.Play();
		if (animation_player == null) return;
		PlayAnimation("attack", last_direction);
	}
	
	public void UpdateHitboxOffset() {
		if (area2d_hitbox == null) return;

		float x = hitbox_offset.X;
		float y = hitbox_offset.Y;

		switch (last_direction)
			{
			case Vector2 last_direction when last_direction == Vector2.Left:
				area2d_hitbox.Position = new Vector2(-x, y);
				break;

			case Vector2 last_direction when last_direction == Vector2.Right:
				area2d_hitbox.Position = new Vector2(x, y);
				break;

			case Vector2 last_direction when last_direction == Vector2.Up:
				area2d_hitbox.Position = new Vector2(y, -x);
				break;

			case Vector2 last_direction when last_direction == Vector2.Down:
				area2d_hitbox.Position = new Vector2(-y, x);
				break;
			}
	}

	public void _on_animation_player_animation_finished()
	{
		if (is_attack)
		{
			is_attack = false;
		}
	}

	public void _on_hit_box_body_entered(Node2D body)
	{
		if (is_attack && body is Slime slime)
		{
			slime.take_damage(strength, Position);
		}
	}

	public void heal(int heal_amount)
	{
		if (isAlive == true)
		{
			health += heal_amount;
			if (health >= max_health)
			{
				health = max_health;
			}
			player_stats.Instance.health = health;
			EmitSignal(SignalName.HealthChanged, health);
		}
	}

	public void take_damage(int damage)
	{
		if (isAlive == true)
		{
			if (damagecooldown.TimeLeft > 0)
			{
				return;
			}
			take_dmgplayer_audio.Play();
			health -= damage;
			player_stats.Instance.health = health;
			EmitSignal(SignalName.HealthChanged, health);
			GD.Print(health);
			if (health <= 0)
			{
				die();
			}
			damagecooldown.Start();
		}
	}

	public async void die()
	{
		if (!isAlive) return;
		animation_player.Play("dying");
		isAlive = false;
		await ToSignal(animation_player, AnimationPlayer.SignalName.AnimationFinished);
		EmitSignal(SignalName.Died);
	}
}
