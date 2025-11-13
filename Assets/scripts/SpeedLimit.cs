using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedLimit : MonoBehaviour
{
	public float speed;

	void OnTriggerStay2D(Collider2D other)
	{
		if (other.CompareTag("player"))
		{
			if (speed >= 40)
			{
				GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Movecar>().Braker();
			}
			if (speed <= 39)
			{
				GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Movecar>().DeBraker();
			}

		}
	}
	private void OnTriggerExit2D(Collider2D collision)
	{
		GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Movecar>().DeBraker();
	}
	void Update()
	{
		speed = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Movecar>().speed;
	}
}