using UnityEngine;

public class Feet : MonoBehaviour
{
	public Player player;

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.gameObject.CompareTag("Spear"))
		{
			Collider2D collider = collision.collider;
			if (!player.isGrounded && collider.bounds.Intersects(player.GetComponent<Collider2D>().bounds))
			{
				player.transform.position += new Vector3(0f, 0.5f, 0f);
			}
		}
	}

	private void OnCollisionStay2D(Collision2D collision)
	{
		if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Spear") || collision.gameObject.CompareTag("Shroom"))
		{
			player.isGrounded = true;
		}
		if (collision.gameObject.CompareTag("Shroom"))
		{
			player.isShroomed = true;
		}
	}

	private void OnCollisionExit2D(Collision2D collision)
	{
		if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Spear") || collision.gameObject.CompareTag("Shroom"))
		{
			player.isGrounded = false;
		}
		if (collision.gameObject.CompareTag("Shroom"))
		{
			player.isShroomed = false;
		}
	}
}
