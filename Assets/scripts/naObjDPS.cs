using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class naObjDPS : MonoBehaviour
{

	public GameObject panelProverki;
	public GameObject panelShtraf;

	public GameObject btnOk;
	public GameObject btnOplata;
	public GameObject btnDogovor;

	public GameObject znakGo;

	public int cost;
	public float speed;
	public int i;
	public int pp;

	public Text textProverka;
	public Text textShtrafContra2;
	public Text textShtraf;
	public Text textShtrafContra;
	void Start()
    {
		i = 0;
		pp = 0;
	}

	void OnTriggerStay2D(Collider2D other)
	{
		if (other.CompareTag("player"))
		{
			if (i < 1)
			{
				if (speed <= 1)
				{
					if (Main.ContrGruz == 1)
					{
						panelProverki.SetActive(true);
						textShtrafContra2.text = ("У ВАС ЗАПРЕЩЕННЫЙ ГРУЗ:\nШТРАФ " + cost + " R");
						btnOplata.SetActive(true);
						btnDogovor.SetActive(true);
						znakGo.SetActive(true);
						i++;
						pp++;
					}
					else
					{
						panelProverki.SetActive(true);
						btnOk.SetActive(true);
						textProverka.text = ("ВСЁ ХОРОШО!\nПРОЕЗЖАЙТЕ!");
						znakGo.SetActive(true);
						i++;
						pp++;
					}



				}
			}
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.CompareTag("player"))
		{
			if (pp == 0 && i < 1)
			{
				if (Main.ContrGruz == 1)
				{
					Main.Money -= cost;
					Main.Money -= 3000;
					Main.ContrGruz--;
					textShtraf.text = ("ВЫ НЕ ПРОШЛИ ПРОВЕРКУ:\nШТРАФ 3.000 R");
					textShtrafContra.text = ("У ВАС ЗАПРЕЩЕННЫЙ ГРУЗ:\nШТРАФ " + cost + " R");
					panelShtraf.SetActive(true);
					znakGo.SetActive(true);
					i++;
				}
				else
				{
					Main.Money -= 3000;
					panelShtraf.SetActive(true);
					textShtraf.text = ("ВЫ НЕ ПРОШЛИ ПРОВЕРКУ:\nШТРАФ 3.000 R");
					znakGo.SetActive(true);
					i++;
				}


			}
		}
	}

	
	void Update()
    {
		cost = (int)Main.Cost;
		speed = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Movecar>().speed;
	}
}
