using Godot;

public partial class Fish : WindowDisplayable
{
	[Export]
	private string fishType;

	[Export]
	private Texture2D texture;

	[Export]
	private Texture2D outlineTexture;

	[Export]
	private double speed;

	private Sprite2D sprite;

	private bool isHovered;

	private float bobSpeed;

	private float bobPhase;



	public int ID { get; set; }

	public double Score { get; set; }

	public string FishType
	{
		get
		{
			return fishType;
		}

		set
		{
			fishType = value;

			texture = FishConfigManager.Instance.GetTexture(fishType);
			outlineTexture = FishConfigManager.Instance.GetOutlineTexture(fishType);
			bobSpeed = FishConfigManager.Instance.GetFishBobSpeed(fishType);
			speed = FishConfigManager.Instance.GetFishSpeed(fishType);

			if (IsNodeReady())
			{
				if (isHovered)
				{
					sprite.Texture = outlineTexture;
				}
				else
				{
					sprite.Texture = texture;
				}
			}
		}
	}

	public bool IsHovered
	{
		get
		{
			return isHovered;
		}
		set
		{
			isHovered = value;
			if (isHovered)
			{
				sprite.Texture = outlineTexture;
			}
			else
			{
				sprite.Texture = texture;
			}
		}
	}



	public override void _Ready()
	{
		base._Ready();

		sprite = GetNode<Sprite2D>("%Sprite");
		sprite.Texture = texture;

		bobSpeed = FishConfigManager.Instance.GetFishBobSpeed(fishType);
		FishConfigManager.Instance.BobSpeedUpdated += OnBobSpeedUpdated;

		speed = FishConfigManager.Instance.GetFishSpeed(fishType);
		FishConfigManager.Instance.SpeedUpdated += OnSpeedUpdated;
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);

		Vector2 moveVector = Vector2.Zero;


		bobPhase += (float)delta * bobSpeed;
		float bobMovement = Mathf.Sin(bobPhase * 2 * Mathf.Pi) / 5;
		moveVector.Y += bobMovement;


		Position += moveVector;
		UpdateWindowLocation();
	}

	public void SetID(int ID)
	{
		this.ID = ID;
	}

	public void OnMouseEntered()
	{
		IsHovered = true;
	}

	public void OnMouseExited()
	{
		IsHovered = false;
	}

	public void OnFishAreaInputEvent(Node _, InputEvent ev, long __)
	{
		if (ev is InputEventMouseButton mouseEvent
			&& mouseEvent.Pressed
			&& mouseEvent.ButtonIndex == MouseButton.Left)
		{
			GD.Print("Fish mouse button event");
		}
	}

	public void OnBobSpeedUpdated(string fishType, float newBobSpeed)
	{
		if (string.Equals(fishType, this.fishType))
		{
			bobSpeed = newBobSpeed;
		}
	}

	public void OnSpeedUpdated(string fishType, float newSpeed)
	{
		if (string.Equals(fishType, this.fishType))
		{
			speed = newSpeed;
		}
	}
}
