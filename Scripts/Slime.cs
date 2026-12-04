using UnityEngine;

public class Slime : MonoBehaviour
{
	[Header("Movement Settings")]
	public float moveSpeed = 2f;

	public float moveDistance = 3f;

	private Vector2 startPos;

	private bool movingRight;

	private Rigidbody2D rb;

	private SpriteRenderer sr;

	private void Start()
	{
		rb = GetComponent<Rigidbody2D>();
		sr = GetComponent<SpriteRenderer>();
		startPos = transform.position;
	}

	private void Update()
	{
		Move();
	}

	private void Move()
	{
		float num = (movingRight ? 1f : (-1f));
		rb.linearVelocity = new Vector2(num * moveSpeed, rb.linearVelocity.y);
		sr.flipX = num < 0f;
		if (!movingRight && transform.position.x <= startPos.x - moveDistance)
		{
			movingRight = true;
		}
		else if (movingRight && transform.position.x >= startPos.x + moveDistance)
		{
			movingRight = false;
		}
	}
}
