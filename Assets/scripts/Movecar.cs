using System.Collections;
using System.Collections.Generic;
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

	GameObject prefcarclon;
	public GameObject prefcar1;
	public GameObject prefcar2;
	public GameObject prefcar3;
	public GameObject prefcar4;
	public GameObject prefcar5;
	public GameObject prefcar6;
	public GameObject prefcar7;
	public GameObject prefcar8;
	public GameObject prefcar9;
	public GameObject prefcar10;
	public GameObject prefcar11;
	public GameObject prefcar12;
	public GameObject prefcar13;
	public GameObject prefcar14;
	public GameObject prefcar15;
	public GameObject prefcar16;
	public GameObject prefcar17;
	public GameObject prefcar18;
	public GameObject prefcar19;
	public GameObject prefcar20;
	public GameObject prefcar21;
	public GameObject prefcar22; //зил + новый прицеп
	public GameObject prefcar23; //маз1
	public GameObject prefcar24;
	public GameObject prefcar25;
	public GameObject prefcar26;
	public GameObject prefcar27;
	public GameObject prefcar28;
	public GameObject prefcar29; //маз2
	public GameObject prefcar30;
	public GameObject prefcar31;
	public GameObject prefcar32;
	public GameObject prefcar33;
	public GameObject prefcar34; //маз3
	public GameObject prefcar35;
	public GameObject prefcar36;
	public GameObject prefcar37;
	public GameObject prefcar38;
	public GameObject prefcar39; //маз4
	public GameObject prefcar40;
	public GameObject prefcar41;
	public GameObject prefcar42;
	public GameObject prefcar43;//avtobus1
	public GameObject prefcar44;//avtobus2
	public GameObject prefcar45;//avt3
	public GameObject prefcar46;//avt4
	public GameObject prefcar47;//avt5
	public GameObject prefcar48;//avt6
	public GameObject prefcar49;//avt7
    public GameObject prefcar50;//combi+прицеп1
    public GameObject prefcar51;//combi+прицеп2
    public GameObject prefcar52;//combi+прицеп3
    public GameObject prefcar53;//combi+прицеп13
    public GameObject prefcar54;//picup+13pricep
    public GameObject prefcar55;//ven+13pricep
    public GameObject prefcar56;//furgon+13pricep
	public GameObject prefcar57;//KAS AMOF15
	//public GameObject prefcar57;// moped - click
	public float kilometers;
	public float XP;
	public float fuel;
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


    public void Awake(){
		carnumber = Main.CarNumber;
		switch (carnumber) {
		case 1:
			maxfuel = Dvigateli.MaxfuelIzh;
			prefcarclon = Instantiate (prefcar1, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersIzh2715;
			fuel = Main.FuelIzh2715;
			damage = Main.DamageIzh2715;
			maxSpeed = Main.MaxSpeedIzh2715;
			maxBackSpeed = Main.MaxBackSpeedIzh2715;
			acceleration = Main.AccelerationIzh2715;
			deacceleration = Main.DeaccelerationIzh2715;
			brakeForce = Main.BrakeForceIzh2715;
			break;
		case 2:
			maxfuel = Dvigateli.MaxfuelUaz;
			prefcarclon = Instantiate (prefcar2, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersUaz;
			fuel = Main.FuelUaz;
			damage = Main.DamageUaz;
			maxSpeed = Main.MaxSpeedUaz;
			maxBackSpeed = Main.MaxBackSpeedUaz;
			acceleration = Main.AccelerationUaz;
			deacceleration = Main.DeaccelerationUaz;
			brakeForce = Main.BrakeForceUaz;
			break;
		case 3:
			maxfuel = Dvigateli.MaxfuelUazcomandos;
			prefcarclon = Instantiate (prefcar3, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersUazkomandos;
			fuel = Main.FuelUazkomandos;
			damage = Main.DamageUazkomandos;
			maxSpeed = Main.MaxSpeedUazkomandos;
			maxBackSpeed = Main.MaxBackSpeedUazkomandos;
			acceleration = Main.AccelerationUazkomandos;
			deacceleration = Main.DeaccelerationUazkomandos;
			brakeForce = Main.BrakeForceUazkomandos;
			break;
		case 4:
			maxfuel = Dvigateli.MaxfuelGazel;
			prefcarclon = Instantiate (prefcar4, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersGazel3302;
			fuel = Main.FuelGazel3302;
			damage = Main.DamageGazel3302;
			maxSpeed = Main.MaxSpeedGazel3302;
			maxBackSpeed = Main.MaxBackSpeedGazel3302;
			acceleration = Main.AccelerationGazel3302;
			deacceleration = Main.DeaccelerationGazel3302;
			brakeForce = Main.BrakeForceGazel3302;
			break;
		case 5:
			maxfuel = Dvigateli.MaxfuelGaz53;
			prefcarclon = Instantiate (prefcar5, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersGaz53;
			fuel = Main.FuelGaz53;
			damage = Main.DamageGaz53;
			maxSpeed = Main.MaxSpeedGaz53;
			maxBackSpeed = Main.MaxBackSpeedGaz53;
			acceleration = Main.AccelerationGaz53;
			deacceleration = Main.DeaccelerationGaz53;
			brakeForce = Main.BrakeForceGaz53;
			break;
		case 6:
			maxfuel = Dvigateli.MaxfuelZil;
			prefcarclon = Instantiate (prefcar6, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersZil130;
			fuel = Main.FuelZil130;
			damage = Main.DamageZil130;
			maxSpeed = Main.MaxSpeedZil130;
			maxBackSpeed = Main.MaxBackSpeedZil130;
			acceleration = Main.AccelerationZil130;
			deacceleration = Main.DeaccelerationZil130;
			brakeForce = Main.BrakeForceZil130;
			break;
		case 7:
			maxfuel = Dvigateli.MaxfuelZilb1;
			prefcarclon = Instantiate (prefcar7, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersZil130b1;
			fuel = Main.FuelZil130b1;
			damage = Main.DamageZil130b1;
			maxSpeed = Main.MaxSpeedZil130b1;
			maxBackSpeed = Main.MaxBackSpeedZil130b1;
			acceleration = Main.AccelerationZil130b1;
			deacceleration = Main.DeaccelerationZil130b1;
			brakeForce = Main.BrakeForceZil130b1;
			break;
		case 8:
			maxfuel = Dvigateli.MaxfuelIzh;
			prefcarclon = Instantiate (prefcar8,startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersIzh2715;
			fuel = Main.FuelIzh2715;
			damage = Main.DamageIzh2715;
			maxSpeed = Main.MaxSpeedIzh2715;
			maxBackSpeed = Main.MaxBackSpeedIzh2715;
			acceleration = Main.AccelerationIzh2715;
			deacceleration = Main.DeaccelerationIzh2715;
			brakeForce = Main.BrakeForceIzh2715;
			break;
		case 9:
			maxfuel = Dvigateli.MaxfuelIzh;
			prefcarclon = Instantiate (prefcar9,startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersIzh2715;
			fuel = Main.FuelIzh2715;
			damage = Main.DamageIzh2715;
			maxSpeed = Main.MaxSpeedIzh2715;
			maxBackSpeed = Main.MaxBackSpeedIzh2715;
			acceleration = Main.AccelerationIzh2715;
			deacceleration = Main.DeaccelerationIzh2715;
			brakeForce = Main.BrakeForceIzh2715;
			break;
		case 10:
			maxfuel = Dvigateli.MaxfuelIzh;
			prefcarclon = Instantiate (prefcar10,startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersIzh2715;
			fuel = Main.FuelIzh2715;
			damage = Main.DamageIzh2715;
			maxSpeed = Main.MaxSpeedIzh2715;
			maxBackSpeed = Main.MaxBackSpeedIzh2715;
			acceleration = Main.AccelerationIzh2715;
			deacceleration = Main.DeaccelerationIzh2715;
			brakeForce = Main.BrakeForceIzh2715;
			break;
            case 54:
                maxfuel = Dvigateli.MaxfuelIzh;
                prefcarclon = Instantiate(prefcar54, startpos, Quaternion.identity) as GameObject;
                target = prefcarclon.transform;
                kilometers = Main.KilometersIzh2715;
                fuel = Main.FuelIzh2715;
                damage = Main.DamageIzh2715;
                maxSpeed = Main.MaxSpeedIzh2715;
                maxBackSpeed = Main.MaxBackSpeedIzh2715;
                acceleration = Main.AccelerationIzh2715;
                deacceleration = Main.DeaccelerationIzh2715;
                brakeForce = Main.BrakeForceIzh2715;
                break;
            case 11:
			maxfuel = Dvigateli.MaxfuelUaz;
			prefcarclon = Instantiate (prefcar11,startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersUaz;
			fuel = Main.FuelUaz;
			damage = Main.DamageUaz;
			maxSpeed = Main.MaxSpeedUaz;
			maxBackSpeed = Main.MaxBackSpeedUaz;
			acceleration = Main.AccelerationUaz;
			deacceleration = Main.DeaccelerationUaz;
			brakeForce = Main.BrakeForceUaz;
			break;
		case 12:
			maxfuel = Dvigateli.MaxfuelUaz;
			prefcarclon = Instantiate (prefcar12,startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersUaz;
			fuel = Main.FuelUaz;
			damage = Main.DamageUaz;
			maxSpeed = Main.MaxSpeedUaz;
			maxBackSpeed = Main.MaxBackSpeedUaz;
			acceleration = Main.AccelerationUaz;
			deacceleration = Main.DeaccelerationUaz;
			brakeForce = Main.BrakeForceUaz;
			break;
		case 13:
			maxfuel = Dvigateli.MaxfuelUaz;
			prefcarclon = Instantiate (prefcar13,startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersUaz;
			fuel = Main.FuelUaz;
			damage = Main.DamageUaz;
			maxSpeed = Main.MaxSpeedUaz;
			maxBackSpeed = Main.MaxBackSpeedUaz;
			acceleration = Main.AccelerationUaz;
			deacceleration = Main.DeaccelerationUaz;
			brakeForce = Main.BrakeForceUaz;
			break;
            case 55:
                maxfuel = Dvigateli.MaxfuelUaz;
                prefcarclon = Instantiate(prefcar55, startpos, Quaternion.identity) as GameObject;
                target = prefcarclon.transform;
                kilometers = Main.KilometersUaz;
                fuel = Main.FuelUaz;
                damage = Main.DamageUaz;
                maxSpeed = Main.MaxSpeedUaz;
                maxBackSpeed = Main.MaxBackSpeedUaz;
                acceleration = Main.AccelerationUaz;
                deacceleration = Main.DeaccelerationUaz;
                brakeForce = Main.BrakeForceUaz;
                break;
            case 14:
			maxfuel = Dvigateli.MaxfuelGazel;
			prefcarclon = Instantiate (prefcar14,startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersGazel3302;
			fuel = Main.FuelGazel3302;
			damage = Main.DamageGazel3302;
			maxSpeed = Main.MaxSpeedGazel3302;
			maxBackSpeed = Main.MaxBackSpeedGazel3302;
			acceleration = Main.AccelerationGazel3302;
			deacceleration = Main.DeaccelerationGazel3302;
			brakeForce = Main.BrakeForceGazel3302;
			break;
		case 15:
			maxfuel = Dvigateli.MaxfuelGazel;
			prefcarclon = Instantiate (prefcar15,startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersGazel3302;
			fuel = Main.FuelGazel3302;
			damage = Main.DamageGazel3302;
			maxSpeed = Main.MaxSpeedGazel3302;
			maxBackSpeed = Main.MaxBackSpeedGazel3302;
			acceleration = Main.AccelerationGazel3302;
			deacceleration = Main.DeaccelerationGazel3302;
			brakeForce = Main.BrakeForceGazel3302;
			break;
		case 16:
			maxfuel = Dvigateli.MaxfuelGazel;
			prefcarclon = Instantiate (prefcar16,startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersGazel3302;
			fuel = Main.FuelGazel3302;
			damage = Main.DamageGazel3302;
			maxSpeed = Main.MaxSpeedGazel3302;
			maxBackSpeed = Main.MaxBackSpeedGazel3302;
			acceleration = Main.AccelerationGazel3302;
			deacceleration = Main.DeaccelerationGazel3302;
			brakeForce = Main.BrakeForceGazel3302;
			break;
            case 56:
                maxfuel = Dvigateli.MaxfuelGazel;
                prefcarclon = Instantiate(prefcar56, startpos, Quaternion.identity) as GameObject;
                target = prefcarclon.transform;
                kilometers = Main.KilometersGazel3302;
                fuel = Main.FuelGazel3302;
                damage = Main.DamageGazel3302;
                maxSpeed = Main.MaxSpeedGazel3302;
                maxBackSpeed = Main.MaxBackSpeedGazel3302;
                acceleration = Main.AccelerationGazel3302;
                deacceleration = Main.DeaccelerationGazel3302;
                brakeForce = Main.BrakeForceGazel3302;
                break;
            case 17:
			maxfuel = Dvigateli.MaxfuelGaz53;
			prefcarclon = Instantiate (prefcar17,startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersGaz53;
			fuel = Main.FuelGaz53;
			damage = Main.DamageGaz53;
			maxSpeed = Main.MaxSpeedGaz53;
			maxBackSpeed = Main.MaxBackSpeedGaz53;
			acceleration = Main.AccelerationGaz53;
			deacceleration = Main.DeaccelerationGaz53;
			brakeForce = Main.BrakeForceGaz53;
			break;
		case 18:
			maxfuel = Dvigateli.MaxfuelGaz53;
			prefcarclon = Instantiate (prefcar18,startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersGaz53;
			fuel = Main.FuelGaz53;
			damage = Main.DamageGaz53;
			maxSpeed = Main.MaxSpeedGaz53;
			maxBackSpeed = Main.MaxBackSpeedGaz53;
			acceleration = Main.AccelerationGaz53;
			deacceleration = Main.DeaccelerationGaz53;
			brakeForce = Main.BrakeForceGaz53;
			break;
		case 19:
			maxfuel = Dvigateli.MaxfuelZil;
			prefcarclon = Instantiate (prefcar19,startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersZil130;
			fuel = Main.FuelZil130;
			damage = Main.DamageZil130;
			maxSpeed = Main.MaxSpeedZil130;
			maxBackSpeed = Main.MaxBackSpeedZil130;
			acceleration = Main.AccelerationZil130;
			deacceleration = Main.DeaccelerationZil130;
			brakeForce = Main.BrakeForceZil130;
			break;
		case 20:
			maxfuel = Dvigateli.MaxfuelZil;
			prefcarclon = Instantiate (prefcar20,startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersZil130;
			fuel = Main.FuelZil130;
			damage = Main.DamageZil130;
			maxSpeed = Main.MaxSpeedZil130;
			maxBackSpeed = Main.MaxBackSpeedZil130;
			acceleration = Main.AccelerationZil130;
			deacceleration = Main.DeaccelerationZil130;
			brakeForce = Main.BrakeForceZil130;
			break;
		case 21:
			maxfuel = Dvigateli.MaxfuelZilb1;
			prefcarclon = Instantiate (prefcar21,startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersZil130b1;
			fuel = Main.FuelZil130b1;
			damage = Main.DamageZil130b1;
			maxSpeed = Main.MaxSpeedZil130b1;
			maxBackSpeed = Main.MaxBackSpeedZil130b1;
			acceleration = Main.AccelerationZil130b1;
			deacceleration = Main.DeaccelerationZil130b1;
			brakeForce = Main.BrakeForceZil130b1;
			break;
		case 22:
			maxfuel = Dvigateli.MaxfuelZilb1;
			prefcarclon = Instantiate (prefcar22, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersZil130b1;
			fuel = Main.FuelZil130b1;
			damage = Main.DamageZil130b1;
			maxSpeed = Main.MaxSpeedZil130b1;
			maxBackSpeed = Main.MaxBackSpeedZil130b1;
			acceleration = Main.AccelerationZil130b1;
			deacceleration = Main.DeaccelerationZil130b1;
			brakeForce = Main.BrakeForceZil130b1;
			break;
		case 23:
			maxfuel = Dvigateli.MaxfuelVIS500;
			prefcarclon = Instantiate (prefcar23, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS500;
			fuel = Main.FuelVIS500;
			damage = Main.DamageVIS500;
			maxSpeed = Main.MaxSpeedVIS500;
			maxBackSpeed = Main.MaxBackSpeedVIS500;
			acceleration = Main.AccelerationVIS500;
			deacceleration = Main.DeaccelerationVIS500;
			brakeForce = Main.BrakeForceVIS500;
			break;
		case 24:
			maxfuel = Dvigateli.MaxfuelVIS500;
			prefcarclon = Instantiate (prefcar24, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS500;
			fuel = Main.FuelVIS500;
			damage = Main.DamageVIS500;
			maxSpeed = Main.MaxSpeedVIS500;
			maxBackSpeed = Main.MaxBackSpeedVIS500;
			acceleration = Main.AccelerationVIS500;
			deacceleration = Main.DeaccelerationVIS500;
			brakeForce = Main.BrakeForceVIS500;
			break;
		case 25:
			maxfuel = Dvigateli.MaxfuelVIS500;
			prefcarclon = Instantiate (prefcar25, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS500;
			fuel = Main.FuelVIS500;
			damage = Main.DamageVIS500;
			maxSpeed = Main.MaxSpeedVIS500;
			maxBackSpeed = Main.MaxBackSpeedVIS500;
			acceleration = Main.AccelerationVIS500;
			deacceleration = Main.DeaccelerationVIS500;
			brakeForce = Main.BrakeForceVIS500;
			break;
		case 26:
			maxfuel = Dvigateli.MaxfuelVIS500;
			prefcarclon = Instantiate (prefcar26, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS500;
			fuel = Main.FuelVIS500;
			damage = Main.DamageVIS500;
			maxSpeed = Main.MaxSpeedVIS500;
			maxBackSpeed = Main.MaxBackSpeedVIS500;
			acceleration = Main.AccelerationVIS500;
			deacceleration = Main.DeaccelerationVIS500;
			brakeForce = Main.BrakeForceVIS500;
			break;
		case 27:
			maxfuel = Dvigateli.MaxfuelVIS500;
			prefcarclon = Instantiate (prefcar27, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS500;
			fuel = Main.FuelVIS500;
			damage = Main.DamageVIS500;
			maxSpeed = Main.MaxSpeedVIS500;
			maxBackSpeed = Main.MaxBackSpeedVIS500;
			acceleration = Main.AccelerationVIS500;
			deacceleration = Main.DeaccelerationVIS500;
			brakeForce = Main.BrakeForceVIS500;
			break;
		case 28:
			maxfuel = Dvigateli.MaxfuelVIS516;
			prefcarclon = Instantiate (prefcar28, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS516;
			fuel = Main.FuelVIS516;
			damage = Main.DamageVIS516;
			maxSpeed = Main.MaxSpeedVIS516;
			maxBackSpeed = Main.MaxBackSpeedVIS516;
			acceleration = Main.AccelerationVIS516;
			deacceleration = Main.DeaccelerationVIS516;
			brakeForce = Main.BrakeForceVIS516;
			break;
		case 29:
			maxfuel = Dvigateli.MaxfuelVIS516;
			prefcarclon = Instantiate (prefcar29, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS516;
			fuel = Main.FuelVIS516;
			damage = Main.DamageVIS516;
			maxSpeed = Main.MaxSpeedVIS516;
			maxBackSpeed = Main.MaxBackSpeedVIS516;
			acceleration = Main.AccelerationVIS516;
			deacceleration = Main.DeaccelerationVIS516;
			brakeForce = Main.BrakeForceVIS516;
			break;
		case 30:
			maxfuel = Dvigateli.MaxfuelVIS516;
			prefcarclon = Instantiate (prefcar30, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS516;
			fuel = Main.FuelVIS516;
			damage = Main.DamageVIS516;
			maxSpeed = Main.MaxSpeedVIS516;
			maxBackSpeed = Main.MaxBackSpeedVIS516;
			acceleration = Main.AccelerationVIS516;
			deacceleration = Main.DeaccelerationVIS516;
			brakeForce = Main.BrakeForceVIS516;
			break;
		case 31:
			maxfuel = Dvigateli.MaxfuelVIS516;
			prefcarclon = Instantiate (prefcar31, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS516;
			fuel = Main.FuelVIS516;
			damage = Main.DamageVIS516;
			maxSpeed = Main.MaxSpeedVIS516;
			maxBackSpeed = Main.MaxBackSpeedVIS516;
			acceleration = Main.AccelerationVIS516;
			deacceleration = Main.DeaccelerationVIS516;
			brakeForce = Main.BrakeForceVIS516;
			break;
		case 32:
			maxfuel = Dvigateli.MaxfuelVIS516;
			prefcarclon = Instantiate (prefcar32, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS516;
			fuel = Main.FuelVIS516;
			damage = Main.DamageVIS516;
			maxSpeed = Main.MaxSpeedVIS516;
			maxBackSpeed = Main.MaxBackSpeedVIS516;
			acceleration = Main.AccelerationVIS516;
			deacceleration = Main.DeaccelerationVIS516;
			brakeForce = Main.BrakeForceVIS516;
			break;
		case 33:
			maxfuel = Dvigateli.MaxfuelVIS504;
			prefcarclon = Instantiate (prefcar33, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS504;
			fuel = Main.FuelVIS504;
			damage = Main.DamageVIS504;
			maxSpeed = Main.MaxSpeedVIS504;
			maxBackSpeed = Main.MaxBackSpeedVIS504;
			acceleration = Main.AccelerationVIS504;
			deacceleration = Main.DeaccelerationVIS504;
			brakeForce = Main.BrakeForceVIS504;
			break;
		case 34:
			maxfuel = Dvigateli.MaxfuelVIS504;
			prefcarclon = Instantiate (prefcar34, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS504;
			fuel = Main.FuelVIS504;
			damage = Main.DamageVIS504;
			maxSpeed = Main.MaxSpeedVIS504;
			maxBackSpeed = Main.MaxBackSpeedVIS504;
			acceleration = Main.AccelerationVIS504;
			deacceleration = Main.DeaccelerationVIS504;
			brakeForce = Main.BrakeForceVIS504;
			break;
		case 35:
			maxfuel = Dvigateli.MaxfuelVIS504;
			prefcarclon = Instantiate (prefcar35, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS504;
			fuel = Main.FuelVIS504;
			damage = Main.DamageVIS504;
			maxSpeed = Main.MaxSpeedVIS504;
			maxBackSpeed = Main.MaxBackSpeedVIS504;
			acceleration = Main.AccelerationVIS504;
			deacceleration = Main.DeaccelerationVIS504;
			brakeForce = Main.BrakeForceVIS504;
			break;
		case 36:
			maxfuel = Dvigateli.MaxfuelVIS504;
			prefcarclon = Instantiate (prefcar36, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS504;
			fuel = Main.FuelVIS504;
			damage = Main.DamageVIS504;
			maxSpeed = Main.MaxSpeedVIS504;
			maxBackSpeed = Main.MaxBackSpeedVIS504;
			acceleration = Main.AccelerationVIS504;
			deacceleration = Main.DeaccelerationVIS504;
			brakeForce = Main.BrakeForceVIS504;
			break;
		case 37:
			maxfuel = Dvigateli.MaxfuelVIS504;
			prefcarclon = Instantiate (prefcar37, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS504;
			fuel = Main.FuelVIS504;
			damage = Main.DamageVIS504;
			maxSpeed = Main.MaxSpeedVIS504;
			maxBackSpeed = Main.MaxBackSpeedVIS504;
			acceleration = Main.AccelerationVIS504;
			deacceleration = Main.DeaccelerationVIS504;
			brakeForce = Main.BrakeForceVIS504;
			break;
		case 38:
			maxfuel = Dvigateli.MaxfuelVIS504;
			prefcarclon = Instantiate (prefcar38, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS504;
			fuel = Main.FuelVIS504;
			damage = Main.DamageVIS504;
			maxSpeed = Main.MaxSpeedVIS504;
			maxBackSpeed = Main.MaxBackSpeedVIS504;
			acceleration = Main.AccelerationVIS504;
			deacceleration = Main.DeaccelerationVIS504;
			brakeForce = Main.BrakeForceVIS504;
			break;
		case 39:
			maxfuel = Dvigateli.MaxfuelVIS515;
			prefcarclon = Instantiate (prefcar39, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS515;
			fuel = Main.FuelVIS515;
			damage = Main.DamageVIS515;
			maxSpeed = Main.MaxSpeedVIS515;
			maxBackSpeed = Main.MaxBackSpeedVIS515;
			acceleration = Main.AccelerationVIS515;
			deacceleration = Main.DeaccelerationVIS515;
			brakeForce = Main.BrakeForceVIS515;
			break;
		case 40:
			maxfuel = Dvigateli.MaxfuelVIS515;
			prefcarclon = Instantiate (prefcar40, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS515;
			fuel = Main.FuelVIS515;
			damage = Main.DamageVIS515;
			maxSpeed = Main.MaxSpeedVIS515;
			maxBackSpeed = Main.MaxBackSpeedVIS515;
			acceleration = Main.AccelerationVIS515;
			deacceleration = Main.DeaccelerationVIS515;
			brakeForce = Main.BrakeForceVIS515;
			break;
		case 41:
			maxfuel = Dvigateli.MaxfuelVIS515;
			prefcarclon = Instantiate (prefcar41, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS515;
			fuel = Main.FuelVIS515;
			damage = Main.DamageVIS515;
			maxSpeed = Main.MaxSpeedVIS515;
			maxBackSpeed = Main.MaxBackSpeedVIS515;
			acceleration = Main.AccelerationVIS515;
			deacceleration = Main.DeaccelerationVIS515;
			brakeForce = Main.BrakeForceVIS515;
			break;
		case 42:
			maxfuel = Dvigateli.MaxfuelVIS515;
			prefcarclon = Instantiate (prefcar42, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersVIS515;
			fuel = Main.FuelVIS515;
			damage = Main.DamageVIS515;
			maxSpeed = Main.MaxSpeedVIS515;
			maxBackSpeed = Main.MaxBackSpeedVIS515;
			acceleration = Main.AccelerationVIS515;
			deacceleration = Main.DeaccelerationVIS515;
			brakeForce = Main.BrakeForceVIS515;
			break;
		case 43:
			maxfuel = Dvigateli.Maxfuelclimber452;
			prefcarclon = Instantiate (prefcar43, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.Kilometersclimber452;
			fuel = Main.Fuelclimber452;
			damage = Main.Damageclimber452;
			maxSpeed = Main.MaxSpeedclimber452;
			maxBackSpeed = Main.MaxBackSpeedclimber452;
			acceleration = Main.Accelerationclimber452;
			deacceleration = Main.Deaccelerationclimber452;
			brakeForce = Main.BrakeForceclimber452;
			break;
		case 44:
			maxfuel = Dvigateli.MaxfuelHarker322;
			prefcarclon = Instantiate (prefcar44, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersHarker322;
			fuel = Main.FuelHarker322;
			damage = Main.DamageHarker322;
			maxSpeed = Main.MaxSpeedHarker322;
			maxBackSpeed = Main.MaxBackSpeedHarker322;
			acceleration = Main.AccelerationHarker322;
			deacceleration = Main.DeaccelerationHarker322;
			brakeForce = Main.BrakeForceHarker322;
			break;
		case 45:
			maxfuel = Dvigateli.Maxfuelzac3201;
			prefcarclon = Instantiate (prefcar45, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.Kilometerszac3201;
			fuel = Main.Fuelzac3201;
			damage = Main.Damagezac3201;
			maxSpeed = Main.MaxSpeedzac3201;
			maxBackSpeed = Main.MaxBackSpeedzac3201;
			acceleration = Main.Accelerationzac3201;
			deacceleration = Main.Deaccelerationzac3201;
			brakeForce = Main.BrakeForcezac3201;
			break;
		case 46:
			maxfuel = Dvigateli.MaxfuelKzac685;
			prefcarclon = Instantiate (prefcar46, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.KilometersKzac685;
			fuel = Main.FuelKzac685;
			damage = Main.DamageKzac685;
			maxSpeed = Main.MaxSpeedKzac685;
			maxBackSpeed = Main.MaxBackSpeedKzac685;
			acceleration = Main.AccelerationKzac685;
			deacceleration = Main.DeaccelerationKzac685;
			brakeForce = Main.BrakeForceKzac685;
			break;
		case 47:
			maxfuel = Dvigateli.Maxfuelzac3205;
			prefcarclon = Instantiate (prefcar47, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.Kilometerszac3205;
			fuel = Main.Fuelzac3205;
			damage = Main.Damagezac3205;
			maxSpeed = Main.MaxSpeedzac3205;
			maxBackSpeed = Main.MaxBackSpeedzac3205;
			acceleration = Main.Accelerationzac3205;
			deacceleration = Main.Deaccelerationzac3205;
			brakeForce = Main.BrakeForcezac3205;
			break;
		case 48:
			maxfuel = Dvigateli.Maxfuelliaz;
			prefcarclon = Instantiate (prefcar48, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.Kilometersliaz;
			fuel = Main.Fuelliaz;
			damage = Main.Damageliaz;
			maxSpeed = Main.MaxSpeedliaz;
			maxBackSpeed = Main.MaxBackSpeedliaz;
			acceleration = Main.Accelerationliaz;
			deacceleration = Main.Deaccelerationliaz;
			brakeForce = Main.BrakeForceliaz;
			break;
		case 49:
			maxfuel = Dvigateli.Maxfuelikarus;
			prefcarclon = Instantiate (prefcar49, startpos, Quaternion.identity) as GameObject;
			target = prefcarclon.transform;
			kilometers = Main.Kilometersikarus;
			fuel = Main.Fuelikarus;
			damage = Main.Damageikarus;
			maxSpeed = Main.MaxSpeedikarus;
			maxBackSpeed = Main.MaxBackSpeedikarus;
			acceleration = Main.Accelerationikarus;
			deacceleration = Main.Deaccelerationikarus;
			brakeForce = Main.BrakeForceikarus;
			break;
        case 50:
                maxfuel = Dvigateli.MaxfuelUazcomandos;
                prefcarclon = Instantiate(prefcar50, startpos, Quaternion.identity) as GameObject;
                target = prefcarclon.transform;
                kilometers = Main.KilometersUazkomandos;
                fuel = Main.FuelUazkomandos;
                damage = Main.DamageUazkomandos;
                maxSpeed = Main.MaxSpeedUazkomandos;
                maxBackSpeed = Main.MaxBackSpeedUazkomandos;
                acceleration = Main.AccelerationUazkomandos;
                deacceleration = Main.DeaccelerationUazkomandos;
                brakeForce = Main.BrakeForceUazkomandos;
                break;
        case 51:
                maxfuel = Dvigateli.MaxfuelUazcomandos;
                prefcarclon = Instantiate(prefcar51, startpos, Quaternion.identity) as GameObject;
                target = prefcarclon.transform;
                kilometers = Main.KilometersUazkomandos;
                fuel = Main.FuelUazkomandos;
                damage = Main.DamageUazkomandos;
                maxSpeed = Main.MaxSpeedUazkomandos;
                maxBackSpeed = Main.MaxBackSpeedUazkomandos;
                acceleration = Main.AccelerationUazkomandos;
                deacceleration = Main.DeaccelerationUazkomandos;
                brakeForce = Main.BrakeForceUazkomandos;
                break;
            case 52:
                maxfuel = Dvigateli.MaxfuelUazcomandos;
                prefcarclon = Instantiate(prefcar52, startpos, Quaternion.identity) as GameObject;
                target = prefcarclon.transform;
                kilometers = Main.KilometersUazkomandos;
                fuel = Main.FuelUazkomandos;
                damage = Main.DamageUazkomandos;
                maxSpeed = Main.MaxSpeedUazkomandos;
                maxBackSpeed = Main.MaxBackSpeedUazkomandos;
                acceleration = Main.AccelerationUazkomandos;
                deacceleration = Main.DeaccelerationUazkomandos;
                brakeForce = Main.BrakeForceUazkomandos;
                break;
            case 53:
                maxfuel = Dvigateli.MaxfuelUazcomandos;
                prefcarclon = Instantiate(prefcar53, startpos, Quaternion.identity) as GameObject;
                target = prefcarclon.transform;
                kilometers = Main.KilometersUazkomandos;
                fuel = Main.FuelUazkomandos;
                damage = Main.DamageUazkomandos;
                maxSpeed = Main.MaxSpeedUazkomandos;
                maxBackSpeed = Main.MaxBackSpeedUazkomandos;
                acceleration = Main.AccelerationUazkomandos;
                deacceleration = Main.DeaccelerationUazkomandos;
                brakeForce = Main.BrakeForceUazkomandos;
                break;
			//KAS AMOF15
			case 57:
				maxfuel = Dvigateli.MaxfuelAMOF15;
				prefcarclon = Instantiate(prefcar57, startpos, Quaternion.identity) as GameObject;
				target = prefcarclon.transform;
				kilometers = Main.KilometersAMOF15;
				XP = Main.BankXpKas;
				fuel = Main.FuelAMOF15;
				damage = Main.DamageAMOF15;
				maxSpeed = Main.MaxSpeedAMOF15;
				maxBackSpeed = Main.MaxBackSpeedAMOF15;
				acceleration = Main.AccelerationAMOF15;
				deacceleration = Main.DeaccelerationAMOF15;
				brakeForce = Main.BrakeForceAMOF15;
				break;
				//case 57:
				//	maxfuel = Dvigateli.Maxfuelclick;
				//	prefcarclon = Instantiate(prefcar57, startpos, Quaternion.identity) as GameObject;
				//	target = prefcarclon.transform;
				//	kilometers = Main.Kilometersclick;
				//	fuel = Main.Fuelclick;
				//	damage = Main.Damageclick;
				//	maxSpeed = Main.MaxSpeedclick;
				//	maxBackSpeed = Main.MaxBackSpeedclick;
				//	acceleration = Main.Accelerationclick;
				//	deacceleration = Main.Deaccelerationclick;
				//	brakeForce = Main.BrakeForceclick;
				//	break;
		}
	}

	void Start () {
		contrGruz = Main.contrGruz;
        indicator = 0;        
		wheelJoints = prefcarclon.GetComponents<WheelJoint2D> ();
		backWheel = wheelJoints [1].motor;
		frontWheel = wheelJoints [0].motor;
		curpos = startpos;
		carSound = prefcarclon.GetComponents<AudioSource> ();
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


	public void SetNewParams () {
		carnumber = Main.CarNumber;
		switch (carnumber) {
		case 1:
		case 8:
		case 9:
		case 10:
        case 54:
            Main.KilometersIzh2715 = kilometers;
			Main.FuelIzh2715 = fuel;
			Main.MotorResCurr1 = motorResCurr;
			Main.KolodkiResCurr1 = kolodkiResCurr;
			Main.BrakeForceIzh2715 = brakeForce;
			Main.AccelerationIzh2715 = acceleration;
			Main.DamageIzh2715 = damage;
			break;
		case 2:
		case 11:
		case 12:
		case 13:
        case 55:
            Main.KilometersUaz = kilometers;
			Main.FuelUaz = fuel;
			Main.MotorResCurr2 = motorResCurr;
			Main.KolodkiResCurr2 = kolodkiResCurr;
			Main.BrakeForceUaz = brakeForce;
			Main.AccelerationUaz = acceleration;
			Main.DamageUaz = damage;
			break;
		case 3:
        case 50:
        case 51:
        case 52:
        case 53:
            Main.KilometersUazkomandos = kilometers;
			Main.FuelUazkomandos = fuel;
			Main.MotorResCurr3 = motorResCurr;
			Main.KolodkiResCurr3 = kolodkiResCurr;
			Main.BrakeForceUazkomandos = brakeForce;
			Main.AccelerationUazkomandos = acceleration;
			Main.DamageUazkomandos = damage;
			break;
		case 4:
		case 14:
		case 15:
		case 16:
        case 56:
            Main.KilometersGazel3302 = kilometers;
			Main.FuelGazel3302 = fuel;
			Main.MotorResCurr4 = motorResCurr;
			Main.KolodkiResCurr4 = kolodkiResCurr;
			Main.BrakeForceGazel3302 = brakeForce;
			Main.AccelerationGazel3302 = acceleration;
			Main.DamageGazel3302 = damage;
			break;
		case 5:
		case 17:
		case 18:
			Main.KilometersGaz53 = kilometers;
			Main.FuelGaz53 = fuel;
			Main.MotorResCurr5 = motorResCurr;
			Main.KolodkiResCurr5 = kolodkiResCurr;
			Main.BrakeForceGaz53 = brakeForce;
			Main.AccelerationGaz53 = acceleration;
			Main.DamageGaz53 = damage;
			break;
		case 6:
		case 19:
		case 20:
			Main.KilometersZil130 = kilometers;
			Main.FuelZil130 = fuel;
			Main.MotorResCurr6 = motorResCurr;
			Main.KolodkiResCurr6 = kolodkiResCurr;
			Main.BrakeForceZil130 = brakeForce;
			Main.AccelerationZil130 = acceleration;
			Main.DamageZil130 = damage;
			break;
		case 7:
		case 21:
		case 22:
			Main.KilometersZil130b1 = kilometers;
			Main.FuelZil130b1 = fuel;
			Main.MotorResCurr7 = motorResCurr;
			Main.KolodkiResCurr7 = kolodkiResCurr;
			Main.BrakeForceZil130b1 = brakeForce;
			Main.AccelerationZil130b1 = acceleration;
			Main.DamageZil130b1 = damage;
			break;
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
			Main.KilometersVIS500 = kilometers;
			Main.FuelVIS500 = fuel;
			Main.MotorResCurrVIS500 = motorResCurr;
			Main.KolodkiResCurrVIS500 = kolodkiResCurr;
			Main.BrakeForceVIS500 = brakeForce;
			Main.AccelerationVIS500 = acceleration;
			Main.DamageVIS500 = damage;
			break;
		case 28:
		case 29:
		case 30:
		case 31:
		case 32:
			Main.KilometersVIS516 = kilometers;
			Main.FuelVIS516 = fuel;
			Main.MotorResCurrVIS516 = motorResCurr;
			Main.KolodkiResCurrVIS516 = kolodkiResCurr;
			Main.BrakeForceVIS516 = brakeForce;
			Main.AccelerationVIS516 = acceleration;
			Main.DamageVIS516 = damage;
			break;
		case 33:
		case 34:
		case 35:
		case 36:
		case 37:
		case 38:
			Main.KilometersVIS504 = kilometers;
			Main.FuelVIS504 = fuel;
			Main.MotorResCurrVIS504 = motorResCurr;
			Main.KolodkiResCurrVIS504 = kolodkiResCurr;
			Main.BrakeForceVIS504 = brakeForce;
			Main.AccelerationVIS504 = acceleration;
			Main.DamageVIS504 = damage;
			break;
		case 39:
		case 40:
		case 41:
		case 42:
			Main.KilometersVIS515 = kilometers;
			Main.FuelVIS515 = fuel;
			Main.MotorResCurrVIS515 = motorResCurr;
			Main.KolodkiResCurrVIS515 = kolodkiResCurr;
			Main.BrakeForceVIS515 = brakeForce;
			Main.AccelerationVIS515 = acceleration;
			Main.DamageVIS515 = damage;
			break;
		case 43:
			Main.Kilometersclimber452 = kilometers;
			Main.Fuelclimber452 = fuel;
			Main.MotorResCurrclimber452 = motorResCurr;
			Main.KolodkiResCurrclimber452 = kolodkiResCurr;
			Main.BrakeForceclimber452 = brakeForce;
			Main.Accelerationclimber452 = acceleration;
			Main.Damageclimber452 = damage;
			break;
		case 44:
			Main.KilometersHarker322 = kilometers;
			Main.FuelHarker322 = fuel;
			Main.MotorResCurrHarker322 = motorResCurr;
			Main.KolodkiResCurrHarker322 = kolodkiResCurr;
			Main.BrakeForceHarker322 = brakeForce;
			Main.AccelerationHarker322 = acceleration;
			Main.DamageHarker322 = damage;
			break;
		case 45:
			Main.Kilometerszac3201 = kilometers;
			Main.Fuelzac3201 = fuel;
			Main.MotorResCurrzac3201 = motorResCurr;
			Main.KolodkiResCurrzac3201 = kolodkiResCurr;
			Main.BrakeForcezac3201 = brakeForce;
			Main.Accelerationzac3201 = acceleration;
			Main.Damagezac3201 = damage;
			break;
		case 46:
			Main.KilometersKzac685 = kilometers;
			Main.FuelKzac685 = fuel;
			Main.MotorResCurrKzac685 = motorResCurr;
			Main.KolodkiResCurrKzac685 = kolodkiResCurr;
			Main.BrakeForceKzac685 = brakeForce;
			Main.AccelerationKzac685 = acceleration;
			Main.DamageKzac685 = damage;
			break;
		case 47:
			Main.Kilometerszac3205 = kilometers;
			Main.Fuelzac3205 = fuel;
			Main.MotorResCurrzac3205 = motorResCurr;
			Main.KolodkiResCurrzac3205 = kolodkiResCurr;
			Main.BrakeForcezac3205 = brakeForce;
			Main.Accelerationzac3205 = acceleration;
			Main.Damagezac3205 = damage;
			break;
		case 48:
			Main.Kilometersliaz = kilometers;
			Main.Fuelliaz = fuel;
			Main.MotorResCurrliaz = motorResCurr;
			Main.KolodkiResCurrliaz = kolodkiResCurr;
			Main.BrakeForceliaz = brakeForce;
			Main.Accelerationliaz = acceleration;
			Main.Damageliaz = damage;
			break;
		case 49:
			Main.Kilometersikarus = kilometers;
			Main.Fuelikarus = fuel;
			Main.MotorResCurrikarus = motorResCurr;
			Main.KolodkiResCurrikarus = kolodkiResCurr;
			Main.BrakeForceikarus = brakeForce;
			Main.Accelerationikarus = acceleration;
			Main.Damageikarus = damage;
			break;
		case 57:
				Main.KilometersAMOF15 = kilometers;
				Main.BankXpKas = (int)XP;
				Main.FuelAMOF15 = fuel;
				Main.MotorResCurrAMOF15 = motorResCurr;
				Main.KolodkiResCurrAMOF15 = kolodkiResCurr;
				Main.BrakeForceAMOF15 = brakeForce;
				Main.AccelerationAMOF15 = acceleration;
				Main.DamageAMOF15 = damage;
				break;
		case 58:
				Main.Kilometersclick = kilometers;
				Main.Fuelclick = fuel;
				Main.MotorResCurrclick = motorResCurr;
				Main.KolodkiResCurrclick = kolodkiResCurr;
				Main.BrakeForceclick = brakeForce;
				Main.Accelerationclick = acceleration;
				Main.Damageclick = damage;
				break;
		}
	}


    void FixedUpdate() {
        frontWheel.motorSpeed = backWheel.motorSpeed;
        angleCar = prefcarclon.transform.localEulerAngles.z;

        switch (carnumber) {
            case 1:
            case 8:
            case 9:
            case 10:
            case 54:
                fuel = Main.FuelIzh2715;
                motorResCurr = Main.MotorResCurr1;
                kolodkiResCurr = Main.KolodkiResCurr1;
                acceleration = Main.AccelerationIzh2715;
                brakeForce = Main.BrakeForceIzh2715;
                damage = Main.DamageIzh2715;
                break;
            case 2:
            case 11:
            case 12:
            case 13:
            case 55:
                fuel = Main.FuelUaz;
                motorResCurr = Main.MotorResCurr2;
                kolodkiResCurr = Main.KolodkiResCurr2;
                acceleration = Main.AccelerationUaz;
                brakeForce = Main.BrakeForceUaz;
                damage = Main.DamageUaz;
                break;
            case 3:
            case 50:
            case 51:
            case 52:
            case 53:
                fuel = Main.FuelUazkomandos;
                motorResCurr = Main.MotorResCurr3;
                kolodkiResCurr = Main.KolodkiResCurr3;
                acceleration = Main.AccelerationUazkomandos;
                brakeForce = Main.BrakeForceUazkomandos;
                damage = Main.DamageUazkomandos;
                break;
            case 4:
            case 14:
            case 15:
            case 16:
            case 56:
                fuel = Main.FuelGazel3302;
                motorResCurr = Main.MotorResCurr4;
                kolodkiResCurr = Main.KolodkiResCurr4;
                acceleration = Main.AccelerationGazel3302;
                brakeForce = Main.BrakeForceGazel3302;
                damage = Main.DamageGazel3302;
                break;
            case 5:
            case 17:
            case 18:
                fuel = Main.FuelGaz53;
                motorResCurr = Main.MotorResCurr5;
                kolodkiResCurr = Main.KolodkiResCurr5;
                acceleration = Main.AccelerationGaz53;
                brakeForce = Main.BrakeForceGaz53;
                damage = Main.DamageGaz53;
                break;
            case 6:
            case 19:
            case 20:
                fuel = Main.FuelZil130;
                motorResCurr = Main.MotorResCurr6;
                kolodkiResCurr = Main.KolodkiResCurr6;
                acceleration = Main.AccelerationZil130;
                brakeForce = Main.BrakeForceZil130;
                damage = Main.DamageZil130;
                break;
            case 7:
            case 21:
            case 22:
                fuel = Main.FuelZil130b1;
                motorResCurr = Main.MotorResCurr7;
                kolodkiResCurr = Main.KolodkiResCurr7;
                acceleration = Main.AccelerationZil130b1;
                brakeForce = Main.BrakeForceZil130b1;
                damage = Main.DamageZil130b1;
                break;
            case 23:
            case 24:
            case 25:
            case 26:
            case 27:
                fuel = Main.FuelVIS500;
                motorResCurr = Main.MotorResCurrVIS500;
                kolodkiResCurr = Main.KolodkiResCurrVIS500;
                acceleration = Main.AccelerationVIS500;
                brakeForce = Main.BrakeForceVIS500;
                damage = Main.DamageVIS500;
                break;
            case 28:
            case 29:
            case 30:
            case 31:
            case 32:
                fuel = Main.FuelVIS516;
                motorResCurr = Main.MotorResCurrVIS516;
                kolodkiResCurr = Main.KolodkiResCurrVIS516;
                acceleration = Main.AccelerationVIS516;
                brakeForce = Main.BrakeForceVIS516;
                damage = Main.DamageVIS516;
                break;
            case 33:
            case 34:
            case 35:
            case 36:
            case 37:
            case 38:
                fuel = Main.FuelVIS504;
                motorResCurr = Main.MotorResCurrVIS504;
                kolodkiResCurr = Main.KolodkiResCurrVIS504;
                acceleration = Main.AccelerationVIS504;
                brakeForce = Main.BrakeForceVIS504;
                damage = Main.DamageVIS504;
                break;
            case 39:
            case 40:
            case 41:
            case 42:
                fuel = Main.FuelVIS515;
                motorResCurr = Main.MotorResCurrVIS515;
                kolodkiResCurr = Main.KolodkiResCurrVIS515;
                acceleration = Main.AccelerationVIS515;
                brakeForce = Main.BrakeForceVIS515;
                damage = Main.DamageVIS515;
                break;
            case 43:
                fuel = Main.Fuelclimber452;
                motorResCurr = Main.MotorResCurrclimber452;
                kolodkiResCurr = Main.KolodkiResCurrclimber452;
                acceleration = Main.Accelerationclimber452;
                brakeForce = Main.BrakeForceclimber452;
                damage = Main.Damageclimber452;
                break;
            case 44:
                fuel = Main.FuelHarker322;
                motorResCurr = Main.MotorResCurrHarker322;
                kolodkiResCurr = Main.KolodkiResCurrHarker322;
                acceleration = Main.AccelerationHarker322;
                brakeForce = Main.BrakeForceHarker322;
                damage = Main.DamageHarker322;
                break;
            case 45:
                fuel = Main.Fuelzac3201;
                motorResCurr = Main.MotorResCurrzac3201;
                kolodkiResCurr = Main.KolodkiResCurrzac3201;
                acceleration = Main.Accelerationzac3201;
                brakeForce = Main.BrakeForcezac3201;
                damage = Main.Damagezac3201;
                break;
            case 46:
                fuel = Main.FuelKzac685;
                motorResCurr = Main.MotorResCurrKzac685;
                kolodkiResCurr = Main.KolodkiResCurrKzac685;
                acceleration = Main.AccelerationKzac685;
                brakeForce = Main.BrakeForceKzac685;
                damage = Main.DamageKzac685;
                break;
            case 47:
                fuel = Main.Fuelzac3205;
                motorResCurr = Main.MotorResCurrzac3205;
                kolodkiResCurr = Main.KolodkiResCurrzac3205;
                acceleration = Main.Accelerationzac3205;
                brakeForce = Main.BrakeForcezac3205;
                damage = Main.Damagezac3205;
                break;
            case 48:
                fuel = Main.Fuelliaz;
                motorResCurr = Main.MotorResCurrliaz;
                kolodkiResCurr = Main.KolodkiResCurrliaz;
                acceleration = Main.Accelerationliaz;
                brakeForce = Main.BrakeForceliaz;
                damage = Main.Damageliaz;
                break;
            case 49:
                fuel = Main.Fuelikarus;
                motorResCurr = Main.MotorResCurrikarus;
                kolodkiResCurr = Main.KolodkiResCurrikarus;
                acceleration = Main.Accelerationikarus;
                brakeForce = Main.BrakeForceikarus;
                damage = Main.Damageikarus;
                break;
			case 57:
				fuel = Main.FuelAMOF15;
				motorResCurr = Main.MotorResCurrAMOF15;
				kolodkiResCurr = Main.KolodkiResCurrAMOF15;
				acceleration = Main.AccelerationAMOF15;
				brakeForce = Main.BrakeForceAMOF15;
				damage = Main.DamageAMOF15;
				break;
			case 58:
				fuel = Main.Fuelclick;
				motorResCurr = Main.MotorResCurrclick;
				kolodkiResCurr = Main.KolodkiResCurrclick;
				acceleration = Main.Accelerationclick;
				brakeForce = Main.BrakeForceclick;
				damage = Main.Damageclick;
				break;
		}


        if (angleCar >= 180) {
            angleCar = angleCar - 360;
        }

        // счетчик километров
        if (curpos.x < prefcarclon.transform.position.x) {
            kilometers += (prefcarclon.transform.position.x - curpos.x) / 3.807f;
			XP += (prefcarclon.transform.position.x - curpos.x) / 3.807f;

			if (fuel > 0 && indicator == 1) 
			{
                fuel -= (prefcarclon.transform.position.x - curpos.x) / 3.807f / 100 * damage;
            } 
			else if (fuel > 0 && indicator == 0)
			{
                
            }
			else
			{
				fuel = 0;
			}

            if (motorResCurr > 10f) {
                motorResCurr -= (prefcarclon.transform.position.x - curpos.x) / 3.807f;
                if (motorResCurr < 2000f) {
                    acceleration += (-(prefcarclon.transform.position.x - curpos.x) / 3.807f) * 1.75f * acceleration / 2000;
                    damage += ((prefcarclon.transform.position.x - curpos.x) / 3.807f) * 0.75f * damage / 2000;					
				}
            } else {
                motorResCurr = 0;
				maxSpeed += ((prefcarclon.transform.position.x - curpos.x) / 3.807f) * 50f;
				acceleration = 50f;
			}

            if (kolodkiResCurr > 10f) {
                kolodkiResCurr -= (prefcarclon.transform.position.x - curpos.x) / 3.807f;
                if (kolodkiResCurr < 1000f) {
                    brakeForce += (-(prefcarclon.transform.position.x - curpos.x) / 3.807f) * brakeForce * 1f / 1000;
                }
            } else {
                kolodkiResCurr = 0;
				brakeForce = 200;
            }
            curpos.x = prefcarclon.transform.position.x;

        } else {
            kilometers += -(prefcarclon.transform.position.x - curpos.x) / 3.807f;
            curpos.x = prefcarclon.transform.position.x;
            if (fuel > 0) {
                fuel -= -(prefcarclon.transform.position.x - curpos.x) / 3.807f / 100 * damage;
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
        SetNewParams ();
        
		moneytext.text = Main.Money.ToString ();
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
