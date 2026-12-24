using Godot;

[DecorationScene("Ring", "res://Scenes/Ring/Ring.tscn")]
public partial class Ring : WindowDisplayable
{
	private Sprite2D backHalf;

	private Sprite2D frontHalf;


	public override void _Ready()
	{
		base._Ready();

		backHalf = GetNode<Sprite2D>("%BackHalf");
		frontHalf = GetNode<Sprite2D>("%FrontHalf");

		// AreaEntered += OnAreaEntered;
	}


	private void OnAreaEntered(Area2D area)
	{
		Fish collidedFish = area.GetParent<Fish>();


	}
}
