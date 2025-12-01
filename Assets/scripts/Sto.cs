using System.Collections;
using System.Collections.Generic;
using Cars;
using UnityEngine;
using UnityEngine.UI;

public class Sto : MonoBehaviour {

	public int carnumber;
	public int i; //номер мотора
	public int r; //номер рессора
	public int b; //номер бака
	public int k; //номер колодок

	public float motorResCurr;
	public float kolodkiResCurr;

	public float fuel;
	public float carrying;
	public float maxSpeed;
	public float acceleration;
	public float brakeForce;
	public float damage;

	public float motorResMax;
	public float kolodkiResMax;

	public float maxFuel;
	public float maxAcceleration;
	public float maxbrakeForce;
	public float maxdamage;

	public int dvig;
	public int res;
	public int bak;
	public int kol;
	public string toplivo;
	public Text motortextcur;
	public Text kolodkitextcur;
	public int costmotor;
	public int costkolodki;
	public Text costmotorText;
	public Text costkolotdkiText;



	[Header("моторы для ремонта")]
	public GameObject Motor1, Motor2, Motor3, Motor4, Motor5, Motor6, Motor7, Motor8, Motor9, Motor10, Motor11, Motor12, Motor13, Motor14, Motor15, Motor16, Motor17, Motor18, Motor19, Motor20, Motor21, Motor22, Motor23, Motor24, Motor25, Motor26, Motor27, Motor28, Motor29, Motor30, Motor31, Motor32, Motor33, Motor34, Motor35, Motor36;
	[Header("колодки для ремонта")]
	public GameObject Kolodka1, Kolodka2, Kolodka3;

	[Header("панель магазина")]
	public GameObject PanelMagazina;

	[Header("кнопки купить антирадар и куплено")]
	public GameObject BBuyAntiradar;
	public GameObject BBoughtAntiradar;

	[Header("панель колодок")]
	public GameObject PanelBuyKol;
	[Header("кнопки колодок")]
	public GameObject NKol1, NKol2, NKol3, NKol4, NKol5, NKol6, NKol7, NKol8, NKol9, NKol10, NKol11, NKol12, NKol13, NKol14, NKol15, NKol16, NKol17, NKol18, NKol19, NKol20, NKol21, NKol22, NKol23, NKol24, NKol25, NKol26, NKol27, NKol28, NKol29, NKol30, NKol31, NKol32, NKol34, NKol35, NKol36;
	[Header("панели колодок и описаний")]
	public GameObject PKol1, PKol2, PKol3, PKol4, PKol5, PKol6, PKol7, PKol8, PKol9, PKol10, PKol11, PKol12, PKol13, PKol14, PKol15, PKol16, PKol17, PKol18, PKol19, PKol20, PKol21, PKol22, PKol23, PKol24, PKol25, PKol26, PKol27, PKol28, PKol29, PKol30, PKol31, PKol32, PKol34, PKol35, PKol36;
	[Header("кнопки купить колодки и куплено")]
	public GameObject BBuyKol;
	public GameObject BBoughtKol;

	[Header("панель баков")]
	public GameObject PanelBuyBak;
	[Header("кнопки баков")]
	public GameObject NBak1, NBak2, NBak3, NBak4, NBak5, NBak6, NBak7, NBak8, NBak9, NBak10, NBak11, NBak12, NBak13, NBak14, NBak15, NBak16, NBak17, NBak18, NBak19, NBak20, NBak21, NBak22, NBak23, NBak24, NBak25, NBak26, NBak27, NBak28, NBak29, NBak30, NBak31, NBak32, NBak34, NBak35;
	[Header("панели баков и описаний")]
	public GameObject PBak1, PBak2, PBak3, PBak4, PBak5, PBak6, PBak7, PBak8, PBak9, PBak10, PBak11, PBak12, PBak13, PBak14, PBak15, PBak16, PBak17, PBak18, PBak19, PBak20, PBak21, PBak22, PBak23, PBak24, PBak25, PBak26, PBak27, PBak28, PBak29, PBak30, PBak31, PBak32, PBak34, PBak35;
	[Header("кнопки купить баки и куплено")]
	public GameObject BBuyBak;
	public GameObject BBoughtBak;

	[Header("панель рессоров")]
	public GameObject PanelBuyRessor;
	[Header("кнопки рессоров")]
	public GameObject NRes1, NRes2, NRes3, NRes4, NRes5, NRes6, NRes7, NRes8, NRes9, NRes10, NRes11, NRes12, NRes13, NRes14, NRes15, NRes16, NRes17, NRes18, NRes19, NRes20, NRes21, NRes22;
	[Header("панели рессоров и описаний")]
	public GameObject PRes1, PRes2, PRes3, PRes4, PRes5, PRes6, PRes7, PRes8, PRes9, PRes10, PRes11, PRes12, PRes13, PRes14, PRes15, PRes16, PRes17, PRes18, PRes19, PRes20, PRes21, PRes22;
	[Header("кнопки купить рессор и куплено")]
	public GameObject BBuyRes;
	public GameObject BBoughtRes;

	[Header("button buy or image MOTOR ")]
	public GameObject BBuy;
	public GameObject BBought;
	[Header("панель моторов")]
	public GameObject PanelBuyMotor;
	[Header("кнопки моторов")]
	public GameObject NMot1, NMot2, NMot3, NMot4, NMot5, NMot6, NMot7, NMot8, NMot9, NMot10, NMot11, NMot12, NMot13, NMot14, NMot15, NMot16, NMot17, NMot18, NMot19, NMot20, NMot21, NMot22, NMot23, NMot24, NMot25, NMot26, NMot27, NMot28, NMot29, NMot30, NMot31, NMot32, NMot33, NMot34, NMot35, NMot36;
	[Header("панели моторов и описаний")]
	public GameObject PMot1, PMot2, PMot3, PMot4, PMot5, PMot6, PMot7, PMot8, PMot9, PMot10, PMot11, PMot12, PMot13, PMot14, PMot15, PMot16, PMot17, PMot18, PMot19, PMot20, PMot21, PMot22, PMot23, PMot24, PMot25, PMot26, PMot27, PMot28, PMot29, PMot30, PMot31, PMot32, PMot33, PMot34, PMot35, PMot36;

	public VehicleDatabase vehicleDatabase;
	//bak - fuel
	//ressori - carring - 2
	//kolodki - brakeforce+kolodkires - 2
	//motor - damage+maxSpeed+accelerator+toplivo - 2

	void Start () {
		Updater ();
	}


	public GameObject NotMoney;
	int NotM = 0;
	public void CloseNotmoney()
	{
		NotM--;
		NotMoney.SetActive(false);
		Updater();
	}


	void CloseMotorRemont () {
		Motor1.SetActive (false);
		Motor2.SetActive (false);
		Motor3.SetActive (false);
		Motor4.SetActive (false);
		Motor5.SetActive (false);
		Motor6.SetActive (false);
		Motor7.SetActive (false);
		Motor8.SetActive (false);
		Motor9.SetActive (false);
		Motor10.SetActive (false);
		Motor11.SetActive (false);
		Motor12.SetActive (false);
		Motor13.SetActive (false);
		Motor14.SetActive (false);
		Motor15.SetActive (false);
		Motor16.SetActive (false);
		Motor17.SetActive (false);
		Motor18.SetActive (false);
		Motor19.SetActive (false);
		Motor20.SetActive (false);
		Motor21.SetActive (false);
		Motor22.SetActive (false);
		Motor23.SetActive (false);
		Motor24.SetActive (false);
		Motor25.SetActive (false);
		Motor26.SetActive (false);
		Motor27.SetActive (false);
		Motor28.SetActive (false);
		Motor29.SetActive (false);
		Motor30.SetActive (false);
		Motor31.SetActive (false);
		Motor32.SetActive (false);
		Motor33.SetActive (false);
		Motor34.SetActive(false);
		Motor35.SetActive(false);
		Motor36.SetActive(false);
	}

	void CloseKolodkaRemont () {
		Kolodka1.SetActive (false);
		Kolodka2.SetActive (false);
		Kolodka3.SetActive (false);
	}

	public void ShowMagazin () {
		PanelMagazina.SetActive (true);
		Updater ();
	}

	public void CloseMagazin () {
		PanelMagazina.SetActive (false);
		BBuyAntiradar.SetActive (false);
		BBoughtAntiradar.SetActive (false);
		Updater ();
	}

	//купить антирадар
	public void BuyAntiradar () {
		if(Main.Money >= 50000) { 
		Main.Money -= 50000;
		Dvigateli.Antiradar = 1;
		}
		else {
			NotM++;
			NotMoney.SetActive(true);
			Updater();
		}
		if (NotM > 0)
		{
			BBuyAntiradar.SetActive(false);
			BBoughtAntiradar.SetActive(true);
			SetSTO();
			Updater();
		}
		else
		{
			BBuyAntiradar.SetActive(true);
			BBoughtAntiradar.SetActive(false);
			SetSTO();
			Updater();
		}
		
	}

	//показать отдел колодок
	public void ShowKol () {
		PanelBuyKol.SetActive (true);
		switch(carnumber) {
		case 1:
		case 8:
		case 9:
		case 10:
        case 54:
            NKol1.SetActive (true);
			NKol2.SetActive (true);
                NKol3.SetActive(true);
                break;
		case 2:
		case 11:
		case 12:
		case 13:
        case 55:
                NKol4.SetActive(true);
                NKol5.SetActive (true);
			NKol6.SetActive (true);
			break;
		case 3:
        case 50:
        case 51:
        case 52:
        case 53:
                NKol7.SetActive(true);
                NKol8.SetActive (true);
			NKol9.SetActive (true);
			break;
		case 4:
		case 14:
		case 15:
		case 16:
        case 56:
                NKol10.SetActive(true);
                NKol11.SetActive (true);
			NKol12.SetActive (true);
			break;
		case 5:
		case 17:
		case 18:
                NKol13.SetActive(true);
                NKol14.SetActive (true);
			NKol15.SetActive (true);
			break;
		case 6:
		case 19:
		case 20:
                NKol16.SetActive(true);
                NKol17.SetActive (true);
			NKol18.SetActive (true);
			break;
		case 7:
		case 21:
		case 22:
                NKol1.SetActive(true);
                NKol2.SetActive (true);
			NKol3.SetActive (true);
			break;
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
                NKol19.SetActive(true);
                NKol20.SetActive (true);
			NKol21.SetActive (true);
			break;
		case 28:
		case 29:
		case 30:
		case 31:
		case 32:
                NKol22.SetActive(true);
                NKol23.SetActive (true);
			NKol24.SetActive (true);
			break;
		case 33:
		case 34:
		case 35:
		case 36:
		case 37:
		case 38:
                NKol25.SetActive(true);
                NKol26.SetActive (true);
			NKol27.SetActive (true);
			break;
		case 39:
		case 40:
		case 41:
		case 42:
                NKol28.SetActive(true);
                NKol29.SetActive (true);
			NKol30.SetActive (true);
			break;
		case 43:
			NKol19.SetActive (true);
			NKol20.SetActive (true);
			break;
		case 44:
			NKol21.SetActive (true);
			NKol22.SetActive (true);
			break;
		case 45:
			NKol23.SetActive (true);
			NKol24.SetActive (true);
			break;
		case 46:
			NKol25.SetActive (true);
			NKol26.SetActive (true);
			break;
		case 47:
			NKol27.SetActive (true);
			NKol28.SetActive (true);
			break;
		case 48:
			NKol29.SetActive (true);
			NKol30.SetActive (true);
			break;
		case 49:
			NKol31.SetActive (true);
			NKol32.SetActive (true);
			break;
		case 57:
			NKol34.SetActive(true);
			NKol35.SetActive(true);
			NKol36.SetActive(true);
			break;
		}
		Updater ();
	}

