using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spinoff : MonoBehaviour {

	public GameObject Spinoffpanel;

	GameObject prefantimoney;
	public GameObject Spinoffmoney;

	public float speed;
	public int i;

	void Start () {
		i = 0;
	}


	void OnTriggerStay2D(Collider2D other) {
		if (other.CompareTag ("player")) {
			if (i < 1) {
				if (speed < 5) {
					i++;
					Spinoffpanel.SetActive (true);
				}
			}
		}
	}

	void OnTriggerExit2D(Collider2D other) {
		if (other.CompareTag ("player")) {
			if (Spinoffpanel.activeSelf == true) {
				ClosePanel ();
			}
		}
	}


	void Update () {
		speed = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Movecar> ().speed;
	}

	public void TakeMoney () {
		Main.Money += 500;
		prefantimoney = Instantiate (Spinoffmoney, transform.position, Quaternion.identity) as GameObject;
	}

	public void ClosePanel () {
		Spinoffpanel.SetActive (false);
	}

}
