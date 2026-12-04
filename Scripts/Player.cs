using UnityEngine;

public class Player : MonoBehaviour
{
	public enum PlayerState
	{
		Idle,
		Walk,
		Jump
	}

	[Header("Movement")]
	public float moveSpeed;

	public float jumpF;

	public float runScale = 1f;

	public float gravityScale = 3f;

	public float hangTimeScale = 2f;

	public float jumpBufferTime = 0.2f;

	public bool isInvincible;

	public bool isGrounded;

	public bool isShroomed;

	public float shroomJumpF;

	private SpriteRenderer sr;

	private Rigidbody2D rB;

	public Animator an;

	private bool isRightFacing = true;

	private float jumpBufferCounter;

	[Header("Spear")]
	public GameObject Spear;

	public float throwCooldown = 1f;

	public float throwTimer;

	private GameObject lastSpear;

	private PlayerState currentState;

	private bool spikeInvincible;

	public float spikeInvincibilityTime = 0.1f;

	private void Awake()
	{
		sr = GetComponent<SpriteRenderer>();
		rB = GetComponent<Rigidbody2D>();
		if (an == null)
		{
			an = GetComponent<Animator>();
		}
	}

	private void Start()
	{
		if (GameManager.instance != null)
		{
			GameManager.instance.RegisterPlayer(this);
		}
	}

	private void Update()
	{
		HandleMovement();
		HandleSpear();
		HandleInvincibilityEffect();
	}

	private void FixedUpdate()
	{
		ApplyMovement();
	}

	private void HandleMovement()
	{
		float axis = Input.GetAxis("Horizontal");
		if (Mathf.Abs(axis) > 0.01f)
		{
			isRightFacing = axis > 0f;
		}
		Vector3 localScale = transform.localScale;
		localScale.x = (isRightFacing ? Mathf.Abs(localScale.x) : (0f - Mathf.Abs(localScale.x)));
		transform.localScale = localScale;
		if (Input.GetKeyUp(KeyCode.Space) && rB.linearVelocity.y > 0f)
		{
			rB.linearVelocity = new Vector2(rB.linearVelocity.x, rB.linearVelocity.y * 0.5f);
		}
		if (Input.GetKeyDown(KeyCode.Space))
		{
			jumpBufferCounter = jumpBufferTime;
		}
		else
		{
			jumpBufferCounter -= Time.deltaTime;
		}
		if (!isGrounded)
		{
			currentState = PlayerState.Jump;
		}
		else if (Mathf.Abs(axis) > 0.01f)
		{
			currentState = PlayerState.Walk;
		}
		else
		{
			currentState = PlayerState.Idle;
		}
		if (an != null)
		{
			an.SetInteger("State", (int)currentState);
		}
	}

	private void ApplyMovement()
	{
		float axis = Input.GetAxis("Horizontal");
		float num = moveSpeed;
		if (Input.GetKey(KeyCode.LeftShift))
		{
			num *= runScale;
		}
		Vector2 linearVelocity = rB.linearVelocity;
		linearVelocity.x = axis * num;
		if (jumpBufferCounter > 0f && isGrounded)
		{
			float y = (isShroomed ? (jumpF * shroomJumpF) : jumpF);
			linearVelocity.y = y;
			jumpBufferCounter = 0f;
		}
		rB.linearVelocity = linearVelocity;
		Rigidbody2D rigidbody2D = rB;
		float num2;
		if (rB.linearVelocity.y > 0f)
		{
			num2 = (Input.GetKey(KeyCode.Space) ? hangTimeScale : gravityScale);
		}
		else
		{
			num2 = gravityScale;
		}
		rigidbody2D.gravityScale = num2;
	}

	private void HandleSpear()
	{
		if (throwTimer > 0f)
		{
			throwTimer -= Time.deltaTime;
		}
		if (lastSpear != null && lastSpear.GetComponent<Spear>().stuck)
		{
			throwTimer = 0f;
		}
		if (Input.GetKeyDown(KeyCode.M) && throwTimer <= 0f)
		{
			throwTimer = throwCooldown;
			if (lastSpear != null)
			{
				Object.Destroy(lastSpear);
			}
			Vector3 direction = (isRightFacing ? Vector3.right : Vector3.left);
			float z = (isRightFacing ? (-90f) : 90f);
			Vector3 vector = new Vector3(0.7f, 0f, 0f);
			if (!isRightFacing)
			{
				vector.x *= -1f;
			}
			Vector3 position = transform.position + vector;
			GameObject gameObject = Object.Instantiate(Spear, position, Quaternion.Euler(0f, 0f, z));
			Spear component = gameObject.GetComponent<Spear>();
			component.direction = direction;
			component.player = this;
			if (SoundManager.smInstance != null)
			{
				SoundManager.smInstance.PlaySpearThrow();
			}
			lastSpear = gameObject;
		}
	}

	private void HandleInvincibilityEffect()
	{
		if (!(sr == null))
		{
			Color color = sr.color;
			color.a = (isInvincible ? Mathf.PingPong(Time.time * 10f, 1f) : 1f);
			sr.color = color;
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.gameObject.CompareTag("Spikes") && !spikeInvincible)
		{
			GameManager.instance?.LoseLife();
			spikeInvincible = true;
			Invoke("ResetSpikeInvincibility", spikeInvincibilityTime);
		}
	}

	private void OnCollisionStay2D(Collision2D collision)
	{
		if (collision.gameObject.CompareTag("Enemy"))
		{
			GameManager.instance?.TakeDamage(1);
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.gameObject.CompareTag("Hazard"))
		{
			GameManager.instance?.TakeDamage(1);
		}
		if (collision.gameObject.CompareTag("Heal"))
		{
			GameManager.instance?.Heal(1);
			Object.Destroy(collision.gameObject);
			SoundManager.smInstance.PlayHeal();
		}
	}

	private void ResetSpikeInvincibility()
	{
		spikeInvincible = false;
	}
}
