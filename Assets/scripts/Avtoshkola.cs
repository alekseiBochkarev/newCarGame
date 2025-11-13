using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Avtoshkola : MonoBehaviour {


	//na imagi open veshat odin i tot ge sprite
	/*public GameObject ActgBuy;*/
	public GameObject Actgopen;
	public GameObject BctgBuy;
	public GameObject Bctgopen;
	public GameObject CctgBuy;
	public GameObject Cctgopen;
	public GameObject DctgBuy;
	public GameObject Dctgopen;
	public GameObject BectgBuy;
	public GameObject Bectgopen;
	public GameObject CectgBuy;
	public GameObject Cectgopen;
	[Header("картинки перечеркиваний")]
	public GameObject Ca;
	public GameObject Cb;
	public GameObject Cc;
	public GameObject Cd;
	public GameObject Cbe;
	public GameObject Cce;



	public GameObject NotEnoughMoneyC;

	void Start () {
		
	}



	public void Close () {
		NotEnoughMoneyC.SetActive (false);
	}

	public void BuyCategory (int i) {
		switch (i) {
		case 0:
			if (Main.Money >= 1000) {
				Main.Money -= 1000;
				Main.Actg++;
			} else {
				NotEnoughMoneyC.SetActive (true);
			}
			break;
		case 1:
			if (Main.Money >= 1000) {
				Main.Money -= 1000;
				Main.Bctg++;
			} else {
				NotEnoughMoneyC.SetActive (true);
			}
			break;
		case 2:
			if (Main.Money >= 30000) {
				Main.Money -= 30000;
				Main.Cctg++;
			} else {
				NotEnoughMoneyC.SetActive (true);
			}
			break;
		case 3: 
			if (Main.Money >= 15000) {
				Main.Money -= 15000;
				Main.Dctg++;
			} else {
				NotEnoughMoneyC.SetActive (true);
			}
			break;
		case 4:
			if (Main.Money >= 1000) {
				Main.Money -= 1000;
				Main.Bectg++;
			} else {
				NotEnoughMoneyC.SetActive (true);
			}
			break;
		case 5: 
			if (Main.Money >= 50000) {
				Main.Money -= 50000;
				Main.Cectg++;
			} else {
				NotEnoughMoneyC.SetActive (true);
			}
			break;
			}
	}
	

	void Update () {
		
		/*if (Main.Actg > 0) {
			Actgopen.SetActive (true);
			ActgBuy.SetActive (false);
			Ca.SetActive (false);
		} else {
			Actgopen.SetActive (false);
			ActgBuy.SetActive (true);
			Ca.SetActive (true);
		}*/
		if (Main.Bctg > 0) {
			Bctgopen.SetActive (true);
			BctgBuy.SetActive (false);
			Cb.SetActive (false);
		} else {
			Bctgopen.SetActive (false);
			BctgBuy.SetActive (true);
			Cb.SetActive (true);
		}
		if (Main.Cctg > 0) {
			Cctgopen.SetActive (true);
			CctgBuy.SetActive (false);
			Cc.SetActive (false);
		} else {
			Cctgopen.SetActive (false);
			CctgBuy.SetActive (true);
			Cc.SetActive (true);
		}
		if (Main.Dctg > 0) {
			Dctgopen.SetActive (true);
			DctgBuy.SetActive (false);
			Cd.SetActive (false);
		} else {
			Dctgopen.SetActive (false);
			DctgBuy.SetActive (true);
			Cd.SetActive (true);
		}
		if (Main.Bectg > 0) {
			Bectgopen.SetActive (true);
			BectgBuy.SetActive (false);
			Cbe.SetActive (false);
		} else {
			Bectgopen.SetActive (false);
			BectgBuy.SetActive (true);
			Cbe.SetActive (true);
		}
		if (Main.Cectg > 0) {
			Cectgopen.SetActive (true);
			CectgBuy.SetActive (false);
			Cce.SetActive (false);
		} else {
			Cectgopen.SetActive (false);
			CectgBuy.SetActive (true);
			Cce.SetActive (true);
		}
	}
}
