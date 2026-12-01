using Godot;
using System;

public partial class Tank : Control
{
	[Export]
	private PackedScene fishScene;


	private FishManager fishManager;
	private Shop shop;
	private ShopIcon shopIcon;



	public override void _Ready()
	{
		base._Ready();

		shop = GetNode<Shop>("%Shop");
		shopIcon = GetNode<ShopIcon>("%ShopIcon");

		DisableShop();
		shop.ExitButtonPressed += OnShopExitButtonPressed;

		FishManager.Instance.FishAdded += OnFishAdded;

		Vector2[] shopButtonPolygon = shopIcon.CollisionPolygon;
		MarginContainer shopIconMargin = GetNode<MarginContainer>("%ShopIconMargin");

		Window gameWindow = GetWindow();
		float windowScaleX = (float)gameWindow.Size.X / gameWindow.ContentScaleSize.X;
		float windowScaleY = (float)gameWindow.Size.Y / gameWindow.ContentScaleSize.Y;

		float minX = float.PositiveInfinity, minY = float.PositiveInfinity, maxX = float.NegativeInfinity, maxY = float.NegativeInfinity;

		for (int i = 0; i < shopButtonPolygon.Length; i++)
		{
			shopButtonPolygon[i].X *= shopIconMargin.Scale.X;
			shopButtonPolygon[i].Y *= shopIconMargin.Scale.Y;

			shopButtonPolygon[i].X += shopIconMargin.GlobalPosition.X;
			shopButtonPolygon[i].Y += shopIconMargin.GlobalPosition.Y;

			if (shopButtonPolygon[i].X < minX)
				minX = shopButtonPolygon[i].X;
			if (shopButtonPolygon[i].Y < minY)
				minY = shopButtonPolygon[i].Y;
			if (shopButtonPolygon[i].X > maxX)
				maxX = shopButtonPolygon[i].X;
			if (shopButtonPolygon[i].Y > maxY)
				maxY = shopButtonPolygon[i].Y;

			shopButtonPolygon[i].X *= windowScaleX;
			shopButtonPolygon[i].Y *= windowScaleY;
		}

		GetWindow().MousePassthroughPolygon = shopButtonPolygon;
	}

	public void OnShopIconPressed()
	{
		EnableShop();
	}

	public void OnShopExitButtonPressed()
	{
		DisableShop();
	}


	private void EnableShop()
	{
		shop.Visible = true;
		shopIcon.Visible = false;
	}

	private void DisableShop()
	{
		shop.Visible = false;
		shopIcon.Visible = true;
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

		AddChild(newFish);
		MoveChild(newFish, 0);
	}
}
