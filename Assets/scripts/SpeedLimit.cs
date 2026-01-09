using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedLimit : MonoBehaviour
{
	public float speed;
	private Movecar _movecar;

	void Start()
	{
		_movecar = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Movecar>();
	}

	void OnTriggerStay2D(Collider2D other)
	{
		if (other.CompareTag("player"))
		{
			if (speed >= 40)
			{
				_movecar.Braker();
			}
			if (speed <= 39)
			{
				_movecar.DeBraker();
			}

		}
	}
	private void OnTriggerExit2D(Collider2D collision)
	{
		_movecar.DeBraker();
	}
	void Update()
	{
		speed = _movecar.speed;
	}
}