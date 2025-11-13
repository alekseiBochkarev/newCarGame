using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShtrafScript80 : MonoBehaviour {

	public GameObject prefantimoney;
	public float speed;
	public int i;
	

	void Start () {
		i = 0;
		
	}

	void OnTriggerEnter2D(Collider2D other) 
	{
		if (other.CompareTag ("player")) 
		{
			if (i < 1) 
			{
				if (speed > 89) 
				{
					Main.Money -= 500;
					i++;
					GameObject.Find ("Click audio").GetComponent<AudioSource> ().Play ();
					prefantimoney.SetActive(true);
				}
			}
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		prefantimoney.SetActive(false);
	}

	void Update () {
		speed = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Movecar> ().speed;
	}
}
