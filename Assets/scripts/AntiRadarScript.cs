using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AntiRadarScript : MonoBehaviour {

    public GameObject RadarSignal;
	public int i;

	void Start () {
		i = 0;
	}

	void OnTriggerEnter2D(Collider2D other) {
		if (other.CompareTag ("player")) {
			if (Dvigateli.Antiradar >0) {
				if (i < 1) {
					i++;
                    RadarSignal.SetActive(true);
                    GameObject.Find ("Antiradarsound").GetComponent<AudioSource> ().Play ();
                }
			}
		}
	}

	void OnTriggerExit2D(Collider2D other) {
		if (other.CompareTag ("player")) {
			if (Dvigateli.Antiradar > 0) {
                RadarSignal.SetActive(false);
                GameObject.Find ("Antiradarsound").GetComponent<AudioSource> ().Stop ();
				
			}
		}
	}

}
