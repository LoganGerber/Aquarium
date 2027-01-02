using Godot;

public abstract partial class WindowDisplayable : Node2D
{
	[Export]
	private Vector2I SpriteSize;


	protected Window embeddedWindow;

	protected Vector2I tankSize;


	public Vector2I TankSize
	{
		set => tankSize = value;
	}

	public Vector2 ScreenRatio
	{
		get
		{
			Vector2 mainScreenSize = DisplayServer.ScreenGetSize(DisplayServer.GetPrimaryScreen());
			return mainScreenSize / tankSize;
		}
	}


	public override void _Ready()
	{
		embeddedWindow = GetNode<Window>("%Window");
		embeddedWindow.ContentScaleSize = SpriteSize;
		Vector2I mainScreenSize = DisplayServer.ScreenGetSize(DisplayServer.GetPrimaryScreen());
		embeddedWindow.Size = SpriteSize * (mainScreenSize.X / tankSize.X);

		embeddedWindow.CurrentScreen = GetWindow().CurrentScreen;
		UpdateWindowLocation();
	}

	public void UpdateWindowLocation()
	{
		int primaryScreen = DisplayServer.GetPrimaryScreen();
		Vector2 screenTopLeft = DisplayServer.ScreenGetPosition(primaryScreen);
		Vector2 positionRatio = GlobalPosition / tankSize;
		Vector2 mainScreenLocation = positionRatio * (Vector2)DisplayServer.ScreenGetSize(primaryScreen);
		embeddedWindow.Position = (Vector2I)(mainScreenLocation + screenTopLeft);
	}
}
