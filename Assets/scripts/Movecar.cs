using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cars;
using UnityEngine;
using UnityEngine.UI;

public class Movecar : MonoBehaviour {

	public int contrGruz;
	public float dampTime = 0f;
	private Vector3 velocity = Vector3.zero;
	public Transform target;
	
	private Camera _camera;

	public Text moneytext;

	WheelJoint2D [] wheelJoints;
	JointMotor2D frontWheel;
	JointMotor2D backWheel;

	private GameObject _prefcarclon;
	
	public float kilometers;
	public float XP;

	private float gravity = 9.8f;
	public float angleCar = 0f;
	
	public Vector3 startpos = new Vector3 (3.420f, 0.77f, 0f);
	public Vector3 curpos;
	public float masscar;
	public AudioSource[] carSound;
	public AudioSource Scrip;
	public int brkclick = 0;


	public int kiloint;
	public Text kmtext;
	public int fuelint;
	//public Text fueltext;
	public float speed;
	//public float maxfuel;
	public FuelType fuelType;

	public GameObject strelka;
	public GameObject fuelstrelka;

	public bool accelclickedIs = false;
	public bool brakeclickedIs = false;

	//инфо картинки
	public GameObject OIL;
	public GameObject DBrake;
	public GameObject DFuel;
    public GameObject Zazhiganie;
    public GameObject ZazhiganieVikl;
    public GameObject BlockGazImage;
	public GameObject OnZag;
	public int indicator;
  //  public GameObject RadarSignal;
	
	private VehicleDatabase _vehicleDatabase;
	private VehicleRuntime _vehicle;

	public void Awake()
	{
		_camera = GetComponent<Camera>();
		_vehicleDatabase = VehicleDatabaseHolder.Instance.vehicleDatabase;
		int carNumber = Main.CarNumber;

		VehicleEntry entry = _vehicleDatabase.vehicles.Find(v => v.carNumber == carNumber);

		if (entry != null && entry.data != null && entry.data.vehiclePrefab != null)
		{
			VehicleData data = entry.data;

			// Загружаем сохранённое состояние
			var savedState = VehicleSaveSystem.LoadVehicleState(data.id);

			// Создаём runtime-объект
			_vehicle = new VehicleRuntime(data, savedState);

			// Применяем установленные запчасти
			_vehicle.ApplyInstalledParts();

            // Спавним машину
            _prefcarclon = Instantiate(data.vehiclePrefab, startpos, Quaternion.identity);
			target = _prefcarclon.transform;

			LogVehicleState(savedState, data);
		}
		else
		{
			Debug.LogError("Машина с номером " + carNumber + " не найдена в базе данных!");
		}
	}
	
	private void LogVehicleState(VehicleState state, VehicleData data)
	{
		//var debugPanel = FindObjectOfType<DebugPanel>();
		//if (debugPanel == null || state == null || data == null) return;

		string log = $"[Vehicle Debug Info]\n" +
		             $"ID: {state.id} ({data.displayName})\n" +
		             $"Fuel: {state.fuel}/{state.maxFuel} fuelType {state.fuelType} (Default: {data.defaultFuelType})\n" +
		             $"Damage: {state.damage}/{state.maxDamage}\n" +
		             $"Acceleration: {state.acceleration}/{state.maxAcceleration}\n" +
		             $"Brake Force: {state.brakeForce}/{state.maxBrakeForce}\n" +
		             $"Motor Resource: {state.motorResCurr}/{state.motorResMax}\n" +
		             $"Pads Resource: {state.padsResCurr}/{state.padsResMax}\n" +
		             $"Carrying Capacity: {state.carryingCapacity}\n" +
		             $"Max Speed: {state.maxSpeed}, Max Back Speed: {data.maxBackSpeed}\n" +
		             $"Deacceleration: {data.deacceleration}\n" +
		             $"Kilometers: {state.kilometers}\n" +
		             $"XP: {state.xp}\n" +
		             $"Installed Parts: {state.installedParts?.Count ?? 0}";

		DebugPanel.Instance?.Log(log);
        
		if (state.installedParts != null)
		{
			foreach (var part in state.installedParts)
			{
				DebugPanel.Instance?.Log($"Installed Part: {part.partId}, Durability: {part.currentDurability}");
			}
		}
	}

	void Start () {
		contrGruz = Main.contrGruz;
        indicator = 0;        
		wheelJoints = _prefcarclon.GetComponents<WheelJoint2D> ();
		backWheel = wheelJoints [1].motor;
		frontWheel = wheelJoints [0].motor;
		curpos = startpos;
		carSound = _prefcarclon.GetComponents<AudioSource> ();
        carSound[0].Pause();
        carSound[1].Pause();       
    }

	public void Acceler () {
		accelclickedIs = true;
	}

	public void Deacceler () {
		accelclickedIs = false;
	}


