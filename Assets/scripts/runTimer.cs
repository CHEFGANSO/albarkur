using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class RunTimer : MonoBehaviour
{
	public TMP_Text timerText;

	private float elapsedTime;
	private bool started;
	private bool finished;

	void Start()
	{
		UpdateDisplay();
	}

	void Update()
	{
		// Respawn / restart level
		if (Keyboard.current != null &&
			Keyboard.current.rKey.wasPressedThisFrame)
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
			return;
		}

		if (finished)
			return;

		// Start timer when player presses an input
		if (!started && DetectInput())
		{
			started = true;
		}

		if (started)
		{
			elapsedTime += Time.deltaTime;
			UpdateDisplay();
		}
	}

	bool DetectInput()
	{
		if (Keyboard.current == null)
			return false;

		return
			Keyboard.current.wKey.wasPressedThisFrame ||
			Keyboard.current.aKey.wasPressedThisFrame ||
			Keyboard.current.sKey.wasPressedThisFrame ||
			Keyboard.current.dKey.wasPressedThisFrame ||
			Keyboard.current.spaceKey.wasPressedThisFrame ||
			Keyboard.current.upArrowKey.wasPressedThisFrame ||
			Keyboard.current.downArrowKey.wasPressedThisFrame ||
			Keyboard.current.leftArrowKey.wasPressedThisFrame ||
			Keyboard.current.rightArrowKey.wasPressedThisFrame;
	}

	void UpdateDisplay()
	{
		int minutes = Mathf.FloorToInt(elapsedTime / 60f);
		int seconds = Mathf.FloorToInt(elapsedTime % 60f);
		int milliseconds = Mathf.FloorToInt((elapsedTime * 100f) % 100f);

		timerText.text = string.Format(
			"{0:00}:{1:00}.{2:00}",
			minutes,
			seconds,
			milliseconds
		);
	}

	void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Finish") && started)
		{
			finished = true;
		}
	}
}