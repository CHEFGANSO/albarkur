
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

[RequireComponent(typeof(CharacterController))]
public class playerMovement : MonoBehaviour
{
	[Header("Input")]
	public InputActionAsset playerControls;

	[Header("Movement")]
	public float moveSpeed = 20f;
	public float acceleration = 120f;
	public float airControl = 0.5f;

	[Header("Jumping")]
	public float jumpHeight = 5f;
	public float gravity = -20f;

	[Header("Bunny Hopping")]
	public float bunnyHopWindow = 0.15f;
	public float bunnyHopSpeedBonus = 1.5f;
	public float maxBunnyHopSpeed = 30f;
	public float speedDecay = 8f;

	[Header("Mouse Look")]
	public Transform cameraTarget;
	public float mouseSensitivity = 0.1f;

	[Header("Camera Effects")]
	public float cameraTiltAngle = 2.5f;
	public float cameraEffectSmoothTime = 0.1f;

	[Header("Speed UI")]
	public TextMeshProUGUI speedText;

	private CharacterController controller;
	private InputActionMap playerMap;

	private float verticalVelocity;
	private float cameraPitch;
	private Vector3 horizontalVelocity;

	private float currentTilt;
	private float tiltVelocity;

	private float bunnyHopTimer;
	private float currentSpeedBonus;
	private bool wasGrounded;

	private void Awake()
	{
		controller = GetComponent<CharacterController>();
		playerMap = playerControls.FindActionMap("Player");
	}

	private void OnEnable()
	{
		playerMap.Enable();
	}

	private void OnDisable()
	{
		playerMap.Disable();
	}

	private void Start()
	{
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;

		wasGrounded = controller.isGrounded;
	}

	private void Update()
	{
		// Mouse Look
		Vector2 mouse = playerMap.FindAction("Look").ReadValue<Vector2>();

		transform.Rotate(Vector3.up * mouse.x * mouseSensitivity);

		cameraPitch -= mouse.y * mouseSensitivity;
		cameraPitch = Mathf.Clamp(cameraPitch, -90f, 90f);

		// Movement Input
		Vector2 input = playerMap.FindAction("Move").ReadValue<Vector2>();

		Vector3 movement =
			transform.right * input.x +
			transform.forward * input.y;

		movement = Vector3.ClampMagnitude(movement, 1f);

		bool grounded = controller.isGrounded;
		bool jumpPressed = playerMap.FindAction("Jump").WasPressedThisFrame();

		// Detect Landing
		if (grounded && !wasGrounded)
		{
			bunnyHopTimer = bunnyHopWindow;
		}

		// Ground and Air Acceleration
		float currentMaxSpeed = Mathf.Min(
			moveSpeed + currentSpeedBonus,
			maxBunnyHopSpeed
		);

		if (grounded)
		{
			horizontalVelocity = Vector3.MoveTowards(
				horizontalVelocity,
				movement * currentMaxSpeed,
				acceleration * Time.deltaTime
			);
		}
		else if (movement.sqrMagnitude > 0.001f)
		{
			horizontalVelocity = Vector3.MoveTowards(
				horizontalVelocity,
				movement * currentMaxSpeed,
				acceleration * airControl * Time.deltaTime
			);
		}

		// Jumping and Bunny Hopping
		if (grounded)
		{
			if (verticalVelocity < 0f)
				verticalVelocity = -2f;

			if (jumpPressed)
			{
				if (bunnyHopTimer > 0f)
				{
					currentSpeedBonus = Mathf.Min(
						currentSpeedBonus + bunnyHopSpeedBonus,
						maxBunnyHopSpeed - moveSpeed
					);
				}

				bunnyHopTimer = 0f;

				verticalVelocity =
					Mathf.Sqrt(jumpHeight * -2f * gravity);
			}
			else
			{
				if (bunnyHopTimer > 0f)
				{
					bunnyHopTimer -= Time.deltaTime;
				}
				else
				{
					currentSpeedBonus = Mathf.MoveTowards(
						currentSpeedBonus,
						0f,
						speedDecay * Time.deltaTime
					);
				}
			}
		}

		// Gravity
		verticalVelocity += gravity * Time.deltaTime;

		// Apply Movement
		Vector3 velocity =
			horizontalVelocity + Vector3.up * verticalVelocity;

		controller.Move(velocity * Time.deltaTime);

		wasGrounded = grounded;

		// Camera Effects
		UpdateCameraEffects(input);

		// Speed UI
		UpdateSpeedUI();
	}

	private void UpdateSpeedUI()
	{
		if (speedText == null)
			return;

		float speed = horizontalVelocity.magnitude;

		speedText.text = speed.ToString("F1");
	}

	private void UpdateCameraEffects(Vector2 input)
	{
		float targetTilt = -input.x * cameraTiltAngle;

		currentTilt = Mathf.SmoothDampAngle(
			currentTilt,
			targetTilt,
			ref tiltVelocity,
			cameraEffectSmoothTime
		);

		cameraTarget.localRotation = Quaternion.Euler(
			cameraPitch,
			0f,
			currentTilt
		);
	}
}