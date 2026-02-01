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
	public GameObject Zanaves;
	public Animator anim;
	public AudioSource door, pic;

	//cheni na toplivo
	private static float pricetoplivoM = 16f;
	private static float pricetoplivoB = 40f;
	private static float pricetoplivoG = 23f;
	private static float pricetoplivoD = 45f;
	
	private VehicleDatabase _vehicleDatabase;
	private VehicleRuntime _vehicle;
	private int _carNumber;
	private VehicleEntry _entry;
	private string _vehicleId;
	private VehicleState _state;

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
    
    void OnEnable()
    {
	    Debug.Log("Объект активирован!");
	    
	    _vehicleDatabase = VehicleDatabaseHolder.Instance.vehicleDatabase;
	    if (_vehicleDatabase == null)
	    {
		    Debug.LogError("VehicleDatabase не найден в AzsScript!");
		    return;
	    }

	    _entry = _vehicleDatabase.vehicles.Find(v => v.carNumber == Main.CarNumber);
	    if (_entry == null || _entry.data == null)
	    {
		    Debug.LogError("Машина не найдена в базе данных!");
		    return;
	    }

	    _vehicleId = _entry.data.id;
	    Debug.Log($"_vehicleId: {_vehicleId}");

	    var loadedState = VehicleSaveSystem.LoadVehicleState(_vehicleId);
	    _vehicle = new VehicleRuntime(_entry.data, loadedState);

	    // Применяем характеристики установленных запчастей
	    _vehicle.ApplyInstalledParts();
    }

    public void SetNewParams ()
    {
	    _state.fuel = fuel;
	    SaveCurrentVehicle();
    }

	public void Buytoplivo () {
		targetfuel = maxfuel - fuel;
		pokupaem = true;
	}
	public void CloseNotMoney() { NotMoney.SetActive(false); }

	void Update()
	{
		if (_vehicle == null) return;

		UpdateFuelInfo();
		HandleFuelPurchase();
		UpdateFuelUI();
		UpdateUIText();
	}
	
	void UpdateFuelInfo()
	{
		fuel = _vehicle.state.fuel;
		maxfuel = _vehicle.state.maxFuel;
		fuelType = _vehicle.state.fuelType;

		price = fuelType switch
		{
			FuelType.Diesel => pricetoplivoD,
			FuelType.Gas => pricetoplivoG,
			FuelType.Gasoline => pricetoplivoB,
			FuelType.Methane => pricetoplivoM,
			_ => 0
		};

		SetFuelTypeUI(fuelType);
	}
	
	void SetFuelTypeUI(FuelType type)
	{
		M.SetActive(type == FuelType.Methane);
		B.SetActive(type == FuelType.Gasoline);
		G.SetActive(type == FuelType.Gas);
		D.SetActive(type == FuelType.Diesel);
	}
	
	void HandleFuelPurchase()
	{
		if (!pokupaem) return;

		if (targetfuel > 0)
		{
			if (Main.Money >= (int)price)
			{
				targetfuel--;
				fuel++;
				litri++;
				dengi += (int)price;
				Main.Money -= (int)price;
				azsSound.SetActive(true);
			}
			else
			{
				pokupaem = false;
				azsSound.SetActive(false);
				NotMoney.SetActive(true);
			}
		}
		else
		{
			pokupaem = false;
			azsSound.SetActive(false);
		}

		_vehicle.state.fuel = fuel; // Обновляем состояние
	}
	
	void UpdateFuelUI()
	{
		fuelstrelka.transform.rotation = Quaternion.Lerp(
			transform.rotation,
			Quaternion.Euler(0, 0, (fuel / maxfuel * -102)),
			5
		);
	}
	
	void UpdateUIText()
	{
		litritext.text = $"{litri} L";
		dengitext.text = $"{dengi} R";
	}
	
	void SaveCurrentVehicle()
	{
		if (_vehicle == null)
		{
			Debug.LogWarning("VehicleRuntime не инициализирован, сохранение невозможно.");
			return;
		}

		VehicleState saveData = _vehicle.ToSaveData();
		VehicleSaveSystem.SaveVehicleState(saveData);

		Debug.Log("Состояние машины сохранено.");
	}

	public void CloseTerminal () 
	{
        pic.Play();
        litri = 0;
		dengi = 0;
		insideAZS.SetActive (true);
	}
	
}


