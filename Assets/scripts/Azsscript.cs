using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Azsscript : MonoBehaviour {

	public GameObject M;
	public GameObject B;
	public GameObject G;
	public GameObject D;
	public GameObject NotMoney;

	public GameObject fuelstrelka;

	public float fuel;
	public float maxfuel;
	public string toplivo;
	public float price;
	public float targetfuel;
	public int litri;
	public int dengi;

	public GameObject azsSound;

	public bool pokupaem = false;

	public Text litritext;
	public Text dengitext;

	public GameObject pnlCafe;
	public GameObject insideAZS;
	public GameObject Zanaves;
	public Animator anim;
	public AudioSource door, pic;



    public void OpenPnlCafe()
	{
        pic.Play();
        pnlCafe.SetActive(true);
	}

    public void ClosePnlCafe()
    {
        pic.Play();
        pnlCafe.SetActive(false);
    }

    public void OpenInsideAZS()
    {
        pic.Play();
        insideAZS.SetActive(true);
    }

    public void CloseInsideAZS()
    {
		pic.Play();
        insideAZS.SetActive(false);
    }

	public void OutOfNeed()
	{
		door.Play();
        anim.SetTrigger("outOfNeed");
        Zanaves.SetActive(true);
        StartCoroutine(TimeOutOfNeed());
    }

    IEnumerator TimeOutOfNeed()
    {
        yield return new WaitForSeconds(15f);

        door.Play();
        anim.SetTrigger("outOfNeed");        
        Zanaves.SetActive(false);
    }

    public void SetNewParams () {
		switch (Main.CarNumber) {
		case 1:
		case 8:
		case 9:
		case 10:
        case 54:
                Main.FuelIzh2715 = fuel;
			break;
		case 2:
		case 11:
		case 12:
		case 13:
            case 55:
                Main.FuelUaz = fuel;
			break;
		case 3:
            case 50:
            case 51:
            case 52:
            case 53:
                Main.FuelUazkomandos = fuel;
			break;
		case 4:
		case 14:
		case 15:
		case 16:
            case 56:
                Main.FuelGazel3302 = fuel;
			break;
		case 5:
		case 17:
		case 18:
			Main.FuelGaz53 = fuel;
			break;
		case 6:
		case 19:
		case 20:
			Main.FuelZil130 = fuel;
			break;
		case 7:
		case 21:
		case 22:
			Main.FuelZil130b1 = fuel;
			break;
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
			Main.FuelVIS500 = fuel;
			break;
		case 28:
		case 29:
		case 30:
		case 31:
		case 32:
			Main.FuelVIS516 = fuel;
			break;
		case 33:
		case 34:
		case 35:
		case 36:
		case 37:
		case 38:
			Main.FuelVIS504 = fuel;
			break;
		case 39:
		case 40:
		case 41:
		case 42:
			Main.FuelVIS515 = fuel;
			break;
		case 43:
			Main.Fuelclimber452 = fuel;
			break;
		case 44:
			Main.FuelHarker322 = fuel;
			break;
		case 45:
			Main.Fuelzac3201 = fuel;
			break;
		case 46:
			Main.FuelKzac685 = fuel;
			break;
		case 47:
			Main.Fuelzac3205 = fuel;
			break;
		case 48:
			Main.Fuelliaz = fuel;
			break;
		case 49:
			Main.Fuelikarus = fuel;
			break;
		case 57:
			Main.FuelAMOF15 = fuel;
			break;
		}
	}


	public void Buytoplivo () {
		targetfuel = maxfuel - fuel;
		pokupaem = true;
	}
	public void CloseNotMoney() { NotMoney.SetActive(false); }

	void Update () {
		switch (Main.CarNumber) {
		case 0:
			M.SetActive (false);
			B.SetActive (false);
			G.SetActive (false);
			D.SetActive (false);
			break;
		case 1:
		case 8:
		case 9:
		case 10:
            case 54:
                fuel = Main.FuelIzh2715;
			maxfuel = Dvigateli.MaxfuelIzh;
			toplivo = Dvigateli.ToplivoIzh;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 2:
		case 11:
		case 12:
		case 13:
            case 55:
                fuel = Main.FuelUaz;
			maxfuel = Dvigateli.MaxfuelUaz;
			toplivo = Dvigateli.ToplivoUaz;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 3:
            case 50:
            case 51:
            case 52:
            case 53:
                fuel = Main.FuelUazkomandos;
			maxfuel = Dvigateli.MaxfuelUazcomandos;
			toplivo = Dvigateli.ToplivoUazcomandos;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 4:
		case 14:
		case 15:
		case 16:
            case 56:
                fuel = Main.FuelGazel3302;
			maxfuel = Dvigateli.MaxfuelGazel;
			toplivo = Dvigateli.ToplivoGazel;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 5:
		case 17:
		case 18:
			fuel = Main.FuelGaz53;
			maxfuel = Dvigateli.MaxfuelGaz53;
			toplivo = Dvigateli.ToplivoGaz53;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 6:
		case 19:
		case 20:
			fuel = Main.FuelZil130;
			maxfuel = Dvigateli.MaxfuelZil;
			toplivo = Dvigateli.ToplivoZil;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 7:
		case 21:
		case 22:
			fuel = Main.FuelZil130b1;
			maxfuel = Dvigateli.MaxfuelZilb1;
			toplivo = Dvigateli.ToplivoZilb1;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 23: //VIS 500 
		case 24:
		case 25:
		case 26:
		case 27:
			fuel = Main.FuelVIS500;
			maxfuel = Dvigateli.MaxfuelVIS500;
			toplivo = Dvigateli.ToplivoVIS500;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 28: //VIS516
		case 29:
		case 30:
		case 31:
		case 32:
			fuel = Main.FuelVIS516;
			maxfuel = Dvigateli.MaxfuelVIS516;
			toplivo = Dvigateli.ToplivoVIS516;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 33: //VIS504
		case 34:
		case 35:
		case 36:
		case 37:
		case 38:
			fuel = Main.FuelVIS504;
			maxfuel = Dvigateli.MaxfuelVIS504;
			toplivo = Dvigateli.ToplivoVIS504;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 39: //VIS515
		case 40:
		case 41:
		case 42:
			fuel = Main.FuelVIS515;
			maxfuel = Dvigateli.MaxfuelVIS515;
			toplivo = Dvigateli.ToplivoVIS515;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 43:
			fuel = Main.Fuelclimber452;
			maxfuel = Dvigateli.Maxfuelclimber452;
			toplivo = Dvigateli.Toplivoclimber452;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 44:
			fuel = Main.FuelHarker322;
			maxfuel = Dvigateli.MaxfuelHarker322;
			toplivo = Dvigateli.ToplivoHarker322;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 45: 
			fuel = Main.Fuelzac3201;
			maxfuel = Dvigateli.Maxfuelzac3201;
			toplivo = Dvigateli.Toplivozac3201;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 46:
			fuel = Main.FuelKzac685;
			maxfuel = Dvigateli.MaxfuelKzac685;
			toplivo = Dvigateli.ToplivoKzac685;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 47:
			fuel = Main.Fuelzac3205;
			maxfuel = Dvigateli.Maxfuelzac3205;
			toplivo = Dvigateli.Toplivozac3205;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 48:
			fuel = Main.Fuelliaz;
			maxfuel = Dvigateli.Maxfuelliaz;
			toplivo = Dvigateli.Toplivoliaz;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 49:
			fuel = Main.Fuelikarus;
			maxfuel = Dvigateli.Maxfuelikarus;
			toplivo = Dvigateli.Toplivoikarus;
			switch (toplivo) {
			case "M":
				price = Dvigateli.PricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "B":
				price = Dvigateli.PricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case "G":
				price = Dvigateli.PricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case "D":
				price = Dvigateli.PricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			}
			break;
		case 57:
			    fuel = Main.FuelAMOF15;
				maxfuel = Dvigateli.MaxfuelAMOF15;
				toplivo = Dvigateli.ToplivoAMOF15;
				switch (toplivo)
				{
					case "M":
						price = Dvigateli.PricetoplivoM;
						M.SetActive(true);
						B.SetActive(false);
						G.SetActive(false);
						D.SetActive(false);
						break;
					case "B":
						price = Dvigateli.PricetoplivoB;
						M.SetActive(false);
						B.SetActive(true);
						G.SetActive(false);
						D.SetActive(false);
						break;
					case "G":
						price = Dvigateli.PricetoplivoG;
						M.SetActive(false);
						B.SetActive(false);
						G.SetActive(true);
						D.SetActive(false);
						break;
					case "D":
						price = Dvigateli.PricetoplivoD;
						M.SetActive(false);
						B.SetActive(false);
						G.SetActive(false);
						D.SetActive(true);
						break;
				}
				break;
		}
		if (pokupaem) {
			if (targetfuel > 0) {
				if(Main.Money >= (int)price) { 
				targetfuel--;
				fuel++;
				litri++;
				dengi += (int)price;
				Main.Money -= (int)price;
				azsSound.SetActive(true);
				}
				else {
					pokupaem = false;
					azsSound.SetActive(false);
					NotMoney.SetActive(true);
				}
			} else {
				pokupaem = false;
				azsSound.SetActive(false);

			}
		}
		fuelstrelka.transform.rotation = Quaternion.Lerp (transform.rotation, Quaternion.Euler (0, 0, (fuel/maxfuel * (-102))), 5);
		SetNewParams ();
		litritext.text = litri.ToString () + " L";
		dengitext.text = dengi.ToString () + " R";
		}

	public void CloseTerminal () 
	{
        pic.Play();
        litri = 0;
		dengi = 0;
		insideAZS.SetActive (true);
	}


}


