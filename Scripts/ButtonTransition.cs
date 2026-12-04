using UnityEngine;

public class ButtonTransition : MonoBehaviour
{
	public string transitionTo;

	public void SelectAndTransition()
	{
		RoomManager.rmInstance.LoadNextScene(transitionTo);
	}

	public void ExitGame()
	{
		Debug.Log("Exiting");
		Application.Quit();
	}

	public void GameReset()
	{
		GameManager.instance.ResetGame();
	}
}
