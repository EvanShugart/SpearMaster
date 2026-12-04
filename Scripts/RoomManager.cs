using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomManager : MonoBehaviour
{
	public static RoomManager rmInstance;

	private void Awake()
	{
		if (rmInstance != null && rmInstance != this)
		{
			Object.Destroy(gameObject);
			return;
		}
		rmInstance = this;
		Object.DontDestroyOnLoad(gameObject);
	}

	public void LoadNextScene(string sceneName)
	{
		SceneManager.LoadScene(sceneName);
	}
}
