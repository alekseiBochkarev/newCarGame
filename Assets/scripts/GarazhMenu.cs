using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GarazhMenu : MonoBehaviour {

	GameObject prefcarclon;
	public Vector3 startpos = new Vector3 (0f, 0f, 0f);

	public GameObject btnOpenPnlPricep;
	public Animator animPnlPricep;


    public float kilometers;
	public float fuel;
	public float motorResCurr;
	public float kolodkiResCurr;

	public float acceleration;
	public float brakeForce;
	public float damage;

	public float maxfuel;
	public float motorResMax;
	public float kolodkiResMax;

	public float maxacceleration;
	public float maxbrakeForce;
	public float maxdamage;

	public GameObject SellButton;
	public GameObject CustomButton;
	public GameObject btn_STO_KAS;
	public GameObject ActivButton;
	public AudioSource[] carSound;

	public GameObject STO_KAS;


	[Header("Гараж кнопки машин и прицепов")]
	public GameObject Gcar1;
	public GameObject Gcar2;
	public GameObject Gcar3;
	public GameObject Gcar4;
	public GameObject Gcar5;
	public GameObject Gcar6;
	public GameObject Gcar7;
	public GameObject Gcar23;
	public GameObject Gcar28;
	public GameObject Gcar33;
	public GameObject Gcar39;
	public GameObject Gcar43; //avtobus1
	public GameObject Gcar44; //автобус2
	public GameObject Gcar45; //автобус3
	public GameObject Gcar46; //автобус4
	public GameObject Gcar47; //автобус5
	public GameObject Gcar48; //автобус6
	public GameObject Gcar49; //автобус7
    public GameObject Gcar50; //combi + прицеп 1
    public GameObject Gcar51; //combi + прицеп 2
    public GameObject Gcar52; //combi + прицеп 3
    public GameObject Gcar53; //combi + прицеп 13
    public GameObject Gcar54; //picup + прицеп 13
    public GameObject Gcar55; //ven + прицеп 13
    public GameObject Gcar56; //furgon + прицеп 13
	public GameObject Gcar57; //KAS AMOF15
	[Header("Гараж кнопки машин и прицепов")]
	public GameObject Gcar8;
	public GameObject Gcar9;
	public GameObject Gcar10;
	public GameObject Gcar11;
	public GameObject Gcar12;
	public GameObject Gcar13;
	public GameObject Gcar14;
	public GameObject Gcar15;
	public GameObject Gcar16;
	public GameObject Gcar17;
	public GameObject Gcar18;
	public GameObject Gcar19;
	public GameObject Gcar20;
	public GameObject Gcar21;
	public GameObject Gcar22;
	public GameObject Gcar24;
	public GameObject Gcar25;
	public GameObject Gcar26;
	public GameObject Gcar27;
	public GameObject Gcar29;
	public GameObject Gcar30;
	public GameObject Gcar31;
	public GameObject Gcar32;
	public GameObject Gcar34;
	public GameObject Gcar35;
	public GameObject Gcar36;
	public GameObject Gcar37;
	public GameObject Gcar38;
	public GameObject Gcar40;
	public GameObject Gcar41;
	public GameObject Gcar42;



	[Header("Izobrazhenia mashin v garazhe")]
	public GameObject Icar1;
	public GameObject Icar2;
	public GameObject Icar3;
	public GameObject Icar4;
	public GameObject Icar5;
	public GameObject Icar6;
	public GameObject Icar7;
	public GameObject Icar8;
	public GameObject Icar9;
	public GameObject Icar10;
	public GameObject Icar11;
	public GameObject Icar12;
	public GameObject Icar13;
	public GameObject Icar14;
	public GameObject Icar15;
	public GameObject Icar16;
	public GameObject Icar17;
	public GameObject Icar18;
	public GameObject Icar19;
	public GameObject Icar20;
	public GameObject Icar21;
	public GameObject Icar22;
	public GameObject Icar23;
	public GameObject Icar24;
	public GameObject Icar25;
	public GameObject Icar26;
	public GameObject Icar27;
	public GameObject Icar28;
	public GameObject Icar29;
	public GameObject Icar30;
	public GameObject Icar31;
	public GameObject Icar32;
	public GameObject Icar33;
	public GameObject Icar34;
	public GameObject Icar35;
	public GameObject Icar36;
	public GameObject Icar37;
	public GameObject Icar38;
	public GameObject Icar39;
	public GameObject Icar40;
	public GameObject Icar41;
	public GameObject Icar42;
	public GameObject Icar43;//автобус1
	public GameObject Icar44;//автобус2
	public GameObject Icar45;//автобус3
	public GameObject Icar46;//автобус4
	public GameObject Icar47;//автобус5
	public GameObject Icar48;//автобус6
	public GameObject Icar49;//автобус7
    public GameObject Icar50;//combi + прицеп 1
    public GameObject Icar51; //combi + прицеп 2
    public GameObject Icar52; //combi + прицеп 3
    public GameObject Icar53; //combi + прицеп 4
    public GameObject Icar54; //picup + прицеп 13
    public GameObject Icar55; //ven + прицеп 13
    public GameObject Icar56; //furgon + прицеп 13
	public GameObject Icar57; //KAS AMO15
	//prodaga mashini


	public void ClosePnlPricep()
	{
        animPnlPricep.SetTrigger("ClosePnlPricep");
        btnOpenPnlPricep.SetActive(true);
    }

    public void OpenPnlPricep()
    {
        animPnlPricep.SetTrigger("OpenPnlPricep");
        btnOpenPnlPricep.SetActive(false);
    }

    public void SellCar () {
		kilometers = 0;
		fuel = maxfuel;
		motorResCurr = motorResMax;
		kolodkiResCurr = kolodkiResMax;
		acceleration = maxacceleration;
		brakeForce = maxbrakeForce;
		damage = maxdamage;
		switch (Main.CarNumber) {
		case 1:
			Main.ActiveCar1 = "false";
			Main.Money += (int)(Main.PriceCar1);
			break;
		case 2:
			Main.ActiveCar2 = "false";
			Main.Money += (int)(Main.PriceCar2/2);
			break;
		case 3:
			Main.ActiveCar3 = "false";
            Main.Money += (int)(Main.PriceCar3/2);
            break;
		case 4:
			Main.ActiveCar4 = "false";
			Main.Money += (int)(Main.PriceCar4/2);
			break;
		case 5:
			Main.ActiveCar5 = "false";
			Main.Money += (int)(Main.PriceCar5/2);
			break;
		case 6:
			Main.ActiveCar6 = "false";
			Main.Money += (int)(Main.PriceCar6/2);
			break;
		case 7:
			Main.ActiveCar7 = "false";
			Main.Money += (int)(Main.PriceCar7/2);
			break;
		case 8:
			Main.ActiveCar8 = "false";
			Main.Money += (int)(Main.PriceCar8/2);
			break;
		case 9:
			Main.ActiveCar9 = "false";
			Main.Money += (int)(Main.PriceCar9/2);
			break;
		case 10:
			Main.ActiveCar10 = "false";
			Main.Money += (int)(Main.PriceCar10/2);
			break;
		case 11:
			Main.ActiveCar8 = "false";
			Main.Money += (int)(Main.PriceCar8/2);
			break;
		case 12:
			Main.ActiveCar9 = "false";
			Main.Money += (int)(Main.PriceCar9/2);
			break;
		case 13:
			Main.ActiveCar10 = "false";
			Main.Money += (int)(Main.PriceCar10/2);
			break;
		case 14:
			Main.ActiveCar8 = "false";
			Main.Money += (int)(Main.PriceCar8/2);
			break;
		case 15:
			Main.ActiveCar9 = "false";
			Main.Money += (int)(Main.PriceCar9/2);
			break;
		case 16:
			Main.ActiveCar10 = "false";
			Main.Money += (int)(Main.PriceCar10/2);
			break;
		case 17:
			Main.ActiveCar11 = "false";
			Main.Money += (int)(Main.PriceCar11/2);
			break;
		case 18:
			Main.ActiveCar12 = "false";
			Main.Money += (int)(Main.PriceCar12/2);
			break;
		case 19:
			Main.ActiveCar11 = "false";
			Main.Money += (int)(Main.PriceCar11/2);
			break;
		case 20:
			Main.ActiveCar12 = "false";
			Main.Money += (int)(Main.PriceCar12/2);
			break;
		case 21:
			Main.ActiveCar13 = "false";
			Main.Money += (int)(Main.PriceCar13/2);
			break;
		case 22:
			Main.ActivePr7 = "false";
			Main.Money += (int)(Main.PricePr7 / 2);
			break;
		case 23:
			Main.ActiveCarVIS500 = "false";
			Main.Money += (int)(Main.PriceCarVIS500 / 2);
			break;
		case 24:
			Main.ActiveCar11 = "false";
			Main.Money += (int)(Main.PriceCar11 / 2);
			break;
		case 25:
			Main.ActiveCar12 = "false";
			Main.Money += (int)(Main.PriceCar12 / 2);
			break;
		case 26:
			Main.ActivePr11 = "false";
			Main.Money += (int)(Main.PricePr11 / 2);
			break;
		case 27:
			Main.ActivePr12 = "false";
			Main.Money += (int)(Main.PricePr12 / 2);
			break;
		case 28:
			Main.ActiveCarVIS516 = "false";
			Main.Money += (int)(Main.PriceCarVIS516/ 2);
			break;
		case 29:
			Main.ActiveCar11 = "false";
			Main.Money += (int)(Main.PriceCar11 / 2);
			break;
		case 30:
			Main.ActiveCar12 = "false";
			Main.Money += (int)(Main.PriceCar12 / 2);
			break;
		case 31:
			Main.ActivePr11 = "false";
			Main.Money += (int)(Main.PricePr11 / 2);
			break;
		case 32:
			Main.ActivePr12 = "false";
			Main.Money += (int)(Main.PricePr12 / 2);
			break;
		case 33:
			Main.ActiveCarVIS504 = "false";
			Main.Money += (int)(Main.PriceCarVIS504/ 2);
			break;
		case 34:
			Main.ActiveCar13 = "false";
			Main.Money += (int)(Main.PriceCar13/ 2);
			break;
		case 35:
			Main.ActivePr7 = "false";
			Main.Money += (int)(Main.PricePr7 / 2);
			break;
		case 36:
			Main.ActivePr8 = "false";
			Main.Money += (int)(Main.PricePr8 / 2);
			break;
		case 37:
			Main.ActivePr9 = "false";
			Main.Money += (int)(Main.PricePr9 / 2);
			break;
		case 38:
			Main.ActivePr10 = "false";
			Main.Money += (int)(Main.PricePr10 / 2);
			break;
		case 39:
			Main.ActiveCarVIS515 = "false";
			Main.Money += (int)(Main.PriceCarVIS515/ 2);
			break;
		case 40:
			Main.ActivePr8 = "false";
			Main.Money += (int)(Main.PricePr8 / 2);
			break;
		case 41:
			Main.ActivePr9 = "false";
			Main.Money += (int)(Main.PricePr9 / 2);
			break;
		case 42:
			Main.ActivePr10 = "false";
			Main.Money += (int)(Main.PricePr10 / 2);
			break;
		case 43:
			Main.ActiveCarclimber452 = "false";
			Main.Money += (int)(Main.PriceCarclimber452/2);
			break;
		case 44:
			Main.ActiveCarHarker322 = "false";
			Main.Money += (int)(Main.PriceCarHarker322/2);
			break;
		case 45:
			Main.ActiveCarzac3201 = "false";
			Main.Money += (int)(Main.PriceCarzac3201/2);
			break;
		case 46:
			Main.ActiveCarKzac685 = "false";
			Main.Money += (int)(Main.PriceCarKzac685/2);
			break;
		case 47:
			Main.ActiveCarzac3205 = "false";
			Main.Money += (int)(Main.PriceCarzac3205/2);
			break;
		case 48:
			Main.ActiveCarliaz = "false";
			Main.Money += (int)(Main.PriceCarliaz/2);
			break;
		case 49:
			Main.ActiveCarikarus = "false";
			Main.Money += (int)(Main.PriceCarikarus/2);
			break;
        case 50:
            Main.ActiveCar8 = "false";
            Main.Money += (int)(Main.PriceCar8/2);
            break;
        case 51:
            Main.ActiveCar9 = "false";
            Main.Money += (int)(Main.PriceCar9/2);
            break;
        case 52:
            Main.ActiveCar10 = "false";
            Main.Money += (int)(Main.PriceCar10/2);
            break;
        case 53:
            Main.ActivePr13 = "false";
            Main.Money += (int)(Main.PricePr13/2);
            break;
        case 54:
                Main.ActivePr13 = "false";
                Main.Money += (int)(Main.PricePr13 / 2);
                break;
        case 55:
                Main.ActivePr13 = "false";
                Main.Money += (int)(Main.PricePr13 / 2);
                break;
        case 56:
                Main.ActivePr13 = "false";
                Main.Money += (int)(Main.PricePr13 / 2);
                break;
        }
		DeactiveButtons ();
		Main.CarNumber = 0;
		DestroyCarClose ();
	}

	//vibor mashini
	public void ChangeCar (int i) {
		Main.CarNumber = i;
		switch (i) {
		case 1:
			ShowImageCar (i);
			Main.CarNumber = i;
			DeactiveButtons ();
			SellButton.SetActive (true);
			CustomButton.SetActive(true);
			ActivButton.SetActive(true);
			if (Main.ActiveCar8.Equals ("true")) {
				Gcar8.SetActive (true);
			}
			if (Main.ActiveCar9.Equals ("true")) {
				Gcar9.SetActive (true);
			}
			//if (Main.ActiveCar10.Equals ("true")) {
			//	Gcar10.SetActive (true);
			//}
   //         if (Main.ActivePr13.Equals("true")) {
   //         Gcar54.SetActive(true);
   //         }
        break;
		case 2:
			ShowImageCar (i);
			Main.CarNumber = i;
			DeactiveButtons ();
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			if (Main.ActiveCar8.Equals("true")) {
				Gcar11.SetActive (true);
			}
			if (Main.ActiveCar9.Equals("true")) {
				Gcar12.SetActive (true);
			}
			//if (Main.ActiveCar10.Equals("true")) {
			//	Gcar13.SetActive (true);
			//}
   //         if (Main.ActivePr13.Equals("true")) {
   //             Gcar55.SetActive(true);
   //         }
        break;
		case 3:
            ShowImageCar(i);			
			Main.CarNumber = i;
            DeactiveButtons ();
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
            if (Main.ActiveCar8.Equals("true")) {
                    Gcar50.SetActive(true);
            }
            if (Main.ActiveCar9.Equals("true")) {
                    Gcar51.SetActive(true);
            }
            if (Main.ActiveCar10.Equals("true")) {
                    Gcar52.SetActive(true);
            }
            if (Main.ActivePr13.Equals("true")) {
                    Gcar53.SetActive(true);
            }
            break;
		case 4:
			ShowImageCar (i);
			Main.CarNumber = i;
			DeactiveButtons ();
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			//if (Main.ActiveCar8.Equals("true")) {
			//	Gcar14.SetActive (true);
			//}
			//if (Main.ActiveCar9.Equals("true")) {
			//	Gcar15.SetActive (true);
			//}
			if (Main.ActiveCar10.Equals("true")) {
				Gcar16.SetActive (true);
			}
            if (Main.ActivePr13.Equals("true")) {
                Gcar56.SetActive(true);
            }
            break;
		case 5:
			DeactiveButtons ();
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			if (Main.ActiveCar11.Equals("true")) {
				Gcar17.SetActive (true);
			}
			if (Main.ActiveCar12.Equals("true")) {
				Gcar18.SetActive (true);
			}
			break;
		case 6:
			DeactiveButtons ();
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			if (Main.ActiveCar11.Equals("true")) {
				Gcar19.SetActive (true);
			}
			if (Main.ActiveCar12.Equals("true")) {
				Gcar20.SetActive (true);
			}
			break;
		case 7:
			DeactiveButtons ();
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			if (Main.ActiveCar13.Equals ("true")) {
				Gcar21.SetActive (true);
			}
			if (Main.ActivePr7.Equals ("true")) {
				Gcar22.SetActive (true);
			}
			break;
		case 23: //первый маз
			DeactiveButtons ();
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			if (Main.ActiveCar11.Equals ("true")) {
				Gcar24.SetActive (true);
			}
			if (Main.ActiveCar12.Equals ("true")) {
				Gcar25.SetActive (true);
			}
			if (Main.ActivePr11.Equals ("true")) {
				Gcar26.SetActive (true);
			}
			if (Main.ActivePr12.Equals ("true")) {
				Gcar27.SetActive (true);
			}
			break;
		case 28: //второй маз
			DeactiveButtons ();
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			if (Main.ActiveCar11.Equals ("true")) {
				Gcar29.SetActive (true);
			}
			if (Main.ActiveCar12.Equals ("true")) {
				Gcar30.SetActive (true);
			}
			if (Main.ActivePr11.Equals ("true")) {
				Gcar31.SetActive (true);
			}
			if (Main.ActivePr12.Equals ("true")) {
				Gcar32.SetActive (true);
			}
			break;
		case 33: //третий МАЗ
			DeactiveButtons ();
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			//if (Main.ActiveCar13.Equals ("true")) {
			//	Gcar34.SetActive (true);
			//}
			if (Main.ActivePr7.Equals ("true")) {
				Gcar35.SetActive (true);
			}
			if (Main.ActivePr8.Equals ("true")) {
				Gcar36.SetActive (true);
			}
			if (Main.ActivePr9.Equals ("true")) {
				Gcar37.SetActive (true);
			}
			//if (Main.ActivePr10.Equals ("true")) {
			//	Gcar38.SetActive (true);
			//}
			break;
		case 39: //четвертый маз
			DeactiveButtons ();
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			if (Main.ActivePr8.Equals ("true")) {
				Gcar40.SetActive (true);
			}
			if (Main.ActivePr9.Equals ("true")) {
				Gcar41.SetActive (true);
			}
			if (Main.ActivePr10.Equals ("true")) {
				Gcar42.SetActive (true);
			}
			break;
		case 8:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 9:
			ShowImageCar (i);
			Main.CarNumber = i;
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 10:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 11:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 12:
			ShowImageCar (i);
			Main.CarNumber = i;
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 13:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 14:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 15:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 16:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 17:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 18:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 19:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 20:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 21:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 22:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 24:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 25:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 26:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 27:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 29:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 30:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 31:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 32:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 34:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 35:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 36:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 37:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 38:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 40:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 41:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 42:
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 43:
			DeactiveButtons ();
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 44:
			DeactiveButtons ();
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 45:
			DeactiveButtons ();
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 46:
			DeactiveButtons ();
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 47:
			DeactiveButtons ();
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 48:
			DeactiveButtons ();
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
		case 49:
			DeactiveButtons ();
			ShowImageCar (i);
			Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive (true);
			break;
        case 50:
                ShowImageCar(i);
                Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive(true);
                break;
        case 51:
                ShowImageCar(i);
                Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive(true);
                break;
        case 52:
                ShowImageCar(i);
                Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive(true);
                break;
        case 53:
                ShowImageCar(i);
                Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive(true);
                break;
        case 54:
                ShowImageCar(i);
                Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive(true);
                break;
        case 55:
                ShowImageCar(i);
                Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive(true);
                break;
        case 56:
                ShowImageCar(i);
                Main.CarNumber = i;
				ActivButton.SetActive(true);
				CustomButton.SetActive(true);
				SellButton.SetActive(true);
                break;
	    case 57:
				ShowImageCar(i);
				Main.CarNumber = i;
				ActivButton.SetActive(true);
				btn_STO_KAS.SetActive(true);
				SellButton.SetActive(true);
				break;
		}
	}

	public void OpenStoKAS()
	{
		STO_KAS.SetActive(true);
	}
	//скрывает все кнопки прицепов
	public void DeactiveButtons () {
		Gcar8.SetActive (false);
		Gcar9.SetActive (false);
		Gcar10.SetActive (false);
		Gcar11.SetActive (false);
		Gcar12.SetActive (false);
		Gcar13.SetActive (false);
		Gcar14.SetActive (false);
		Gcar15.SetActive (false);
		Gcar16.SetActive (false);
		Gcar17.SetActive (false);
		Gcar18.SetActive (false);
		Gcar19.SetActive (false);
		Gcar20.SetActive (false);
		Gcar21.SetActive (false);
		Gcar22.SetActive (false);
		Gcar24.SetActive (false);
		Gcar25.SetActive (false);
		Gcar26.SetActive (false);
		Gcar27.SetActive (false);
		Gcar29.SetActive (false);
		Gcar30.SetActive (false);
		Gcar31.SetActive (false);
		Gcar32.SetActive (false);
		Gcar34.SetActive (false);
		Gcar35.SetActive (false);
		Gcar36.SetActive (false);
		Gcar37.SetActive (false);
		Gcar38.SetActive (false);
		Gcar40.SetActive (false);
		Gcar41.SetActive (false);
		Gcar42.SetActive (false);
        Gcar50.SetActive (false);
        Gcar51.SetActive (false);
        Gcar52.SetActive (false);
        Gcar53.SetActive (false);
        Gcar54.SetActive(false);
        Gcar55.SetActive(false);
        Gcar56.SetActive(false);
    }

	public void ShowImageCar (int i) {		
		switch (i) {			
		case 1:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar1, new Vector3(-5.6f,0.6f,0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();				
				break;
		case 2:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar2, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 3:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar3, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 4:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar4, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 5:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar5, new Vector3(0f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 6:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar6, new Vector3(-1.4f, 1f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 7:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar7, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 8:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar8, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 9:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar9, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 10:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar10, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 11:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar11, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 12:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar12, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 13:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar13, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 14:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar14, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 15:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar15, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 16:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar16, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 17:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar17, new Vector3(0f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 18:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar18, new Vector3(0f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 19:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar19, new Vector3(-1.4f, 1f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 20:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar20, new Vector3(-1.4f, 1f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 21:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar21, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 22:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar22, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 23:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar23, new Vector3(2f, 1.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 24:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar24, new Vector3(2f, 1.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 25:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar25, new Vector3(2f, 1.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 26:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar26, new Vector3(2f, 1.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 27:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar27, new Vector3(2f, 1.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 28:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar28, new Vector3(3.3f, 2f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 29:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar29, new Vector3(3.3f, 2f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 30:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar30, new Vector3(3.3f, 2f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 31:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar31, new Vector3(3.3f, 2f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 32:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar32, new Vector3(3.3f, 2f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 33:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar33, new Vector3(4f, 2f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 34:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar34, new Vector3(4f, 2f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 35:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar35, new Vector3(4f, 2f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 36:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar36, new Vector3(4f, 2f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 37:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar37, new Vector3(4f, 2f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 38:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar38, new Vector3(4f, 2f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 39:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar39, new Vector3(4f, 1.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 40:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar40, new Vector3(4f, 1.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 41:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar41, new Vector3(4f, 1.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 42:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar42, new Vector3(4f, 1.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 43:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar43, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 44:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar44, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 45:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar45, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 46:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar46, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 47:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar47, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 48:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar48, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		case 49:
			Destroy (prefcarclon);
			prefcarclon = Instantiate (Icar49, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
        case 50:
            Destroy(prefcarclon);
            prefcarclon = Instantiate(Icar50, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
        case 51:
            Destroy(prefcarclon);
            prefcarclon = Instantiate(Icar51, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
        case 52:
            Destroy(prefcarclon);
            prefcarclon = Instantiate(Icar52, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
        case 53:
            Destroy(prefcarclon);
            prefcarclon = Instantiate(Icar53, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
            case 54:
                Destroy(prefcarclon);
                prefcarclon = Instantiate(Icar54, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
            case 55:
                Destroy(prefcarclon);
                prefcarclon = Instantiate(Icar55, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
            case 56:
                Destroy(prefcarclon);
                prefcarclon = Instantiate(Icar56, new Vector3(-5.6f, 0.6f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
			case 57:
				Destroy(prefcarclon);
				prefcarclon = Instantiate(Icar57, new Vector3(-5.6f, 0.8f, 0f), Quaternion.identity) as GameObject;
				carSound = prefcarclon.GetComponents<AudioSource>();
				carSound[0].Pause();
				carSound[1].Pause();
				break;
		}
	}

	public void DestroyCarClose () {
		Main.CargoCondition = 1;
		Destroy (prefcarclon);
	}

	void Start () {		
	}
	

	void Update () {		
		if (Main.ActiveCar1.Equals ("true")) {
			Gcar1.SetActive (true);
		} else {
			Gcar1.SetActive (false);
		}
		if (Main.ActiveCar2.Equals ("true")) {
			Gcar2.SetActive (true);
		} else {
			Gcar2.SetActive (false);
		}
		if (Main.ActiveCar3.Equals ("true")) {
			Gcar3.SetActive (true);
		} else {
			Gcar3.SetActive (false);
		}
		if (Main.ActiveCar4.Equals ("true")) {
			Gcar4.SetActive (true);
		} else {
			Gcar4.SetActive (false);
		}
		if (Main.ActiveCar5.Equals ("true")) {
			Gcar5.SetActive (true);
		} else {
			Gcar5.SetActive (false);
		}
		if (Main.ActiveCar6.Equals ("true")) {
			Gcar6.SetActive (true);
		} else {
			Gcar6.SetActive (false);
		}
		if (Main.ActiveCar7.Equals ("true")) {
			Gcar7.SetActive (true);
		} else {
			Gcar7.SetActive (false);
		}
		if (Main.ActiveCarVIS500.Equals ("true")) {
			Gcar23.SetActive (true);
		} else {
			Gcar23.SetActive (false);
		}
		if (Main.ActiveCarVIS516.Equals ("true")) {
			Gcar28.SetActive (true);
		} else {
			Gcar28.SetActive (false);
		}
		if (Main.ActiveCarVIS504.Equals ("true")) {
			Gcar33.SetActive (true);
		} else {
			Gcar33.SetActive (false);
		}
		if (Main.ActiveCarVIS515.Equals ("true")) {
			Gcar39.SetActive (true);
		} else {
			Gcar39.SetActive (false);
		}
		if (Main.ActiveCarclimber452.Equals ("true")) {
			Gcar43.SetActive (true);
		} else {
			Gcar43.SetActive (false);
		}
		if (Main.ActiveCarHarker322.Equals ("true")) {
			Gcar44.SetActive (true);
		} else {
			Gcar44.SetActive (false);
		}
		if (Main.ActiveCarzac3201.Equals ("true")) {
			Gcar45.SetActive (true);
		} else {
			Gcar45.SetActive (false);
		}
		if (Main.ActiveCarKzac685.Equals ("true")) {
			Gcar46.SetActive (true);
		} else {
			Gcar46.SetActive (false);
		}
		if (Main.ActiveCarzac3205.Equals ("true")) {
			Gcar47.SetActive (true);
		} else {
			Gcar47.SetActive (false);
		}
		if (Main.ActiveCarliaz.Equals ("true")) {
			Gcar48.SetActive (true);
		} else {
			Gcar48.SetActive (false);
		}
		if (Main.ActiveCarikarus.Equals ("true")) {
			Gcar49.SetActive (true);
		} else {
			Gcar49.SetActive (false);
		}
		if (Main.ActiveCarAMOF15.Equals("true"))
		{
			Gcar57.SetActive(true);
		}
		else
		{
			Gcar57.SetActive(false);
		}
	}
}


