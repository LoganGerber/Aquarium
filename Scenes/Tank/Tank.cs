using Godot;
using System;
using Godot.Collections;

public partial class Tank : Node2D
{
	[Export]
	private PackedScene fishScene;

	[Export]
	private Vector2I tankSize;


	public Vector2I TankSize { get => tankSize; }


	public override void _Ready()
	{
		base._Ready();

		FishManager.Instance.FishAdded += OnFishAdded;
		DecorationManager.Instance.DecorationAdded += OnDecorationAdded;
		Array<FishData> savedFish = FishManager.Instance.GetAllFishData();
		foreach (FishData fish in savedFish)
		{
			OnFishAdded(fish);
		}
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
		newFish.Name = $"Fish{fishData.ID}";
		newFish.ID = fishData.ID;
		newFish.Score = fishData.Score;
		newFish.TankSize = tankSize;

		AddChild(newFish);
		MoveChild(newFish, 0);
	}

	private void OnDecorationAdded(DecorationData decorationData, BaseDecoration newDecoration)
	{
		newDecoration.Name = $"Decoration{decorationData.ID}";
		newDecoration.TankSize = tankSize;

		AddChild(newDecoration);
		MoveChild(newDecoration, 0);
	}
}
