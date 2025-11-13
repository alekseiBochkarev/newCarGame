using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Kupicar : MonoBehaviour {

	private string carname;
	private int carnumber;
	private int money;
	private int price;
	private int XPprice;
	private int XPBank;
	public GameObject XP_panel;
	public Text XP_text;
	public GameObject Not_XP;
	public GameObject KASpanel;

	public GameObject pnlPrcepList;
	public GameObject pnlCharCar;
	public Text PrcepList;
	public Text CharCar;

	[Header("panel vibor categorii v avtosalone")]
	public GameObject Vibor;

	[Header("панель с кнопками выбор машины для покупки")]
	public GameObject Mashini;
	[Header("кнопки машин")]
	public GameObject Car1;
	public GameObject Car2;
	public GameObject Car3;
	public GameObject Car4;
	public GameObject Car5;
	public GameObject Car6;
	public GameObject Car7;
	public GameObject Car8;
	public GameObject Car9;
	public GameObject Car10;
	public GameObject Car11;
	public GameObject Car12;
	public GameObject Car13;
	public GameObject Car14;//maz1
	public GameObject Car15;//maz2
	public GameObject Car16;//maz3
	public GameObject Car17;//maz4
	public GameObject Car18;//pr7
	public GameObject Car19;//pr8
	public GameObject Car20;//pr9
	public GameObject Car21;//pr10
	public GameObject Car22;//pr11
	public GameObject Car23;//pr12
	public GameObject Car24;//авт1
	public GameObject Car25;//авт2
	public GameObject Car26;//авт3
	public GameObject Car27;//авт4
	public GameObject Car28;//авт5
	public GameObject Car29;//авт6
	public GameObject Car30;//авт7
    public GameObject Car31;//прицеп легковой4
	public GameObject Car32;//KAS AMOF15


	[Header("панели машин и прицепов")]
	public GameObject Pcar1;
	public GameObject Pcar2;
	public GameObject Pcar3;
	public GameObject Pcar4;
	public GameObject Pcar5;
	public GameObject Pcar6;
	public GameObject Pcar7;
	public GameObject Pcar8;//прицеп1
	public GameObject Pcar9;//прицеп2
	public GameObject Pcar10;//прицеп3
	public GameObject Pcar11;//прицеп4 на грузовик
	public GameObject Pcar12;//прицеп5 на грузовик
	public GameObject Pcar13;//прицеп6 на грузовик
	public GameObject Pcar14;//maz1
	public GameObject Pcar15;//maz2
	public GameObject Pcar16;//maz3
	public GameObject Pcar17;//maz4
	public GameObject Pcar18;//pr7
	public GameObject Pcar19;//pr8
	public GameObject Pcar20;//pr9
	public GameObject Pcar21;//pr10
	public GameObject Pcar22;//pr11
	public GameObject Pcar23;//pr12
	public GameObject Pcar24;//авт1
	public GameObject Pcar25;//авт2
	public GameObject Pcar26;//авт3
	public GameObject Pcar27;//авт4
	public GameObject Pcar28;//авт5
	public GameObject Pcar29;//авт6
	public GameObject Pcar30;//авт7
    public GameObject Pcar31;//прицеп легковой4
	public GameObject Pcar32;//KAS AMOF15

	[Header("недостаточно денег")]
	public GameObject PNotEnoughMoney;

	[Header("button buy or image ")]
	public GameObject BBuy;
	public GameObject BBought;
	public GameObject OpnCategori;
	public GameObject btnBuyKAS;

	void Start () {
		
	}
	

	void Update () {
		money = Main.Money;
		XPBank = Main.BankXpKas;
	}
	//close panel not enough money
	public void CloseNotMoney () {
		PNotEnoughMoney.SetActive (false);
	}
	public void CloseNot_XP()
	{
		Not_XP.SetActive(false);
	}

	public void CloseVibor () {
		Vibor.SetActive (false);
	}
	public void XPKAStextShow()
	{
		XP_text.text = XPBank.ToString();
	}
	//close all panels
	public void CloseAllpanelSalon () {
		Mashini.SetActive (false);
		Pcar1.SetActive (false);
		Pcar2.SetActive (false);
		Pcar3.SetActive (false);
		Pcar4.SetActive (false);
		Pcar5.SetActive (false);
		Pcar6.SetActive (false);
		Pcar7.SetActive (false);
		Pcar8.SetActive (false);
		Pcar9.SetActive (false);
		Pcar10.SetActive (false);
		Pcar11.SetActive (false);
		Pcar12.SetActive (false);
		Pcar13.SetActive (false);
		Pcar14.SetActive (false);
		Pcar15.SetActive (false);
		Pcar16.SetActive (false);
		Pcar17.SetActive (false);
		Pcar18.SetActive (false);
		Pcar19.SetActive (false);
		Pcar20.SetActive (false);
		Pcar21.SetActive (false);
		Pcar22.SetActive (false);
		Pcar23.SetActive (false);
		Pcar24.SetActive (false);
		Pcar25.SetActive (false);
		Pcar26.SetActive (false);
		Pcar27.SetActive (false);
		Pcar28.SetActive (false);
		Pcar29.SetActive (false);
		Pcar30.SetActive (false);
        Pcar31.SetActive(false);
		Pcar32.SetActive(false);
		BBuy.SetActive (false);
		BBought.SetActive (false);
		OpnCategori.SetActive (false);
		Car1.SetActive (false);
		Car2.SetActive (false);
		Car3.SetActive (false);
		Car4.SetActive (false);
		Car5.SetActive (false);
		Car6.SetActive (false);
		Car7.SetActive (false);
		Car8.SetActive (false);
		Car9.SetActive (false);
		Car10.SetActive (false);
		Car11.SetActive (false);
		Car12.SetActive (false);
		Car13.SetActive (false);
		Car14.SetActive (false);
		Car15.SetActive (false);
		Car16.SetActive (false);
		Car17.SetActive (false);
		Car18.SetActive (false);
		Car19.SetActive (false);
		Car20.SetActive (false);
		Car21.SetActive (false);
		Car22.SetActive (false);
		Car23.SetActive (false);
		Car24.SetActive (false);
		Car25.SetActive (false);
		Car26.SetActive (false);
		Car27.SetActive (false);
		Car28.SetActive (false);
		Car29.SetActive (false);
		Car30.SetActive (false);
        Car31.SetActive(false);
		Car32.SetActive(false);
		XP_panel.SetActive(false);
		KASpanel.SetActive(false);
		Vibor.SetActive (true);
		pnlPrcepList.SetActive(false);
		pnlCharCar.SetActive(false);
	}

	public void OpenPnlCharCar()
	{
		pnlPrcepList.SetActive(true);
		pnlCharCar.SetActive(true);
		if (Main.Language == 1)
		{
			PrcepList.text = "СОВМЕСТИМ С ПРИЦЕПАМИ:";
			CharCar.text = "МАКС.СКОРОСТЬ\nРАСХ ТОПЛ\nОБЪЕМ БАКА\nГРУЗОПОДЪЕМНОСТЬ";
		}
		else
		{
			PrcepList.text = "COMPATIBLE WITH TRAILERS:";
			CharCar.text = "MAX SPEED\nFUEL CONSUMPTION\nVOLUME OF THE TANK\nLOAD CAPACITY";
		}
	}
	public void OpenPnlCharPricep()
	{
		pnlPrcepList.SetActive(true);
		pnlCharCar.SetActive(true);
		if (Main.Language == 1)
		{
			PrcepList.text = "СОВМЕСТИМ С АВТОМОБИЛЯМИ:";
			CharCar.text = "ГРУЗОПОДЪЕМНОСТЬ";
		}
		else
		{
			PrcepList.text = "COMPATIBLE WITH CARS:";
			CharCar.text = "LOADING CAPACITY";
		}
	}
	//функции для кнопок категорий авто
	public void CatAShow () {
		if (Main.Actg > 0) {
			//ZAMENIT NA MOTOCICLE KOGDA ZDELAEM
			if (Main.ActiveCar1.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void KASshow()
	{
		KASpanel.SetActive(true);
		Mashini.SetActive(true);
		Car32.SetActive(true);
		Pcar32.SetActive(true);
		carname = "car32";
		XP_panel.SetActive(true);
		XPKAStextShow();
		price = Main.PriceCarAMOF15;
		XPprice = Main.XP_KAS;
		if (Main.ActiveCarAMOF15.Equals("true"))
		{
			BBought.SetActive(true);
			btnBuyKAS.SetActive(false);
			OpnCategori.SetActive(false);
		}
		else
		{
			btnBuyKAS.SetActive(true);
			BBought.SetActive(false);
			OpnCategori.SetActive(false);
		}
	}
	public void KASshowClose()
	{
		Mashini.SetActive(false);
		XP_panel.SetActive(false);
		KASpanel.SetActive(false);
		btnBuyKAS.SetActive(false);
	}
	public void CatBShow () {
		Mashini.SetActive (true);
		Car1.SetActive (true);
		Car2.SetActive (true);
		Car3.SetActive (true);
		Car4.SetActive (true);
		Pcar1.SetActive (true);
		OpenPnlCharCar();
		carname = "car1";
		price = Main.PriceCar1;
		if (Main.Bctg > 0) {
			if (Main.ActiveCar1.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void CatCShow () {
		
		Mashini.SetActive (true);
		Car5.SetActive (true);
		Car6.SetActive (true);
		Car7.SetActive (true);
		Car14.SetActive (true);
		Car15.SetActive (true);
		Car16.SetActive (true);
		Car17.SetActive (true);
		Pcar5.SetActive (true);
		OpenPnlCharCar();
		carname = "car5";
		price = Main.PriceCar5;
		if (Main.Cctg > 0) {
			if (Main.ActiveCar5.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void CatDShow () {
		//avtobusi
		Mashini.SetActive (true);
		Car24.SetActive (true);
		Car25.SetActive (true);
		Car26.SetActive (true);
		Car27.SetActive (true);
		Car28.SetActive (true);
		Car29.SetActive (true);
		Car30.SetActive (true);
		Pcar24.SetActive (true);
		carname = "car24";
		if (Main.Dctg > 0) {
			if (Main.ActiveCarclimber452.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void CatEBShow () {
		Mashini.SetActive (true);
		Car8.SetActive (true);
		Car9.SetActive (true);
		Car10.SetActive (true);
        Car31.SetActive(true);
        Pcar8.SetActive (true);
		OpenPnlCharPricep();
		carname = "car8";
		price = Main.PriceCar8;
		if (Main.Bectg > 0) {
			if (Main.ActiveCar8.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void CatECShow () {
		Mashini.SetActive (true);
		Car11.SetActive (true);
		Car12.SetActive (true);
		Car13.SetActive (true);
		Car18.SetActive (true);
		Car19.SetActive (true);
		Car20.SetActive (true);
		Car21.SetActive (true);
		Car22.SetActive (true);
		Car23.SetActive (true);
		Pcar11.SetActive (true);
		OpenPnlCharPricep();
		carname = "car11";
		price = Main.PriceCar11;
		if (Main.Cectg > 0) {
			if (Main.ActiveCar11.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}


	//функции для выбора панели с машиной (13 штук) - с учетом новых грузовиков 23
	//с учетом автобусов 30
	public void ShowCar1 () {
		Pcar1.SetActive (true);
		Pcar2.SetActive (false);
		Pcar3.SetActive (false);
		Pcar4.SetActive (false);		
		carname = "car1";
		price = Main.PriceCar1;
		if (Main.Bctg > 0) {
			if (Main.ActiveCar1.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar2 () {
		Pcar2.SetActive (true);
		Pcar1.SetActive (false);
		Pcar3.SetActive (false);
		Pcar4.SetActive (false);		
		carname = "car2";
		price = Main.PriceCar2;
		if (Main.Bctg > 0) {
			if (Main.ActiveCar2.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}


    public void ShowCar3() {
        Pcar3.SetActive(true);
        Pcar2.SetActive(false);
        Pcar1.SetActive(false);
        Pcar4.SetActive(false);		
		carname = "car3";
        price = Main.PriceCar3;
        if (Main.Bctg > 0) {
            if (Main.ActiveCar3.Equals("true")) {
                BBought.SetActive(true);
                BBuy.SetActive(false);
                OpnCategori.SetActive(false);
            } else {
                BBuy.SetActive(true);
                BBought.SetActive(false);
                OpnCategori.SetActive(false);
            }
        } else {
            OpnCategori.SetActive(true);

        }
    }

	public void ShowCar4 () {
		Pcar4.SetActive (true);
		Pcar2.SetActive (false);
		Pcar3.SetActive (false);
		Pcar1.SetActive (false);		
		carname = "car4";
		price = Main.PriceCar4;
		if (Main.Bctg > 0) {
			if (Main.ActiveCar4.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar5 () {
		Pcar5.SetActive (true);
		Pcar6.SetActive (false);
		Pcar7.SetActive (false);
		Pcar14.SetActive (false);
		Pcar15.SetActive (false);
		Pcar16.SetActive (false);
		Pcar17.SetActive (false);		
		carname = "car5";
		price = Main.PriceCar5;
		if (Main.Cctg > 0) {
			if (Main.ActiveCar5.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar6 () {
		Pcar6.SetActive (true);
		Pcar5.SetActive (false);
		Pcar7.SetActive (false);
		Pcar14.SetActive (false);
		Pcar15.SetActive (false);
		Pcar16.SetActive (false);
		Pcar17.SetActive (false);		
		carname = "car6";
		price = Main.PriceCar6;
		if (Main.Cctg > 0) {
			if (Main.ActiveCar6.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar7 () {
		Pcar7.SetActive (true);
		Pcar5.SetActive (false);
		Pcar6.SetActive (false);
		Pcar14.SetActive (false);
		Pcar15.SetActive (false);
		Pcar16.SetActive (false);
		Pcar17.SetActive (false);		
		carname = "car7";
		price = Main.PriceCar7;
		if (Main.Cctg > 0) {
			if (Main.ActiveCar7.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar8 () {
		Pcar8.SetActive (true);
		Pcar9.SetActive (false);
		Pcar10.SetActive (false);
        Pcar31.SetActive(false);		
		carname = "car8";
		price = Main.PriceCar8;
		if (Main.Bectg > 0) {
			if (Main.ActiveCar8.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar9 () {
		Pcar9.SetActive (true);
		Pcar8.SetActive (false);
		Pcar10.SetActive (false);
        Pcar31.SetActive(false);		
		carname = "car9";
		price = Main.PriceCar9;
		if (Main.Bectg > 0) {
			if (Main.ActiveCar9.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar10 () {
		Pcar10.SetActive (true);
		Pcar8.SetActive (false);
		Pcar9.SetActive (false);
        Pcar31.SetActive(false);		
		carname = "car10";
		price = Main.PriceCar10;
		if (Main.Bectg > 0) {
			if (Main.ActiveCar10.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

    public void ShowCar31() {
        Pcar31.SetActive(true);
        Pcar10.SetActive(false);
        Pcar8.SetActive(false);
        Pcar9.SetActive(false);		
		carname = "car31";
        price = Main.PricePr13;
        if (Main.Bectg > 0) {
            if (Main.ActivePr13.Equals("true")) {
                BBought.SetActive(true);
                BBuy.SetActive(false);
                OpnCategori.SetActive(false);
            } else {
                BBuy.SetActive(true);
                BBought.SetActive(false);
                OpnCategori.SetActive(false);
            }
        } else {
            OpnCategori.SetActive(true);
        }
    }

    public void ShowCar11 () {
		Pcar11.SetActive (true);
		Pcar12.SetActive (false);
		Pcar13.SetActive (false);
		Pcar18.SetActive (false);
		Pcar19.SetActive (false);
		Pcar20.SetActive (false);
		Pcar21.SetActive (false);
		Pcar22.SetActive (false);
		Pcar23.SetActive (false);
		carname = "car11";
		price = Main.PriceCar11;
		if (Main.Cectg > 0) {
			if (Main.ActiveCar11.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar12 () {
		Pcar12.SetActive (true);
		Pcar11.SetActive (false);
		Pcar13.SetActive (false);
		Pcar18.SetActive (false);
		Pcar19.SetActive (false);
		Pcar20.SetActive (false);
		Pcar21.SetActive (false);
		Pcar22.SetActive (false);
		Pcar23.SetActive (false);
		carname = "car12";
		price = Main.PriceCar12;
		if (Main.Cectg > 0) {
			if (Main.ActiveCar12.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar13 () {
		Pcar13.SetActive (true);
		Pcar11.SetActive (false);
		Pcar12.SetActive (false);
		Pcar18.SetActive (false);
		Pcar19.SetActive (false);
		Pcar20.SetActive (false);
		Pcar21.SetActive (false);
		Pcar22.SetActive (false);
		Pcar23.SetActive (false);
		carname = "car13";
		price = Main.PriceCar13;
		if (Main.Cectg > 0) {
			if (Main.ActiveCar13.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar14 () { //maz1
		Pcar5.SetActive (false);
		Pcar6.SetActive (false);
		Pcar7.SetActive (false);
		Pcar14.SetActive (true);
		Pcar15.SetActive (false);
		Pcar16.SetActive (false);
		Pcar17.SetActive (false);		
		carname = "car14";
		price = Main.PriceCarVIS500;
		if (Main.Cctg > 0) {
			if (Main.ActiveCarVIS500.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar15 () { //maz 2
		Pcar5.SetActive (false);
		Pcar6.SetActive (false);
		Pcar7.SetActive (false);
		Pcar14.SetActive (false);
		Pcar15.SetActive (true);
		Pcar16.SetActive (false);
		Pcar17.SetActive (false);		
		carname = "car15";
		price = Main.PriceCarVIS516;
		if (Main.Cctg > 0) {
			if (Main.ActiveCarVIS516.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar16 () { //maz 3
		Pcar5.SetActive (false);
		Pcar6.SetActive (false);
		Pcar7.SetActive (false);
		Pcar14.SetActive (false);
		Pcar15.SetActive (false);
		Pcar16.SetActive (true);
		Pcar17.SetActive (false);		
		carname = "car16";
		price = Main.PriceCarVIS504;
		if (Main.Cctg > 0) {
			if (Main.ActiveCarVIS504.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar17 () { // maz 4
		Pcar5.SetActive (false);
		Pcar6.SetActive (false);
		Pcar7.SetActive (false);
		Pcar14.SetActive (false);
		Pcar15.SetActive (false);
		Pcar16.SetActive (false);
		Pcar17.SetActive (true);		
		carname = "car17";
		price = Main.PriceCarVIS515;
		if (Main.Cctg > 0) {
			if (Main.ActiveCarVIS515.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar18 () {
		Pcar13.SetActive (false);
		Pcar11.SetActive (false);
		Pcar12.SetActive (false);
		Pcar18.SetActive (true);
		Pcar19.SetActive (false);
		Pcar20.SetActive (false);
		Pcar21.SetActive (false);
		Pcar22.SetActive (false);
		Pcar23.SetActive (false);
		carname = "car18";
		price = Main.PricePr7;
		if (Main.Cectg > 0) {
			if (Main.ActivePr7.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar19 () {
		Pcar13.SetActive (false);
		Pcar11.SetActive (false);
		Pcar12.SetActive (false);
		Pcar18.SetActive (false);
		Pcar19.SetActive (true);
		Pcar20.SetActive (false);
		Pcar21.SetActive (false);
		Pcar22.SetActive (false);
		Pcar23.SetActive (false);
		carname = "car19";
		price = Main.PricePr8;
		if (Main.Cectg > 0) {
			if (Main.ActivePr8.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar20 () {
		Pcar13.SetActive (false);
		Pcar11.SetActive (false);
		Pcar12.SetActive (false);
		Pcar18.SetActive (false);
		Pcar19.SetActive (false);
		Pcar20.SetActive (true);
		Pcar21.SetActive (false);
		Pcar22.SetActive (false);
		Pcar23.SetActive (false);
		carname = "car20";
		price = Main.PricePr9;
		if (Main.Cectg > 0) {
			if (Main.ActivePr9.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar21 () {
		Pcar13.SetActive (false);
		Pcar11.SetActive (false);
		Pcar12.SetActive (false);
		Pcar18.SetActive (false);
		Pcar19.SetActive (false);
		Pcar20.SetActive (false);
		Pcar21.SetActive (true);
		Pcar22.SetActive (false);
		Pcar23.SetActive (false);
		carname = "car21";
		price = Main.PricePr10;
		if (Main.Cectg > 0) {
			if (Main.ActivePr10.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar22 () {
		Pcar13.SetActive (false);
		Pcar11.SetActive (false);
		Pcar12.SetActive (false);
		Pcar18.SetActive (false);
		Pcar19.SetActive (false);
		Pcar20.SetActive (false);
		Pcar21.SetActive (false);
		Pcar22.SetActive (true);
		Pcar23.SetActive (false);
		carname = "car22";
		price = Main.PricePr11;
		if (Main.Cectg > 0) {
			if (Main.ActivePr11.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar23 () {
		Pcar13.SetActive (false);
		Pcar11.SetActive (false);
		Pcar12.SetActive (false);
		Pcar18.SetActive (false);
		Pcar19.SetActive (false);
		Pcar20.SetActive (false);
		Pcar21.SetActive (false);
		Pcar22.SetActive (false);
		Pcar23.SetActive (true);
		carname = "car23";
		price = Main.PricePr12;
		if (Main.Cectg > 0) {
			if (Main.ActivePr12.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar24 () { // avtobus 1 climber452
		Pcar24.SetActive (true);
		Pcar25.SetActive (false);
		Pcar26.SetActive (false);
		Pcar27.SetActive (false);
		Pcar28.SetActive (false);
		Pcar29.SetActive (false);
		Pcar30.SetActive (false);
		carname = "car24";
		price = Main.PriceCarclimber452;
		if (Main.Dctg > 0) {
			if (Main.ActiveCarclimber452.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar25 () { // avtobus 2 Harker322
		Pcar24.SetActive (false);
		Pcar25.SetActive (true);
		Pcar26.SetActive (false);
		Pcar27.SetActive (false);
		Pcar28.SetActive (false);
		Pcar29.SetActive (false);
		Pcar30.SetActive (false);
		carname = "car25";
		price = Main.PriceCarHarker322;
		if (Main.Dctg > 0) {
			if (Main.ActiveCarHarker322.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar26 () { // avtobus 3 zac3201
		Pcar24.SetActive (false);
		Pcar25.SetActive (false);
		Pcar26.SetActive (true);
		Pcar27.SetActive (false);
		Pcar28.SetActive (false);
		Pcar29.SetActive (false);
		Pcar30.SetActive (false);
		carname = "car26";
		price = Main.PriceCarzac3201;
		if (Main.Dctg > 0) {
			if (Main.ActiveCarzac3201.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar27 () { // avtobus 4 Kzac685
		Pcar24.SetActive (false);
		Pcar25.SetActive (false);
		Pcar26.SetActive (false);
		Pcar27.SetActive (true);
		Pcar28.SetActive (false);
		Pcar29.SetActive (false);
		Pcar30.SetActive (false);
		carname = "car27";
		price = Main.PriceCarKzac685;
		if (Main.Dctg > 0) {
			if (Main.ActiveCarKzac685.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar28 () { // avtobus 5 zac3205
 		Pcar24.SetActive (false);
		Pcar25.SetActive (false);
		Pcar26.SetActive (false);
		Pcar27.SetActive (false);
		Pcar28.SetActive (true);
		Pcar29.SetActive (false);
		Pcar30.SetActive (false);
		carname = "car28";
		price = Main.PriceCarzac3205;
		if (Main.Dctg > 0) {
			if (Main.ActiveCarzac3205.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar29 () { // avtobus 6 liaz
		Pcar24.SetActive (false);
		Pcar25.SetActive (false);
		Pcar26.SetActive (false);
		Pcar27.SetActive (false);
		Pcar28.SetActive (false);
		Pcar29.SetActive (true);
		Pcar30.SetActive (false);
		carname = "car29";
		price = Main.PriceCarliaz;
		if (Main.Dctg > 0) {
			if (Main.ActiveCarliaz.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}

	public void ShowCar30 () { // avtobus 7 ikarus
		Pcar24.SetActive (false);
		Pcar25.SetActive (false);
		Pcar26.SetActive (false);
		Pcar27.SetActive (false);
		Pcar28.SetActive (false);
		Pcar29.SetActive (false);
		Pcar30.SetActive (true);
		carname = "car30";
		price = Main.PriceCarikarus;
		if (Main.Dctg > 0) {
			if (Main.ActiveCarikarus.Equals ("true")) {
				BBought.SetActive (true);
				BBuy.SetActive (false);
				OpnCategori.SetActive (false);
			} else {
				BBuy.SetActive (true);
				BBought.SetActive (false);
				OpnCategori.SetActive (false);
			}
		} else {
			OpnCategori.SetActive (true);
		}
	}
	// KAS AMOF15
	public void ShowCar32()
	{ 
		Pcar32.SetActive(true);		
		carname = "car32";
		price = Main.PriceCarAMOF15;
		XP_panel.SetActive(true);
		XPprice = Main.XP_KAS;
		if (Main.ActiveCarAMOF15.Equals("true"))
		{
			BBought.SetActive(true);
			btnBuyKAS.SetActive(false);
			OpnCategori.SetActive(false);
		}
		else
		{
			btnBuyKAS.SetActive(true);
			BBought.SetActive(false);
			OpnCategori.SetActive(false);
		}		
	}

	//для кнопки покупки
	public void BuyCar () {
		money = Main.Money;
		if (money >= price) {
			money -= price;
			BBought.SetActive (true);
			BBuy.SetActive (false);
			switch (carname) {
			case "car1":
				Main.ActiveCar1 = "true";
				break;
			case "car2":
				Main.ActiveCar2 = "true";
				break;
			case "car3":
				Main.ActiveCar3 = "true";
				break;
			case "car4":
				Main.ActiveCar4 = "true";
				break;
			case "car5":
				Main.ActiveCar5 = "true";
				break;
			case "car6":
				Main.ActiveCar6 = "true";
				break;
			case "car7":
				Main.ActiveCar7 = "true";
				break;
			case "car8":
				Main.ActiveCar8 = "true";
				break;
			case "car9":
				Main.ActiveCar9 = "true";
				break;
			case "car10":
				Main.ActiveCar10 = "true";
				break;
			case "car11":
				Main.ActiveCar11 = "true";
				break;
			case "car12":
				Main.ActiveCar12 = "true";
				break;
			case "car13":
				Main.ActiveCar13 = "true";
				break;
			case "car14":
				Main.ActiveCarVIS500 = "true";
				break;
			case "car15":
				Main.ActiveCarVIS516 = "true";
				break;
			case "car16":
				Main.ActiveCarVIS504 = "true";
				break;
			case "car17":
				Main.ActiveCarVIS515 = "true";
				break;
			case "car18":
				Main.ActivePr7 = "true";
				break;
			case "car19":
				Main.ActivePr8 = "true";
				break;
			case "car20":
				Main.ActivePr9 = "true";
				break;
			case "car21":
				Main.ActivePr10 = "true";
				break;
			case "car22":
				Main.ActivePr11 = "true";
				break;
			case "car23":
				Main.ActivePr12 = "true";
				break;
			case "car24":
				Main.ActiveCarclimber452 = "true";
				break;
			case "car25":
				Main.ActiveCarHarker322 = "true";
				break;
			case "car26":
				Main.ActiveCarzac3201 = "true";
				break;
			case "car27":
				Main.ActiveCarKzac685 = "true";
				break;
			case "car28":
				Main.ActiveCarzac3205 = "true";
				break;
			case "car29":
				Main.ActiveCarliaz = "true";
				break;
			case "car30":
				Main.ActiveCarikarus = "true";
				break;
            case "car31":
                Main.ActivePr13 = "true";
                break;
			}
			Main.Money = money;
		} else {
			PNotEnoughMoney.SetActive (true);
		}
	}
	public void BuyKAS()
	{
		money = Main.Money;
		XPBank = Main.BankXpKas;
		if (money >= price && XPBank >= XPprice)
		{
			money -= price;
			XPBank -= XPprice;
			XPKAStextShow();
			BBought.SetActive(true);
			btnBuyKAS.SetActive(false);
			switch (carname)
			{
				case "car32":
					Main.ActiveCarAMOF15 = "true";
					break;
			}
			Main.Money = money;
			Main.BankXpKas = XPBank;
		}
		else if (money <= price) { PNotEnoughMoney.SetActive(true); }		
		else if (XPBank <= XPprice) { Not_XP.SetActive(true); }		
	}
}

