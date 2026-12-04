using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
	private void Start()
	{
		if (GameManager.instance != null)
		{
			GameManager.instance.playerSpawnPoint = transform;
		}
	}
}
