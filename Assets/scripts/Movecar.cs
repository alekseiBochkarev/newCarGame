using System.Collections;
using System.Collections.Generic;
using Cars;
using UnityEngine;
using UnityEngine.UI;

public class Movecar : MonoBehaviour {

	public int contrGruz;
	public float dampTime = 0f;
	private Vector3 velocity = Vector3.zero;
	public Transform target;
	public int carnumber;

	public Text moneytext;

	WheelJoint2D [] wheelJoints;
	JointMotor2D frontWheel;
	JointMotor2D backWheel;

	private GameObject _prefcarclon;
	
	public float kilometers;
	public float XP;
	public float fuel;
	public float maxFuel;
	public float damage;
	public float maxSpeed;
	private float maxBackSpeed;
	public float acceleration;
	private float deacceleration;
	public float brakeForce;
	private float gravity = 9.8f;
	public float angleCar = 0f;

    public float motorResCurr;
	public float kolodkiResCurr;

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
	public float maxfuel;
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
	
  public VehicleDatabase vehicleDatabase;

    public void Awake(){
	    int carNumber = Main.CarNumber;

	    VehicleEntry entry = vehicleDatabase.vehicles.Find(v => v.carNumber == carNumber);

	    if (entry != null && entry.data != null && entry.data.vehiclePrefab != null)
	    {
		    VehicleData data = entry.data;

		    _prefcarclon = Instantiate(data.vehiclePrefab, startpos, Quaternion.identity);
		    target = _prefcarclon.transform;

		    maxfuel = data.fuel;
		    kilometers = data.kilometers;
		    fuel = data.fuel;
		    maxFuel = data.maxFuel;
		    damage = data.damage;
		    maxSpeed = data.maxSpeed;
		    maxBackSpeed = data.maxBackSpeed;
		    acceleration = data.acceleration;
		    deacceleration = data.deacceleration;
		    brakeForce = data.brakeForce;
		    fuelType = data.fuelType;
	    }
	    else
	    {
		    Debug.LogError("Машина с номером " + carNumber + " не найдена в базе данных!");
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


	public void Braker () {
		brakeclickedIs = true;
		brkclick += 1;
		if (kolodkiResCurr < 1000f)
		{
			Scrip.Play();
		}
	}

	public void DeBraker () {
		brakeclickedIs = false;
		brkclick -= 1;
		Scrip.Stop();
	}
	
    void FixedUpdate() {
        frontWheel.motorSpeed = backWheel.motorSpeed;
        angleCar = _prefcarclon.transform.localEulerAngles.z;

        LoadCurrentVehicle();
        
        if (angleCar >= 180) {
            angleCar = angleCar - 360;
        }

        // счетчик километров
        if (curpos.x < _prefcarclon.transform.position.x) {
            kilometers += (_prefcarclon.transform.position.x - curpos.x) / 3.807f;
			XP += (_prefcarclon.transform.position.x - curpos.x) / 3.807f;

			if (fuel > 0 && indicator == 1) 
			{
                fuel -= (_prefcarclon.transform.position.x - curpos.x) / 3.807f / 100 * damage;
            } 
			else if (fuel > 0 && indicator == 0)
			{
                
            }
			else
			{
				fuel = 0;
			}

            if (motorResCurr > 10f) {
                motorResCurr -= (_prefcarclon.transform.position.x - curpos.x) / 3.807f;
                if (motorResCurr < 2000f) {
                    acceleration += (-(_prefcarclon.transform.position.x - curpos.x) / 3.807f) * 1.75f * acceleration / 2000;
                    damage += ((_prefcarclon.transform.position.x - curpos.x) / 3.807f) * 0.75f * damage / 2000;					
				}
            } else {
                motorResCurr = 0;
				maxSpeed += ((_prefcarclon.transform.position.x - curpos.x) / 3.807f) * 50f;
				acceleration = 50f;
			}

            if (kolodkiResCurr > 10f) {
                kolodkiResCurr -= (_prefcarclon.transform.position.x - curpos.x) / 3.807f;
                if (kolodkiResCurr < 1000f) {
                    brakeForce += (-(_prefcarclon.transform.position.x - curpos.x) / 3.807f) * brakeForce * 1f / 1000;
                }
            } else {
                kolodkiResCurr = 0;
				brakeForce = 200;
            }
            curpos.x = _prefcarclon.transform.position.x;

        } else {
            kilometers += -(_prefcarclon.transform.position.x - curpos.x) / 3.807f;
            curpos.x = _prefcarclon.transform.position.x;
            if (fuel > 0) {
                fuel -= -(_prefcarclon.transform.position.x - curpos.x) / 3.807f / 100 * damage;
            } else {
                fuel = 0;
            }
        }
        kiloint = (int)kilometers;
        kmtext.text = kiloint.ToString();

		if (maxSpeed >= 0)
		{
			maxSpeed = 0;
		}

        if (backWheel.motorSpeed < 0) {
            speed = -backWheel.motorSpeed / 20f;
        } else {
            speed = backWheel.motorSpeed / 20f;
        }

        strelka.transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, (speed / -0.44f)), 5);
        fuelstrelka.transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, (fuel / maxfuel * (-96))), 7);
        // включение датчиков
        if (fuel / maxfuel < 0.2f) {
            DFuel.SetActive(true);
        } else {
            DFuel.SetActive(false);
        }

        if (motorResCurr < 2000f) {
            OIL.SetActive(true);
        } else {
            OIL.SetActive(false);
        }

        if (kolodkiResCurr < 1000f) {
            DBrake.SetActive(true);
			if (brkclick == 1)
			{
				if (speed < 10)
					Scrip.Stop();
			}
			if (brkclick == 0)
			{
				Scrip.Stop();
			}
			
		} 
		else 
		{
            DBrake.SetActive(false);
        }

        //движение камеры
        if (target) {
            Vector3 point = GetComponent<Camera>().WorldToViewportPoint(new Vector3(target.position.x, target.position.y, target.position.z));
            Vector3 delta = new Vector3(target.position.x, target.position.y, target.position.z) - GetComponent<Camera>().ViewportToWorldPoint(new Vector3(0.3f, 0.65f, point.z)); //(new Vector3(0.5, 0.5, point.z));
            Vector3 destination = transform.position + delta;
            transform.position = Vector3.SmoothDamp(transform.position, destination, ref velocity, dampTime);
        }

        //движение автомобиля

        if (brakeclickedIs == false) {
            if (fuel > 0) {
                if (accelclickedIs == true) {
                    backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (acceleration - gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, maxSpeed + gravity * Mathf.PI * (angleCar / 180) * 80 * 2, maxBackSpeed);
                } else if (backWheel.motorSpeed < 0) {
                    backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, maxSpeed + gravity * Mathf.PI * (angleCar / 180) * 80 * 2, 0);
                } else if (backWheel.motorSpeed > 0) {
                    backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (-deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, 0, maxBackSpeed);
                } else if (angleCar < 0) {
                    backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, maxSpeed + gravity * Mathf.PI * (angleCar / 180) * 80 * 2, 0);
                } else {
                    backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (-deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, 0, maxBackSpeed);
                }
			}
			else if (backWheel.motorSpeed < 0)
			{
				backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, maxSpeed + gravity * Mathf.PI * (angleCar / 180) * 80 * 2, 0);
			}
			else if (backWheel.motorSpeed > 0)
			{
				backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (-deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, 0, maxBackSpeed);
			}
			else if (angleCar < 0)
			{
				backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, maxSpeed + gravity * Mathf.PI * (angleCar / 180) * 80 * 2, 0);
			}
			else
			{
				backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (-deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, 0, maxBackSpeed);
			}
        } else {
            if (backWheel.motorSpeed > 0) {
                backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - brakeForce * Time.deltaTime, 0, maxBackSpeed);
            } else if (backWheel.motorSpeed < 0) {
                backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed + brakeForce * Time.deltaTime, maxSpeed, 0);
            }
        }
        wheelJoints[1].motor = backWheel;
        wheelJoints[0].motor = frontWheel;
                  
        carSound[0].pitch = Mathf.Clamp(-(backWheel.motorSpeed / 750), 0.1f, 5f);
		carSound[0].volume = Mathf.Clamp(-(backWheel.motorSpeed / 500), 0f, 1f);

		if (backWheel.motorSpeed < 1500f && backWheel.motorSpeed >= -350f){
			carSound[1].volume = 0.3f; 
		}
		else {
			carSound[1].volume = 0f;
		}

		if (fuel == 0 && indicator == 1)
        {
            OffZazhiganie();
			indicator = 0;
        }                    
        SaveCurrentVehicle();
        
		moneytext.text = Main.Money.ToString ();
	}
    
	void SaveCurrentVehicle()
	{
		VehicleEntry entry = vehicleDatabase.vehicles.Find(v => v.carNumber == Main.CarNumber);
		if (entry != null)
		{
			VehicleSaveSystem.SaveVehicleState(
				entry.data,
				kilometers,
				fuel,
				maxFuel,
				damage,
				motorResCurr,
				kolodkiResCurr,
				brakeForce,
				acceleration,
				XP,
				fuelType
			);
		}
	}
    
    void LoadCurrentVehicle()
	{
		VehicleEntry entry = vehicleDatabase.vehicles.Find(v => v.carNumber == Main.CarNumber);
		if (entry != null)
		{
			VehicleState state = VehicleSaveSystem.LoadVehicleState(entry.data.id);
			if (state != null)
			{
				kilometers = state.kilometers;
				fuel = state.fuel;
				maxFuel = state.maxFuel;
				damage = state.damage;
				motorResCurr = state.motorResCurrent;
				kolodkiResCurr = state.padsResCurrent;
				brakeForce = state.brakeForce;
				acceleration = state.acceleration;
				XP = state.xp;
				fuelType = state.fuelType;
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
