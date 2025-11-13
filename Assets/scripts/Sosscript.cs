using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sosscript : MonoBehaviour {

	public GameObject Sospanel;
	public GameObject AZS;
	public GameObject Sto;
	public GameObject panelVGarage;
	public GameObject panelNoMoney;

	public void CloseNoMoney() { panelNoMoney.SetActive(false); }


	public void OpenSospanel () {
		Sospanel.SetActive (true);
	}

	public void OpenAZS () {
		if(Main.Money >= 1000) {
			AZS.SetActive(true);
			Main.Money -= 1000;
			Sospanel.SetActive(false);
		}
		else 
		{ 
			panelNoMoney.SetActive(true);
		}
		
	}

	public void OpenSTO () {
		if (Main.Money >= 1000)
		{
			Sto.SetActive(true);
			Main.Money -= 1000;
			Sospanel.SetActive(false);
		}
		else
		{
			panelNoMoney.SetActive(true);
		}
	}
	public void OpenVGarage() {
		
		panelVGarage.SetActive(true);
		Sospanel.SetActive(false);
		
	}

	public void CloseSospanel () {
		Sospanel.SetActive (false);
	}

	public void CloseSTO () {
		Sto.SetActive (false);
	}

	public void CloseAZS () {
		AZS.SetActive (false);
	}
	public void CloseVGarage() {
		panelVGarage.SetActive(false);
	}

}
