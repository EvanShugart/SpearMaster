using UnityEngine;

public class Ruby : MonoBehaviour
{
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.CompareTag("Player"))
		{
			GameManager.instance.CollectRuby();
			Object.Destroy(gameObject);
		}
	}
}
