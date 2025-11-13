using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Avtostop : MonoBehaviour
{

	public GameObject panelAvtostop;
	public GameObject Avtostopchik;
	public GameObject AvtostopchikFuck;
	public float speed;
	public int i;
	public int cost;
	public int Plata;
	public Text textPlata;


	void Start()
	{
		i = 0;
	}

	void OnTriggerStay2D(Collider2D other)
	{
		if (other.CompareTag("player"))
		{
			if (i < 1)
			{
				if (speed <= 1)
				{
					panelAvtostop.SetActive(true);
					Plata = Random.Range(0,1000);
					i++;
					if (Plata <= 200)
					{
						textPlata.text = ("БЕСПЛАТНО");
					}
					else
					{
						textPlata.text = ("ЗА " + Plata + " R?");
					}
				}
			}
		}
		if (other.CompareTag("player2"))
		{
			if (i < 1)
			{
				if (speed <= 1)
				{
					panelAvtostop.SetActive(true);
					textPlata.text = ("КУДА Я СЯДУ?\nНА ГОЛОВУ ТЕБЕ?\nЕЗЖАЙ ОТСЮДА!");
				}
			}
		}
	}

	public void NoAvtostop()
	{
		AvtostopchikFuck.SetActive(true);
		Avtostopchik.SetActive(false);
		panelAvtostop.SetActive(false);
	}

	
	public void OkAvtostop()
	{
		if (Plata <=200)
		{
			Avtostopchik.SetActive(false);
			panelAvtostop.SetActive(false);
		}
		else
		{
			Main.Money += Plata;
			Avtostopchik.SetActive(false);
			panelAvtostop.SetActive(false);
		}
	}

	
	void Update()
	{
		cost = (int)Main.Cost;
		speed = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Movecar>().speed;
	}
}