using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IconMove : MonoBehaviour
{
	public Transform[] pins;

	public Transform[] uiNodes;

	public Transform secretNode;

	public string[] levelNames;

	public string secretLevelName;

	public string[] sceneNames;

	private int currentNode;

	public TMP_Text LevelName;

	public GameObject infoPanel;

	public GameObject secretPanel;

	public GameObject endPanel;

	public bool isOnSecretNode;

	public string transitionTo;

	public string titleScreenScene;

	public Image[] treasureIcons;

	public Sprite questionMark;

	public Sprite[] treasureSprites;

	public bool completed;

	public GameObject wNotifier;

	private void Start()
	{
		CheckQuestCompleted();
		if (GameManager.instance != null && GameManager.instance.AllOnes(GameManager.instance.levelsComplete) && !GameManager.instance.endMessageSent)
		{
			if (endPanel != null)
			{
				endPanel.SetActive(value: true);
			}
			SoundManager.smInstance.PlayVictory();
			GameManager.instance.endMessageSent = true;
		}
		else if (endPanel != null)
		{
			endPanel.SetActive(value: false);
		}
		if (completed && wNotifier != null)
		{
			wNotifier.SetActive(value: true);
		}
		else if (wNotifier != null)
		{
			wNotifier.SetActive(value: false);
		}
		transform.position = pins[currentNode].position;
		DisplayText(currentNode);
		infoPanel.transform.position = uiNodes[currentNode].position;
		infoPanel.SetActive(value: true);
	}

	private void Update()
	{
		if (endPanel != null && endPanel.activeSelf)
		{
			if (Input.GetKeyDown(KeyCode.B))
			{
				endPanel.SetActive(value: false);
			}
			return;
		}
		int[] array = ((GameManager.instance != null) ? GameManager.instance.levelsComplete : new int[sceneNames.Length]);
		if (isOnSecretNode)
		{
			if (Input.GetKeyDown(KeyCode.W))
			{
				SoundManager.smInstance.PlayProhibit();
			}
			if (Input.GetKeyDown(KeyCode.S))
			{
				isOnSecretNode = false;
				currentNode = pins.Length - 1;
				MoveToNode(currentNode);
				DisplayText(currentNode);
				if (infoPanel != null)
				{
					infoPanel.SetActive(value: true);
				}
				if (secretPanel != null)
				{
					secretPanel.SetActive(value: false);
				}
			}
			if (Input.GetKeyDown(KeyCode.Space))
			{
				RoomManager.rmInstance.LoadNextScene(secretLevelName);
			}
			return;
		}
		if (Input.GetKeyDown(KeyCode.W))
		{
			int num = currentNode + 1;
			if (num < pins.Length)
			{
				if (array[currentNode] == 1)
				{
					currentNode = num;
					MoveToNode(currentNode);
					DisplayText(currentNode);
				}
				else
				{
					SoundManager.smInstance.PlayProhibit();
				}
			}
			else if (completed && secretNode != null)
			{
				isOnSecretNode = true;
				transform.position = secretNode.position;
				if (infoPanel != null)
				{
					infoPanel.SetActive(value: false);
				}
				if (secretPanel != null)
				{
					secretPanel.SetActive(value: true);
				}
				SoundManager.smInstance.PlaySelectBeep();
			}
			else
			{
				SoundManager.smInstance.PlayProhibit();
			}
		}
		if (Input.GetKeyDown(KeyCode.S))
		{
			int num2 = currentNode - 1;
			if (num2 >= 0 && array[num2] == 1)
			{
				currentNode = num2;
				MoveToNode(currentNode);
				DisplayText(currentNode);
			}
			else
			{
				SoundManager.smInstance.PlayProhibit();
			}
		}
		if (Input.GetKeyDown(KeyCode.Space))
		{
			RoomManager.rmInstance.LoadNextScene(transitionTo);
		}
		if (Input.GetKeyDown(KeyCode.B))
		{
			RoomManager.rmInstance.LoadNextScene(titleScreenScene);
		}
	}

	private void MoveToNode(int node)
	{
		SoundManager.smInstance.PlaySelectBeep();
		transform.position = pins[node].position;
		if (infoPanel != null && uiNodes.Length > node)
		{
			infoPanel.transform.position = uiNodes[node].position;
		}
	}

	private void DisplayText(int Node)
	{
		LevelName.text = levelNames[Node];
		transitionTo = sceneNames[Node];
		UpdateTreasureIcons(Node);
	}

	private void UpdateTreasureIcons(int node)
	{
		for (int i = 0; i < treasureIcons.Length; i++)
		{
			int num = node * 3 + i;
			if (GameManager.instance == null)
			{
				treasureIcons[i].sprite = questionMark;
			}
			else if (GameManager.instance.treasureChests[num] == 1)
			{
				treasureIcons[i].sprite = treasureSprites[num];
			}
			else
			{
				treasureIcons[i].sprite = questionMark;
			}
		}
	}

	private bool CheckQuestCompleted()
	{
		if (GameManager.instance == null)
		{
			return false;
		}
		if (GameManager.instance.AllOnes(GameManager.instance.treasureChests) && GameManager.instance.AllOnes(GameManager.instance.levelsComplete))
		{
			completed = true;
			return true;
		}
		return false;
	}
}
