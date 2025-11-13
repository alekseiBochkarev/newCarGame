using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FinishScript : MonoBehaviour
{
    public float cost;
    public int i;
    public GameObject PanelFinish;
    public Text FinishTextCost;
    public string nameCity;
    public string nameCitytext;


    void Start()
    {
        i = 0;
        nameCity = Main.NameCity;
    }

    void Update()
    {
        Main.NameCity = nameCity;
        cost = Main.Cost;
    }

   public void SmenaSceni()
   {
        Main.Money += (int)Main.Cost;
        GameMenedjer.levelName = 0;
        SceneManager.LoadScene("Loading");
   }

    public void SmenaSceniDosrochno()
    {
        if (i <= 0)
        {
            nameCity = Main.NameCity;
        }
        GameMenedjer.levelName = 0;
        SceneManager.LoadScene("Loading");
        if (Main.ContrGruz >= 1)
        {
            Main.ContrGruz--;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (i < 1)
        {
            if (other.CompareTag("player") || other.CompareTag("player2"))
            {
                GameObject.Find("Main Camera").GetComponent<Movecar>().Braker();
                if (Main.ContrGruz >= 1)
                {
                    Main.ContrGruz--;
                }
                if (gameObject.tag == "STOLICA")
                {
                    nameCity = "STOLICA";
                    nameCitytext = "Столицу";
                }
                if (gameObject.tag == ("BLIZKIY"))
                {
                    nameCity = "BLIZKIY";
                    nameCitytext = "Близкий";
                }
                if (gameObject.tag == ("OZERNIY"))
                {
                    nameCity = "OZERNIY";
                    nameCitytext = "Озёрный";
                }
                if (gameObject.tag == ("LESNOY"))
                {
                    nameCity = "LESNOY";
                    nameCitytext = "Лесное";
                }
                if (gameObject.tag == ("GORNIY"))
                {
                    nameCity = "GORNIY";
                    nameCitytext = "Горный";
                }
                if (gameObject.tag == ("DALYNIY"))
                {
                    nameCity = "DALYNIY";
                    nameCitytext = "Дальний";
                }
                if (gameObject.tag == ("SEVERNIY"))
                {
                    nameCity = "SEVERNIY";
                    nameCitytext = "Северный";
                }
                if (gameObject.tag == ("PUSTOSH"))
                {
                    nameCity = "PUSTOSH";
                    nameCitytext = "Пустошь";
                }
                if (gameObject.tag == ("BOLOTA"))
                {
                    nameCity = "BOLOTA";
                    nameCitytext = "Болота";
                }
                if (gameObject.tag == ("PRIBREGHNIY"))
                {
                    nameCity = "PRIBREGHNIY";
                    nameCitytext = "Прибрежный";
                }
                if (gameObject.tag == ("BRONTO"))
                {
                    nameCity = "BRONTO";
                    nameCitytext = "Бронто";
                }
                if (gameObject.tag == ("TAYGA"))
                {
                    nameCity = "TAYGA";
                    nameCitytext = "Тайгу";
                }
                PanelFinish.SetActive(true);
                if (Main.CoinsDolg > 0)
                {
                    if (Main.CoinsDolg < 14999) { 
                    Main.Money -= (int)(Main.Cost * 0.05f);
                    FinishTextCost.text = "Ты приехал в " + nameCitytext + "\nЗаработал: " + (int)Main.Cost + " R\nМИНУС 10% ПО КРЕДИТУ:\n" + (int)(Main.Cost * 0.1f) + " R";
                        i++;
                    }
                    else if (Main.CoinsDolg > 14999 && Main.CoinsDolg < 24999)
                    {
                        Main.Money -= (int)(Main.Cost * 0.1f);
                        FinishTextCost.text = "Ты приехал в " + nameCitytext + "\nЗаработал: " + (int)Main.Cost + " R\nМИНУС 20% ПО КРЕДИТУ:\n" + (int)(Main.Cost * 0.2f) + " R";
                        i++;
                    }
                    else
                    {
                        Main.Money -= (int)(Main.Cost * 0.15f);
                        FinishTextCost.text = "Ты приехал в " + nameCitytext + "\nЗаработал: " + (int)Main.Cost + " R\nМИНУС 30% ПО КРЕДИТУ:\n" + (int)(Main.Cost * 0.3f) + " R";
                        i++;
                    }
                }
                else if (Main.CoinsDolg <= 0) 
                { 
                    FinishTextCost.text = "Ты приехал в " + nameCitytext + "\nЗаработал: " + (int)Main.Cost + " R";
                    i++;
                }               
                
            }
        }
    }
}