	//vibrat kol
      public void ShowNkol (int a) {
		switch (a) {
		case 1:
			k = 1;
			CloseAllKol ();
			PKol1.SetActive (true);
			switch (kol) {
			case 1:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 2:
			k = 2;
			CloseAllKol ();
			PKol2.SetActive (true);
			switch (kol) {
			case 2:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 3:
			k = 3;
			CloseAllKol ();
			PKol3.SetActive (true);
			switch (kol) {
			case 3:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 4:
			k = 1;
			CloseAllKol ();
			PKol4.SetActive (true);
			switch (kol) {
			case 1:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 5:
			k = 2;
			CloseAllKol ();
			PKol5.SetActive (true);
			switch (kol) {
			case 2:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 6:
			k = 3;
			CloseAllKol ();
			PKol6.SetActive (true);
			switch (kol) {
			case 3:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 7:
			k = 1;
			CloseAllKol ();
			PKol7.SetActive (true);
			switch (kol) {
			case 1:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 8:
			k = 2;
			CloseAllKol ();
			PKol8.SetActive (true);
			switch (kol) {
			case 2:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 9:
			k = 3;
			CloseAllKol ();
			PKol9.SetActive (true);
			switch (kol) {
			case 3:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 10:
			k = 1;
			CloseAllKol ();
			PKol10.SetActive (true);
			switch (kol) {
			case 1:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 11:
			k = 2;
			CloseAllKol ();
			PKol11.SetActive (true);
			switch (kol) {
			case 2:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 12:
			k = 3;
			CloseAllKol ();
			PKol12.SetActive (true);
			switch (kol) {
			case 3:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 13:
			k = 1;
			CloseAllKol ();
			PKol13.SetActive (true);
			switch (kol) {
			case 1:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 14:
			k = 2;
			CloseAllKol ();
			PKol14.SetActive (true);
			switch (kol) {
			case 2:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 15:
			k = 3;
			CloseAllKol ();
			PKol15.SetActive (true);
			switch (kol) {
			case 3:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 16:
			k = 1;
			CloseAllKol ();
			PKol16.SetActive (true);
			switch (kol) {
			case 1:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 17:
			k = 2;
			CloseAllKol ();
			PKol17.SetActive (true);
			switch (kol) {
			case 2:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 18:
			k = 3;
			CloseAllKol ();
			PKol18.SetActive (true);
			switch (kol) {
			case 3:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 19:
			k = 1;
			CloseAllKol ();
			PKol19.SetActive (true);
			switch (kol) {
			case 1:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 20:
			k = 2;
			CloseAllKol ();
			PKol20.SetActive (true);
			switch (kol) {
			case 2:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 21:
			k = 3;
			CloseAllKol ();
			PKol21.SetActive (true);
			switch (kol) {
			case 3:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 22:
			k = 1;
			CloseAllKol ();
			PKol22.SetActive (true);
			switch (kol) {
			case 1:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 23:
			k = 2;
			CloseAllKol ();
			PKol23.SetActive (true);
			switch (kol) {
			case 2:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 24:
			k = 3;
			CloseAllKol ();
			PKol24.SetActive (true);
			switch (kol) {
			case 3:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 25:
			k = 1;
			CloseAllKol ();
			PKol25.SetActive (true);
			switch (kol) {
			case 1:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 26:
			k = 2;
			CloseAllKol ();
			PKol26.SetActive (true);
			switch (kol) {
			case 2:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 27:
			k = 3;
			CloseAllKol ();
			PKol27.SetActive (true);
			switch (kol) {
			case 3:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 28:
			k = 1;
			CloseAllKol ();
			PKol28.SetActive (true);
			switch (kol) {
			case 1:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 29:
			k = 2;
			CloseAllKol ();
			PKol29.SetActive (true);
			switch (kol) {
			case 2:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 30:
			k = 3;
			CloseAllKol ();
			PKol30.SetActive (true);
			switch (kol) {
			case 3:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 31:
			k = 1;
			CloseAllKol ();
			PKol31.SetActive (true);
			switch (kol) {
			case 1:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 32:
			k = 2;
			CloseAllKol ();
			PKol32.SetActive (true);
			switch (kol) {
			case 2:
				BBoughtKol.SetActive (true);
				BBuyKol.SetActive (false);
				break;
			default:
				BBuyKol.SetActive (true);
				BBoughtKol.SetActive (false);
				break;
			}
			break;
		case 34:
				k = 1;
				CloseAllKol();
				PKol34.SetActive(true);
				switch (kol)
				{
					case 1:
						BBoughtKol.SetActive(true);
						BBuyKol.SetActive(false);
						break;
					default:
						BBuyKol.SetActive(true);
						BBoughtKol.SetActive(false);
						break;
				}
				break;
		case 35:
				k = 2;
				CloseAllKol();
				PKol35.SetActive(true);
				switch (kol)
				{
					case 2:
						BBoughtKol.SetActive(true);
						BBuyKol.SetActive(false);
						break;
					default:
						BBuyKol.SetActive(true);
						BBoughtKol.SetActive(false);
						break;
				}
				break;
		case 36:
				k = 3;
				CloseAllKol();
				PKol36.SetActive(true);
				switch (kol)
				{
					case 3:
						BBoughtKol.SetActive(true);
						BBuyKol.SetActive(false);
						break;
					default:
						BBuyKol.SetActive(true);
						BBoughtKol.SetActive(false);
						break;
				}
				break;
		}
		Updater ();
   }
//купить колодку
public void BuyNewKol () {
		kol = k;
		switch (k) {
		case 1:
			switch (carnumber) {
			case 1:
			case 8:
			case 9:
			case 10:
                    case 54:
						if (Main.Money >= 500)
						{
							Main.Money -= 500;
							maxbrakeForce = 400f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 3000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 2:
			case 11:
			case 12:
			case 13:
                    case 55:
						if (Main.Money >= 2000)
						{
							Main.Money -= 2000;
							maxbrakeForce = 500f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 4000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 3:
                    case 50:
                    case 51:
                    case 52:
                    case 53:
						if (Main.Money >= 3000)
						{
							Main.Money -= 3000;
							maxbrakeForce = 600f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 5000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 4:
			case 14:
			case 15:
			case 16:
                    case 56:
						if (Main.Money >= 7000)
						{
							Main.Money -= 7000;
							maxbrakeForce = 400f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 4000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 5:
			case 17:
			case 18:
						if (Main.Money >= 3000)
						{
							Main.Money -= 3000;
							maxbrakeForce = 500f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 5000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 6:
			case 19:
			case 20:
						if (Main.Money >= 5000)
						{
							Main.Money -= 5000;
							maxbrakeForce = 400f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 4000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 7:
			case 21:
			case 22:
						if (Main.Money >= 500)
						{
							Main.Money -= 500;
							maxbrakeForce = 400f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 3000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
						if (Main.Money >= 8000)
						{
							Main.Money -= 8000;
							maxbrakeForce = 400f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 5000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
						if (Main.Money >= 12000)
						{
							Main.Money -= 12000;
							maxbrakeForce = 400f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 5000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
						if (Main.Money >= 9000)
						{
							Main.Money -= 9000;
							maxbrakeForce = 500f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 6000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 39:
			case 40:
			case 41:
			case 42:
						if (Main.Money >= 12000)
						{
							Main.Money -= 12000;
							maxbrakeForce = 600f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 5000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 43:
				Main.Money -= 3000;
				maxbrakeForce = 1500f;
				brakeForce = maxbrakeForce;
				kolodkiResMax = 4000f;
				kolodkiResCurr = kolodkiResMax;
				break;
			case 44:
				Main.Money -= 3000;
				maxbrakeForce = 1800f;
				brakeForce = maxbrakeForce;
				kolodkiResMax = 4000f;
				kolodkiResCurr = kolodkiResMax;
				break;
			case 45:
				Main.Money -= 6000;
				maxbrakeForce = 1800f;
				brakeForce = maxbrakeForce;
				kolodkiResMax = 4000f;
				kolodkiResCurr = kolodkiResMax;
				break;
			case 46:
				Main.Money -= 6000;
				maxbrakeForce = 1800f;
				brakeForce = maxbrakeForce;
				kolodkiResMax = 4000f;
				kolodkiResCurr = kolodkiResMax;
				break;
			case 47:
				Main.Money -= 6000;
				maxbrakeForce = 1800f;
				brakeForce = maxbrakeForce;
				kolodkiResMax = 4000f;
				kolodkiResCurr = kolodkiResMax;
				break;
			case 48:
				Main.Money -= 10000;
				maxbrakeForce = 1800f;
				brakeForce = maxbrakeForce;
				kolodkiResMax = 4000f;
				kolodkiResCurr = kolodkiResMax;
				break;
			case 49:
				Main.Money -= 14000;
				maxbrakeForce = 1800f;
				brakeForce = maxbrakeForce;
				kolodkiResMax = 4000f;
				kolodkiResCurr = kolodkiResMax;
				break;
			case 57:
						if (Main.Money >= 500)
						{
							Main.Money -= 500;
							maxbrakeForce = 400f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 2000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else
						{
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
						break;
				}
			break;
		case 2:
			switch (carnumber) {
			case 1:
			case 8:
			case 9:
			case 10:
                    case 54:
						if (Main.Money >= 700)
						{
							Main.Money -= 700;
							maxbrakeForce = 600f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 5000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 2:
			case 11:
			case 12:
			case 13:
                    case 55:
						if (Main.Money >= 2500)
						{
							Main.Money -= 2500;
							maxbrakeForce = 700f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 7000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 3:
                    case 50:
                    case 51:
                    case 52:
                    case 53:
						if (Main.Money >= 5000)
						{
							Main.Money -= 5000;
							maxbrakeForce = 800f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 10000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 4:
			case 14:
			case 15:
			case 16:
                    case 56:
						if (Main.Money >= 9000)
						{
							Main.Money -= 9000;
							maxbrakeForce = 600f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 6000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 5:
			case 17:
			case 18:
						if (Main.Money >= 5000)
						{
							Main.Money -= 5000;
							maxbrakeForce = 700f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 10000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 6:
			case 19:
			case 20:
						if (Main.Money >= 7000)
						{
							Main.Money -= 7000;
							maxbrakeForce = 600f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 7000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 7:
			case 21:
			case 22:
						if (Main.Money >= 700)
						{
							Main.Money -= 700;
							maxbrakeForce = 600f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 5000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
						if (Main.Money >= 10000)
						{
							Main.Money -= 10000;
							maxbrakeForce = 600f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 7000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
						if (Main.Money >= 16000)
						{
							Main.Money -= 16000;
							maxbrakeForce = 600f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 7000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
						if (Main.Money >= 12000)
						{
							Main.Money -= 12000;
							maxbrakeForce = 700f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 10000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 39:
			case 40:
			case 41:
			case 42:
						if (Main.Money >= 18000)
						{
							Main.Money -= 18000;
							maxbrakeForce = 800f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 8000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 43:
				Main.Money -= 4500;
				maxbrakeForce = 1800f;
				brakeForce = maxbrakeForce;
				kolodkiResMax = 5000f;
				kolodkiResCurr = kolodkiResMax;
				break;
			case 44:
				Main.Money -= 4500;
				maxbrakeForce = 2250f;
				brakeForce = maxbrakeForce;
				kolodkiResMax = 5000f;
				kolodkiResCurr = kolodkiResMax;
				break;
			case 45:
				Main.Money -= 9000;
				maxbrakeForce = 2250f;
				brakeForce = maxbrakeForce;
				kolodkiResMax = 5000f;
				kolodkiResCurr = kolodkiResMax;
				break;
			case 46:
				Main.Money -= 9000;
				maxbrakeForce = 2250f;
				brakeForce = maxbrakeForce;
				kolodkiResMax = 5000f;
				kolodkiResCurr = kolodkiResMax;
				break;
			case 47:
				Main.Money -= 9000;
				maxbrakeForce = 2250f;
				brakeForce = maxbrakeForce;
				kolodkiResMax = 5000f;
				kolodkiResCurr = kolodkiResMax;
				break;
			case 48:
				Main.Money -= 15000;
				maxbrakeForce = 2250f;
				brakeForce = maxbrakeForce;
				kolodkiResMax = 5000f;
				kolodkiResCurr = kolodkiResMax;
				break;
			case 49:
				Main.Money -= 21000;
				maxbrakeForce = 2250f;
				brakeForce = maxbrakeForce;
				kolodkiResMax = 5000f;
				kolodkiResCurr = kolodkiResMax;
				break;
					case 57:
						if (Main.Money >= 700)
						{
							Main.Money -= 700;
							maxbrakeForce = 500f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 2500f;
							kolodkiResCurr = kolodkiResMax;
						}
						else
						{
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
						break;
				}
			break;
        case 3:
                switch (carnumber)
                {
                    case 1:
                    case 8:
                    case 9:
                    case 10:
                    case 54:
						if (Main.Money >= 1000)
						{
							Main.Money -= 1000;
							maxbrakeForce = 800f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 8000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
                        break;
                    case 2:
                    case 11:
                    case 12:
                    case 13:
                    case 55:
						if (Main.Money >= 3000)
						{
							Main.Money -= 3000;
							maxbrakeForce = 900f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 9000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
                        break;
                    case 3:
                    case 50:
                    case 51:
                    case 52:
                    case 53:
						if (Main.Money >= 7000)
						{
							Main.Money -= 7000;
							maxbrakeForce = 1000f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 12000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
                        break;
                    case 4:
                    case 14:
                    case 15:
                    case 16:
                    case 56:
						if (Main.Money >= 11000)
						{
							Main.Money -= 11000;
                        maxbrakeForce = 800f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 10000f;
                        kolodkiResCurr = kolodkiResMax;
						}
						else
						{
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
						break;
                    case 5:
                    case 17:
                    case 18:
						if (Main.Money >= 7000)
						{
							Main.Money -= 7000;
                        maxbrakeForce = 900f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 13000f;
                        kolodkiResCurr = kolodkiResMax;
						}
						else
						{
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
						break;
                    case 6:
                    case 19:
                    case 20:
						if (Main.Money >= 9000)
						{
							Main.Money -= 9000;
                        maxbrakeForce = 800f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 10000f;
                        kolodkiResCurr = kolodkiResMax;
						}
						else
						{
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
						break;
                    case 7:
                    case 21:
                    case 22:
						if (Main.Money >= 1000)
						{
							Main.Money -= 1000;
                        maxbrakeForce = 800f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 8000f;
                        kolodkiResCurr = kolodkiResMax;
						}
						else
						{
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
						break;
                    case 23:
                    case 24:
                    case 25:
                    case 26:
                    case 27:
						if (Main.Money >= 12000)
						{
							Main.Money -= 12000;
                        maxbrakeForce = 800f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 12000f;
                        kolodkiResCurr = kolodkiResMax;
						}
						else
						{
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
						break;
                    case 28:
                    case 29:
                    case 30:
                    case 31:
                    case 32:
						if (Main.Money >= 20000)
						{
							Main.Money -= 20000;
                        maxbrakeForce = 800f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 10000f;
                        kolodkiResCurr = kolodkiResMax;
						}
						else
						{
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
						break;
                    case 33:
                    case 34:
                    case 35:
                    case 36:
                    case 37:
                    case 38:
						if (Main.Money >= 15000)
						{
							Main.Money -= 15000;
                        maxbrakeForce = 900f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 15000f;
                        kolodkiResCurr = kolodkiResMax;
						}
						else
						{
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
						break;
                    case 39:
                    case 40:
                    case 41:
                    case 42:
						if (Main.Money >= 22000)
						{
							Main.Money -= 22000;
                        maxbrakeForce = 1000f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 12000f;
                        kolodkiResCurr = kolodkiResMax;
						}
						else
						{
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
						break;
                    case 43:
                        Main.Money -= 4500;
                        maxbrakeForce = 1800f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 5000f;
                        kolodkiResCurr = kolodkiResMax;
                        break;
                    case 44:
                        Main.Money -= 4500;
                        maxbrakeForce = 2250f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 5000f;
                        kolodkiResCurr = kolodkiResMax;
                        break;
                    case 45:
                        Main.Money -= 9000;
                        maxbrakeForce = 2250f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 5000f;
                        kolodkiResCurr = kolodkiResMax;
                        break;
                    case 46:
                        Main.Money -= 9000;
                        maxbrakeForce = 2250f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 5000f;
                        kolodkiResCurr = kolodkiResMax;
                        break;
                    case 47:
                        Main.Money -= 9000;
                        maxbrakeForce = 2250f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 5000f;
                        kolodkiResCurr = kolodkiResMax;
                        break;
                    case 48:
                        Main.Money -= 15000;
                        maxbrakeForce = 2250f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 5000f;
                        kolodkiResCurr = kolodkiResMax;
                        break;
                    case 49:
                        Main.Money -= 21000;
                        maxbrakeForce = 2250f;
                        brakeForce = maxbrakeForce;
                        kolodkiResMax = 5000f;
                        kolodkiResCurr = kolodkiResMax;
                        break;
					case 57:
						if (Main.Money >= 1000)
						{
							Main.Money -= 1000;
							maxbrakeForce = 600f;
							brakeForce = maxbrakeForce;
							kolodkiResMax = 3000f;
							kolodkiResCurr = kolodkiResMax;
						}
						else
						{
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
						break;
				}
                break;
		}
		if (NotM > 0)
		{
			BBoughtKol.SetActive(false);
			BBuyKol.SetActive(true);
			SetSTO();
			Updater();
		}
		else
		{
			BBoughtKol.SetActive(true);
			BBuyKol.SetActive(false);
			SetSTO();
			Updater();
		}
	
	}

	//закрыть панели колодок
	void CloseAllKol () {
		PKol1.SetActive (false);
		PKol2.SetActive (false);
		PKol3.SetActive (false);
		PKol4.SetActive (false);
		PKol5.SetActive (false);
		PKol6.SetActive (false);
		PKol7.SetActive (false);
		PKol8.SetActive (false);
		PKol9.SetActive (false);
		PKol10.SetActive (false);
		PKol11.SetActive (false);
		PKol12.SetActive (false);
		PKol13.SetActive (false);
		PKol14.SetActive (false);
		PKol15.SetActive (false);
		PKol16.SetActive (false);
		PKol17.SetActive (false);
		PKol18.SetActive (false);
		PKol19.SetActive (false);
		PKol20.SetActive (false);
		PKol21.SetActive (false);
		PKol22.SetActive (false);
		PKol23.SetActive (false);
		PKol24.SetActive (false);
		PKol25.SetActive (false);
		PKol26.SetActive (false);
		PKol27.SetActive (false);
		PKol28.SetActive (false);
		PKol29.SetActive (false);
		PKol30.SetActive (false);
		PKol31.SetActive (false);
		PKol32.SetActive (false);
		PKol34.SetActive(false);
		PKol35.SetActive(false);
		PKol36.SetActive(false);
		Updater ();
	}
	//закрыть панель колодок
	public void CloseBuyKolPanel () {
		PanelBuyKol.SetActive (false);
		CloseAllKol ();
		NKol1.SetActive (false);
		NKol2.SetActive (false);
		NKol3.SetActive (false);
		NKol4.SetActive (false);
		NKol5.SetActive (false);
		NKol6.SetActive (false);
		NKol7.SetActive (false);
		NKol8.SetActive (false);
		NKol9.SetActive (false);
		NKol10.SetActive (false);
		NKol11.SetActive (false);
		NKol12.SetActive (false);
		NKol13.SetActive (false);
		NKol14.SetActive (false);
		NKol15.SetActive (false);
		NKol16.SetActive (false);
		NKol17.SetActive (false);
		NKol18.SetActive (false);
		NKol19.SetActive (false);
		NKol20.SetActive (false);
		NKol21.SetActive (false);
		NKol22.SetActive (false);
		NKol23.SetActive (false);
		NKol24.SetActive (false);
		NKol25.SetActive (false);
		NKol26.SetActive (false);
		NKol27.SetActive (false);
		NKol28.SetActive (false);
		NKol29.SetActive (false);
		NKol30.SetActive (false);
		NKol31.SetActive (false);
		NKol32.SetActive (false);
		NKol34.SetActive(false);
		NKol35.SetActive(false);
		NKol36.SetActive(false);
		Updater ();
		BBuyKol.SetActive (false);
		BBoughtKol.SetActive (false);
	}


	//показать отдел баков
	public void ShowBak () {
		PanelBuyBak.SetActive (true);
		switch(carnumber) {
		case 1:
		case 8:
		case 9:
		case 10:
            case 54:
                NBak1.SetActive (true);
			NBak2.SetActive (true);
			break;
		case 2:
		case 11:
		case 12:
		case 13:
            case 55:
                NBak3.SetActive (true);
			NBak4.SetActive (true);
			break;
		case 3:
            case 50:
            case 51:
            case 52:
            case 53:
                NBak5.SetActive (true);
			NBak6.SetActive (true);
			break;
		case 4:
		case 14:
		case 15:
		case 16:
            case 56:
                NBak7.SetActive (true);
			NBak8.SetActive (true);
			break;
		case 5:
		case 17:
		case 18:
			NBak9.SetActive (true);
			NBak10.SetActive (true);
			break;
		case 6:
		case 19:
		case 20:
			NBak11.SetActive (true);
			NBak12.SetActive (true);
			break;
		case 7:
		case 21:
		case 22:
			NBak13.SetActive (true);
			NBak14.SetActive (true);
			break;
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
			NBak15.SetActive (true);
			NBak16.SetActive (true);
			break;
		case 28:
		case 29:
		case 30:
		case 31:
		case 32:
			NBak17.SetActive (true);
			NBak18.SetActive (true);
			break;
		case 33:
		case 34:
		case 35:
		case 36:
		case 37:
		case 38:
			NBak19.SetActive (true);
			NBak20.SetActive (true);
			break;
		case 39:
		case 40:
		case 41:
		case 42:
			NBak21.SetActive (true);
			NBak22.SetActive (true);
			break;
		case 43:
			NBak23.SetActive (true);
			NBak24.SetActive (true);
			break;
		case 44:
			NBak21.SetActive (true);
			NBak22.SetActive (true);
			break;
		case 45:
			NBak23.SetActive (true);
			NBak24.SetActive (true);
			break;
		case 46:
			NBak25.SetActive (true);
			NBak26.SetActive (true);
			break;
		case 47:
			NBak27.SetActive (true);
			NBak28.SetActive (true);
			break;
		case 48:
			NBak29.SetActive (true);
			NBak30.SetActive (true);
			break;
		case 49:
			NBak31.SetActive (true);
			NBak32.SetActive (true);
			break;
		case 57:
			NBak34.SetActive(true);
			NBak35.SetActive(true);
			break;
		}
		Updater ();
	}

	//vibrat bak
	public void ShowNbak (int a) {
		switch (a) {
		case 1:
			b = 1;
			CloseAllBak ();
			PBak1.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 2:
			b = 2;
			CloseAllBak ();
			PBak2.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 3:
			b = 1;
			CloseAllBak ();
			PBak3.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 4:
			b = 2;
			CloseAllBak ();
			PBak4.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 5:
			b = 1;
			CloseAllBak ();
			PBak5.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 6:
			b = 2;
			CloseAllBak ();
			PBak6.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 7:
			b = 1;
			CloseAllBak ();
			PBak7.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 8:
			b = 2;
			CloseAllBak ();
			PBak8.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 9:
			b = 1;
			CloseAllBak ();
			PBak9.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 10:
			b = 2;
			CloseAllBak ();
			PBak10.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 11:
			b = 1;
			CloseAllBak ();
			PBak11.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 12:
			b = 2;
			CloseAllBak ();
			PBak12.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 13:
			b = 1;
			CloseAllBak ();
			PBak13.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 14:
			b = 2;
			CloseAllBak ();
			PBak14.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 15:
			b = 1;
			CloseAllBak ();
			PBak15.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 16:
			b = 2;
			CloseAllBak ();
			PBak16.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 17:
			b = 1;
			CloseAllBak ();
			PBak17.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 18:
			b = 2;
			CloseAllBak ();
			PBak18.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 19:
			b = 1;
			CloseAllBak ();
			PBak19.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 20:
			b = 2;
			CloseAllBak ();
			PBak20.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 21:
			b = 1;
			CloseAllBak ();
			PBak21.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 22:
			b = 2;
			CloseAllBak ();
			PBak22.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 23:
			b = 1;
			CloseAllBak ();
			PBak23.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 24:
			b = 2;
			CloseAllBak ();
			PBak24.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 25:
			b = 1;
			CloseAllBak ();
			PBak25.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 26:
			b = 2;
			CloseAllBak ();
			PBak26.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 27:
			b = 1;
			CloseAllBak ();
			PBak27.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 28:
			b = 2;
			CloseAllBak ();
			PBak28.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 29:
			b = 1;
			CloseAllBak ();
			PBak29.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 30:
			b = 2;
			CloseAllBak ();
			PBak30.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 31:
			b = 1;
			CloseAllBak ();
			PBak31.SetActive (true);
			switch (bak) {
			case 1:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 32:
			b = 2;
			CloseAllBak ();
			PBak32.SetActive (true);
			switch (bak) {
			case 2:
				BBoughtBak.SetActive (true);
				BBuyBak.SetActive (false);
				break;
			default:
				BBuyBak.SetActive (true);
				BBoughtBak.SetActive (false);
				break;
			}
			break;
		case 34:
				b = 1;
				CloseAllBak();
				PBak34.SetActive(true);
				switch (bak)
				{
					case 1:
						BBoughtBak.SetActive(true);
						BBuyBak.SetActive(false);
						break;
					default:
						BBuyBak.SetActive(true);
						BBoughtBak.SetActive(false);
						break;
				}
				break;
			case 35:
				b = 2;
				CloseAllBak();
				PBak35.SetActive(true);
				switch (bak)
				{
					case 2:
						BBoughtBak.SetActive(true);
						BBuyBak.SetActive(false);
						break;
					default:
						BBuyBak.SetActive(true);
						BBoughtBak.SetActive(false);
						break;
				}
				break;
		}
		Updater ();
	}
	//купить бак
	public void BuyNewBak () {
		bak = b;
		switch (b) {
		case 1:
			switch (carnumber) {
			case 1:
			case 8:
			case 9:
			case 10:
                    case 54:
						if (Main.Money >= 1000)
						{
							Main.Money -= 1000;
							maxFuel = 90f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}                
				break;
			case 2:
			case 11:
			case 12:
			case 13:
                    case 55:
						if (Main.Money >= 1000)
						{
							Main.Money -= 1000;
							maxFuel = 80f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 3:
                    case 50:
                    case 51:
                    case 52:
                    case 53:
						if (Main.Money >= 1000)
						{
							Main.Money -= 1000;
							maxFuel = 120f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 4:
			case 14:
			case 15:
			case 16:
                    case 56:
						if (Main.Money >= 2000)
						{
							Main.Money -= 2000;
							maxFuel = 150f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 5:
			case 17:
			case 18:
						if (Main.Money >= 2000)
						{
							Main.Money -= 2000;
							maxFuel = 170f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 6:
			case 19:
			case 20:
						if (Main.Money >= 5000)
						{
							Main.Money -= 5000;
							maxFuel = 250f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 7:
			case 21:
			case 22:
						if (Main.Money >= 2000)
						{
							Main.Money -= 2000;
							maxFuel = 200f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
						if (Main.Money >= 7000)
						{
							Main.Money -= 7000;
							maxFuel = 550f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
						if (Main.Money >= 7000)
						{
							Main.Money -= 7000;
							maxFuel = 600f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
						if (Main.Money >= 20000)
						{
							Main.Money -= 20000;
							maxFuel = 850f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 39:
			case 40:
			case 41:
			case 42:
						if (Main.Money >= 20000)
						{
							Main.Money -= 20000;
							maxFuel = 1350f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 43:
				Main.Money -= 2000;
				maxFuel = 80f;
				fuel = maxFuel;
				break;
			case 44:
				Main.Money -= 5000;
				maxFuel = 100f;
				fuel = maxFuel;
				break;
			case 45:
				Main.Money -= 15000;
				maxFuel = 150f;
				fuel = maxFuel;
				break;
			case 46:
				Main.Money -= 15000;
				maxFuel = 150f;
				fuel = maxFuel;
				break;
			case 47:
				Main.Money -= 15000;
				maxFuel = 150f;
				fuel = maxFuel;
				break;
			case 48:
				Main.Money -= 40000;
				maxFuel = 400f;
				fuel = maxFuel;
				break;
			case 49:
				Main.Money -= 40000;
				maxFuel = 400f;
				fuel = maxFuel;
				break;
			case 57:
				if (Main.Money >= 1000)
				{
					Main.Money -= 1000;
					maxFuel = 90f;
					fuel = maxFuel;
				}
				else
				{
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
				}
			break;
		case 2:
			switch (carnumber) {
			case 1:
			case 8:
			case 9:
			case 10:
                    case 54:
						if (Main.Money >= 2000)
						{
							Main.Money -= 2000;
							maxFuel = 120f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 2:
			case 11:
			case 12:
			case 13:
                    case 55:
						if (Main.Money >= 2000)
						{
							Main.Money -= 2000;
							maxFuel = 110f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 3:
                    case 50:
                    case 51:
                    case 52:
                    case 53:
						if (Main.Money >= 2000)
						{
							Main.Money -= 2000;
							maxFuel = 150f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 4:
			case 14:
			case 15:
			case 16:
                    case 56:
						if (Main.Money >= 5000)
						{
							Main.Money -= 5000;
							maxFuel = 200f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 5:
			case 17:
			case 18:
						if (Main.Money >= 5000)
						{
							Main.Money -= 5000;
							maxFuel = 220f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 6:
			case 19:
			case 20:
						if (Main.Money >= 10000)
						{
							Main.Money -= 10000;
							maxFuel = 300f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 7:
			case 21:
			case 22:
						if (Main.Money >= 10000)
						{
							Main.Money -= 10000;
							maxFuel = 300f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
						if (Main.Money >= 20000)
						{
							Main.Money -= 20000;
							maxFuel = 700f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
						if (Main.Money >= 20000)
						{
							Main.Money -= 20000;
							maxFuel = 750f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
						if (Main.Money >= 35000)
						{
							Main.Money -= 35000;
							maxFuel = 1000f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 39:
			case 40:
			case 41:
			case 42:
						if (Main.Money >= 35000)
						{
							Main.Money -= 35000;
							maxFuel = 1500f;
							fuel = maxFuel;
						}
						else {
							NotM++;
							NotMoney.SetActive(true);
							Updater();
						}
				break;
			case 43:
				Main.Money -= 5000;
				maxFuel = 100f;
				fuel = maxFuel;
				break;
			case 44:
				Main.Money -= 10000;
				maxFuel = 120f;
				fuel = maxFuel;
				break;
			case 45:
				Main.Money -= 20000;
				maxFuel = 200f;
				fuel = maxFuel;
				break;
			case 46:
				Main.Money -= 20000;
				maxFuel = 200f;
				fuel = maxFuel;
				break;
			case 47:
				Main.Money -= 20000;
				maxFuel = 200f;
				fuel = maxFuel;
				break;
			case 48:
				Main.Money -= 50000;
				maxFuel = 500f;
				fuel = maxFuel;
				break;
			case 49:
				Main.Money -= 50000;
				maxFuel = 500f;
				fuel = maxFuel;
				break;
			case 57:
				if (Main.Money >= 2000)
				{
					Main.Money -= 2000;
					maxFuel = 120f;
					fuel = maxFuel;
				}
				else
				{
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
				}
			break;
		}
		if (NotM > 0)
		{
			BBoughtBak.SetActive(false);
			BBuyBak.SetActive(true);
			SetSTO();
			Updater();
		}
		else
		{
			BBoughtBak.SetActive(true);
			BBuyBak.SetActive(false);
			SetSTO();
			Updater();
		}
		
	}

	//закрыть панели баков
	void CloseAllBak () {
		PBak1.SetActive (false);
		PBak2.SetActive (false);
		PBak3.SetActive (false);
		PBak4.SetActive (false);
		PBak5.SetActive (false);
		PBak6.SetActive (false);
		PBak7.SetActive (false);
		PBak8.SetActive (false);
		PBak9.SetActive (false);
		PBak10.SetActive (false);
		PBak11.SetActive (false);
		PBak12.SetActive (false);
		PBak13.SetActive (false);
		PBak14.SetActive (false);
		PBak15.SetActive (false);
		PBak16.SetActive (false);
		PBak17.SetActive (false);
		PBak18.SetActive (false);
		PBak19.SetActive (false);
		PBak20.SetActive (false);
		PBak21.SetActive (false);
		PBak22.SetActive (false);
		PBak23.SetActive (false);
		PBak24.SetActive (false);
		PBak25.SetActive (false);
		PBak26.SetActive (false);
		PBak27.SetActive (false);
		PBak28.SetActive (false);
		PBak29.SetActive (false);
		PBak30.SetActive (false);
		PBak31.SetActive (false);
		PBak32.SetActive (false);
		PBak34.SetActive(false);
		PBak35.SetActive(false);
		Updater ();
	}

	public void CloseBuyBakPanel () {
		PanelBuyBak.SetActive (false);
		CloseAllBak ();
		NBak1.SetActive (false);
		NBak2.SetActive (false);
		NBak3.SetActive (false);
		NBak4.SetActive (false);
		NBak5.SetActive (false);
		NBak6.SetActive (false);
		NBak7.SetActive (false);
		NBak8.SetActive (false);
		NBak9.SetActive (false);
		NBak10.SetActive (false);
		NBak11.SetActive (false);
		NBak12.SetActive (false);
		NBak13.SetActive (false);
		NBak14.SetActive (false);
		NBak15.SetActive (false);
		NBak16.SetActive (false);
		NBak17.SetActive (false);
		NBak18.SetActive (false);
		NBak19.SetActive (false);
		NBak20.SetActive (false);
		NBak21.SetActive (false);
		NBak22.SetActive (false);
		NBak23.SetActive (false);
		NBak24.SetActive (false);
		NBak25.SetActive (false);
		NBak26.SetActive (false);
		NBak27.SetActive (false);
		NBak28.SetActive (false);
		NBak29.SetActive (false);
		NBak30.SetActive (false);
		NBak31.SetActive (false);
		NBak32.SetActive (false);
		NBak34.SetActive(false);
		NBak35.SetActive(false);
		Updater ();
		BBuyBak.SetActive (false);
		BBoughtBak.SetActive (false);
	}


	//показать отдел рессоров
	public void ShowRes () {
		PanelBuyRessor.SetActive (true);
		switch(carnumber) {
		case 1:
		case 8:
		case 9:
		case 10:
            case 54:
                NRes1.SetActive (true);
			NRes2.SetActive (true);
			break;
		case 2:
		case 11:
		case 12:
		case 13:
            case 55:
                NRes3.SetActive (true);
			NRes4.SetActive (true);
			break;
		case 3:
            case 50:
            case 51:
            case 52:
            case 53:
                NRes5.SetActive (true);
			NRes6.SetActive (true);
			break;
		case 4:
		case 14:
		case 15:
		case 16:
            case 56:
                NRes7.SetActive (true);
			NRes8.SetActive (true);
			break;
		case 5:
		case 17:
		case 18:
			NRes9.SetActive (true);
			NRes10.SetActive (true);
			break;
		case 6:
		case 19:
		case 20:
			NRes11.SetActive (true);
			NRes12.SetActive (true);
			break;
		case 7:
		case 21:
		case 22:
			NRes13.SetActive (true);
			NRes14.SetActive (true);
			break;
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
			NRes15.SetActive (true);
			NRes16.SetActive (true);
			break;
		case 28:
		case 29:
		case 30:
		case 31:
		case 32:
			NRes17.SetActive (true);
			NRes18.SetActive (true);
			break;
		case 33:
		case 34:
		case 35:
		case 36:
		case 37:
		case 38:
			NRes19.SetActive (true);
			NRes20.SetActive (true);
			break;
		case 39:
		case 40:
		case 41:
		case 42:
			NRes21.SetActive (true);
			NRes22.SetActive (true);
			break;
		}
		Updater ();
	}

	public void ShowNres (int a) {
		switch (a) {
		case 1:
			r = 1;
			CloseAllRes ();
			PRes1.SetActive (true);
			switch (res) {
			case 1:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 2:
			r = 2;
			CloseAllRes ();
			PRes2.SetActive (true);
			switch (res) {
			case 2:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 3:
			r = 1;
			CloseAllRes ();
			PRes3.SetActive (true);
			switch (res) {
			case 1:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 4:
			r = 2;
			CloseAllRes ();
			PRes4.SetActive (true);
			switch (res) {
			case 2:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 5:
			r = 1;
			CloseAllRes ();
			PRes5.SetActive (true);
			switch (res) {
			case 1:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 6:
			r = 2;
			CloseAllRes ();
			PRes6.SetActive (true);
			switch (res) {
			case 2:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 7:
			r = 1;
			CloseAllRes ();
			PRes7.SetActive (true);
			switch (res) {
			case 1:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 8:
			r = 2;
			CloseAllRes ();
			PRes8.SetActive (true);
			switch (res) {
			case 2:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 9:
			r = 1;
			CloseAllRes ();
			PRes9.SetActive (true);
			switch (res) {
			case 1:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 10:
			r = 2;
			CloseAllRes ();
			PRes10.SetActive (true);
			switch (res) {
			case 2:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 11:
			r = 1;
			CloseAllRes ();
			PRes11.SetActive (true);
			switch (res) {
			case 1:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 12:
			r = 2;
			CloseAllRes ();
			PRes12.SetActive (true);
			switch (res) {
			case 2:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 13:
			r = 1;
			CloseAllRes ();
			PRes13.SetActive (true);
			switch (res) {
			case 1:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 14:
			r = 2;
			CloseAllRes ();
			PRes14.SetActive (true);
			switch (res) {
			case 2:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 15:
			r = 1;
			CloseAllRes ();
			PRes15.SetActive (true);
			switch (res) {
			case 1:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 16:
			r = 2;
			CloseAllRes ();
			PRes16.SetActive (true);
			switch (res) {
			case 2:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 17:
			r = 1;
			CloseAllRes ();
			PRes17.SetActive (true);
			switch (res) {
			case 1:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 18:
			r = 2;
			CloseAllRes ();
			PRes18.SetActive (true);
			switch (res) {
			case 2:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 19:
			r = 1;
			CloseAllRes ();
			PRes19.SetActive (true);
			switch (res) {
			case 1:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 20:
			r = 2;
			CloseAllRes ();
			PRes20.SetActive (true);
			switch (res) {
			case 2:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 21:
			r = 1;
			CloseAllRes ();
			PRes21.SetActive (true);
			switch (res) {
			case 1:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		case 22:
			r = 2;
			CloseAllRes ();
			PRes22.SetActive (true);
			switch (res) {
			case 2:
				BBoughtRes.SetActive (true);
				BBuyRes.SetActive (false);
				break;
			default:
				BBuyRes.SetActive (true);
				BBoughtRes.SetActive (false);
				break;
			}
			break;
		}
		Updater ();
	}

	public void BuyNewRes () {
		res = r;
		switch (r) {
		case 1:
			switch (carnumber) {
			case 1:
			case 8:
			case 9:
			case 10:
                    case 54:
                        Main.Money -= 1000;
				carrying = 0.8f;
				break;
			case 2:
			case 11:
			case 12:
			case 13:
                    case 55:
                        Main.Money -= 2000;
				carrying = 1.1f;
				break;
			case 3:
                    case 50:
                    case 51:
                    case 52:
                    case 53:
                        Main.Money -= 5000;
				carrying = 2.5f;
				break;
			case 4:
			case 14:
			case 15:
			case 16:
                    case 56:
                        Main.Money -= 5000;
				carrying = 2f;
				break;
			case 5:
			case 17:
			case 18:
				Main.Money -= 15000;
				carrying = 5f;
				break;
			case 6:
			case 19:
			case 20:
				Main.Money -= 20000;
				carrying = 7f;
				break;
			case 7:
			case 21:
			case 22:
				Main.Money -= 20000;
				carrying = 1f;
				break;
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
				Main.Money -= 30000;
				carrying = 10f;
				break;
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
				Main.Money -= 40000;
				carrying = 16.5f;
				break;
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
				Main.Money -= 30000;
				carrying = 2f;
				break;
			case 39:
			case 40:
			case 41:
			case 42:
				Main.Money -= 40000;
				carrying = 2f;
				break;
			}
			break;
		case 2:
			switch (carnumber) {
			case 1:
			case 8:
			case 9:
			case 10:
                    case 54:
                        Main.Money -= 2000;
				carrying = 1f;
				break;
			case 2:
			case 11:
			case 12:
			case 13:
                    case 55:
                        Main.Money -= 5000;
				carrying = 1.5f;
				break;
			case 3:
                    case 50:
                    case 51:
                    case 52:
                    case 53:
                        Main.Money -= 10000;
				carrying = 3f;
				break;
			case 4:
			case 14:
			case 15:
			case 16:
                    case 56:
                        Main.Money -= 10000;
				carrying = 2.5f;
				break;
			case 5:
			case 17:
			case 18:
				Main.Money -= 20000;
				carrying = 5.5f;
				break;
			case 6:
			case 19:
			case 20:
				Main.Money -= 25000;
				carrying = 8f;
				break;
			case 7:
			case 21:
			case 22:
				Main.Money -= 25000;
				carrying = 2f;
				break;
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
				Main.Money -= 40000;
				carrying = 12f;
				break;
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
				Main.Money -= 50000;
				carrying = 19.5f;
				break;
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
				Main.Money -= 40000;
				carrying = 4f;
				break;
			case 39:
			case 40:
			case 41:
			case 42:
				Main.Money -= 50000;
				carrying = 5f;
				break;
			}
			break;
		}
		BBoughtRes.SetActive (true);
		BBuyRes.SetActive (false);
		SetSTO ();
		Updater ();
	}

	void CloseAllRes () {
		PRes1.SetActive (false);
		PRes2.SetActive (false);
		PRes3.SetActive (false);
		PRes4.SetActive (false);
		PRes5.SetActive (false);
		PRes6.SetActive (false);
		PRes7.SetActive (false);
		PRes8.SetActive (false);
		PRes9.SetActive (false);
		PRes10.SetActive (false);
		PRes11.SetActive (false);
		PRes12.SetActive (false);
		PRes13.SetActive (false);
		PRes14.SetActive (false);
		PRes15.SetActive (false);
		PRes16.SetActive (false);
		PRes17.SetActive (false);
		PRes18.SetActive (false);
		PRes19.SetActive (false);
		PRes20.SetActive (false);
		PRes21.SetActive (false);
		PRes22.SetActive (false);
		Updater ();
	}

	public void CloseResBuyPanel () {
		PanelBuyRessor.SetActive (false);
		CloseAllRes ();
		NRes1.SetActive (false);
		NRes2.SetActive (false);
		NRes3.SetActive (false);
		NRes4.SetActive (false);
		NRes5.SetActive (false);
		NRes6.SetActive (false);
		NRes7.SetActive (false);
		NRes8.SetActive (false);
		NRes9.SetActive (false);
		NRes10.SetActive (false);
		NRes11.SetActive (false);
		NRes12.SetActive (false);
		NRes13.SetActive (false);
		NRes14.SetActive (false);
		NRes15.SetActive (false);
		NRes16.SetActive (false);
		NRes17.SetActive (false);
		NRes18.SetActive (false);
		NRes19.SetActive (false);
		NRes20.SetActive (false);
		NRes21.SetActive (false);
		NRes22.SetActive (false);
		Updater ();
		BBuyRes.SetActive (false);
		BBoughtRes.SetActive (false);
	}



	public void ShowMotors () {
		PanelBuyMotor.SetActive (true);
		switch (Main.CarNumber) {
		case 1:
		case 8:
		case 9:
		case 10:
            case 54:
                NMot1.SetActive (true);
			NMot2.SetActive (true);
			NMot3.SetActive (true);
			break;
		case 2:
		case 11:
		case 12:
		case 13:
            case 55:
                NMot4.SetActive (true);
			NMot5.SetActive (true);
			NMot6.SetActive (true);
			break;
		case 3:
            case 50:
            case 51:
            case 52:
            case 53:
                NMot7.SetActive (true);
                NMot8.SetActive(true);
                NMot9.SetActive(true);
                break;
		case 4:
		case 14:
		case 15:
		case 16:
            case 56:
                NMot10.SetActive (true);
			NMot11.SetActive (true);
			NMot12.SetActive (true);
			break;
		case 5:
		case 17:
		case 18:
			NMot13.SetActive (true);
			NMot14.SetActive (true);
			NMot15.SetActive (true);
			break;
		case 6:
		case 19:
		case 20:
			NMot16.SetActive (true);
			NMot17.SetActive (true);
			NMot18.SetActive (true);
			break;
		case 7:
		case 21:
		case 22:
			NMot19.SetActive (true);
			NMot20.SetActive (true);
			NMot21.SetActive (true);
			break;
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
			NMot22.SetActive (true);
			NMot23.SetActive (true);
            NMot24.SetActive(true);
            break;
		case 28:
		case 29:
		case 30:
		case 31:
		case 32:
            NMot22.SetActive(true);
            NMot23.SetActive(true);
            NMot24.SetActive(true);
            break;
		case 33:
		case 34:
		case 35:
		case 36:
		case 37:
		case 38:
			NMot25.SetActive (true);
			NMot26.SetActive (true);
            NMot27.SetActive(true);
            break;
		case 39:
		case 40:
		case 41:
		case 42:
			NMot28.SetActive (true);
			NMot29.SetActive (true);
            NMot30.SetActive(true);
            break;
		case 43:
			NMot18.SetActive (true);
			NMot20.SetActive (true);
			NMot21.SetActive (true);
			break;
		case 44:
			NMot19.SetActive (true);
			NMot21.SetActive (true);
			NMot22.SetActive (true);
			break;
		case 45:
			NMot23.SetActive (true);
			NMot26.SetActive (true);
			NMot28.SetActive (true);
			break;
		case 46:
			NMot24.SetActive (true);
			NMot27.SetActive (true);
			NMot29.SetActive (true);
			break;
		case 47:
			NMot25.SetActive (true);
			NMot27.SetActive (true);
			NMot29.SetActive (true);
			break;
		case 48:
			NMot30.SetActive (true);
			NMot31.SetActive (true);
			NMot32.SetActive (true);
			break;
		case 49:
			NMot33.SetActive (true);
			break;
		case 57:
			NMot34.SetActive(true);
			NMot35.SetActive(true);
			NMot36.SetActive(true);
				break;
		}
		Updater ();
	}

	public void ShowNmot (int a) {
		switch (a) {
		case 1:
			i = a;
			CloseAllMotor ();
			PMot1.SetActive (true);
			switch (dvig) {
			case 1: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 2:
			i = a;
			CloseAllMotor ();
			PMot2.SetActive (true);
			switch (dvig) {
			case 2: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 3:
			i = a;
			CloseAllMotor ();
			PMot3.SetActive (true);
			switch (dvig) {
			case 3: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 4:
			i = a;
			CloseAllMotor ();
			PMot4.SetActive (true);
			switch (dvig) {
			case 4: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 5:
			i = a;
			CloseAllMotor ();
			PMot5.SetActive (true);
			switch (dvig) {
			case 5: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 6:
			i = a;
			CloseAllMotor ();
			PMot6.SetActive (true);
			switch (dvig) {
			case 6: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 7:
			i = a;
			CloseAllMotor ();
			PMot7.SetActive (true);
			switch (dvig) {
			case 7: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 8:
			i = a;
			CloseAllMotor ();
			PMot8.SetActive (true);
			switch (dvig) {
			case 8: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 9:
			i = a;
			CloseAllMotor ();
			PMot9.SetActive (true);
			switch (dvig) {
			case 9: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 10:
			i = a;
			CloseAllMotor ();
			PMot10.SetActive (true);
			switch (dvig) {
			case 10: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 11:
			i = a;
			CloseAllMotor ();
			PMot11.SetActive (true);
			switch (dvig) {
			case 11: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 12:
			i = a;
			CloseAllMotor ();
			PMot12.SetActive (true);
			switch (dvig) {
			case 12: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 13:
			i = a;
			CloseAllMotor ();
			PMot13.SetActive (true);
			switch (dvig) {
			case 13: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			} 
			break;
		case 14:
			i = a;
			CloseAllMotor ();
			PMot14.SetActive (true);
			switch (dvig) {
			case 14: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 15:
			i = a;
			CloseAllMotor ();
			PMot15.SetActive (true);
			switch (dvig) {
			case 15: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 16:
			i = a;
			CloseAllMotor ();
			PMot16.SetActive (true);
			switch (dvig) {
			case 16: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 17:
			i = a;
			CloseAllMotor ();
			PMot17.SetActive (true);
			switch (dvig) {
			case 17: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 18:
			i = a;
			CloseAllMotor ();
			PMot18.SetActive (true);
			switch (dvig) {
			case 18: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 19:
			i = a;
			CloseAllMotor ();
			PMot19.SetActive (true);
			switch (dvig) {
			case 19: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 20:
			i = a;
			CloseAllMotor ();
			PMot20.SetActive (true);
			switch (dvig) {
			case 20: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 21:
			i = a;
			CloseAllMotor ();
			PMot21.SetActive (true);
			switch (dvig) {
			case 21: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 22:
			i = a;
			CloseAllMotor ();
			PMot22.SetActive (true);
			switch (dvig) {
			case 22: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 23:
			i = a;
			CloseAllMotor ();
			PMot23.SetActive (true);
			switch (dvig) {
			case 23: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 24:
			i = a;
			CloseAllMotor ();
			PMot24.SetActive (true);
			switch (dvig) {
			case 24: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 25:
			i = a;
			CloseAllMotor ();
			PMot25.SetActive (true);
			switch (dvig) {
			case 25: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 26:
			i = a;
			CloseAllMotor ();
			PMot26.SetActive (true);
			switch (dvig) {
			case 26: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 27:
			i = a;
			CloseAllMotor ();
			PMot27.SetActive (true);
			switch (dvig) {
			case 27: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 28:
			i = a;
			CloseAllMotor ();
			PMot28.SetActive (true);
			switch (dvig) {
			case 28: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 29:
			i = a;
			CloseAllMotor ();
			PMot29.SetActive (true);
			switch (dvig) {
			case 29: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 30:
			i = a;
			CloseAllMotor ();
			PMot30.SetActive (true);
			switch (dvig) {
			case 30: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 31:
			i = a;
			CloseAllMotor ();
			PMot31.SetActive (true);
			switch (dvig) {
			case 31: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 32:
			i = a;
			CloseAllMotor ();
			PMot32.SetActive (true);
			switch (dvig) {
			case 32: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 33:
			i = a;
			CloseAllMotor ();
			PMot33.SetActive (true);
			switch (dvig) {
			case 33: 
				BBought.SetActive (true);
				BBuy.SetActive (false);
				break;
			default:
				BBuy.SetActive (true);
				BBought.SetActive (false);
				break;
			}
			break;
		case 34:
				i = a;
				CloseAllMotor();
				PMot34.SetActive(true);
				switch (dvig)
				{
					case 34:
						BBought.SetActive(true);
						BBuy.SetActive(false);
						break;
					default:
						BBuy.SetActive(true);
						BBought.SetActive(false);
						break;
				}
				break;
			case 35:
				i = a;
				CloseAllMotor();
				PMot35.SetActive(true);
				switch (dvig)
				{
					case 35:
						BBought.SetActive(true);
						BBuy.SetActive(false);
						break;
					default:
						BBuy.SetActive(true);
						BBought.SetActive(false);
						break;
				}
				break;
			case 36:
				i = a;
				CloseAllMotor();
				PMot36.SetActive(true);
				switch (dvig)
				{
					case 36:
						BBought.SetActive(true);
						BBuy.SetActive(false);
						break;
					default:
						BBuy.SetActive(true);
						BBought.SetActive(false);
						break;
				}
				break;
		}
		Updater ();
	}

	void CloseAllMotor () {
		PMot1.SetActive (false);
		PMot2.SetActive (false);
		PMot3.SetActive (false);
		PMot4.SetActive (false);
		PMot5.SetActive (false);
		PMot6.SetActive (false);
		PMot7.SetActive (false);
		PMot8.SetActive (false);
		PMot9.SetActive (false);
		PMot10.SetActive (false);
		PMot11.SetActive (false);
		PMot12.SetActive (false);
		PMot13.SetActive (false);
		PMot14.SetActive (false);
		PMot15.SetActive (false);
		PMot16.SetActive (false);
		PMot17.SetActive (false);
		PMot18.SetActive (false);
		PMot19.SetActive (false);
		PMot20.SetActive (false);
		PMot21.SetActive (false);
		PMot22.SetActive (false);
		PMot23.SetActive (false);
		PMot24.SetActive (false);
		PMot25.SetActive (false);
		PMot26.SetActive (false);
		PMot27.SetActive (false);
		PMot28.SetActive (false);
		PMot29.SetActive (false);
		PMot30.SetActive (false);
		PMot31.SetActive (false);
		PMot32.SetActive (false);
		PMot33.SetActive (false);
		PMot34.SetActive(false);
		PMot35.SetActive(false);
		PMot36.SetActive(false);
		Updater ();
	}

	public void CloseBuyMotorPanel () {
		PanelBuyMotor.SetActive (false);
		CloseAllMotor ();
		NMot1.SetActive (false);
		NMot2.SetActive (false);
		NMot3.SetActive (false);
		NMot4.SetActive (false);
		NMot5.SetActive (false);
		NMot6.SetActive (false);
		NMot7.SetActive (false);
		NMot8.SetActive (false);
		NMot9.SetActive (false);
		NMot10.SetActive (false);
		NMot11.SetActive (false);
		NMot12.SetActive (false);
		NMot13.SetActive (false);
		NMot14.SetActive (false);
		NMot15.SetActive (false);
		NMot16.SetActive (false);
		NMot17.SetActive (false);
		NMot18.SetActive (false);
		NMot19.SetActive (false);
		NMot20.SetActive (false);
		NMot21.SetActive (false);
		NMot22.SetActive (false);
		NMot23.SetActive (false);
		NMot24.SetActive (false);
		NMot25.SetActive (false);
		NMot26.SetActive (false);
		NMot27.SetActive (false);
		NMot28.SetActive (false);
		NMot29.SetActive (false);
		NMot30.SetActive (false);
		NMot31.SetActive (false);
		NMot32.SetActive (false);
		NMot33.SetActive (false);
		NMot34.SetActive(false);
		NMot35.SetActive(false);
		NMot36.SetActive(false);
		Updater ();
		BBuy.SetActive (false);
		BBought.SetActive (false);

	}
	

	public void BuyNewMotor () {
		dvig = i;
		switch (i) {
		case 1:
				if(Main.Money >= 1000) { 
			Main.Money -= 1000;
			maxdamage = 8;
			damage = maxdamage;
			toplivo = "B";
			maxSpeed = -1200f;
			maxAcceleration = 220f;
			acceleration = maxAcceleration;
			motorResMax = 5000f;
			motorResCurr = motorResMax;
				}
				else
				{
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
		case 2:
				if(Main.Money >= 1500) {
					Main.Money -= 1500;
					maxdamage = 7;
					damage = maxdamage;
					toplivo = "B";
					maxSpeed = -1400f;
					maxAcceleration = 320f;
					acceleration = maxAcceleration;
					motorResMax = 8000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
			
			break;
			case 3:
				if (Main.Money >= 3000)
				{
					Main.Money -= 3000;
					maxdamage = 10;
					damage = maxdamage;
					toplivo = "G";
					maxSpeed = -1600f;
					maxAcceleration = 280f;
					acceleration = maxAcceleration;
					motorResMax = 10000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 4:
				if (Main.Money >= 7000)
				{
					Main.Money -= 7000;
					maxdamage = 15;
					damage = maxdamage;
					toplivo = "B";
					maxSpeed = -1600f;
					maxAcceleration = 280f;
					acceleration = maxAcceleration;
					motorResMax = 6000f;
					motorResCurr = motorResMax;
				}
				else
				{
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 5:
				if (Main.Money >= 10000)
				{
					Main.Money -= 10000;
					maxdamage = 14;
					damage = maxdamage;
					toplivo = "B";
					maxSpeed = -2000f;
					maxAcceleration = 360f;
					acceleration = maxAcceleration;
					motorResMax = 7000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 6:
				if (Main.Money >= 22000)
				{
					Main.Money -= 22000;
					maxdamage = 20;
					damage = maxdamage;
					toplivo = "G";
					maxSpeed = -1800f;
					maxAcceleration = 320f;
					acceleration = maxAcceleration;
					motorResMax = 10000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 7:
				if (Main.Money >= 40000)
				{
					Main.Money -= 40000;
					maxdamage = 12;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -2400f;
					maxAcceleration = 600f;
					acceleration = maxAcceleration;
					motorResMax = 10000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 8:
				if (Main.Money >= 50000)
				{
					Main.Money -= 50000;
					maxdamage = 10;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -2800f;
					maxAcceleration = 700f;
					acceleration = maxAcceleration;
					motorResMax = 12000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 9:
				if (Main.Money >= 60000)
				{
					Main.Money -= 60000;
					maxdamage = 17;
					damage = maxdamage;
					toplivo = "M";
					maxSpeed = -2600f;
					maxAcceleration = 550f;
					acceleration = maxAcceleration;
					motorResMax = 12000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 10:
				if (Main.Money >= 60000)
				{
					Main.Money -= 35000;
					maxdamage = 25;
					damage = maxdamage;
					toplivo = "B";
					maxSpeed = -1200f;
					maxAcceleration = 220f;
					acceleration = maxAcceleration;
					motorResMax = 5000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 11:
				if (Main.Money >= 50000)
				{
					Main.Money -= 50000;
					maxdamage = 17;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -1400f;
					maxAcceleration = 240f;
					acceleration = maxAcceleration;
					motorResMax = 8000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 12:
				if (Main.Money >= 60000)
				{
					Main.Money -= 60000;
					maxdamage = 18;
					damage = maxdamage;
					toplivo = "B";
					maxSpeed = -1800f;
					maxAcceleration = 350f;
					acceleration = maxAcceleration;
					motorResMax = 10000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 13:
				if (Main.Money >= 40000)
				{
					Main.Money -= 40000;
					maxdamage = 15;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -1600f;
					maxAcceleration = 300f;
					acceleration = maxAcceleration;
					motorResMax = 8000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 14:
				if (Main.Money >= 50000)
				{
					Main.Money -= 50000;
					maxdamage = 13;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -1800f;
					maxAcceleration = 350f;
					acceleration = maxAcceleration;
					motorResMax = 12000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 15:
				if (Main.Money >= 70000)
				{
					Main.Money -= 70000;
					maxdamage = 18;
					damage = maxdamage;
					toplivo = "M";
					maxSpeed = -2000f;
					maxAcceleration = 350f;
					acceleration = maxAcceleration;
					motorResMax = 15000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 16:
				if (Main.Money >= 50000)
				{
					Main.Money -= 50000;
					maxdamage = 18;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -1600f;
					maxAcceleration = 260f;
					acceleration = maxAcceleration;
					motorResMax = 8000f;
					motorResCurr = motorResMax;
				}
				else{
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 17:
				if (Main.Money >= 65000)
				{
					Main.Money -= 65000;
					maxdamage = 15;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -1800f;
					acceleration = 300f;
					motorResMax = 11000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 18:
				if (Main.Money >= 90000)
				{
					Main.Money -= 90000;
					maxdamage = 20;
					damage = maxdamage;
					toplivo = "M";
					maxSpeed = -1800f;
					maxAcceleration = 280f;
					acceleration = maxAcceleration;
					motorResMax = 12000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 19:
				if (Main.Money >= 10000)
				{
					Main.Money -= 10000;
					maxdamage = 25;
					damage = maxdamage;
					toplivo = "B";
					maxSpeed = -1200f;
					maxAcceleration = 250f;
					acceleration = maxAcceleration;
					motorResMax = 3000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 20:
				if (Main.Money >= 15000)
				{
					Main.Money -= 15000;
					maxdamage = 18;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -1400f;
					maxAcceleration = 280f;
					acceleration = maxAcceleration;
					motorResMax = 6000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 21:
				if (Main.Money >= 20000)
				{
					Main.Money -= 20000;
					maxdamage = 14;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -1600f;
					maxAcceleration = 300f;
					acceleration = maxAcceleration;
					motorResMax = 10000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 22:
				if (Main.Money >= 70000)
				{
					Main.Money -= 70000;
					maxdamage = 30;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -1400f;
					maxAcceleration = 250f;
					acceleration = maxAcceleration;
					motorResMax = 10000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 23:
				if (Main.Money >= 90000)
				{
					Main.Money -= 90000;
					maxdamage = 25;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -1600f;
					maxAcceleration = 280f;
					acceleration = maxAcceleration;
					motorResMax = 12000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 24:
				if (Main.Money >= 140000)
				{
					Main.Money -= 140000;
					maxdamage = 35;
					damage = maxdamage;
					toplivo = "M";
					maxSpeed = -1800f;
					maxAcceleration = 250f;
					acceleration = maxAcceleration;
					motorResMax = 15000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 25:
				if (Main.Money >= 50000)
				{
					Main.Money -= 50000;
					maxdamage = 28;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -1600f;
					maxAcceleration = 300f;
					acceleration = maxAcceleration;
					motorResMax = 10000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 26:
				if (Main.Money >= 80000)
				{
					Main.Money -= 80000;
					maxdamage = 25;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -1800f;
					maxAcceleration = 350f;
					acceleration = maxAcceleration;
					motorResMax = 12000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 27:
				if (Main.Money >= 180000)
				{
					Main.Money -= 180000;
					maxdamage = 35;
					damage = maxdamage;
					toplivo = "M";
					maxSpeed = -2000f;
					maxAcceleration = 350f;
					acceleration = maxAcceleration;
					motorResMax = 15000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 28:
				if (Main.Money >= 90000)
				{
					Main.Money -= 90000;
					maxdamage = 40;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -2000f;
					maxAcceleration = 350f;
					acceleration = maxAcceleration;
					motorResMax = 8000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 29:
				if (Main.Money >= 120000)
				{
					Main.Money -= 120000;
					maxdamage = 35;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -2000f;
					maxAcceleration = 400f;
					acceleration = maxAcceleration;
					motorResMax = 10000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 30:
				if (Main.Money >= 200000)
				{
					Main.Money -= 200000;
					maxdamage = 50;
					damage = maxdamage;
					toplivo = "M";
					maxSpeed = -2200f;
					maxAcceleration = 450f;
					acceleration = maxAcceleration;
					motorResMax = 14000f;
					motorResCurr = motorResMax;
				}
				else {
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 31:
				Main.Money -= 70000;
				maxdamage = 27;
				damage = maxdamage;
				toplivo = "AI80";
				maxSpeed = -3426.3f;
				maxAcceleration = 950f;
				acceleration = maxAcceleration;
				motorResMax = 25000f;
				motorResCurr = motorResMax;
				break;
			case 32:
				Main.Money -= 85000;
				maxdamage = 29;
				damage = maxdamage;
				toplivo = "Dizel";
				maxSpeed = -3807f;
				maxAcceleration = 1050f;
				acceleration = maxAcceleration;
				motorResMax = 30000f;
				motorResCurr = motorResMax;
				break;
			case 33:
				Main.Money -= 70000;
				maxdamage = 33;
				damage = maxdamage;
				toplivo = "Dizel";
				maxSpeed = -3426.3f;
				maxAcceleration = 900f;
				acceleration = maxAcceleration;
				motorResMax = 18000f;
				motorResCurr = motorResMax;
				break;
			case 34:
				if (Main.Money >= 1000)
				{
					Main.Money -= 1000;
					maxdamage = 24;
					damage = maxdamage;
					toplivo = "B";
					maxSpeed = -800f;
					maxAcceleration = 220f;
					acceleration = maxAcceleration;
					motorResMax = 3000f;
					motorResCurr = motorResMax;
				}
				else
				{
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
			case 35:
				if (Main.Money >= 1500)
				{
					Main.Money -= 1500;
					maxdamage = 22;
					damage = maxdamage;
					toplivo = "B";
					maxSpeed = -1000f;
					maxAcceleration = 250f;
					acceleration = maxAcceleration;
					motorResMax = 4000f;
					motorResCurr = motorResMax;
				}
				else
				{
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}

				break;
			case 36:
				if (Main.Money >= 3000)
				{
					Main.Money -= 3000;
					maxdamage = 15;
					damage = maxdamage;
					toplivo = "D";
					maxSpeed = -1000f;
					maxAcceleration = 250f;
					acceleration = maxAcceleration;
					motorResMax = 5000f;
					motorResCurr = motorResMax;
				}
				else
				{
					NotM++;
					NotMoney.SetActive(true);
					Updater();
				}
				break;
		}
		if (NotM > 0)
		{
			BBought.SetActive(false);
			BBuy.SetActive(true);
			SetSTO();
			Updater();
		}
		else {
			BBought.SetActive(true);
			BBuy.SetActive(false);
			SetSTO();
			Updater();
		}
	}



	public void RemontMotor () {
		float koefficient = motorResCurr / motorResMax;
		motorResCurr = motorResMax;
		acceleration = maxAcceleration;
		damage = maxdamage;
		if(Main.Money >= (int)((1 - koefficient) * costmotor * 0.7f)) { 
		Main.Money -= (int)((1-koefficient)*costmotor* 0.7f);
		SetSTO ();
		Updater ();
		}
		else {
			NotM++;
			NotMoney.SetActive(true);
			Updater();
		}
	}

	public void RemontKolodki () {
		kolodkiResCurr = kolodkiResMax;
		brakeForce = maxbrakeForce;
		if(Main.Money >= costkolodki) { 
		Main.Money -= costkolodki;
		SetSTO ();
		Updater ();
		}
		else {
			NotM++;
			NotMoney.SetActive(true);
			Updater();
		}
	}



	public void SetSTO () {
		VehicleEntry entry = vehicleDatabase.vehicles.Find(v => v.carNumber == Main.CarNumber);
		if (entry != null)
		{
			VehicleSaveSystem.SaveVehicleStateSto(
				entry.data,
				maxFuel,
				fuel,
				damage,
				acceleration,
				maxAcceleration,
				brakeForce,
				motorResMax,
				motorResCurr,
				kolodkiResMax,
				kolodkiResCurr,
				maxbrakeForce,
				maxdamage,
				carrying,
				maxSpeed
			);
		}
		switch (carnumber) {
		case 0:

			break;
		case 1:
		case 8:
		case 9:
		case 10:
        case 54:
			Dvigateli.DvigIzh = dvig;
			Dvigateli.ToplivoIzh = toplivo;
			Dvigateli.ResIzh = res;
			Dvigateli.BakIzh = bak;
			Dvigateli.KolIzh = kol;
			break;
		case 2:
		case 11:
		case 12:
		case 13:
        case 55:
			Dvigateli.DvigUaz = dvig;
			Dvigateli.ToplivoUaz = toplivo;
			Dvigateli.ResUaz = res;
			Dvigateli.BakUaz = bak;
			Dvigateli.KolUaz = kol;
			break;
		case 3:
            case 50:
            case 51:
            case 52:
            case 53:
			Dvigateli.DvigUazcomandos = dvig;
			Dvigateli.ToplivoUazcomandos = toplivo;
			Dvigateli.ResUazcomandos = res;
			Dvigateli.BakUazcomandos = bak;
			Dvigateli.KolUazcomandos = kol;
			break;
		case 4:
		case 14:
		case 15:
		case 16:
        case 56:
			Dvigateli.DvigGazel = dvig;
			Dvigateli.ToplivoGazel = toplivo;
			Dvigateli.ResGazel = res;
			Dvigateli.BakGazel = bak;
			Dvigateli.KolGazel = kol;
			break;
		case 5:
		case 17:
		case 18:
			Dvigateli.DvigGaz53 = dvig;
			Dvigateli.ToplivoGaz53 = toplivo;
			Dvigateli.ResGaz53 = res;
			Dvigateli.BakGaz53 = bak;
			Dvigateli.KolGaz53 = kol;
			break;
		case 6:
		case 19:
		case 20:
			Dvigateli.DvigZil = dvig;
			Dvigateli.ToplivoZil = toplivo;
			Dvigateli.ResZil = res;
			Dvigateli.BakZil = bak;
			Dvigateli.KolZil = kol;
			break;
		case 7:
		case 21:
		case 22:
			Dvigateli.DvigZilb1 = dvig;
			Dvigateli.ToplivoZilb1 = toplivo;
			Dvigateli.ResZilb1 = res;
			Dvigateli.BakZilb1 = bak;
			Dvigateli.KolZilb1 = kol;
			break;
		case 23: //маз1
		case 24:
		case 25:
		case 26:
		case 27:
			Dvigateli.DvigVIS500 = dvig;
			Dvigateli.ToplivoVIS500 = toplivo;
			Dvigateli.ResVIS500 = res;
			Dvigateli.BakVIS500 = bak;
			Dvigateli.KolVIS500 = kol;
			break;
		case 28:
		case 29:
		case 30:
		case 31:
		case 32:
			Dvigateli.DvigVIS516 = dvig;
			Dvigateli.ToplivoVIS516 = toplivo;
			Dvigateli.ResVIS516 = res;
			Dvigateli.BakVIS516 = bak;
			Dvigateli.KolVIS516 = kol;
			break;
		case 33:
		case 34:
		case 35:
		case 36:
		case 37:
		case 38:
			Dvigateli.DvigVIS504 = dvig;
			Dvigateli.ToplivoVIS504 = toplivo;
			Dvigateli.ResVIS504 = res;
			Dvigateli.BakVIS504 = bak;
			Dvigateli.KolVIS504 = kol;
			break;
		case 39:
		case 40:
		case 41:
		case 42:
			Dvigateli.DvigVIS515 = dvig;
			Dvigateli.ToplivoVIS515 = toplivo;
			Dvigateli.ResVIS515 = res;
			Dvigateli.BakVIS515 = bak;
			Dvigateli.KolVIS515 = kol;
			break;
		case 43: //автобус1
			Dvigateli.Dvigclimber452 = dvig;
			Dvigateli.Toplivoclimber452 = toplivo;
			Dvigateli.Bakclimber452 = bak;
			Dvigateli.Kolclimber452 = kol;
			break;
		case 44: //автобус2
			Dvigateli.DvigHarker322 = dvig;
			Dvigateli.ToplivoHarker322 = toplivo;
			Dvigateli.BakHarker322 = bak;
			Dvigateli.KolHarker322 = kol;
			break;
		case 45: //автобус3
			Dvigateli.Dvigzac3201 = dvig;
			Dvigateli.Toplivozac3201 = toplivo;
			Dvigateli.Bakzac3201 = bak;
			Dvigateli.Kolzac3201 = kol;
			break;
		case 46: //автобус4
			Dvigateli.DvigKzac685 = dvig;
			Dvigateli.ToplivoKzac685 = toplivo;
			Dvigateli.BakKzac685 = bak;
			Dvigateli.KolKzac685 = kol;
			break;
		case 47: //автобус5
			Dvigateli.Dvigzac3205 = dvig;
			Dvigateli.Toplivozac3205 = toplivo;
			Dvigateli.Bakzac3205 = bak;
			Dvigateli.Kolzac3205 = kol;
			break;
		case 48: //автобус6
			Dvigateli.Dvigliaz = dvig;
			Dvigateli.Toplivoliaz = toplivo;
			Dvigateli.Bakliaz = bak;
			Dvigateli.Kolliaz = kol;
			break;
		case 49: //автобус7
			Dvigateli.Dvigikarus = dvig;
			Dvigateli.Toplivoikarus = toplivo;
			Dvigateli.Bakikarus = bak;
			Dvigateli.Kolikarus = kol;
			break;
		case 57: //KAS AMOF15
			Dvigateli.DvigAMOF15 = dvig;
			Dvigateli.ToplivoAMOF15 = toplivo;
			Dvigateli.BakAMOF15 = bak;
			Dvigateli.KolAMOF15 = kol;
			break;
		}
		Updater ();
	}


	void Updater () {
		if (Dvigateli.Antiradar < 1) {
			BBuyAntiradar.SetActive (true);
			BBoughtAntiradar.SetActive (false);
		} else {
			BBuyAntiradar.SetActive (false);
			BBoughtAntiradar.SetActive (true);
		}
		carnumber = Main.CarNumber;

		VehicleEntry entry = vehicleDatabase.vehicles.Find(v => v.carNumber == carnumber);

		if (entry != null && entry.data != null && entry.data.vehiclePrefab != null)
		{
			VehicleData data = entry.data;
			
			maxFuel = data.fuel;
			fuel = data.fuel;
			damage = data.damage;
			maxSpeed = data.maxSpeed;
			acceleration = data.acceleration;
			maxAcceleration = data.maxAcceleration;
			brakeForce = data.brakeForce;
			motorResMax = data.motorResMax;
			motorResCurr = data.motorResCurrent;
			kolodkiResMax = data.padsResMax;
			kolodkiResCurr = data.padsResCurrent;
			maxbrakeForce = data.maxBrakeForce;
			maxdamage = data.maxDamage;
			carrying = data.carryingCapacity;
			maxSpeed = data.maxSpeed;
		}
		carnumber = Main.CarNumber;
		switch (carnumber) {
		case 0:
			//прописать какую нибудь картинку выберите машину в гараже
			break;
		case 1:
		case 8:
		case 9:
		case 10:
		case 54:
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.DvigIzh;
			switch (dvig) {
			case 1:
				costmotor = 1000;
				Motor1.SetActive (true);
				break;
			case 2:
				costmotor = 1500;
				Motor2.SetActive (true);
				break;
			case 3:
				costmotor = 3000;
				Motor3.SetActive (true);
				break;
			}
			toplivo = Dvigateli.ToplivoIzh;
			res = Dvigateli.ResIzh;
			bak = Dvigateli.BakIzh;
			kol = Dvigateli.KolIzh;
			switch (kol) {
			case 1:
				costkolodki = 500;
				Kolodka1.SetActive(true);
				break;
			case 2:
				costkolodki = 700;
				Kolodka2.SetActive (true);
				break;
            case 3:
                costkolodki = 1000;
                Kolodka3.SetActive(true);
                break;
            default:
				costkolodki = 500;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 2:
		case 11:
		case 12:
		case 13:
		case 55:
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.DvigUaz;
			switch (dvig) {
			case 4:
				costmotor = 7000;
				Motor4.SetActive (true);
				break;
			case 5:
				costmotor = 10000;
				Motor5.SetActive (true);
				break;
			case 6:
				costmotor = 22000;
				Motor6.SetActive (true);
				break;
			}
			toplivo = Dvigateli.ToplivoUaz;
			res = Dvigateli.ResUaz;
			bak = Dvigateli.BakUaz;
			kol = Dvigateli.KolUaz;
			switch (kol) {
			case 1:
				costkolodki = 2000;
				Kolodka1.SetActive(true);
				break;
			case 2:
				costkolodki = 2500;
				Kolodka2.SetActive (true);
				break;
                    case 3:
                        costkolodki = 3000;
                        Kolodka3.SetActive(true);
                        break;
                    default:
				costkolodki = 2000;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 3:
            case 50:
            case 51:
            case 52:
            case 53:
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.DvigUazcomandos;
			switch (dvig) {
			case 7:
				costmotor = 40000;
				Motor7.SetActive (true);
				break;
			case 8:
				costmotor = 50000;
				Motor8.SetActive (true);
				break;
			case 9:
				costmotor = 60000;
				Motor9.SetActive (true);
				break;
			}
			toplivo = Dvigateli.ToplivoUazcomandos;
			res = Dvigateli.ResUazcomandos;
			bak = Dvigateli.BakUazcomandos;
			kol = Dvigateli.KolUazcomandos;
			switch (kol) {
			case 1:
				costkolodki = 3000;
				Kolodka1.SetActive(true);
				break;
			case 2:
				costkolodki = 5000;
				Kolodka2.SetActive (true);
				break;
                    case 3:
                        costkolodki = 7000;
                        Kolodka3.SetActive(true);
                        break;
                    default:
				costkolodki = 3000;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 4:
		case 14:
		case 15:
		case 16:
		case 56:
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.DvigGazel;
			switch (dvig) {
			case 10:
				costmotor = 35000;
				Motor10.SetActive (true);
				break;
			case 11:
				costmotor = 50000;
				Motor11.SetActive (true);
				break;
			case 12:
				costmotor = 60000;
				Motor12.SetActive (true);
				break;
			}
			toplivo = Dvigateli.ToplivoGazel;
			res = Dvigateli.ResGazel;
			bak = Dvigateli.BakGazel;
			kol = Dvigateli.KolGazel;
			switch (kol) {
			case 1:
				costkolodki = 7000;
				Kolodka1.SetActive(true);
				break;
			case 2:
				costkolodki = 9000;
				Kolodka2.SetActive (true);
				break;
			case 3:
				costkolodki = 11000;
				Kolodka3.SetActive(true);
				break;
			default:
				costkolodki = 7000;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 5:
		case 17:
		case 18:
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.DvigGaz53;
			switch (dvig) {
			case 13:
				costmotor = 40000;
				Motor13.SetActive (true);
				break;
			case 14:
				costmotor = 50000;
				Motor14.SetActive (true);
				break;
			case 15:
				costmotor = 70000;
				Motor15.SetActive (true);
				break;
			}
			toplivo = Dvigateli.ToplivoGaz53;
			res = Dvigateli.ResGaz53;
			bak = Dvigateli.BakGaz53;
			kol = Dvigateli.KolGaz53;
			switch (kol) {
			case 1:
				costkolodki = 3000;
				Kolodka1.SetActive(true);
				break;
			case 2:
				costkolodki = 5000;
				Kolodka2.SetActive (true);
				break;
                    case 3:
                        costkolodki = 7000;
                        Kolodka3.SetActive(true);
                        break;
                    default:
				costkolodki = 3000;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 6:
		case 19:
		case 20:
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.DvigZil;
			switch (dvig) {
			case 16:
				costmotor = 50000;
				Motor16.SetActive (true);
				break;
			case 17:
				costmotor = 65000;
				Motor17.SetActive (true);
				break;
			case 18:
				costmotor = 90000;
				Motor18.SetActive (true);
				break;
			}
			toplivo = Dvigateli.ToplivoZil;
			res = Dvigateli.ResZil;
			bak = Dvigateli.BakZil;
			kol = Dvigateli.KolZil;
			switch (kol) {
			case 1:
				costkolodki = 5000;
				Kolodka1.SetActive(true);
				break;
			case 2:
				costkolodki = 7000;
				Kolodka2.SetActive (true);
				break;
			case 3:
				costkolodki = 9000;
				Kolodka3.SetActive(true);
				break;
			default:
				costkolodki = 5000;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 7:
		case 21:
		case 22:
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.DvigZilb1;
			switch (dvig) {
			case 19:
				costmotor = 10000;
				Motor19.SetActive (true);
				break;
			case 20:
				costmotor = 15000;
				Motor20.SetActive (true);
				break;
			case 21:
				costmotor = 20000;
				Motor21.SetActive (true);
				break;
			}
			toplivo = Dvigateli.ToplivoZilb1;
			res = Dvigateli.ResZilb1;
			bak = Dvigateli.BakZilb1;
			kol = Dvigateli.KolZilb1;
			switch (kol) {
			case 1:
				costkolodki = 500;
				Kolodka1.SetActive(true);
				break;
			case 2:
				costkolodki = 700;
				Kolodka2.SetActive (true);
				break;
			case 3:
				costkolodki = 1000;
				Kolodka3.SetActive(true);
				break;
			default:
				costkolodki = 500;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		
		case 23: //maz 1
		case 24:
		case 25:
		case 26:
		case 27:
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.DvigVIS500;
			switch (dvig) {
			case 22:
				costmotor = 70000;
				Motor22.SetActive (true);
				break;
			case 23:
				costmotor = 90000;
				Motor23.SetActive (true);
				break;
            case 24:
                costmotor = 140000;
                Motor24.SetActive(true);
            break;
            }
			toplivo = Dvigateli.ToplivoVIS500;
			res = Dvigateli.ResVIS500;
			bak = Dvigateli.BakVIS500;
			kol = Dvigateli.KolVIS500;
			switch (kol) {
			case 1:
				costkolodki = 8000;
				Kolodka1.SetActive(true);
				break;
			case 2:
				costkolodki = 10000;
				Kolodka2.SetActive (true);
				break;
                    case 3:
                        costkolodki = 12000;
                        Kolodka3.SetActive(true);
                        break;
                    default:
				costkolodki = 8000;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 28: //maz2
		case 29:
		case 30:
		case 31:
		case 32:
		//	costmotor = 49000;
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.DvigVIS516;
			switch (dvig) {
			case 22:
				costmotor = 70000;
				Motor22.SetActive (true);
				break;
			case 23:
				costmotor = 90000;
				Motor23.SetActive (true);
				break;
            case 24:
                costmotor = 140000;
                Motor24.SetActive(true);
                break;
            }
			toplivo = Dvigateli.ToplivoVIS516;
			res = Dvigateli.ResVIS516;
			bak = Dvigateli.BakVIS516;
			kol = Dvigateli.KolVIS516;
			switch (kol) {
			case 1:
				costkolodki = 12000;
				Kolodka1.SetActive(true);
				break;
			case 2:
				costkolodki = 16000;
				Kolodka2.SetActive (true);
				break;
			case 3:
				costkolodki = 20000;
				Kolodka3.SetActive(true);
				break;
			default:
				costkolodki = 12000;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 33://maz 3
		case 34:
		case 35:
		case 36:
		case 37:
		case 38:
		//	costmotor = 49000;
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.DvigVIS504;
			switch (dvig) {
			case 25:
				costmotor = 50000;
				Motor25.SetActive (true);
				break;
			case 26:
				costmotor = 80000;
				Motor26.SetActive (true);
				break;
            case 27:
                costmotor = 180000;
                Motor27.SetActive(true);
                break;
            }
			toplivo = Dvigateli.ToplivoVIS504;
			res = Dvigateli.ResVIS504;
			bak = Dvigateli.BakVIS504;
			kol = Dvigateli.KolVIS504;
			switch (kol) {
			case 1:
				costkolodki = 9000;
				Kolodka1.SetActive (true);
				break;
			case 2:
				costkolodki = 12000;
				Kolodka2.SetActive (true);
				break;
			case 3:
				costkolodki = 15000;
				Kolodka3.SetActive(true);
				break;
			default:
				costkolodki = 9000;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 39: //VIS515
		case 40:
		case 41:
		case 42:
		//	costmotor = 49000;
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.DvigVIS515;
			switch (dvig) {
			case 28:
				costmotor = 90000;
				Motor28.SetActive (true);
				break;
			case 29:
				costmotor = 120000;
				Motor29.SetActive (true);
				break;
            case 30:
                costmotor = 200000;
                Motor30.SetActive(true);
                break;
            }
			toplivo = Dvigateli.ToplivoVIS515;
			res = Dvigateli.ResVIS515;
			bak = Dvigateli.BakVIS515;
			kol = Dvigateli.KolVIS515;
			switch (kol) {
			case 1:
				costkolodki = 12000;
				Kolodka1.SetActive (true);
				break;
			case 2:
				costkolodki = 18000;
				Kolodka2.SetActive (true);
				break;
			case 3: 
				costkolodki = 22000;
				Kolodka3.SetActive(true);
				break;
			default:
				costkolodki = 12000;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 43:
		//	costmotor = 4000;
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.Dvigclimber452;
			switch (dvig) {
			case 18:
				costmotor = 7000;
				Motor18.SetActive (true);
				break;
			case 20:
				costmotor = 12000;
				Motor20.SetActive (true);
				break;
			case 21:
				costmotor = 17000;
				Motor21.SetActive (true);
				break;
			}
			toplivo = Dvigateli.Toplivoclimber452;
			bak = Dvigateli.Bakclimber452;
			kol = Dvigateli.Kolclimber452;
			switch (kol) {
			case 1:
				costkolodki = 3000;
				Kolodka2.SetActive (true);
				break;
			case 2:
				costkolodki = 4500;
				Kolodka3.SetActive (true);
				break;
			default:
				costkolodki = 1500;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 44:
		//	costmotor = 4000;
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.DvigHarker322;
			switch (dvig) {
			case 19:
				costmotor = 7000;
				Motor19.SetActive (true);
				break;
			case 21:
				costmotor = 17000;
				Motor21.SetActive (true);
				break;
			case 22:
				costmotor = 25000;
				Motor22.SetActive (true);
				break;
			}
			toplivo = Dvigateli.ToplivoHarker322;
			bak = Dvigateli.BakHarker322;
			kol = Dvigateli.KolHarker322;
			switch (kol) {
			case 1:
				costkolodki = 3000;
				Kolodka2.SetActive (true);
				break;
			case 2:
				costkolodki = 4500;
				Kolodka3.SetActive (true);
				break;
			default:
				costkolodki = 1500;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 45:
		//	costmotor = 12000;
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.Dvigzac3201;
			switch (dvig) {
			case 23:
				costmotor = 20000;
				Motor23.SetActive (true);
				break;
			case 26:
				costmotor = 35000;
				Motor26.SetActive (true);
				break;
			case 28:
				costmotor = 40000;
				Motor28.SetActive (true);
				break;
			}
			toplivo = Dvigateli.Toplivozac3201;
			bak = Dvigateli.Bakzac3201;
			kol = Dvigateli.Kolzac3201;
			switch (kol) {
			case 1:
				costkolodki = 6000;
				Kolodka2.SetActive (true);
				break;
			case 2:
				costkolodki = 9000;
				Kolodka3.SetActive (true);
				break;
			default:
				costkolodki = 3000;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 46:
			//costmotor = 12000;
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.DvigKzac685;
			switch (dvig) {
			case 24:
				costmotor = 20000;
				Motor24.SetActive (true);
				break;
			case 27:
				costmotor = 40000;
				Motor27.SetActive (true);
				break;
			case 29:
				costmotor = 40000;
				Motor29.SetActive (true);
				break;
			}
			toplivo = Dvigateli.ToplivoKzac685;
			bak = Dvigateli.BakKzac685;
			kol = Dvigateli.KolKzac685;
			switch (kol) {
			case 1:
				costkolodki = 6000;
				Kolodka2.SetActive (true);
				break;
			case 2:
				costkolodki = 9000;
				Kolodka3.SetActive (true);
				break;
			default:
				costkolodki = 3000;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 47:
			//costmotor = 12000;
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.Dvigzac3205;
			switch (dvig) {
			case 25:
				costmotor = 20000;
				Motor25.SetActive (true);
				break;
			case 27:
				costmotor = 40000;
				Motor27.SetActive (true);
				break;
			case 29:
				costmotor = 40000;
				Motor29.SetActive (true);
				break;
			}
			toplivo = Dvigateli.Toplivozac3205;
			bak = Dvigateli.Bakzac3205;
			kol = Dvigateli.Kolzac3205;
			switch (kol) {
			case 1:
				costkolodki = 6000;
				Kolodka2.SetActive (true);
				break;
			case 2:
				costkolodki = 9000;
				Kolodka3.SetActive (true);
				break;
			default:
				costkolodki = 3000;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 48:
		//	costmotor = 35000;
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.Dvigliaz;
			switch (dvig) {
			case 30:
				costmotor = 50000;
				Motor30.SetActive (true);
				break;
			case 31:
				costmotor = 70000;
				Motor31.SetActive (true);
				break;
			case 32:
				costmotor = 85000;
				Motor32.SetActive (true);
				break;
			}
			toplivo = Dvigateli.Toplivoliaz;
			bak = Dvigateli.Bakliaz;
			kol = Dvigateli.Kolliaz;
			switch (kol) {
			case 1:
				costkolodki = 10000;
				Kolodka2.SetActive (true);
				break;
			case 2:
				costkolodki = 15000;
				Kolodka3.SetActive (true);
				break;
			default:
				costkolodki = 5000;
				Kolodka1.SetActive (true);
				break;
			}
			break;
		case 49:
			//costmotor = 49000;
			//costkolodki = 7000;
			CloseMotorRemont ();
			CloseKolodkaRemont ();
			dvig = Dvigateli.Dvigikarus;
			switch (dvig) {
			case 33:
				costmotor = 70000;
				Motor33.SetActive (true);
				break;
			}
			toplivo = Dvigateli.Toplivoikarus;
			bak = Dvigateli.Bakikarus;
			kol = Dvigateli.Kolikarus;
			switch (kol) {
			case 1:
				costkolodki = 14000;
				Kolodka2.SetActive (true);
				break;
			case 2:
				costkolodki = 21000;
				Kolodka3.SetActive (true);
				break;
			default:
				costkolodki = 7000;
				Kolodka1.SetActive (true);
				break;
			}
				break;
			case 57:				
				CloseMotorRemont();
				CloseKolodkaRemont();
				dvig = Dvigateli.DvigAMOF15;
				switch (dvig)
				{
					case 34:
						costmotor = 1000;
						Motor34.SetActive(true);
						break;
					case 35:
						costmotor = 1500;
						Motor35.SetActive(true);
						break;
					case 36:
						costmotor = 3000;
						Motor36.SetActive(true);
						break;
				}
				toplivo = Dvigateli.ToplivoAMOF15;
				res = Dvigateli.ResIzh;
				bak = Dvigateli.BakAMOF15;
				kol = Dvigateli.KolAMOF15;
				switch (kol)
				{
					case 1:
						costkolodki = 500;
						Kolodka1.SetActive(true);
						break;
					case 2:
						costkolodki = 700;
						Kolodka2.SetActive(true);
						break;
					case 3:
						costkolodki = 1000;
						Kolodka3.SetActive(true);
						break;
					default:
						costkolodki = 500;
						Kolodka1.SetActive(true);
						break;
				}
				break;
		}
		float koefficient = motorResCurr / motorResMax;
        int motorResCurForTxt = (int)motorResCurr;
        int kolodkiResCurrForTxt = (int)kolodkiResCurr;
		if (Main.Language == 1)
		{
			motortextcur.text = "Ресурс: " + motorResCurForTxt.ToString() + " km";
			kolodkitextcur.text = "Ресурс: " + kolodkiResCurrForTxt.ToString() + " km";
			costmotorText.text = "Цена: " + ((int)((1 - koefficient) * costmotor * 0.7f)).ToString() + " R";
			costkolotdkiText.text = "Цена: " + costkolodki.ToString() + " R";
		}
		else
		{
			motortextcur.text = "Resource: " + motorResCurForTxt.ToString() + " km";
			kolodkitextcur.text = "Resource: " + kolodkiResCurrForTxt.ToString() + " km";
			costmotorText.text = "Price: " + ((int)((1 - koefficient) * costmotor * 0.7f)).ToString() + " R";
			costkolotdkiText.text = "Price: " + costkolodki.ToString() + " R";
		}
        
		//SetSTO ();
	}

}
