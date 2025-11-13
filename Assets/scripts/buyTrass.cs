using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class buyTrass : MonoBehaviour {


	
	public GameObject Trass1Buy;
	public GameObject Trass2Buy;
	public GameObject Trass3Buy;
	public GameObject Trass4Buy;
	public GameObject Trass5Buy;




	public GameObject NotEnoughMoneyC;

	void Start () {
		
	}



	public void Close () {
		NotEnoughMoneyC.SetActive (false);
	}

	public void BuyTrass (int i) {
		switch (i) {
		case 0:
			if (Main.Money >= 5000) {
				Main.Money -= 5000;
				Main.BuyT1++;

				} else {
				NotEnoughMoneyC.SetActive (true);
			}
			break;
		case 1:
			if (Main.Money >= 10000) {
				Main.Money -= 10000;
			    Main.BuyT2++;
			} else {
				NotEnoughMoneyC.SetActive (true);
			}
			break;
		case 2:
			if (Main.Money >= 25000) {
				Main.Money -= 25000;
				Main.BuyT3++;

				} else {
				NotEnoughMoneyC.SetActive (true);
			}
			break;
		case 3: 
			if (Main.Money >= 50000) {
				Main.Money -= 50000;
				Main.BuyT4++;

				} else {
				NotEnoughMoneyC.SetActive (true);
			}
			break;
		case 4:
			if (Main.Money >= 100000) {
				Main.Money -= 100000;
				Main.BuyT5++;

				} else {
				NotEnoughMoneyC.SetActive (true);
			}
			break;
				//case 5: 
				//	if (Main.Money >= 150000) {
				//		Main.Money -= 150000;


				//	} else {
				//		NotEnoughMoneyC.SetActive (true);
				//	}
				//	break;
		}
	}
	

	void Update () {

		if (Main.BuyT1 > 0){
			Trass1Buy.SetActive(false);
		}
		else{
			Trass1Buy.SetActive(true);
		}
		if (Main.BuyT2 > 0){
			Trass2Buy.SetActive(false);
		}
		else{
			Trass2Buy.SetActive(true);
		}
		if (Main.BuyT3 > 0)
		{
			Trass3Buy.SetActive(false);
		}
		else
		{
			Trass3Buy.SetActive(true);
		}
		if (Main.BuyT4 > 0)
		{
			Trass4Buy.SetActive(false);
		}
		else
		{
			Trass4Buy.SetActive(true);
		}
		if (Main.BuyT5 > 0)
		{
			Trass5Buy.SetActive(false);
		}
		else
		{
			Trass5Buy.SetActive(true);
		}
	}
}
