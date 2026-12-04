using TMPro;
using UnityEngine;

public class SceneUI : MonoBehaviour
{
	public TMP_Text healthText;

	public TMP_Text livesText;

	public TMP_Text rubyText;

	private void Start()
	{
		GameManager.instance.healthText = healthText;
		GameManager.instance.livesText = livesText;
		GameManager.instance.rubyText = rubyText;
		GameManager.instance.UpdateUI();
	}
}
