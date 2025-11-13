using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DPSscript : MonoBehaviour
{

	
	public GameObject panelProverki;
	public GameObject panelShtraf;
	public GameObject btnOk;
	public GameObject btnOplata;
	public GameObject btnDogovor;
	
	
	
	public int cost;
	public int contrGruz;
	public int nastroyDPS;
	public int ActiveDogovor;
	public int DogovorOk;

	public Text textProverka;
	public Text textShtrafContra2;

	void Start()
	{
		DogovorOk = 0;
	}

	public void ClosePanelShtraf()
	{
		panelShtraf.SetActive(false);
	}

	public void ClosePanelDPS()
	{
		if (Main.ContrGruz == 1 && ActiveDogovor == 1)
		{
			if(DogovorOk == 0) { 
			Main.Money -=(int)(cost*1.5f);
			Main.ContrGruz -= 1;
			panelProverki.SetActive(false);
			textProverka.text = ("");
			textShtrafContra2.text = ("");
			btnOk.SetActive(false);
			btnOplata.SetActive(false);
			btnDogovor.SetActive(false);

			}
			else if(DogovorOk == 1)
			{
				Main.Money -= cost / 2;
				Main.ContrGruz -= 1;
				panelProverki.SetActive(false);
				textProverka.text = ("");
				textShtrafContra2.text = ("");
				btnOk.SetActive(false);
				btnOplata.SetActive(false);
				btnDogovor.SetActive(false);
			}
			else {
				Main.Money -= cost / 2;
				Main.ContrGruz -= 1;
				panelProverki.SetActive(false);
				textProverka.text = ("");
				textShtrafContra2.text = ("");
				btnOk.SetActive(false);
				btnOplata.SetActive(false);
				btnDogovor.SetActive(false);
			}
		}
		else if (Main.ContrGruz == 1 && ActiveDogovor == 0)
		{
			Main.Money -= cost;
			Main.ContrGruz -= 1;
			panelProverki.SetActive(false);
			textProverka.text = ("");
			textShtrafContra2.text = ("");
			btnOk.SetActive(false);
			btnOplata.SetActive(false);
			btnDogovor.SetActive(false);
		}
		else {
			panelProverki.SetActive(false);
			textProverka.text = ("");
			textShtrafContra2.text = ("");
			btnOk.SetActive(false);
			btnOplata.SetActive(false);
			btnDogovor.SetActive(false);
		}
		
		
	}

	public void Dogovor()
	{
		nastroyDPS = Random.Range(0, 3);
		ActiveDogovor+=1;
		if (nastroyDPS == 0)
		{
			textShtrafContra2.text = ("ДОГОВОРИЛИСЬ:\nШТРАФ " + cost / 2 + " R");
			DogovorOk += 1;
			btnDogovor.SetActive(false);
		}
		else if (nastroyDPS == 1)
		{
			textShtrafContra2.text = ("ДОГОВОРИЛИСЬ:\nШТРАФ " + cost / 2 + " R");
			DogovorOk += 2;
			btnDogovor.SetActive(false);
		}
		else
		{
			textShtrafContra2.text = ("НЕ ДОГОВОРИЛИСЬ:\nШТРАФ " + cost * 1.5f + " R");
			btnDogovor.SetActive(false);
		}

	}
	void Update()
	{
		cost =(int)Main.Cost;
	}
}