	public void Braker()
	{
		brakeclickedIs = true;
		brkclick += 1;

		var brakePads = _vehicle.installedParts
			.FirstOrDefault(p => p.partData is BrakePadData);

		if (brakePads != null && brakePads.currentDurability < 1000f)
		{
			Scrip.Play();
		}
	}

	public void DeBraker () {
		brakeclickedIs = false;
		brkclick -= 1;
		Scrip.Stop();
	}
	
	void FixedUpdate()
	{
		if (_vehicle == null) return;

		frontWheel.motorSpeed = backWheel.motorSpeed;

		UpdateAngle();
		UpdateKilometersAndFuel();
		UpdateDurability();
		UpdateUI();
		UpdateCamera();
		UpdateMovement();
		UpdateSound();
		CheckWarnings();

		SaveCurrentVehicle();
	}
	
	void UpdateAngle()
	{
		angleCar = _prefcarclon.transform.localEulerAngles.z;
		if (angleCar >= 180)
			angleCar -= 360;
	}
	
	void UpdateKilometersAndFuel()
	{
		float deltaX = _prefcarclon.transform.position.x - curpos.x;
		float distance = Mathf.Abs(deltaX) / 3.807f;

		if (deltaX != 0)
		{
			_vehicle.state.kilometers += distance;
			XP += distance;

			if (_vehicle.state.fuel > 0 && indicator == 1)
			{
				_vehicle.state.fuel -= distance / 100f * _vehicle.state.damage;
			}
			else if (_vehicle.state.fuel <= 0)
			{
				_vehicle.state.fuel = 0;
			}

			curpos.x = _prefcarclon.transform.position.x;
		}

		kiloint = (int)_vehicle.state.kilometers;
	}
	
	void UpdateDurability()
	{
		float distance = Mathf.Abs(_prefcarclon.transform.position.x - curpos.x) / 3.807f;

		var engine = _vehicle.GetInstalledPart<EngineData>();
		var enginePart = _vehicle.installedParts.FirstOrDefault(p => p.partData is EngineData);

		if (enginePart != null && enginePart.currentDurability > 10f)
		{
			enginePart.currentDurability -= distance;

			if (enginePart.currentDurability < 2000f)
			{
				_vehicle.state.acceleration += -distance * 1.75f * _vehicle.state.acceleration / 2000;
				_vehicle.state.damage += distance * 0.75f * _vehicle.state.damage / 2000;
			}
		}
		else if (enginePart != null)
		{
			enginePart.currentDurability = 0;
			_vehicle.state.maxSpeed += distance * 50f;
			_vehicle.state.acceleration = 50f;
		}

		var brakes = _vehicle.installedParts.FirstOrDefault(p => p.partData is BrakePadData);
		if (brakes != null && brakes.currentDurability > 10f)
		{
			brakes.currentDurability -= distance;
			if (brakes.currentDurability < 1000f)
			{
				_vehicle.state.brakeForce += -distance * _vehicle.state.brakeForce / 1000;
			}
		}
		else if (brakes != null)
		{
			brakes.currentDurability = 0;
			_vehicle.state.brakeForce = 200;
		}
	}
	
