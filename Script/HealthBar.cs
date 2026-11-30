using Godot;
using System;

public partial class HealthBar : Node2D
{
	private Sprite2D Health_Bar;
	private float _defaultWidth;
	private float _defaultHeight;

	public override void _Ready()
	{
		Health_Bar = GetNode<Sprite2D>("Health");
		_defaultWidth = Health_Bar.RegionRect.Size.X;
		_defaultHeight = Health_Bar.RegionRect.Size.Y;
	}

	public void UpdateHealth(int newHealth)
	{
		float newWidth = (newHealth / 100.0f) * _defaultWidth;

		Health_Bar.RegionRect = new Rect2(0, 0, newWidth, _defaultHeight);
	}
}
