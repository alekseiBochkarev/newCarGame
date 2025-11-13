using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AvtoVokzal : MonoBehaviour {

	public string nameCity;
	private int carnumber;
	public int rasstoyanie;
	public float carrying;
	public float priceGruz;
	public float cost;

	private int way;

	[Header("панель для старта где указаны расстояние вес стоимость")]
	public GameObject PanelInfo;
	public Text costText;
	public Text carryingText;
	public Text rasstoyanieText;
	public GameObject GoButton;


	//zacritie paneli dubl
	public void CloseAllpanelAvtovokzal () {
		PanelInfo.SetActive (false);
	}


	//методы при нажатии на кнопку финиш (с городом)
	public void PlayBrino () {
		PanelInfo.SetActive (true);
		switch (nameCity) {
		case "brino":
			break;
		case "hazar":
			rasstoyanie = 100;
			way = 1;
			break;
		case "kobi":
			rasstoyanie = 200;
			way = 2;
			break;
		case "yugan":
			rasstoyanie = 320;
			way = 3;
			break;
		case "gornozavodsk":
			rasstoyanie = 580;
			way = 4;
			break;
        case "borovsk":
            rasstoyanie = 780;
            way = 5;
            break;
        }
		cost = rasstoyanie * priceGruz * carrying;
		costText.text = cost.ToString();
		rasstoyanieText.text = rasstoyanie.ToString();
		carryingText.text = carrying.ToString ();
	}

	/*public void PlayHazar () {
		PanelInfo.SetActive (true);
		switch (nameCity) {
		case "brino":
			rasstoyanie = 300;
			way = 2;
			break;
		case "hazar":

			break;
		case "kobi":
			rasstoyanie = 600;
			way = 15;
			break;
		case "yugan":
			rasstoyanie = 620;
			way = 19;
			break;
		case "gornozavodsk":
			rasstoyanie = 580;
			way = 6;
			break;
		}
		cost = rasstoyanie * priceGruz * carrying;
		costText.text = cost.ToString();
		rasstoyanieText.text = rasstoyanie.ToString();
		carryingText.text = carrying.ToString ();
	}

	public void PlayKobi () {
		PanelInfo.SetActive (true);
		switch (nameCity) {
		case "brino":
			rasstoyanie = 300;
			way = 3;
			break;
		case "hazar":
			rasstoyanie = 600;
			way = 11;
			break;
		case "kobi":

			break;
		case "yugan":
			rasstoyanie = 620;
			way = 20;
			break;
		case "gornozavodsk":
			rasstoyanie = 600;
			way = 7;
			break;
		}
		cost = rasstoyanie * priceGruz * carrying;
		costText.text = cost.ToString();
		rasstoyanieText.text = rasstoyanie.ToString();
		carryingText.text = carrying.ToString ();
	}

	public void PlayYugan () {
		PanelInfo.SetActive (true);
		switch (nameCity) {
		case "brino":
			rasstoyanie = 320;
			way = 4;
			break;
		case "hazar":
			rasstoyanie = 620;
			way = 12;
			break;
		case "kobi":
			rasstoyanie = 620;
			way = 16;
			break;
		case "yugan":

			break;
		case "gornozavodsk":
			rasstoyanie = 600;
			way = 8;
			break;
		case "borovsk":
			rasstoyanie = 260;
			way = 22;
			break;
		}
		cost = rasstoyanie * priceGruz * carrying;
		costText.text = cost.ToString();
		rasstoyanieText.text = rasstoyanie.ToString();
		carryingText.text = carrying.ToString ();
	}

	public void PlayGornozavodsk () {
		PanelInfo.SetActive (true);
		switch (nameCity) {
		case "brino":
			rasstoyanie = 280;
			way = 1;
			break;
		case "hazar":
			rasstoyanie = 580;
			way = 10;
			break;
		case "kobi":
			rasstoyanie = 580;
			way = 14;
			break;
		case "yugan":
			rasstoyanie = 600;
			way = 18;
			break;
		case "gornozavodsk":

			break;
		}
		cost = rasstoyanie * priceGruz * carrying;
		costText.text = cost.ToString();
		rasstoyanieText.text = rasstoyanie.ToString();
		carryingText.text = carrying.ToString ();
	}

	public void PlayBorovsk () {
		PanelInfo.SetActive (true);
		switch (nameCity) {
		case "yugan":
			rasstoyanie = 260;
			way = 21;
			break;
		}
		cost = rasstoyanie * priceGruz * carrying;
		costText.text = cost.ToString();
		rasstoyanieText.text = rasstoyanie.ToString();
		carryingText.text = carrying.ToString ();
	}*/


	public void GoToLevel () {
		PanelInfo.SetActive (false);
		GameMenedjer.levelName = way;
		SceneManager.LoadScene ("Loading");
		Main.Cost = cost;
	}


	void Start () {

	}


	void Update () {
		nameCity = Main.NameCity;
		carnumber = Main.CarNumber;
		switch (carnumber) {
		case 0:
			GoButton.SetActive (false);
			break;
		case 43:
			carrying = Main.Carryingclimber452;
			GoButton.SetActive (true);
			break;
		case 44:
			carrying = Main.CarryingHarker322;
			GoButton.SetActive (true);
			break;
		case 45:
			carrying = Main.Carryingzac3201;
			GoButton.SetActive (true);
			break;
		case 46:
			carrying = Main.CarryingKzac685;
			GoButton.SetActive (true);
			break;
		case 47:
			carrying = Main.Carryingzac3205;
			GoButton.SetActive (true);
			break;
		case 48:
			carrying = Main.Carryingliaz;
			GoButton.SetActive (true);
			break;
		case 49:
			carrying = Main.Carryingikarus;
			GoButton.SetActive (true);
			break;
		default:
			GoButton.SetActive (false);
			break;
		}

			priceGruz = 1f;

	}
}
