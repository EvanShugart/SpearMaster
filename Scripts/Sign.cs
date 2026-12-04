using UnityEngine;

public class Sign : MonoBehaviour
{
	private bool playerInside;

	public GameObject W;

	public GameObject SignNotifier;

	private void Start()
	{
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.CompareTag("Player"))
		{
			playerInside = true;
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.CompareTag("Player"))
		{
			playerInside = false;
			W.SetActive(value: false);
			SignNotifier.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (SignNotifier.activeSelf)
		{
			if (Input.GetKeyDown(KeyCode.B))
			{
				SignNotifier.SetActive(value: false);
				Time.timeScale = 1f;
			}
		}
		else if (playerInside)
		{
			W.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.W))
			{
				W.SetActive(value: false);
				SignNotifier.SetActive(value: true);
				Time.timeScale = 0f;
			}
		}
	}
}
