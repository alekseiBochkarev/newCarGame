using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VizovAZS : MonoBehaviour {


	public GameObject AZS;
    //public GameObject AZSButton;
    public float speed;
    public bool indicatorAzs;

    public void OpenAZStrassa () {
		AZS.SetActive (true);
		//AZSButton.SetActive (false);
	}

	public void CloseAZStrassa () {
		AZS.SetActive (false);
	}

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            //AZSButton.SetActive (true);
            if (!indicatorAzs) 
            if (speed <= 1)
            {
                AZS.SetActive(true);
                    indicatorAzs = true;
            }
        }
    }

  /*  void OnTriggerEnter2D(Collider2D other) {
		if (other.CompareTag ("player")) {
            //AZSButton.SetActive (true);
            if (speed <= 1)
            {
                AZS.SetActive(true);
            }
		}
	}

    */
	void OnTriggerExit2D(Collider2D other) {
		if (other.CompareTag ("player")) {
            //AZSButton.SetActive (false);
            indicatorAzs = false;
		}
	}


	void Start () {
        indicatorAzs = false;
    }
	

	void Update () {
        speed = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Movecar>().speed;
    }
}
