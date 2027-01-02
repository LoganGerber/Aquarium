using Godot;

public abstract partial class DragableDecoration : BaseDecoration
{
	private bool isDragging = false;
	private Vector2 clickOffset;


	public override void _Ready()
	{
		base._Ready();

		Area2D dragArea = GetNode<Area2D>("%DragArea");
		dragArea.MouseEntered += OnMouseEntered;
		dragArea.MouseExited += OnMouseExited;
		dragArea.InputEvent += OnInputEvent;
	}

	public override void _Process(double delta)
	{
		base._Process(delta);

		if (isDragging)
		{
			if (!Input.IsMouseButtonPressed(MouseButton.Left))
			{
				isDragging = false;
			}
			GlobalPosition = GetMouseCanvasCoordinates() - clickOffset;
			UpdateWindowLocation();
		}
	}


	private Vector2 GetMouseCanvasCoordinates()
	{
		int primaryScreen = DisplayServer.GetPrimaryScreen();
		Vector2I screenTopLeft = DisplayServer.ScreenGetPosition(primaryScreen);
		Vector2I screenMouseCoordinates = DisplayServer.MouseGetPosition() - screenTopLeft;

		return screenMouseCoordinates / ScreenRatio;
	}

	private void OnInputEvent(Node _, InputEvent ev, long __)
	{
		if (ev is InputEventMouseButton buttonEvent
			&& buttonEvent.Pressed
			&& buttonEvent.ButtonIndex == MouseButton.Left)
		{
			isDragging = true;
			clickOffset = GetMouseCanvasCoordinates() - GlobalPosition;
		}
	}

	private void OnMouseEntered()
	{
		Input.SetDefaultCursorShape(Input.CursorShape.Move);
	}

	private void OnMouseExited()
	{
		Input.SetDefaultCursorShape(Input.CursorShape.Arrow);
	}
}
