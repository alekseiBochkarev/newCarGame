using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Bank : MonoBehaviour
{
    public GameObject panelBank;
    public GameObject panelNoMoney;
    public GameObject btnBorrow;

    public Text textDolg;
    

    void Start()
    {
        
    }

    public void closeBank()
    {
        panelBank.SetActive(false);
    }

    public void borrow()
    {
        while (Main.Money < 10000)
        {
            Main.Money += 1;
            Main.CoinsDolg += 1;
        }
    }
    public void returndebt()
    {
        if (Main.CoinsDolg > 0)
        {
            if (Main.Money >= Main.CoinsDolg) 
            { 
                Main.Money -= Main.CoinsDolg;
                Main.CoinsDolg -= Main.CoinsDolg;
                btnBorrow.SetActive(true);
            }
            if (Main.Money < Main.CoinsDolg)
            {
                panelNoMoney.SetActive(true);
            }
           
        }
    }

    public void CloseNoMoney()
    {
        panelNoMoney.SetActive(false);
    }
    void Update()
    {
        if(Main.Language == 1)
        {
            textDolg.text = ("ДОЛГ СОСТАВЛЯЕТ\n" + Main.CoinsDolg + " R");
        }
        else
        {
            textDolg.text = ("INDEBTEDNESS\n" + Main.CoinsDolg + " R");
        }
    }
}
