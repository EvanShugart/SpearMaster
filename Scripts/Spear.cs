using UnityEngine;

public class Spear : MonoBehaviour
{
	public float speed = 13f;

	public Vector3 direction;

	public bool stuck;

	public Player player;

	public GameObject GooSplatterPrefab;

	public Rigidbody2D rB;

	public Collider2D col;

	[Header("Settings")]
	public float solidDelay = 0.25f;

	private bool waitingToSolidify;

	private float solidTimer;

	private bool touchingPlayer;

	private void Start()
	{
		if (rB == null)
		{
			rB = GetComponent<Rigidbody2D>();
		}
		if (col == null)
		{
			col = GetComponent<Collider2D>();
		}
		col.isTrigger = true;
		if (rB != null)
		{
			rB.bodyType = RigidbodyType2D.Kinematic;
			rB.gravityScale = 0f;
			rB.linearVelocity = Vector2.zero;
		}
	}

	private void Update()
	{
		if (!stuck)
		{
			transform.Translate(direction * speed * Time.deltaTime, Space.World);
		}
		if (!waitingToSolidify || touchingPlayer)
		{
			return;
		}
		solidTimer += Time.deltaTime;
		if (solidTimer >= solidDelay)
		{
			col.isTrigger = false;
			if (rB != null)
			{
				rB.linearVelocity = Vector2.zero;
			}
			waitingToSolidify = false;
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.CompareTag("Player"))
		{
			touchingPlayer = true;
		}
		if (other.CompareTag("Ground") && !stuck)
		{
			stuck = true;
			if (SoundManager.smInstance != null)
			{
				SoundManager.smInstance.PlaySpearHit();
			}
			waitingToSolidify = true;
			solidTimer = 0f;
		}
		if (other.CompareTag("Enemy"))
		{
			stuck = true;
			if (player != null)
			{
				player.throwTimer = 0f;
			}
			Object.Instantiate(GooSplatterPrefab, transform.position, transform.rotation);
			if (SoundManager.smInstance != null)
			{
				SoundManager.smInstance.PlayEnemyDeath();
			}
			Object.Destroy(other.gameObject);
			Object.Destroy(gameObject);
		}
		if (other.CompareTag("Metal"))
		{
			stuck = true;
			if (player != null)
			{
				player.throwTimer = 0f;
			}
			SoundManager.smInstance.PlayClang();
			Object.Destroy(gameObject);
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.CompareTag("Player"))
		{
			touchingPlayer = false;
		}
	}
}
