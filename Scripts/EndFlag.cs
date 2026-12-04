using UnityEngine;

public class EndFlag : MonoBehaviour
{
	public GameObject victoryScreen;

	public int flagNo;

	private bool levelEnded;

	private void Update()
	{
		if (levelEnded && Input.GetKeyDown(KeyCode.B))
		{
			Time.timeScale = 1f;
			RoomManager.rmInstance.LoadNextScene("CircleSelect");
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.gameObject.CompareTag("Player"))
		{
			victoryScreen.SetActive(value: true);
			Time.timeScale = 0f;
			SoundManager.smInstance.PlayEndLevel();
			levelEnded = true;
			GameManager.instance.ClearLevel(flagNo);
			string text = string.Join(", ", GameManager.instance.levelsComplete);
			Debug.Log("Levels complete array: " + text);
		}
	}
}
