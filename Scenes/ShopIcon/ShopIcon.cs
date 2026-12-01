using Godot;

public partial class ShopIcon : Control
{
	[Signal]
	public delegate void PressedEventHandler();


	[Export]
	private CompressedTexture2D defaultIcon;

	[Export]
	private CompressedTexture2D hoverIcon;


	private Area2D shopIconArea;

	private TextureRect texture;

	private CollisionPolygon2D collider;



	public Vector2[] CollisionPolygon
	{
		get
		{
			Vector2[] colliderPoints = collider.Polygon;
			for (int i = 0; i < colliderPoints.Length; i++)
			{
				colliderPoints[i].X *= collider.Scale.X * shopIconArea.Scale.X * Scale.X;
				colliderPoints[i].Y *= collider.Scale.Y * shopIconArea.Scale.Y * Scale.Y;
			}

			return colliderPoints;
		}
	}


	public override void _Ready()
	{
		base._Ready();

		shopIconArea = GetNode<Area2D>("%ShopIconArea");
		texture = GetNode<TextureRect>("%Texture");
		collider = GetNode<CollisionPolygon2D>("%AreaCollider");

		texture.Texture = defaultIcon;
	}

	private void OnShopIconAreaInputEvent(Node _, InputEvent @event, int __)
	{
		if (@event is InputEventMouseButton mouseEvent
			&& mouseEvent.Pressed
			&& mouseEvent.ButtonIndex == MouseButton.Left)
		{
			EmitSignal(SignalName.Pressed);
		}
	}


	private void OnHover()
	{
		texture.Texture = hoverIcon;
	}

	private void OnUnhover()
	{
		texture.Texture = defaultIcon;
	}
}
