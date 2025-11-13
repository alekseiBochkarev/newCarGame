using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrulPredup : MonoBehaviour
{

	public GameObject panelPredup;

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.CompareTag("player"))
		{
			panelPredup.SetActive(true);
		}
	}
}

