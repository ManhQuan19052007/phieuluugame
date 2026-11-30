using Godot;
using System;

public partial class Hud : CanvasLayer
{
	private const int HeartSize = 20;

	private static readonly Texture2D HeartFull = GD.Load<Texture2D>("res://Assets/images/UI/Heart_full.png");
	private static readonly Texture2D HeartHalf = GD.Load<Texture2D>("res://Assets/images/UI/Heart_half.png");
	private static readonly Texture2D HeartEmpty = GD.Load<Texture2D>("res://Assets/images/UI/Heart_empty.png");
	private ColorRect _fadeOverlay;
	private Player player;
	private HBoxContainer _heartsContainer;

	public override void _Ready()
	{
		_fadeOverlay = GetNode<ColorRect>("FadeOverlay");
		_heartsContainer = GetNode<HBoxContainer>("Hearts");
		UpdateHealth(50);
	}

	public void SetPlayer(Player p)
	{
		player = p;
		if (player != null)
		{
			player.HealthChanged += UpdateHealth;
			UpdateHealth(player.health);
		}
	}

	private void UpdateHealth(int newHealth)
	{
		var hearts = _heartsContainer.GetChildren();
		int maxHearts = hearts.Count;

		int full = newHealth / HeartSize;
		int half = (newHealth % HeartSize > 0) ? 1 : 0;
		int empty = maxHearts - (full + half);

		for (int i = 0; i < full; i++)
		{
			((TextureRect)hearts[i]).Texture = HeartFull;
		}

		if (half > 0)
		{
			((TextureRect)hearts[full]).Texture = HeartHalf;
		}

		for (int i = 0; i < empty; i++)
		{
			int index = hearts.Count - 1 - i;
			((TextureRect)hearts[index]).Texture = HeartEmpty;
		}
	}

	private async void Fade(float toAlpha)
	{
		Tween tween = CreateTween();
		// Thay đổi thuộc tính modulate:a (Alpha) thông qua biến đổi Color
		tween.TweenProperty(_fadeOverlay, "modulate:a", toAlpha, 1.5f);
		
		await ToSignal(tween, Tween.SignalName.Finished);
	}
}
