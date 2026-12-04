using UnityEngine;

public class Saw : MonoBehaviour
{
	public int mode;

	public float distance = 2f;

	public float speed = 2f;

	private Vector3 startPos;

	private int dirY = 1;

	private int dirX = 1;

	private void Start()
	{
		startPos = transform.position;
	}

	private void Update()
	{
		if (mode == 0)
		{
			return;
		}
		if (mode == 1)
		{
			transform.position += new Vector3(0f, (float)dirY * speed * Time.deltaTime, 0f);
			float num = transform.position.y - startPos.y;
			if (num >= distance)
			{
				transform.position = new Vector3(transform.position.x, startPos.y + distance, transform.position.z);
				dirY = -1;
			}
			else if (num <= 0f - distance)
			{
				transform.position = new Vector3(transform.position.x, startPos.y - distance, transform.position.z);
				dirY = 1;
			}
		}
		else if (mode == 2)
		{
			transform.position += new Vector3((float)dirX * speed * Time.deltaTime, 0f, 0f);
			float num2 = transform.position.x - startPos.x;
			if (num2 >= distance)
			{
				transform.position = new Vector3(startPos.x + distance, transform.position.y, transform.position.z);
				dirX = -1;
			}
			else if (num2 <= 0f - distance)
			{
				transform.position = new Vector3(startPos.x - distance, transform.position.y, transform.position.z);
				dirX = 1;
			}
		}
	}
}
