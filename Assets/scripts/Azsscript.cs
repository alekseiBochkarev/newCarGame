using System.Collections;
using System.Collections.Generic;
using Cars;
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
	
	public FuelType fuelType;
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

	//cheni na toplivo
	private static float pricetoplivoM = 16f;
	private static float pricetoplivoB = 40f;
	private static float pricetoplivoG = 23f;
	private static float pricetoplivoD = 45f;
	
	public VehicleDatabase vehicleDatabase;
	private int _carNumber;
	private VehicleEntry _entry;
	private string _vehicleId;
	private VehicleState _state;

    public void OpenPnlCafe()
	{
		pnlCafe.SetActive(true);
	}

    public void ClosePnlCafe()
    {
        pnlCafe.SetActive(false);
    }

    public void OpenInsideAZS()
    {
        insideAZS.SetActive(true);
    }

    public void CloseInsideAZS()
    {
        insideAZS.SetActive(false);
    }
    
    void OnEnable()
    {
	    Debug.Log("Объект активирован!");
	    _carNumber = Main.CarNumber;
	    _entry = vehicleDatabase.vehicles.Find(v => v.carNumber == _carNumber);

	    if (_entry == null || _entry.data == null)
	    {
		    Debug.LogError("Машина не найдена в базе данных!");
		    return;
	    }
	    _vehicleId = _entry.data.id;
	    _state = VehicleSaveSystem.LoadVehicleState(_vehicleId);
    }

    public void SetNewParams ()
    {
	    _state.fuel = fuel;
    }


	public void Buytoplivo () {
		targetfuel = maxfuel - fuel;
		pokupaem = true;
	}
	public void CloseNotMoney() { NotMoney.SetActive(false); }

	void Update ()
	{
		fuel = _state.fuel;
		maxfuel = _state.maxFuel;
		fuelType = _state.fuelType;
		switch (fuelType)
		{
			case FuelType.Diesel:
				price = pricetoplivoD;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (true);
				break;
			case FuelType.Gas:
				price = pricetoplivoG;
				M.SetActive (false);
				B.SetActive (false);
				G.SetActive (true);
				D.SetActive (false);
				break;
			case FuelType.Gasoline:
				price = pricetoplivoB;
				M.SetActive (false);
				B.SetActive (true);
				G.SetActive (false);
				D.SetActive (false);
				break;
			case FuelType.Methane:
				price = pricetoplivoM;
				M.SetActive (true);
				B.SetActive (false);
				G.SetActive (false);
				D.SetActive (false);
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
		litri = 0;
		dengi = 0;
		insideAZS.SetActive (true);
	}
	
}


