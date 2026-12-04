using UnityEngine;

public class TreasureChestOpen : MonoBehaviour
{
	private bool playerInside;

	public Sprite newSprite;

	private SpriteRenderer sr;

	public GameObject W;

	public GameObject TreasureNotifier;

	public bool opened;

	public int chestNumber;

	private void Start()
	{
		sr = GetComponent<SpriteRenderer>();
		if (GameManager.instance != null && GameManager.instance.treasureChests[chestNumber] == 1)
		{
			opened = true;
			sr.sprite = newSprite;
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
			W.SetActive(value: false);
			TreasureNotifier.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (TreasureNotifier.activeSelf)
		{
			if (Input.GetKeyDown(KeyCode.B))
			{
				TreasureNotifier.SetActive(value: false);
				Time.timeScale = 1f;
			}
		}
		else if (playerInside && !opened)
		{
			W.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.W))
			{
				SoundManager.smInstance.PlayTreasureGet();
				sr.sprite = newSprite;
				opened = true;
				GameManager.instance.treasureChests[chestNumber] = 1;
				string text = string.Join(", ", GameManager.instance.treasureChests);
				Debug.Log("Treasure array: " + text);
				W.SetActive(value: false);
				TreasureNotifier.SetActive(value: true);
				Time.timeScale = 0f;
			}
		}
	}
}
