using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	public static GameManager instance;

	public Player player;

	[Header("Player Spawn")]
	public Transform playerSpawnPoint;

	[Header("Player Stats")]
	public int maxHealth = 3;

	public int playerHealth;

	public int playerLives = 4;

	public float playerRubies;

	[Header("Treasure")]
	public int[] treasureChests = new int[15];

	public int[] levelsComplete = new int[5];

	[Header("UI References")]
	public TMP_Text healthText;

	public TMP_Text livesText;

	public TMP_Text rubyText;

	[Header("Settings")]
	public float invincibilityTime = 2f;

	private float lastDamageTime = -999f;

	public bool endMessageSent;

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
			Object.DontDestroyOnLoad(gameObject);
			playerHealth = maxHealth;
		}
		else
		{
			Object.Destroy(gameObject);
		}
	}

	public void RegisterPlayer(Player p)
	{
		player = p;
		if (playerSpawnPoint != null)
		{
			player.transform.position = playerSpawnPoint.position;
		}
		UpdateUI();
	}

	public void TakeDamage(int amount)
	{
		if (!(player == null) && !(Time.time < lastDamageTime + invincibilityTime))
		{
			lastDamageTime = Time.time;
			playerHealth -= amount;
			if (playerHealth <= 0)
			{
				playerHealth = 0;
				LoseLife();
			}
			UpdateUI();
			player.isInvincible = true;
			Invoke("EndInvincibility", invincibilityTime);
			if (SoundManager.smInstance != null)
			{
				SoundManager.smInstance.PlayTakeDamage();
			}
		}
	}

	private void EndInvincibility()
	{
		if (player != null)
		{
			player.isInvincible = false;
		}
	}

	public void LoseLife()
	{
		if (player == null)
		{
			return;
		}
		playerLives--;
		playerHealth = maxHealth;
		UpdateUI();
		if (SoundManager.smInstance != null)
		{
			SoundManager.smInstance.PlayLoseLife();
		}
		if (playerLives <= 0)
		{
			playerLives = 0;
			RoomManager.rmInstance.LoadNextScene("GameOver");
		}
		else if (playerSpawnPoint != null)
		{
			Rigidbody2D component = player.GetComponent<Rigidbody2D>();
			if (component != null)
			{
				component.linearVelocity = Vector2.zero;
			}
			player.transform.position = playerSpawnPoint.position;
		}
	}

	public void Heal(int amount)
	{
		if (!(player == null))
		{
			playerHealth += amount;
			if (playerHealth > maxHealth)
			{
				playerHealth = maxHealth;
			}
			UpdateUI();
		}
	}

	public void CollectRuby()
	{
		if (!(player == null))
		{
			playerRubies++;
			if (playerRubies >= 50f)
			{
				playerRubies = 0f;
				playerLives++;
			}
			UpdateUI();
			if (SoundManager.smInstance != null)
			{
				SoundManager.smInstance.PlayCoinGet();
			}
		}
	}

	public void UpdateUI()
	{
		if (healthText != null)
		{
			healthText.text = "> Health: " + playerHealth;
		}
		if (livesText != null)
		{
			livesText.text = "> Lives: " + playerLives;
		}
		if (rubyText != null)
		{
			rubyText.text = "> Rubies: " + playerRubies;
		}
	}

	public void ResetGame()
	{
		for (int i = 0; i < treasureChests.Length; i++)
		{
			treasureChests[i] = 0;
		}
		for (int j = 0; j < levelsComplete.Length; j++)
		{
			levelsComplete[j] = 0;
		}
		playerHealth = maxHealth;
		playerLives = 4;
		playerRubies = 0f;
		endMessageSent = false;
	}

	public void ClearLevel(int levelNo)
	{
		levelsComplete[levelNo] = 1;
		Debug.Log("Cleared Level" + levelNo);
	}

	public bool AllOnes(int[] arr)
	{
		for (int i = 0; i < arr.Length; i++)
		{
			if (arr[i] != 1)
			{
				return false;
			}
		}
		return true;
	}

	public void DebugCompleteAll()
	{
		for (int i = 0; i < treasureChests.Length; i++)
		{
			treasureChests[i] = 1;
		}
		for (int j = 0; j < levelsComplete.Length; j++)
		{
			levelsComplete[j] = 1;
		}
		Debug.Log("DEBUG: All treasures and levels set to 1");
	}
}
