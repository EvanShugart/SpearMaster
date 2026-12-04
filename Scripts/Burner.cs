using UnityEngine;

public class Burner : MonoBehaviour
{
	public GameObject flamePrefab;

	public float cycleTime = 2f;

	public float yOffset;

	public float flipSpeed = 0.1f;

	private GameObject currentFlame;

	private float timer;

	private bool flameOn;

	private float flipTimer;

	private bool flipped;

	private void Update()
	{
		timer += Time.deltaTime;
		if (timer >= cycleTime)
		{
			timer = 0f;
			if (flameOn)
			{
				Object.Destroy(currentFlame);
				flameOn = false;
			}
			else
			{
				currentFlame = Object.Instantiate(position: new Vector3(transform.position.x, transform.position.y + yOffset, transform.position.z), original: flamePrefab, rotation: Quaternion.identity);
				flameOn = true;
				flipTimer = 0f;
			}
		}
		if (flameOn && currentFlame != null)
		{
			flipTimer += Time.deltaTime;
			if (flipTimer >= flipSpeed)
			{
				flipTimer = 0f;
				flipped = !flipped;
				Vector3 localScale = currentFlame.transform.localScale;
				localScale.x = (flipped ? (0f - Mathf.Abs(localScale.x)) : Mathf.Abs(localScale.x));
				currentFlame.transform.localScale = localScale;
			}
		}
	}
}
