using UnityEngine;

public class FinalChest : MonoBehaviour
{
	private bool playerInside;

	public Sprite openSprite;

	private SpriteRenderer sr;

	public GameObject promptW;

	public GameObject treasureNotifier;

	private bool opened;

	private void Start()
	{
		sr = GetComponent<SpriteRenderer>();
		if (opened)
		{
			sr.sprite = openSprite;
		}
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
			promptW.SetActive(value: false);
			treasureNotifier.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (treasureNotifier.activeSelf)
		{
			if (Input.GetKeyDown(KeyCode.B))
			{
				treasureNotifier.SetActive(value: false);
				Time.timeScale = 1f;
			}
		}
		else if (playerInside && !opened)
		{
			promptW.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.W))
			{
				OpenChest();
			}
		}
	}

	private void OpenChest()
	{
		SoundManager.smInstance.PlayTreasureGet();
		sr.sprite = openSprite;
		opened = true;
		promptW.SetActive(value: false);
		treasureNotifier.SetActive(value: true);
		Time.timeScale = 0f;
	}
}
