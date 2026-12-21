using Godot;
using System;

public partial class Tank : Node2D
{
	[Export]
	private PackedScene fishScene;

	[Export]
	private Vector2I tankSize;


	public override void _Ready()
	{
		base._Ready();

		FishManager.Instance.FishAdded += OnFishAdded;
	}


	private void OnFishAdded(FishData fishData)
	{
		Fish newFish = fishScene.Instantiate<Fish>();

		Random rand = new Random();
		Vector2 screenSize = GetViewport().GetVisibleRect().Size;
		newFish.GlobalPosition = new Vector2(
			rand.NextSingle() * screenSize.X,
			rand.NextSingle() * screenSize.Y
		);

		newFish.FishType = fishData.FishType;
		newFish.Name = $"Fish{newFish.ID}";
		newFish.ID = fishData.ID;
		newFish.Score = fishData.Score;
		newFish.TankSize = tankSize;

		AddChild(newFish);
		MoveChild(newFish, 0);
	}
}