	void UpdateUI()
	{
		kmtext.text = kiloint.ToString();
		fuelstrelka.transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, (_vehicle.state.fuel / _vehicle.state.maxFuel * -96)), 7);
		moneytext.text = Main.Money.ToString();
	}
	
	void CheckWarnings()
	{
		DFuel.SetActive(_vehicle.state.fuel / _vehicle.state.maxFuel < 0.2f);

		var engine = _vehicle.installedParts.FirstOrDefault(p => p.partData is EngineData);
		OIL.SetActive(engine != null && engine.currentDurability < 2000f);

		var brakes = _vehicle.installedParts.FirstOrDefault(p => p.partData is BrakePadData);
		if (brakes != null && brakes.currentDurability < 1000f)
		{
			DBrake.SetActive(true);
			if (brkclick == 0 || (brkclick == 1 && speed < 10))
			{
				Scrip.Stop();
			}
		}
		else
		{
			DBrake.SetActive(false);
		}
	}
	
	void UpdateCamera()
	{
		if (target is null) return;

		Vector3 point = _camera.WorldToViewportPoint(target.position);
		Vector3 delta = target.position - _camera.ViewportToWorldPoint(new Vector3(0.3f, 0.65f, point.z));
		Vector3 destination = transform.position + delta;

		transform.position = Vector3.SmoothDamp(transform.position, destination, ref velocity, dampTime);
	}
	
	void UpdateMovement()
	{
	    float acc = _vehicle.state.acceleration;
	    float dec = _vehicle.vehicleData.deacceleration; // можно хранить в VehicleData
	    float maxSpeed = _vehicle.state.maxSpeed;
	    float maxBackSpeed = _vehicle.vehicleData.maxBackSpeed;
	    float brakeForce = _vehicle.state.brakeForce;

	    float angleFactor = gravity * Mathf.PI * (angleCar / 180) * 80;

	    if (!brakeclickedIs)
	    {
	        if (_vehicle.state.fuel > 0)
	        {
	            if (accelclickedIs)
	            {
	                backWheel.motorSpeed = Mathf.Clamp(
	                    backWheel.motorSpeed - (acc - angleFactor) * Time.deltaTime,
	                    maxSpeed + angleFactor * 2,
	                    maxBackSpeed
	                );
	            }
	            else if (backWheel.motorSpeed < 0)
	            {
	                backWheel.motorSpeed = Mathf.Clamp(
	                    backWheel.motorSpeed - (dec - 2.5f * angleFactor) * Time.deltaTime,
	                    maxSpeed + angleFactor * 2,
	                    0
	                );
	            }
	            else if (backWheel.motorSpeed > 0)
	            {
	                backWheel.motorSpeed = Mathf.Clamp(
	                    backWheel.motorSpeed + (-dec - 2.5f * angleFactor) * Time.deltaTime,
	                    0,
	                    maxBackSpeed
	                );
	            }
	            else if (angleCar < 0)
	            {
	                backWheel.motorSpeed = Mathf.Clamp(
	                    backWheel.motorSpeed - (dec - 2.5f * angleFactor) * Time.deltaTime,
	                    maxSpeed + angleFactor * 2,
	                    0
	                );
	            }
	            else
	            {
	                backWheel.motorSpeed = Mathf.Clamp(
	                    backWheel.motorSpeed + (-dec - 2.5f * angleFactor) * Time.deltaTime,
	                    0,
	                    maxBackSpeed
	                );
	            }
	        }
	        else
	        {
	            // без топлива — просто замедляемся
	            if (backWheel.motorSpeed < 0)
	            {
	                backWheel.motorSpeed = Mathf.Clamp(
	                    backWheel.motorSpeed - (dec - 2.5f * angleFactor) * Time.deltaTime,
	                    maxSpeed + angleFactor * 2,
	                    0
	                );
	            }
	            else if (backWheel.motorSpeed > 0)
	            {
	                backWheel.motorSpeed = Mathf.Clamp(
	                    backWheel.motorSpeed + (-dec - 2.5f * angleFactor) * Time.deltaTime,
	                    0,
	                    maxBackSpeed
	                );
	            }
	        }
	    }
	    else
	    {
	        // торможение
	        if (backWheel.motorSpeed > 0)
	        {
	            backWheel.motorSpeed = Mathf.Clamp(
	                backWheel.motorSpeed - brakeForce * Time.deltaTime,
	                0,
	                maxBackSpeed
	            );
	        }
	        else if (backWheel.motorSpeed < 0)
	        {
	            backWheel.motorSpeed = Mathf.Clamp(
	                backWheel.motorSpeed + brakeForce * Time.deltaTime,
	                maxSpeed,
	                0
	            );
	        }
	    }

	    // передаём моторы в колёса
	    wheelJoints[1].motor = backWheel;
	    wheelJoints[0].motor = frontWheel;
	}
	
	void UpdateSound()
	{
		float motorSpeed = backWheel.motorSpeed;

		carSound[0].pitch = Mathf.Clamp(-motorSpeed / 750f, 0.1f, 5f);
		carSound[0].volume = Mathf.Clamp(-motorSpeed / 500f, 0f, 1f);

		if (motorSpeed < 1500f && motorSpeed >= -350f)
		{
			carSound[1].volume = 0.3f;
		}
		else
		{
			carSound[1].volume = 0f;
		}
	}
    
	void SaveCurrentVehicle()
	{
		if (_vehicle == null) return;

		VehicleState saveData = _vehicle.ToSaveData();
		VehicleSaveSystem.SaveVehicleState(saveData);
	}
    
	void LoadCurrentVehicle()
	{
		VehicleEntry entry = _vehicleDatabase.vehicles.Find(v => v.carNumber == Main.CarNumber);
		if (entry != null)
		{
			VehicleState loadedState = VehicleSaveSystem.LoadVehicleState(entry.data.id);
			if (loadedState != null)
			{
				_vehicle = new VehicleRuntime(entry.data, loadedState);
				_vehicle.ApplyInstalledParts();
			}
		}
	}

    public void OnZazhiganie ()
    {
		indicator = 1;
		carSound[2].Play();
        Zazhiganie.SetActive(true);
        ZazhiganieVikl.SetActive(false);
        carSound[0].Play();
        carSound[1].Play();
        BlockGazImage.SetActive(false);        
		OnZag.SetActive(true);
    }

    public void OffZazhiganie ()
    {
		indicator = 0;
		Zazhiganie.SetActive(false);
        ZazhiganieVikl.SetActive(true);
        carSound[2].Play();
        carSound[0].Pause();
        carSound[1].Pause();
        BlockGazImage.SetActive(true);
		OnZag.SetActive(false);
		Deacceler();
    }
}
