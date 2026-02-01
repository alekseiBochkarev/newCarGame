using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Main : MonoBehaviour {

	private static int money = 50000000;
	private static int bank_xp_kas = 100;
	private static float cost;
	private static int score;
	private static string carname = "Izh2715";
	private static string nameCity = "STOLICA";
	private static int language = 1;
	private static int carnumber = 1;
	private static int motor;
	private static int actg;
	private static int bctg = 1;
	private static int cctg;
	private static int dctg;
	private static int bectg;
	private static int cectg;
	private static int coinsDolg;

	private static int buyT1 = 1;
	private static int buyT2;
	private static int buyT3;
	private static int buyT4;
	private static int buyT5;

	private static int music;

	public static int contrGruz = 0;

	public static int cargo_condition;
	//KAS Seria
	//AMO-F15
	private static string activeCarAMOF15 = "false";
	private static int priceCarAMOF15 = 11000;
	private static int xp_kas = 100;
	private static float kilometersAMOF15;
	private static float fuelAMOF15 = 70f;
	private static float damageAMOF15 = 24f;
	private static float carryingAMOF15 = 2f; //грузоподъемность
	private static float maxSpeedAMOF15 = -800f;
	private static float maxBackSpeedAMOF15 = 1500f;
	private static float accelerationAMOF15 = 220f;
	private static float deaccelerationAMOF15 = -200f;
	private static float brakeForceAMOF15 = 400f;
	private static float motorResMaxAMOF15 = 3000f;
	private static float motorResCurrAMOF15 = 3000f;
	private static float kolodkiResMaxAMOF15 = 2000f;
	private static float kolodkiResCurrAMOF15 = 2000f;
	private static float maxaccelerationAMOF15 = 220f;
	private static float maxbrakeForceAMOF15 = 400f;
	private static float maxdamageAMOF15 = 24f;
	//Мопед - click
	private static string activeCarclick = "false";
	private static int priceCarclick = 1000;
	private static float kilometersclick;
	private static float fuelclick = 8f;
	private static float damageclick = 1f;
	private static float carryingclick = 0.25f; //грузоподъемность
	private static float maxSpeedclick = -1600f;
	private static float maxBackSpeedclick = 1500f;
	private static float accelerationclick = 500f;
	private static float deaccelerationclick = -200f;
	private static float brakeForceclick = 500f;
	private static float motorResMaxclick = 3000f;
	private static float motorResCurrclick = 3000f;
	private static float kolodkiResMaxclick = 3000f;
	private static float kolodkiResCurrclick = 3000f;
	private static float maxaccelerationclick = 500f;
	private static float maxbrakeForceclick = 1200f;
	private static float maxdamageclick = 1f;

	//автобус уаз452 - climber452
	private static string activeCarclimber452 = "false";
	private static int priceCarclimber452 = 30000;
	private static float kilometersclimber452;
	private static float fuelclimber452 = 55f;
	private static float damageclimber452 = 11f;
	private static float carryingclimber452 = 10f; //грузоподъемность
	private static float maxSpeedclimber452 = -3045.6f;
	private static float maxBackSpeedclimber452 = 1500f;
	private static float accelerationclimber452 = 750f;
	private static float deaccelerationclimber452 = -200f;
	private static float brakeForceclimber452 = 1200f;
	private static float motorResMaxclimber452 = 20000f;
	private static float motorResCurrclimber452 = 20000f;
	private static float kolodkiResMaxclimber452 = 3000f;
	private static float kolodkiResCurrclimber452 = 3000f;
	private static float maxaccelerationclimber452 = 750f;
	private static float maxbrakeForceclimber452 = 1200f;
	private static float maxdamageclimber452 = 11f;

	//автобус газель322 - Harker322
	private static string activeCarHarker322 = "false";
	private static int priceCarHarker322 = 60000;
	private static float kilometersHarker322;
	private static float fuelHarker322 = 70f;
	private static float damageHarker322 = 11f;
	private static float carryingHarker322 = 13f; //грузоподъемность
	private static float maxSpeedHarker322 = -3426.3f;
	private static float maxBackSpeedHarker322 = 1500f;
	private static float accelerationHarker322 = 800f;
	private static float deaccelerationHarker322 = -200f;
	private static float brakeForceHarker322 = 1500f;
	private static float motorResMaxHarker322 = 20000f;
	private static float motorResCurrHarker322 = 20000f;
	private static float kolodkiResMaxHarker322 = 3000f;
	private static float kolodkiResCurrHarker322 = 3000f;
	private static float maxaccelerationHarker322 = 800f;
	private static float maxbrakeForceHarker322 = 1500f;
	private static float maxdamageHarker322 = 11f;

	//автобус паз3201 - zac3201
	private static string activeCarzac3201 = "false";
	private static int priceCarzac3201 = 100000;
	private static float kilometerszac3201;
	private static float fuelzac3201 = 100f;
	private static float damagezac3201 = 26f;
	private static float carryingzac3201 = 26f; //грузоподъемность
	private static float maxSpeedzac3201 = -2664.9f;
	private static float maxBackSpeedzac3201 = 1500f;
	private static float accelerationzac3201 = 700f;
	private static float deaccelerationzac3201 = -200f;
	private static float brakeForcezac3201 = 1500f;
	private static float motorResMaxzac3201 = 18000f;
	private static float motorResCurrzac3201 = 18000f;
	private static float kolodkiResMaxzac3201 = 3000f;
	private static float kolodkiResCurrzac3201 = 3000f;
	private static float maxaccelerationzac3201 = 700f;
	private static float maxbrakeForcezac3201 = 1500f;
	private static float maxdamagezac3201 = 26f;

	//автобус кавз685 - Kzac685
	private static string activeCarKzac685 = "false";
	private static int priceCarKzac685 = 90000;
	private static float kilometersKzac685;
	private static float fuelKzac685 = 105f;
	private static float damageKzac685 = 21f;
	private static float carryingKzac685 = 21f; //грузоподъемность
	private static float maxSpeedKzac685 = -3045.6f;
	private static float maxBackSpeedKzac685 = 1500f;
	private static float accelerationKzac685 = 750f;
	private static float deaccelerationKzac685 = -200f;
	private static float brakeForceKzac685 = 1500f;
	private static float motorResMaxKzac685 = 18000f;
	private static float motorResCurrKzac685 = 18000f;
	private static float kolodkiResMaxKzac685 = 3000f;
	private static float kolodkiResCurrKzac685 = 3000f;
	private static float maxaccelerationKzac685 = 750f;
	private static float maxbrakeForceKzac685 = 1500f;
	private static float maxdamageKzac685 = 21f;

	//автобус паз3205 - zac3205
	private static string activeCarzac3205 = "false";
	private static int priceCarzac3205 = 120000;
	private static float kilometerszac3205;
	private static float fuelzac3205 = 100f;
	private static float damagezac3205 = 23f;
	private static float carryingzac3205 = 28f; //грузоподъемность
	private static float maxSpeedzac3205 = -3045.6f;
	private static float maxBackSpeedzac3205 = 1500f;
	private static float accelerationzac3205 = 800f;
	private static float deaccelerationzac3205 = -200f;
	private static float brakeForcezac3205 = 1500f;
	private static float motorResMaxzac3205 = 18000f;
	private static float motorResCurrzac3205 = 18000f;
	private static float kolodkiResMaxzac3205 = 3000f;
	private static float kolodkiResCurrzac3205 = 3000f;
	private static float maxaccelerationzac3205 = 800f;
	private static float maxbrakeForcezac3205 = 1500f;
	private static float maxdamagezac3205 = 23f;

	//автобус лиаз - liaz
	private static string activeCarliaz = "false";
	private static int priceCarliaz = 180000;
	private static float kilometersliaz;
	private static float fuelliaz = 300f;
	private static float damageliaz = 35f;
	private static float carryingliaz = 35f; //грузоподъемность
	private static float maxSpeedliaz = -3045.6f;
	private static float maxBackSpeedliaz = 1500f;
	private static float accelerationliaz = 850f;
	private static float deaccelerationliaz = -200f;
	private static float brakeForceliaz = 1500f;
	private static float motorResMaxliaz = 20000f;
	private static float motorResCurrliaz = 20000f;
	private static float kolodkiResMaxliaz = 3000f;
	private static float kolodkiResCurrliaz = 3000f;
	private static float maxaccelerationliaz = 850f;
	private static float maxbrakeForceliaz = 1500f;
	private static float maxdamageliaz = 35f;

	//автобус икарус - ikarus
	private static string activeCarikarus = "false";
	private static int priceCarikarus = 200000;
	private static float kilometersikarus;
	private static float fuelikarus = 300f;
	private static float damageikarus = 33f;
	private static float carryingikarus = 43f; //грузоподъемность
	private static float maxSpeedikarus = -3426.3f;
	private static float maxBackSpeedikarus = 1500f;
	private static float accelerationikarus = 900f;
	private static float deaccelerationikarus = -200f;
	private static float brakeForceikarus = 1500f;
	private static float motorResMaxikarus = 25000f;
	private static float motorResCurrikarus = 25000f;
	private static float kolodkiResMaxikarus = 3000f;
	private static float kolodkiResCurrikarus = 3000f;
	private static float maxaccelerationikarus = 900f;
	private static float maxbrakeForceikarus = 1500f;
	private static float maxdamageikarus = 33f;
	
	
	//Pricepi
	private static string activeCar8 = "false"; //прицеп 1
	private static int priceCar8 = 7000;
	private static float carryingpr1 = 1f;
	private static string activeCar9 = "false"; //прицеп 2
	private static int priceCar9 = 35000;
	private static float carryingpr2 = 2f;
	private static string activeCar10 = "false"; //прицеп 3
	private static int priceCar10 = 60000;
	private static float carryingpr3 = 3f;
	private static string activeCar11 = "false"; //прицеп 4
	private static int priceCar11 = 150000;
	private static float carryingpr4 = 4f;
	private static string activeCar12 = "false"; //прицеп 5
	private static int priceCar12 = 180000;
	private static float carryingpr5 = 6f;
	private static string activeCar13 = "false"; //прицеп 6
	private static int priceCar13 = 80000;
	private static float carryingpr6 = 5f;
    //Pr7	
	private static string activePr7 = "false";
	private static int pricePr7 = 250000;
	private static float carryingPr7 = 8f;
	//Pr8	
	private static string activePr8 = "false";
	private static int pricePr8 = 350000;
	private static float carryingPr8 = 18f;
	//Pr9	
	private static string activePr9 = "false";
	private static int pricePr9 = 500000;
	private static float carryingPr9 = 20f;
	//Pr10	
	private static string activePr10 = "false";
	private static int pricePr10 = 1000000;
	private static float carryingPr10 = 36f;
	//Pr11	
	private static string activePr11 = "false";
	private static int pricePr11 = 250000;
	private static float carryingPr11 = 8f;
	//Pr12	
	private static string activePr12 = "false";
	private static int pricePr12 = 320000;
	private static float carryingPr12 = 12f;
    //Pr13	
    private static string activePr13 = "false";
    private static int pricePr13 = 120000;
    private static float carryingPr13 = 4f;

    //новая машина МАЗ1 = VIS500 
    private static string activeCarVIS500 = "false";
	private static int priceCarVIS500 = 1000000;
	private static float kilometersVIS500;
	private static float fuelVIS500 = 350f;
	private static float damageVIS500 = 30f;
	private static float carryingVIS500 = 8f; //грузоподъемность
	private static float maxSpeedVIS500 = -1400f;
	private static float maxBackSpeedVIS500 = 1500f;
	private static float accelerationVIS500 = 250f;
	private static float deaccelerationVIS500 = -200f;
	private static float brakeForceVIS500 = 400f;
	private static float motorResMaxVIS500 = 10000f;
	private static float motorResCurrVIS500 = 10000f;
	private static float kolodkiResMaxVIS500 = 5000f;
	private static float kolodkiResCurrVIS500 = 5000f;
	private static float maxaccelerationVIS500 = 250f;
	private static float maxbrakeForceVIS500 = 400f;
	private static float maxdamageVIS500 = 30f;

	//новая машина МАЗ2 = VIS516
	private static string activeCarVIS516 = "false";
	private static int priceCarVIS516 = 1150000;
	private static float kilometersVIS516;
	private static float fuelVIS516 = 400f;
	private static float damageVIS516 = 30f;
	private static float carryingVIS516 = 10f; //грузоподъемность
	private static float maxSpeedVIS516 = -1400f;
	private static float maxBackSpeedVIS516 = 1500f;
	private static float accelerationVIS516 = 250f;
	private static float deaccelerationVIS516 = -200f;
	private static float brakeForceVIS516 = 400f;
	private static float motorResMaxVIS516 = 10000f;
	private static float motorResCurrVIS516 = 10000f;
	private static float kolodkiResMaxVIS516 = 5000f;
	private static float kolodkiResCurrVIS516 = 5000f;
	private static float maxaccelerationVIS516 = 250f;
	private static float maxbrakeForceVIS516 = 400f;
	private static float maxdamageVIS516 = 30f;

	//новая машина МАЗ3 = VIS504
	private static string activeCarVIS504 = "false";
	private static int priceCarVIS504 = 2000000;
	private static float kilometersVIS504;
	private static float fuelVIS504 = 500f;
	private static float damageVIS504 = 28f;
	private static float carryingVIS504 = 0f; //грузоподъемность
	private static float maxSpeedVIS504 = -1600f;
	private static float maxBackSpeedVIS504 = 1500f;
	private static float accelerationVIS504 = 300f;
	private static float deaccelerationVIS504 = -200f;
	private static float brakeForceVIS504 = 500f;
	private static float motorResMaxVIS504 = 10000f;
	private static float motorResCurrVIS504 = 10000f;
	private static float kolodkiResMaxVIS504 = 6000f;
	private static float kolodkiResCurrVIS504 = 6000f;
	private static float maxaccelerationVIS504 = 300f;
	private static float maxbrakeForceVIS504 = 500f;
	private static float maxdamageVIS504 = 28f;

	//новая машина МАЗ4 = VIS515
	private static string activeCarVIS515 = "false";
	private static int priceCarVIS515 = 3000000;
	private static float kilometersVIS515;
	private static float fuelVIS515 = 1000f;
	private static float damageVIS515 = 40f;
	private static float carryingVIS515 = 0f; //грузоподъемность
	private static float maxSpeedVIS515 = -2000f;
	private static float maxBackSpeedVIS515 = 1500f;
	private static float accelerationVIS515 = 350f;
	private static float deaccelerationVIS515 = -200f;
	private static float brakeForceVIS515 = 600f;
	private static float motorResMaxVIS515 = 8000f;
	private static float motorResCurrVIS515 = 8000f;
	private static float kolodkiResMaxVIS515 = 5000f;
	private static float kolodkiResCurrVIS515 = 5000f;
	private static float maxaccelerationVIS515 = 350f;
	private static float maxbrakeForceVIS515 = 600f;
	private static float maxdamageVIS515 = 40f;


	//стандартные значения ускорения, торможения и расхода топлива (для износа деталей)
	private static float maxacceleration1 = 220f;
	private static float maxbrakeForce1 = 400f;
	private static float maxdamage1 = 8f;

	private static float maxacceleration2 = 280f;
	private static float maxbrakeForce2 = 500f;
	private static float maxdamage2 = 15f;

	private static float maxacceleration3 = 400f;
	private static float maxbrakeForce3 = 600f;
	private static float maxdamage3 = 12f;

	private static float maxacceleration4 = 220f;
	private static float maxbrakeForce4 = 400f;
	private static float maxdamage4 = 25f;

	private static float maxacceleration5 = 300f;
	private static float maxbrakeForce5 = 1300f;
	private static float maxdamage5 = 15f;

	private static float maxacceleration6 = 260f;
	private static float maxbrakeForce6 = 400f;
	private static float maxdamage6 = 18f;

	private static float maxacceleration7 = 250f;
	private static float maxbrakeForce7 = 400f;
	private static float maxdamage7 = 25f;

	//ресурсы мотора и колодок
	//Picup
	private static float motorResMax1 =5000f;
	private static float motorResCurr1 =5000f;
	private static float kolodkiResMax1 = 3000f;
	private static float kolodkiResCurr1 = 3000f;
	//Ven
	private static float motorResMax2 = 6000f;
	private static float motorResCurr2 = 6000f;
	private static float kolodkiResMax2 = 4000f;
	private static float kolodkiResCurr2 = 4000f;
	//Combi
	private static float motorResMax3 = 10000f;
	private static float motorResCurr3 = 10000f;
	private static float kolodkiResMax3 = 5000f;
	private static float kolodkiResCurr3 = 5000f;
	//Furgon
	private static float motorResMax4 = 5000f;
	private static float motorResCurr4 = 5000f;
	private static float kolodkiResMax4 = 4000f;
	private static float kolodkiResCurr4 = 4000f;
	//Cargo
	private static float motorResMax5 = 8000f;
	private static float motorResCurr5 = 8000f;
	private static float kolodkiResMax5 = 5000f;
	private static float kolodkiResCurr5 = 5000f;
	//Fino
	private static float motorResMax6 = 8000f;
	private static float motorResCurr6 = 8000f;
	private static float kolodkiResMax6 = 4000f;
	private static float kolodkiResCurr6 = 4000f;
	//Forb
	private static float motorResMax7 = 3000f;
	private static float motorResCurr7 = 3000f;
	private static float kolodkiResMax7 = 3000f;
	private static float kolodkiResCurr7 = 3000f;

	//damage = rashod topliva
	//Picup
	private static string activeCar1 = "true";
	private static int priceCar1 = 10000;
	private static float kilometersIzh2715;
	private static float fuelIzh2715 = 70f;
	private static float damageIzh2715 = 8f;
	private static float carryingIzh2715 = 1f; //грузоподъемность
	private static float maxSpeedIzh2715 = -1200f;
	private static float maxBackSpeedIzh2715 = 1500f;
	private static float accelerationIzh2715 = 220f;
	private static float deaccelerationIzh2715 = -280f;
	private static float brakeForceIzh2715 = 400f;

	//Ven
	private static string activeCar2 = "false";
	private static int priceCar2 = 25000;
	private static float kilometersUaz;
	private static float fuelUaz = 60f;
	private static float damageUaz = 15f;
	private static float carryingUaz = 2f; //грузоподъемность
	private static float maxSpeedUaz = -1600f;
	private static float maxBackSpeedUaz = 1500f;
	private static float accelerationUaz = 280f;
	private static float deaccelerationUaz = -200f;
	private static float brakeForceUaz = 500f;

	//Combi
	private static string activeCar3 = "false";
    private static int priceCar3 = 200000;//цена в реальных деньгах
    private static float kilometersUazkomandos;
	private static float fuelUazkomandos = 100f;
	private static float damageUazkomandos = 12f;
	private static float carryingUazkomandos = 2f; //грузоподъемность
	private static float maxSpeedUazkomandos = -2400f;
	private static float maxBackSpeedUazkomandos = 1500f;
	private static float accelerationUazkomandos = 600f;
	private static float deaccelerationUazkomandos = -200f;
	private static float brakeForceUazkomandos = 600f;

	//Furgon
	private static string activeCar4 = "false";
	private static int priceCar4 = 150000;
	private static float kilometersGazel3302;
	private static float fuelGazel3302 = 100f;
	private static float damageGazel3302 = 25f;
	private static float carryingGazel3302 = 6f; //грузоподъемность
	private static float maxSpeedGazel3302 = -1200f;
	private static float maxBackSpeedGazel3302 = 1500f;
	private static float accelerationGazel3302 = 220f;
	private static float deaccelerationGazel3302 = -200f;
	private static float brakeForceGazel3302 = 400f;

	//Cargo
	private static string activeCar5 = "false";
	private static int priceCar5 = 300000;
	private static float kilometersGaz53;
	private static float fuelGaz53 = 120f;
	private static float damageGaz53 = 15f;
	private static float carryingGaz53 = 6f; //грузоподъемность
	private static float maxSpeedGaz53 = -1600f;
	private static float maxBackSpeedGaz53 = 1500f;
	private static float accelerationGaz53 = 300f;
	private static float deaccelerationGaz53 = -200f;
	private static float brakeForceGaz53 = 500f;

	//Fino
	private static string activeCar6 = "false";
	private static int priceCar6 = 500000;
	private static float kilometersZil130;
	private static float fuelZil130 = 150f;
	private static float damageZil130 = 18f;
	private static float carryingZil130 = 8f; //грузоподъемность
	private static float maxSpeedZil130 = -1600f;
	private static float maxBackSpeedZil130 = 1500f;
	private static float accelerationZil130 = 260f;
	private static float deaccelerationZil130 = -200f;
	private static float brakeForceZil130 = 400f;

	//Forb
	private static string activeCar7 = "false";
	private static int priceCar7 = 55000;
	private static float kilometersZil130b1;
	private static float fuelZil130b1 = 150f;
	private static float damageZil130b1 = 25f;
	private static float carryingZil130b1 = 0f; //грузоподъемность
	private static float maxSpeedZil130b1 = -1200f;
	private static float maxBackSpeedZil130b1 = 1500f;
	private static float accelerationZil130b1 = 250f;
	private static float deaccelerationZil130b1 = -200f;
	private static float brakeForceZil130b1 = 400f;

	


	void Awake () {
		if (PlayerPrefs.HasKey ("language")) {
			language = PlayerPrefs.GetInt ("language");
		}
		//KAS Seria
		//автобус AMOF15
		if (PlayerPrefs.HasKey("activeCarAMOF15"))
		{
			activeCarAMOF15 = PlayerPrefs.GetString("activeCarAMOF15");
		}
		if (PlayerPrefs.HasKey("priceCarAMOF15"))
		{
			priceCarAMOF15 = PlayerPrefs.GetInt("priceCarAMOF15");
		}
		if (PlayerPrefs.HasKey("xp_kas"))
		{
			xp_kas = PlayerPrefs.GetInt("xp_kas");
		}
		if (PlayerPrefs.HasKey("kilometersAMOF15"))
		{
			kilometersAMOF15 = PlayerPrefs.GetFloat("kilometersAMOF15");
		}
		if (PlayerPrefs.HasKey("fuelAMOF15"))
		{
			fuelAMOF15 = PlayerPrefs.GetFloat("fuelAMOF15");
		}
		if (PlayerPrefs.HasKey("damageAMOF15"))
		{
			damageAMOF15 = PlayerPrefs.GetFloat("damageAMOF15");
		}
		if (PlayerPrefs.HasKey("carryingAMOF15"))
		{
			carryingAMOF15 = PlayerPrefs.GetFloat("carryingAMOF15");
		}
		if (PlayerPrefs.HasKey("maxSpeedAMOF15"))
		{
			maxSpeedAMOF15 = PlayerPrefs.GetFloat("maxSpeedAMOF15");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedAMOF15"))
		{
			maxBackSpeedAMOF15 = PlayerPrefs.GetFloat("maxBackSpeedAMOF15");
		}
		if (PlayerPrefs.HasKey("accelerationAMOF15"))
		{
			accelerationAMOF15 = PlayerPrefs.GetFloat("accelerationAMOF15");
		}
		if (PlayerPrefs.HasKey("deaccelerationAMOF15"))
		{
			deaccelerationAMOF15 = PlayerPrefs.GetFloat("deaccelerationAMOF15");
		}
		if (PlayerPrefs.HasKey("brakeForceAMOF15"))
		{
			brakeForceAMOF15 = PlayerPrefs.GetFloat("brakeForceAMOF15");
		}
		if (PlayerPrefs.HasKey("motorResMaxAMOF15"))
		{
			motorResMaxAMOF15 = PlayerPrefs.GetFloat("motorResMaxAMOF15");
		}
		if (PlayerPrefs.HasKey("motorResCurrAMOF15"))
		{
			motorResCurrAMOF15 = PlayerPrefs.GetFloat("motorResCurrAMOF15");
		}
		if (PlayerPrefs.HasKey("kolodkiResMaxAMOF15"))
		{
			kolodkiResMaxAMOF15 = PlayerPrefs.GetFloat("kolodkiResMaxAMOF15");
		}
		if (PlayerPrefs.HasKey("kolodkiResCurrAMOF15"))
		{
			kolodkiResCurrAMOF15 = PlayerPrefs.GetFloat("kolodkiResCurrAMOF15");
		}
		if (PlayerPrefs.HasKey("maxaccelerationAMOF15"))
		{
			maxaccelerationAMOF15 = PlayerPrefs.GetFloat("maxaccelerationAMOF15");
		}
		if (PlayerPrefs.HasKey("maxbrakeForceAMOF15"))
		{
			maxbrakeForceAMOF15 = PlayerPrefs.GetFloat("maxbrakeForceAMOF15");
		}
		if (PlayerPrefs.HasKey("maxdamageAMOF15"))
		{
			maxdamageAMOF15 = PlayerPrefs.GetFloat("maxdamageAMOF15");
		}

		//автобус ikarus
		if (PlayerPrefs.HasKey("activeCarikarus")) {
			activeCarikarus = PlayerPrefs.GetString("activeCarikarus");
		}
		if (PlayerPrefs.HasKey("priceCarikarus")) {
			priceCarikarus = PlayerPrefs.GetInt("priceCarikarus");
		}
		if (PlayerPrefs.HasKey("kilometersikarus")) {
			kilometersikarus = PlayerPrefs.GetFloat("kilometersikarus");
		}
		if (PlayerPrefs.HasKey("fuelikarus")) {
			fuelikarus = PlayerPrefs.GetFloat("fuelikarus");
		}
		if (PlayerPrefs.HasKey("damageikarus")) {
			damageikarus = PlayerPrefs.GetFloat("damageikarus");
		}
		if (PlayerPrefs.HasKey("carryingikarus")) {
			carryingikarus = PlayerPrefs.GetFloat("carryingikarus");
		}
		if (PlayerPrefs.HasKey("maxSpeedikarus")) {
			maxSpeedikarus = PlayerPrefs.GetFloat("maxSpeedikarus");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedikarus")) {
			maxBackSpeedikarus = PlayerPrefs.GetFloat("maxBackSpeedikarus");
		}
		if (PlayerPrefs.HasKey("accelerationikarus")) {
			accelerationikarus = PlayerPrefs.GetFloat("accelerationikarus");
		}
		if (PlayerPrefs.HasKey("deaccelerationikarus")) {
			deaccelerationikarus = PlayerPrefs.GetFloat("deaccelerationikarus");
		}
		if (PlayerPrefs.HasKey("brakeForceikarus")) {
			brakeForceikarus = PlayerPrefs.GetFloat("brakeForceikarus");
		}
		if (PlayerPrefs.HasKey("motorResMaxikarus")) {
			motorResMaxikarus = PlayerPrefs.GetFloat("motorResMaxikarus");
		}
		if (PlayerPrefs.HasKey("motorResCurrikarus")) {
			motorResCurrikarus = PlayerPrefs.GetFloat("motorResCurrikarus");
		}
		if (PlayerPrefs.HasKey("kolodkiResMaxikarus")) {
			kolodkiResMaxikarus = PlayerPrefs.GetFloat("kolodkiResMaxikarus");
		}
		if (PlayerPrefs.HasKey("kolodkiResCurrikarus")) {
			kolodkiResCurrikarus = PlayerPrefs.GetFloat("kolodkiResCurrikarus");
		}
		if (PlayerPrefs.HasKey("maxaccelerationikarus")) {
			maxaccelerationikarus = PlayerPrefs.GetFloat("maxaccelerationikarus");
		}
		if (PlayerPrefs.HasKey("maxbrakeForceikarus")) {
			maxbrakeForceikarus = PlayerPrefs.GetFloat("maxbrakeForceikarus");
		}
		if (PlayerPrefs.HasKey("maxdamageikarus")) {
			maxdamageikarus = PlayerPrefs.GetFloat("maxdamageikarus");
		}

		//автобус liaz
		if (PlayerPrefs.HasKey("activeCarliaz")) {
			activeCarliaz = PlayerPrefs.GetString("activeCarliaz");
		}
		if (PlayerPrefs.HasKey("priceCarliaz")) {
			priceCarliaz = PlayerPrefs.GetInt("priceCarliaz");
		}
		if (PlayerPrefs.HasKey("kilometersliaz")) {
			kilometersliaz = PlayerPrefs.GetFloat("kilometersliaz");
		}
		if (PlayerPrefs.HasKey("fuelliaz")) {
			fuelliaz = PlayerPrefs.GetFloat("fuelliaz");
		}
		if (PlayerPrefs.HasKey("damageliaz")) {
			damageliaz = PlayerPrefs.GetFloat("damageliaz");
		}
		if (PlayerPrefs.HasKey("carryingliaz")) {
			carryingliaz = PlayerPrefs.GetFloat("carryingliaz");
		}
		if (PlayerPrefs.HasKey("maxSpeedliaz")) {
			maxSpeedliaz = PlayerPrefs.GetFloat("maxSpeedliaz");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedliaz")) {
			maxBackSpeedliaz = PlayerPrefs.GetFloat("maxBackSpeedliaz");
		}
		if (PlayerPrefs.HasKey("accelerationliaz")) {
			accelerationliaz = PlayerPrefs.GetFloat("accelerationliaz");
		}
		if (PlayerPrefs.HasKey("deaccelerationliaz")) {
			deaccelerationliaz = PlayerPrefs.GetFloat("deaccelerationliaz");
		}
		if (PlayerPrefs.HasKey("brakeForceliaz")) {
			brakeForceliaz = PlayerPrefs.GetFloat("brakeForceliaz");
		}
		if (PlayerPrefs.HasKey("motorResMaxliaz")) {
			motorResMaxliaz = PlayerPrefs.GetFloat("motorResMaxliaz");
		}
		if (PlayerPrefs.HasKey("motorResCurrliaz")) {
			motorResCurrliaz = PlayerPrefs.GetFloat("motorResCurrliaz");
		}
		if (PlayerPrefs.HasKey("kolodkiResMaxliaz")) {
			kolodkiResMaxliaz = PlayerPrefs.GetFloat("kolodkiResMaxliaz");
		}
		if (PlayerPrefs.HasKey("kolodkiResCurrliaz")) {
			kolodkiResCurrliaz = PlayerPrefs.GetFloat("kolodkiResCurrliaz");
		}
		if (PlayerPrefs.HasKey("maxaccelerationliaz")) {
			maxaccelerationliaz = PlayerPrefs.GetFloat("maxaccelerationliaz");
		}
		if (PlayerPrefs.HasKey("maxbrakeForceliaz")) {
			maxbrakeForceliaz = PlayerPrefs.GetFloat("maxbrakeForceliaz");
		}
		if (PlayerPrefs.HasKey("maxdamageliaz")) {
			maxdamageliaz = PlayerPrefs.GetFloat("maxdamageliaz");
		}

		//автобус zac3205
		if (PlayerPrefs.HasKey("activeCarzac3205")) {
			activeCarzac3205 = PlayerPrefs.GetString("activeCarzac3205");
		}
		if (PlayerPrefs.HasKey("priceCarzac3205")) {
			priceCarzac3205 = PlayerPrefs.GetInt("priceCarzac3205");
		}
		if (PlayerPrefs.HasKey("kilometerszac3205")) {
			kilometerszac3205 = PlayerPrefs.GetFloat("kilometerszac3205");
		}
		if (PlayerPrefs.HasKey("fuelzac3205")) {
			fuelzac3205 = PlayerPrefs.GetFloat("fuelzac3205");
		}
		if (PlayerPrefs.HasKey("damagezac3205")) {
			damagezac3205 = PlayerPrefs.GetFloat("damagezac3205");
		}
		if (PlayerPrefs.HasKey("carryingzac3205")) {
			carryingzac3205 = PlayerPrefs.GetFloat("carryingzac3205");
		}
		if (PlayerPrefs.HasKey("maxSpeedzac3205")) {
			maxSpeedzac3205 = PlayerPrefs.GetFloat("maxSpeedzac3205");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedzac3205")) {
			maxBackSpeedzac3205 = PlayerPrefs.GetFloat("maxBackSpeedzac3205");
		}
		if (PlayerPrefs.HasKey("accelerationzac3205")) {
			accelerationzac3205 = PlayerPrefs.GetFloat("accelerationzac3205");
		}
		if (PlayerPrefs.HasKey("deaccelerationzac3205")) {
			deaccelerationzac3205 = PlayerPrefs.GetFloat("deaccelerationzac3205");
		}
		if (PlayerPrefs.HasKey("brakeForcezac3205")) {
			brakeForcezac3205 = PlayerPrefs.GetFloat("brakeForcezac3205");
		}
		if (PlayerPrefs.HasKey("motorResMaxzac3205")) {
			motorResMaxzac3205 = PlayerPrefs.GetFloat("motorResMaxzac3205");
		}
		if (PlayerPrefs.HasKey("motorResCurrzac3205")) {
			motorResCurrzac3205 = PlayerPrefs.GetFloat("motorResCurrzac3205");
		}
		if (PlayerPrefs.HasKey("kolodkiResMaxzac3205")) {
			kolodkiResMaxzac3205 = PlayerPrefs.GetFloat("kolodkiResMaxzac3205");
		}
		if (PlayerPrefs.HasKey("kolodkiResCurrzac3205")) {
			kolodkiResCurrzac3205 = PlayerPrefs.GetFloat("kolodkiResCurrzac3205");
		}
		if (PlayerPrefs.HasKey("maxaccelerationzac3205")) {
			maxaccelerationzac3205 = PlayerPrefs.GetFloat("maxaccelerationzac3205");
		}
		if (PlayerPrefs.HasKey("maxbrakeForcezac3205")) {
			maxbrakeForcezac3205 = PlayerPrefs.GetFloat("maxbrakeForcezac3205");
		}
		if (PlayerPrefs.HasKey("maxdamagezac3205")) {
			maxdamagezac3205 = PlayerPrefs.GetFloat("maxdamagezac3205");
		}

		//автобус Kzac685
		if (PlayerPrefs.HasKey("activeCarKzac685")) {
			activeCarKzac685 = PlayerPrefs.GetString("activeCarKzac685");
		}
		if (PlayerPrefs.HasKey("priceCarKzac685")) {
			priceCarKzac685 = PlayerPrefs.GetInt("priceCarKzac685");
		}
		if (PlayerPrefs.HasKey("kilometersKzac685")) {
			kilometersKzac685 = PlayerPrefs.GetFloat("kilometersKzac685");
		}
		if (PlayerPrefs.HasKey("fuelKzac685")) {
			fuelKzac685 = PlayerPrefs.GetFloat("fuelKzac685");
		}
		if (PlayerPrefs.HasKey("damageKzac685")) {
			damageKzac685 = PlayerPrefs.GetFloat("damageKzac685");
		}
		if (PlayerPrefs.HasKey("carryingKzac685")) {
			carryingKzac685 = PlayerPrefs.GetFloat("carryingKzac685");
		}
		if (PlayerPrefs.HasKey("maxSpeedKzac685")) {
			maxSpeedKzac685 = PlayerPrefs.GetFloat("maxSpeedKzac685");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedKzac685")) {
			maxBackSpeedKzac685 = PlayerPrefs.GetFloat("maxBackSpeedKzac685");
		}
		if (PlayerPrefs.HasKey("accelerationKzac685")) {
			accelerationKzac685 = PlayerPrefs.GetFloat("accelerationKzac685");
		}
		if (PlayerPrefs.HasKey("deaccelerationKzac685")) {
			deaccelerationKzac685 = PlayerPrefs.GetFloat("deaccelerationKzac685");
		}
		if (PlayerPrefs.HasKey("brakeForceKzac685")) {
			brakeForceKzac685 = PlayerPrefs.GetFloat("brakeForceKzac685");
		}
		if (PlayerPrefs.HasKey("motorResMaxKzac685")) {
			motorResMaxKzac685 = PlayerPrefs.GetFloat("motorResMaxKzac685");
		}
		if (PlayerPrefs.HasKey("motorResCurrKzac685")) {
			motorResCurrKzac685 = PlayerPrefs.GetFloat("motorResCurrKzac685");
		}
		if (PlayerPrefs.HasKey("kolodkiResMaxKzac685")) {
			kolodkiResMaxKzac685 = PlayerPrefs.GetFloat("kolodkiResMaxKzac685");
		}
		if (PlayerPrefs.HasKey("kolodkiResCurrKzac685")) {
			kolodkiResCurrKzac685 = PlayerPrefs.GetFloat("kolodkiResCurrKzac685");
		}
		if (PlayerPrefs.HasKey("maxaccelerationKzac685")) {
			maxaccelerationKzac685 = PlayerPrefs.GetFloat("maxaccelerationKzac685");
		}
		if (PlayerPrefs.HasKey("maxbrakeForceKzac685")) {
			maxbrakeForceKzac685 = PlayerPrefs.GetFloat("maxbrakeForceKzac685");
		}
		if (PlayerPrefs.HasKey("maxdamageKzac685")) {
			maxdamageKzac685 = PlayerPrefs.GetFloat("maxdamageKzac685");
		}

		//автобус zac3201
		if (PlayerPrefs.HasKey("activeCarzac3201")) {
			activeCarzac3201 = PlayerPrefs.GetString("activeCarzac3201");
		}
		if (PlayerPrefs.HasKey("priceCarzac3201")) {
			priceCarzac3201 = PlayerPrefs.GetInt("priceCarzac3201");
		}
		if (PlayerPrefs.HasKey("kilometerszac3201")) {
			kilometerszac3201 = PlayerPrefs.GetFloat("kilometerszac3201");
		}
		if (PlayerPrefs.HasKey("fuelzac3201")) {
			fuelzac3201 = PlayerPrefs.GetFloat("fuelzac3201");
		}
		if (PlayerPrefs.HasKey("damagezac3201")) {
			damagezac3201 = PlayerPrefs.GetFloat("damagezac3201");
		}
		if (PlayerPrefs.HasKey("carryingzac3201")) {
			carryingzac3201 = PlayerPrefs.GetFloat("carryingzac3201");
		}
		if (PlayerPrefs.HasKey("maxSpeedzac3201")) {
			maxSpeedzac3201 = PlayerPrefs.GetFloat("maxSpeedzac3201");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedzac3201")) {
			maxBackSpeedzac3201 = PlayerPrefs.GetFloat("maxBackSpeedzac3201");
		}
		if (PlayerPrefs.HasKey("accelerationzac3201")) {
			accelerationzac3201 = PlayerPrefs.GetFloat("accelerationzac3201");
		}
		if (PlayerPrefs.HasKey("deaccelerationzac3201")) {
			deaccelerationzac3201 = PlayerPrefs.GetFloat("deaccelerationzac3201");
		}
		if (PlayerPrefs.HasKey("brakeForcezac3201")) {
			brakeForcezac3201 = PlayerPrefs.GetFloat("brakeForcezac3201");
		}
		if (PlayerPrefs.HasKey("motorResMaxzac3201")) {
			motorResMaxzac3201 = PlayerPrefs.GetFloat("motorResMaxzac3201");
		}
		if (PlayerPrefs.HasKey("motorResCurrzac3201")) {
			motorResCurrzac3201 = PlayerPrefs.GetFloat("motorResCurrzac3201");
		}
		if (PlayerPrefs.HasKey("kolodkiResMaxzac3201")) {
			kolodkiResMaxzac3201 = PlayerPrefs.GetFloat("kolodkiResMaxzac3201");
		}
		if (PlayerPrefs.HasKey("kolodkiResCurrzac3201")) {
			kolodkiResCurrzac3201 = PlayerPrefs.GetFloat("kolodkiResCurrzac3201");
		}
		if (PlayerPrefs.HasKey("maxaccelerationzac3201")) {
			maxaccelerationzac3201 = PlayerPrefs.GetFloat("maxaccelerationzac3201");
		}
		if (PlayerPrefs.HasKey("maxbrakeForcezac3201")) {
			maxbrakeForcezac3201 = PlayerPrefs.GetFloat("maxbrakeForcezac3201");
		}
		if (PlayerPrefs.HasKey("maxdamagezac3201")) {
			maxdamagezac3201 = PlayerPrefs.GetFloat("maxdamagezac3201");
		}

		//автобус Harker322
		if (PlayerPrefs.HasKey("activeCarHarker322")) {
			activeCarHarker322 = PlayerPrefs.GetString("activeCarHarker322");
		}
		if (PlayerPrefs.HasKey("priceCarHarker322")) {
			priceCarHarker322 = PlayerPrefs.GetInt("priceCarHarker322");
		}
		if (PlayerPrefs.HasKey("kilometersHarker322")) {
			kilometersHarker322 = PlayerPrefs.GetFloat("kilometersHarker322");
		}
		if (PlayerPrefs.HasKey("fuelHarker322")) {
			fuelHarker322 = PlayerPrefs.GetFloat("fuelHarker322");
		}
		if (PlayerPrefs.HasKey("damageHarker322")) {
			damageHarker322 = PlayerPrefs.GetFloat("damageHarker322");
		}
		if (PlayerPrefs.HasKey("carryingHarker322")) {
			carryingHarker322 = PlayerPrefs.GetFloat("carryingHarker322");
		}
		if (PlayerPrefs.HasKey("maxSpeedHarker322")) {
			maxSpeedHarker322 = PlayerPrefs.GetFloat("maxSpeedHarker322");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedHarker322")) {
			maxBackSpeedHarker322 = PlayerPrefs.GetFloat("maxBackSpeedHarker322");
		}
		if (PlayerPrefs.HasKey("accelerationHarker322")) {
			accelerationHarker322 = PlayerPrefs.GetFloat("accelerationHarker322");
		}
		if (PlayerPrefs.HasKey("deaccelerationHarker322")) {
			deaccelerationHarker322 = PlayerPrefs.GetFloat("deaccelerationHarker322");
		}
		if (PlayerPrefs.HasKey("brakeForceHarker322")) {
			brakeForceHarker322 = PlayerPrefs.GetFloat("brakeForceHarker322");
		}
		if (PlayerPrefs.HasKey("motorResMaxHarker322")) {
			motorResMaxHarker322 = PlayerPrefs.GetFloat("motorResMaxHarker322");
		}
		if (PlayerPrefs.HasKey("motorResCurrHarker322")) {
			motorResCurrHarker322 = PlayerPrefs.GetFloat("motorResCurrHarker322");
		}
		if (PlayerPrefs.HasKey("kolodkiResMaxHarker322")) {
			kolodkiResMaxHarker322 = PlayerPrefs.GetFloat("kolodkiResMaxHarker322");
		}
		if (PlayerPrefs.HasKey("kolodkiResCurrHarker322")) {
			kolodkiResCurrHarker322 = PlayerPrefs.GetFloat("kolodkiResCurrHarker322");
		}
		if (PlayerPrefs.HasKey("maxaccelerationHarker322")) {
			maxaccelerationHarker322 = PlayerPrefs.GetFloat("maxaccelerationHarker322");
		}
		if (PlayerPrefs.HasKey("maxbrakeForceHarker322")) {
			maxbrakeForceHarker322 = PlayerPrefs.GetFloat("maxbrakeForceHarker322");
		}
		if (PlayerPrefs.HasKey("maxdamageHarker322")) {
			maxdamageHarker322 = PlayerPrefs.GetFloat("maxdamageHarker322");
		}

		//мопед - Click
		if (PlayerPrefs.HasKey("activeCarclick"))
		{
			activeCarclick = PlayerPrefs.GetString("activeCarclick");
		}
		if (PlayerPrefs.HasKey("priceCarclick"))
		{
			priceCarclick = PlayerPrefs.GetInt("priceCarclick");
		}
		if (PlayerPrefs.HasKey("kilometersclick"))
		{
			kilometersclick = PlayerPrefs.GetFloat("kilometersclick");
		}
		if (PlayerPrefs.HasKey("fuelclick"))
		{
			fuelclick = PlayerPrefs.GetFloat("fuelclick");
		}
		if (PlayerPrefs.HasKey("damageclick"))
		{
			damageclick = PlayerPrefs.GetFloat("damageclick");
		}
		if (PlayerPrefs.HasKey("carryingclick"))
		{
			carryingclick = PlayerPrefs.GetFloat("carryingclick");
		}
		if (PlayerPrefs.HasKey("maxSpeedclick"))
		{
			maxSpeedclick = PlayerPrefs.GetFloat("maxSpeedclick");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedclick"))
		{
			maxBackSpeedclick = PlayerPrefs.GetFloat("maxBackSpeedclick");
		}
		if (PlayerPrefs.HasKey("accelerationclick"))
		{
			accelerationclick = PlayerPrefs.GetFloat("accelerationclick");
		}
		if (PlayerPrefs.HasKey("deaccelerationclick"))
		{
			deaccelerationclick = PlayerPrefs.GetFloat("deaccelerationclick");
		}
		if (PlayerPrefs.HasKey("brakeForceclick"))
		{
			brakeForceclick = PlayerPrefs.GetFloat("brakeForceclick");
		}
		if (PlayerPrefs.HasKey("motorResMaxclick"))
		{
			motorResMaxclick = PlayerPrefs.GetFloat("motorResMaxclick");
		}
		if (PlayerPrefs.HasKey("motorResCurrclick"))
		{
			motorResCurrclick = PlayerPrefs.GetFloat("motorResCurrclick");
		}
		if (PlayerPrefs.HasKey("kolodkiResMaxclick"))
		{
			kolodkiResMaxclick = PlayerPrefs.GetFloat("kolodkiResMaxclick");
		}
		if (PlayerPrefs.HasKey("kolodkiResCurrclick"))
		{
			kolodkiResCurrclick = PlayerPrefs.GetFloat("kolodkiResCurrclick");
		}
		if (PlayerPrefs.HasKey("maxaccelerationclick"))
		{
			maxaccelerationclick = PlayerPrefs.GetFloat("maxaccelerationclick");
		}
		if (PlayerPrefs.HasKey("maxbrakeForceclick"))
		{
			maxbrakeForceclick = PlayerPrefs.GetFloat("maxbrakeForceclick");
		}
		if (PlayerPrefs.HasKey("maxdamageclick"))
		{
			maxdamageclick = PlayerPrefs.GetFloat("maxdamageclick");
		}

		//автобус climber452
		if (PlayerPrefs.HasKey("activeCarclimber452")) {
			activeCarclimber452 = PlayerPrefs.GetString("activeCarclimber452");
		}
		if (PlayerPrefs.HasKey("priceCarclimber452")) {
			priceCarclimber452 = PlayerPrefs.GetInt("priceCarclimber452");
		}
		if (PlayerPrefs.HasKey("kilometersclimber452")) {
			kilometersclimber452 = PlayerPrefs.GetFloat("kilometersclimber452");
		}
		if (PlayerPrefs.HasKey("fuelclimber452")) {
			fuelclimber452 = PlayerPrefs.GetFloat("fuelclimber452");
		}
		if (PlayerPrefs.HasKey("damageclimber452")) {
			damageclimber452 = PlayerPrefs.GetFloat("damageclimber452");
		}
		if (PlayerPrefs.HasKey("carryingclimber452")) {
			carryingclimber452 = PlayerPrefs.GetFloat("carryingclimber452");
		}
		if (PlayerPrefs.HasKey("maxSpeedclimber452")) {
			maxSpeedclimber452 = PlayerPrefs.GetFloat("maxSpeedclimber452");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedclimber452")) {
			maxBackSpeedclimber452 = PlayerPrefs.GetFloat("maxBackSpeedclimber452");
		}
		if (PlayerPrefs.HasKey("accelerationclimber452")) {
			accelerationclimber452 = PlayerPrefs.GetFloat("accelerationclimber452");
		}
		if (PlayerPrefs.HasKey("deaccelerationclimber452")) {
			deaccelerationclimber452 = PlayerPrefs.GetFloat("deaccelerationclimber452");
		}
		if (PlayerPrefs.HasKey("brakeForceclimber452")) {
			brakeForceclimber452 = PlayerPrefs.GetFloat("brakeForceclimber452");
		}
		if (PlayerPrefs.HasKey("motorResMaxclimber452")) {
			motorResMaxclimber452 = PlayerPrefs.GetFloat("motorResMaxclimber452");
		}
		if (PlayerPrefs.HasKey("motorResCurrclimber452")) {
			motorResCurrclimber452 = PlayerPrefs.GetFloat("motorResCurrclimber452");
		}
		if (PlayerPrefs.HasKey("kolodkiResMaxclimber452")) {
			kolodkiResMaxclimber452 = PlayerPrefs.GetFloat("kolodkiResMaxclimber452");
		}
		if (PlayerPrefs.HasKey("kolodkiResCurrclimber452")) {
			kolodkiResCurrclimber452 = PlayerPrefs.GetFloat("kolodkiResCurrclimber452");
		}
		if (PlayerPrefs.HasKey("maxaccelerationclimber452")) {
			maxaccelerationclimber452 = PlayerPrefs.GetFloat("maxaccelerationclimber452");
		}
		if (PlayerPrefs.HasKey("maxbrakeForceclimber452")) {
			maxbrakeForceclimber452 = PlayerPrefs.GetFloat("maxbrakeForceclimber452");
		}
		if (PlayerPrefs.HasKey("maxdamageclimber452")) {
			maxdamageclimber452 = PlayerPrefs.GetFloat("maxdamageclimber452");
		}

		//Pr7
		if (PlayerPrefs.HasKey("activePr7")) {
			activePr7 = PlayerPrefs.GetString("activePr7");
		}
		//Pr8
		if (PlayerPrefs.HasKey("activePr8")) {
			activePr8 = PlayerPrefs.GetString("activePr8");
		}
		//Pr9
		if (PlayerPrefs.HasKey("activePr9")) {
			activePr9 = PlayerPrefs.GetString("activePr9");
		}
		//Pr10
		if (PlayerPrefs.HasKey("activePr10")) {
			activePr10 = PlayerPrefs.GetString("activePr10");
		}
		//Pr11
		if (PlayerPrefs.HasKey("activePr11")) {
			activePr11 = PlayerPrefs.GetString("activePr11");
		}
		//Pr12
		if (PlayerPrefs.HasKey("activePr12")) {
			activePr12 = PlayerPrefs.GetString("activePr12");
		}
        //Pr13
        if (PlayerPrefs.HasKey("activePr13")) {
            activePr13 = PlayerPrefs.GetString("activePr13");
        }


        //MAZ1
        if (PlayerPrefs.HasKey("activeCarVIS500")) {
			activeCarVIS500 = PlayerPrefs.GetString("activeCarVIS500");
		}
		if (PlayerPrefs.HasKey("priceCarVIS500")) {
			priceCarVIS500 = PlayerPrefs.GetInt("priceCarVIS500");
		}
		if (PlayerPrefs.HasKey("kilometersVIS500")) {
			kilometersVIS500 = PlayerPrefs.GetFloat("kilometersVIS500");
		}
		if (PlayerPrefs.HasKey("fuelVIS500")) {
			fuelVIS500 = PlayerPrefs.GetFloat("fuelVIS500");
		}
		if (PlayerPrefs.HasKey("damageVIS500")) {
			damageVIS500 = PlayerPrefs.GetFloat("damageVIS500");
		}
		if (PlayerPrefs.HasKey("carryingVIS500")) {
			carryingVIS500 = PlayerPrefs.GetFloat("carryingVIS500");
		}
		if (PlayerPrefs.HasKey("maxSpeedVIS500")) {
			maxSpeedVIS500 = PlayerPrefs.GetFloat("maxSpeedVIS500");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedVIS500")) {
			maxBackSpeedVIS500 = PlayerPrefs.GetFloat("maxBackSpeedVIS500");
		}
		if (PlayerPrefs.HasKey("accelerationVIS500")) {
			accelerationVIS500 = PlayerPrefs.GetFloat("accelerationVIS500");
		}
		if (PlayerPrefs.HasKey("deaccelerationVIS500")) {
			deaccelerationVIS500 = PlayerPrefs.GetFloat("deaccelerationVIS500");
		}
		if (PlayerPrefs.HasKey("brakeForceVIS500")) {
			brakeForceVIS500 = PlayerPrefs.GetFloat("brakeForceVIS500");
		}
		if (PlayerPrefs.HasKey("motorResMaxVIS500")) {
			motorResMaxVIS500 = PlayerPrefs.GetFloat("motorResMaxVIS500");
		}
		if (PlayerPrefs.HasKey("motorResCurrVIS500")) {
			motorResCurrVIS500 = PlayerPrefs.GetFloat("motorResCurrVIS500");
		}
		if (PlayerPrefs.HasKey("kolodkiResMaxVIS500")) {
			kolodkiResMaxVIS500 = PlayerPrefs.GetFloat("kolodkiResMaxVIS500");
		}
		if (PlayerPrefs.HasKey("kolodkiResCurrVIS500")) {
			kolodkiResCurrVIS500 = PlayerPrefs.GetFloat("kolodkiResCurrVIS500");
		}
		if (PlayerPrefs.HasKey("maxaccelerationVIS500")) {
			maxaccelerationVIS500 = PlayerPrefs.GetFloat("maxaccelerationVIS500");
		}
		if (PlayerPrefs.HasKey("maxbrakeForceVIS500")) {
			maxbrakeForceVIS500 = PlayerPrefs.GetFloat("maxbrakeForceVIS500");
		}
		if (PlayerPrefs.HasKey("maxdamageVIS500")) {
			maxdamageVIS500 = PlayerPrefs.GetFloat("maxdamageVIS500");
		}

		//Maz 2
		if (PlayerPrefs.HasKey("activeCarVIS516")) {
			activeCarVIS516 = PlayerPrefs.GetString("activeCarVIS516");
		}
		if (PlayerPrefs.HasKey("priceCarVIS516")) {
			priceCarVIS516 = PlayerPrefs.GetInt("priceCarVIS516");
		}
		if (PlayerPrefs.HasKey("kilometersVIS516")) {
			kilometersVIS516 = PlayerPrefs.GetFloat("kilometersVIS516");
		}
		if (PlayerPrefs.HasKey("fuelVIS516")) {
			fuelVIS516 = PlayerPrefs.GetFloat("fuelVIS516");
		}
		if (PlayerPrefs.HasKey("damageVIS516")) {
			damageVIS516 = PlayerPrefs.GetFloat("damageVIS516");
		}
		if (PlayerPrefs.HasKey("carryingVIS516")) {
			carryingVIS516 = PlayerPrefs.GetFloat("carryingVIS516");
		}
		if (PlayerPrefs.HasKey("maxSpeedVIS516")) {
			maxSpeedVIS516 = PlayerPrefs.GetFloat("maxSpeedVIS516");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedVIS516")) {
			maxBackSpeedVIS516 = PlayerPrefs.GetFloat("maxBackSpeedVIS516");
		}
		if (PlayerPrefs.HasKey("accelerationVIS516")) {
			accelerationVIS516 = PlayerPrefs.GetFloat("accelerationVIS516");
		}
		if (PlayerPrefs.HasKey("deaccelerationVIS516")) {
			deaccelerationVIS516 = PlayerPrefs.GetFloat("deaccelerationVIS516");
		}
		if (PlayerPrefs.HasKey("brakeForceVIS516")) {
			brakeForceVIS516 = PlayerPrefs.GetFloat("brakeForceVIS516");
		}
		if (PlayerPrefs.HasKey("motorResMaxVIS516")) {
			motorResMaxVIS516 = PlayerPrefs.GetFloat("motorResMaxVIS516");
		}
		if (PlayerPrefs.HasKey("motorResCurrVIS516")) {
			motorResCurrVIS516 = PlayerPrefs.GetFloat("motorResCurrVIS516");
		}
		if (PlayerPrefs.HasKey("kolodkiResMaxVIS516")) {
			kolodkiResMaxVIS516 = PlayerPrefs.GetFloat("kolodkiResMaxVIS516");
		}
		if (PlayerPrefs.HasKey("kolodkiResCurrVIS516")) {
			kolodkiResCurrVIS516 = PlayerPrefs.GetFloat("kolodkiResCurrVIS516");
		}
		if (PlayerPrefs.HasKey("maxaccelerationVIS516")) {
			maxaccelerationVIS516 = PlayerPrefs.GetFloat("maxaccelerationVIS516");
		}
		if (PlayerPrefs.HasKey("maxbrakeForceVIS516")) {
			maxbrakeForceVIS516 = PlayerPrefs.GetFloat("maxbrakeForceVIS516");
		}
		if (PlayerPrefs.HasKey("maxdamageVIS516")) {
			maxdamageVIS516 = PlayerPrefs.GetFloat("maxdamageVIS516");
		}
		//MAZ 3
		if (PlayerPrefs.HasKey("activeCarVIS504")) {
			activeCarVIS504 = PlayerPrefs.GetString("activeCarVIS504");
		}
		if (PlayerPrefs.HasKey("priceCarVIS504")) {
			priceCarVIS504 = PlayerPrefs.GetInt("priceCarVIS504");
		}
		if (PlayerPrefs.HasKey("kilometersVIS504")) {
			kilometersVIS504 = PlayerPrefs.GetFloat("kilometersVIS504");
		}
		if (PlayerPrefs.HasKey("fuelVIS504")) {
			fuelVIS504 = PlayerPrefs.GetFloat("fuelVIS504");
		}
		if (PlayerPrefs.HasKey("damageVIS504")) {
			damageVIS504 = PlayerPrefs.GetFloat("damageVIS504");
		}
		if (PlayerPrefs.HasKey("carryingVIS504")) {
			carryingVIS504 = PlayerPrefs.GetFloat("carryingVIS504");
		}
		if (PlayerPrefs.HasKey("maxSpeedVIS504")) {
			maxSpeedVIS504 = PlayerPrefs.GetFloat("maxSpeedVIS504");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedVIS504")) {
			maxBackSpeedVIS504 = PlayerPrefs.GetFloat("maxBackSpeedVIS504");
		}
		if (PlayerPrefs.HasKey("accelerationVIS504")) {
			accelerationVIS504 = PlayerPrefs.GetFloat("accelerationVIS504");
		}
		if (PlayerPrefs.HasKey("deaccelerationVIS504")) {
			deaccelerationVIS504 = PlayerPrefs.GetFloat("deaccelerationVIS504");
		}
		if (PlayerPrefs.HasKey("brakeForceVIS504")) {
			brakeForceVIS504 = PlayerPrefs.GetFloat("brakeForceVIS504");
		}
		if (PlayerPrefs.HasKey("motorResMaxVIS504")) {
			motorResMaxVIS504 = PlayerPrefs.GetFloat("motorResMaxVIS504");
		}
		if (PlayerPrefs.HasKey("motorResCurrVIS504")) {
			motorResCurrVIS504 = PlayerPrefs.GetFloat("motorResCurrVIS504");
		}
		if (PlayerPrefs.HasKey("kolodkiResMaxVIS504")) {
			kolodkiResMaxVIS504 = PlayerPrefs.GetFloat("kolodkiResMaxVIS504");
		}
		if (PlayerPrefs.HasKey("kolodkiResCurrVIS504")) {
			kolodkiResCurrVIS504 = PlayerPrefs.GetFloat("kolodkiResCurrVIS504");
		}
		if (PlayerPrefs.HasKey("maxaccelerationVIS504")) {
			maxaccelerationVIS504 = PlayerPrefs.GetFloat("maxaccelerationVIS504");
		}
		if (PlayerPrefs.HasKey("maxbrakeForceVIS504")) {
			maxbrakeForceVIS504 = PlayerPrefs.GetFloat("maxbrakeForceVIS504");
		}
		if (PlayerPrefs.HasKey("maxdamageVIS504")) {
			maxdamageVIS504 = PlayerPrefs.GetFloat("maxdamageVIS504");
		}

		//MAZ 4
		if (PlayerPrefs.HasKey("activeCarVIS515")) {
			activeCarVIS515 = PlayerPrefs.GetString("activeCarVIS515");
		}
		if (PlayerPrefs.HasKey("priceCarVIS515")) {
			priceCarVIS515 = PlayerPrefs.GetInt("priceCarVIS515");
		}
		if (PlayerPrefs.HasKey("kilometersVIS515")) {
			kilometersVIS515 = PlayerPrefs.GetFloat("kilometersVIS515");
		}
		if (PlayerPrefs.HasKey("fuelVIS515")) {
			fuelVIS515 = PlayerPrefs.GetFloat("fuelVIS515");
		}
		if (PlayerPrefs.HasKey("damageVIS515")) {
			damageVIS515 = PlayerPrefs.GetFloat("damageVIS515");
		}
		if (PlayerPrefs.HasKey("carryingVIS515")) {
			carryingVIS515 = PlayerPrefs.GetFloat("carryingVIS515");
		}
		if (PlayerPrefs.HasKey("maxSpeedVIS515")) {
			maxSpeedVIS515 = PlayerPrefs.GetFloat("maxSpeedVIS515");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedVIS515")) {
			maxBackSpeedVIS515 = PlayerPrefs.GetFloat("maxBackSpeedVIS515");
		}
		if (PlayerPrefs.HasKey("accelerationVIS515")) {
			accelerationVIS515 = PlayerPrefs.GetFloat("accelerationVIS515");
		}
		if (PlayerPrefs.HasKey("deaccelerationVIS515")) {
			deaccelerationVIS515 = PlayerPrefs.GetFloat("deaccelerationVIS515");
		}
		if (PlayerPrefs.HasKey("brakeForceVIS515")) {
			brakeForceVIS515 = PlayerPrefs.GetFloat("brakeForceVIS515");
		}
		if (PlayerPrefs.HasKey("motorResMaxVIS515")) {
			motorResMaxVIS515 = PlayerPrefs.GetFloat("motorResMaxVIS515");
		}
		if (PlayerPrefs.HasKey("motorResCurrVIS515")) {
			motorResCurrVIS515 = PlayerPrefs.GetFloat("motorResCurrVIS515");
		}
		if (PlayerPrefs.HasKey("kolodkiResMaxVIS515")) {
			kolodkiResMaxVIS515 = PlayerPrefs.GetFloat("kolodkiResMaxVIS515");
		}
		if (PlayerPrefs.HasKey("kolodkiResCurrVIS515")) {
			kolodkiResCurrVIS515 = PlayerPrefs.GetFloat("kolodkiResCurrVIS515");
		}
		if (PlayerPrefs.HasKey("maxaccelerationVIS515")) {
			maxaccelerationVIS515 = PlayerPrefs.GetFloat("maxaccelerationVIS515");
		}
		if (PlayerPrefs.HasKey("maxbrakeForceVIS515")) {
			maxbrakeForceVIS515 = PlayerPrefs.GetFloat("maxbrakeForceVIS515");
		}
		if (PlayerPrefs.HasKey("maxdamageVIS515")) {
			maxdamageVIS515 = PlayerPrefs.GetFloat("maxdamageVIS515");
		}

		//стандартные значения ускорения, торможения и расхода топлива (для износа деталей)
		if (PlayerPrefs.HasKey ("maxacceleration1")) {
			maxacceleration1 = PlayerPrefs.GetFloat ("maxacceleration1");
		}
		if (PlayerPrefs.HasKey ("maxbrakeForce1")) {
			maxbrakeForce1 = PlayerPrefs.GetFloat ("maxbrakeForce1");
		}
		if (PlayerPrefs.HasKey ("maxdamage1")) {
			maxdamage1 = PlayerPrefs.GetFloat ("maxdamage1");
		}

		if (PlayerPrefs.HasKey ("maxacceleration2")) {
			maxacceleration2 = PlayerPrefs.GetFloat ("maxacceleration2");
		}
		if (PlayerPrefs.HasKey ("maxbrakeForce2")) {
			maxbrakeForce2 = PlayerPrefs.GetFloat ("maxbrakeForce2");
		}
		if (PlayerPrefs.HasKey ("maxdamage2")) {
			maxdamage2 = PlayerPrefs.GetFloat ("maxdamage2");
		}

		if (PlayerPrefs.HasKey ("maxacceleration3")) {
			maxacceleration3 = PlayerPrefs.GetFloat ("maxacceleration3");
		}
		if (PlayerPrefs.HasKey ("maxbrakeForce3")) {
			maxbrakeForce3 = PlayerPrefs.GetFloat ("maxbrakeForce3");
		}
		if (PlayerPrefs.HasKey ("maxdamage3")) {
			maxdamage3 = PlayerPrefs.GetFloat ("maxdamage3");
		}

		if (PlayerPrefs.HasKey ("maxacceleration4")) {
			maxacceleration4 = PlayerPrefs.GetFloat ("maxacceleration4");
		}
		if (PlayerPrefs.HasKey ("maxbrakeForce4")) {
			maxbrakeForce4 = PlayerPrefs.GetFloat ("maxbrakeForce4");
		}
		if (PlayerPrefs.HasKey ("maxdamage4")) {
			maxdamage4 = PlayerPrefs.GetFloat ("maxdamage4");
		}

		if (PlayerPrefs.HasKey ("maxacceleration5")) {
			maxacceleration5 = PlayerPrefs.GetFloat ("maxacceleration5");
		}
		if (PlayerPrefs.HasKey ("maxbrakeForce5")) {
			maxbrakeForce5 = PlayerPrefs.GetFloat ("maxbrakeForce5");
		}
		if (PlayerPrefs.HasKey ("maxdamage5")) {
			maxdamage5 = PlayerPrefs.GetFloat ("maxdamage5");
		}

		if (PlayerPrefs.HasKey ("maxacceleration6")) {
			maxacceleration6 = PlayerPrefs.GetFloat ("maxacceleration6");
		}
		if (PlayerPrefs.HasKey ("maxbrakeForce6")) {
			maxbrakeForce6 = PlayerPrefs.GetFloat ("maxbrakeForce6");
		}
		if (PlayerPrefs.HasKey ("maxdamage6")) {
			maxdamage6 = PlayerPrefs.GetFloat ("maxdamage6");
		}

		if (PlayerPrefs.HasKey ("maxacceleration7")) {
			maxacceleration7 = PlayerPrefs.GetFloat ("maxacceleration7");
		}
		if (PlayerPrefs.HasKey ("maxbrakeForce7")) {
			maxbrakeForce7 = PlayerPrefs.GetFloat ("maxbrakeForce7");
		}
		if (PlayerPrefs.HasKey ("maxdamage7")) {
			maxdamage7 = PlayerPrefs.GetFloat ("maxdamage7");
		}

		//resurs motora i kolodok
		if (PlayerPrefs.HasKey ("motorResMax1")) {
			motorResMax1 = PlayerPrefs.GetFloat ("motorResMax1");
		}
		if (PlayerPrefs.HasKey ("motorResCurr1")) {
			motorResCurr1 = PlayerPrefs.GetFloat ("motorResCurr1");
		}
		if (PlayerPrefs.HasKey ("kolodkiResMax1")) {
			kolodkiResMax1 = PlayerPrefs.GetFloat ("kolodkiResMax1");
		}
		if (PlayerPrefs.HasKey ("kolodkiResCurr1")) {
			kolodkiResCurr1 = PlayerPrefs.GetFloat ("kolodkiResCurr1");
		}
		if (PlayerPrefs.HasKey ("motorResMax2")) {
			motorResMax2 = PlayerPrefs.GetFloat ("motorResMax2");
		}
		if (PlayerPrefs.HasKey ("motorResCurr2")) {
			motorResCurr2 = PlayerPrefs.GetFloat ("motorResCurr2");
		}
		if (PlayerPrefs.HasKey ("kolodkiResMax2")) {
			kolodkiResMax2 = PlayerPrefs.GetFloat ("kolodkiResMax2");
		}
		if (PlayerPrefs.HasKey ("kolodkiResCurr2")) {
			kolodkiResCurr2 = PlayerPrefs.GetFloat ("kolodkiResCurr2");
		}
		if (PlayerPrefs.HasKey ("motorResMax3")) {
			motorResMax3 = PlayerPrefs.GetFloat ("motorResMax3");
		}
		if (PlayerPrefs.HasKey ("motorResCurr3")) {
			motorResCurr3 = PlayerPrefs.GetFloat ("motorResCurr3");
		}
		if (PlayerPrefs.HasKey ("kolodkiResMax3")) {
			kolodkiResMax3 = PlayerPrefs.GetFloat ("kolodkiResMax3");
		}
		if (PlayerPrefs.HasKey ("kolodkiResCurr3")) {
			kolodkiResCurr3 = PlayerPrefs.GetFloat ("kolodkiResCurr3");
		}
		if (PlayerPrefs.HasKey ("motorResMax4")) {
			motorResMax4 = PlayerPrefs.GetFloat ("motorResMax4");
		}
		if (PlayerPrefs.HasKey ("motorResCurr4")) {
			motorResCurr4 = PlayerPrefs.GetFloat ("motorResCurr4");
		}
		if (PlayerPrefs.HasKey ("kolodkiResMax4")) {
			kolodkiResMax4 = PlayerPrefs.GetFloat ("kolodkiResMax4");
		}
		if (PlayerPrefs.HasKey ("kolodkiResCurr4")) {
			kolodkiResCurr4 = PlayerPrefs.GetFloat ("kolodkiResCurr4");
		}
		if (PlayerPrefs.HasKey ("motorResMax5")) {
			motorResMax5 = PlayerPrefs.GetFloat ("motorResMax5");
		}
		if (PlayerPrefs.HasKey ("motorResCurr5")) {
			motorResCurr5 = PlayerPrefs.GetFloat ("motorResCurr5");
		}
		if (PlayerPrefs.HasKey ("kolodkiResMax5")) {
			kolodkiResMax5 = PlayerPrefs.GetFloat ("kolodkiResMax5");
		}
		if (PlayerPrefs.HasKey ("kolodkiResCurr5")) {
			kolodkiResCurr5 = PlayerPrefs.GetFloat ("kolodkiResCurr5");
		}
		if (PlayerPrefs.HasKey ("motorResMax6")) {
			motorResMax6 = PlayerPrefs.GetFloat ("motorResMax6");
		}
		if (PlayerPrefs.HasKey ("motorResCurr6")) {
			motorResCurr6 = PlayerPrefs.GetFloat ("motorResCurr6");
		}
		if (PlayerPrefs.HasKey ("kolodkiResMax6")) {
			kolodkiResMax6 = PlayerPrefs.GetFloat ("kolodkiResMax6");
		}
		if (PlayerPrefs.HasKey ("kolodkiResCurr6")) {
			kolodkiResCurr6 = PlayerPrefs.GetFloat ("kolodkiResCurr6");
		}
		if (PlayerPrefs.HasKey ("motorResMax7")) {
			motorResMax7 = PlayerPrefs.GetFloat ("motorResMax7");
		}
		if (PlayerPrefs.HasKey ("motorResCurr7")) {
			motorResCurr7 = PlayerPrefs.GetFloat ("motorResCurr7");
		}
		if (PlayerPrefs.HasKey ("kolodkiResMax7")) {
			kolodkiResMax7 = PlayerPrefs.GetFloat ("kolodkiResMax7");
		}
		if (PlayerPrefs.HasKey ("kolodkiResCurr7")) {
			kolodkiResCurr7 = PlayerPrefs.GetFloat ("kolodkiResCurr7");
		}




		//kategorii
		if (PlayerPrefs.HasKey ("actg")) {
			actg = PlayerPrefs.GetInt ("actg");
		}

		if (PlayerPrefs.HasKey ("bctg")) {
			bctg = PlayerPrefs.GetInt ("bctg");
		}

		if (PlayerPrefs.HasKey ("cctg")) {
			cctg = PlayerPrefs.GetInt ("cctg");
		}

		if (PlayerPrefs.HasKey ("dctg")) {
			dctg = PlayerPrefs.GetInt ("dctg");
		}

		if (PlayerPrefs.HasKey ("bectg")) {
			bectg = PlayerPrefs.GetInt ("bectg");
		}

		if (PlayerPrefs.HasKey ("cectg")) {
			cectg = PlayerPrefs.GetInt ("cectg");
		}

		//Save Buy Trass

		if (PlayerPrefs.HasKey("buyT1"))
		{
			buyT1 = PlayerPrefs.GetInt("buyT1");
		}
		if (PlayerPrefs.HasKey("buyT2"))
		{
			buyT2 = PlayerPrefs.GetInt("buyT2");
		}
		if (PlayerPrefs.HasKey("buyT3"))
		{
			buyT3 = PlayerPrefs.GetInt("buyT3");
		}
		if (PlayerPrefs.HasKey("buyT4"))
		{
			buyT4 = PlayerPrefs.GetInt("buyT4");
		}
		if (PlayerPrefs.HasKey("buyT5"))
		{
			buyT5 = PlayerPrefs.GetInt("buyT5");
		}

		if (PlayerPrefs.HasKey("music"))
		{
			music = PlayerPrefs.GetInt("music");
		}

		if (PlayerPrefs.HasKey("cargo_condition"))
		{
			cargo_condition = PlayerPrefs.GetInt("cargo_condition");
		}

		if (PlayerPrefs.HasKey ("motor")) {
			motor = PlayerPrefs.GetInt ("motor");
		}

		if (PlayerPrefs.HasKey ("carname")) {
			carname = PlayerPrefs.GetString ("carname");
		}
		if (PlayerPrefs.HasKey ("nameCity")) {
			nameCity = PlayerPrefs.GetString ("nameCity");
		}
		if (PlayerPrefs.HasKey ("carnumber")) {
			carnumber = PlayerPrefs.GetInt ("carnumber");
		}
		if (PlayerPrefs.HasKey ("money")) {
			money = PlayerPrefs.GetInt ("money");
		}
		if (PlayerPrefs.HasKey("bank_xp_kas"))
		{
			bank_xp_kas = PlayerPrefs.GetInt("bank_xp_kas");
		}
		if (PlayerPrefs.HasKey("coinsDolg"))
		{
			coinsDolg = PlayerPrefs.GetInt("coinsDolg");
		}
		if (PlayerPrefs.HasKey ("cost")) {
			cost = PlayerPrefs.GetFloat ("cost");
		}
		//Izh2715
		if (PlayerPrefs.HasKey("activeCar1")) {
			activeCar1 = PlayerPrefs.GetString("activeCar1");
		}
		if (PlayerPrefs.HasKey("kilometersIzh2715")) {
			kilometersIzh2715 = PlayerPrefs.GetFloat("kilometersIzh2715");
		}
		if (PlayerPrefs.HasKey("fuelIzh2715")) {
			fuelIzh2715 = PlayerPrefs.GetFloat("fuelIzh2715");
		}
		if (PlayerPrefs.HasKey("damageIzh2715")) {
			damageIzh2715 = PlayerPrefs.GetFloat("damageIzh2715");
		}
		if (PlayerPrefs.HasKey("carryingIzh2715")) {
			carryingIzh2715 = PlayerPrefs.GetFloat("carryingIzh2715");
		}
		if (PlayerPrefs.HasKey("maxSpeedIzh2715")) {
			maxSpeedIzh2715 = PlayerPrefs.GetFloat("maxSpeedIzh2715");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedIzh2715")) {
			maxBackSpeedIzh2715 = PlayerPrefs.GetFloat("maxBackSpeedIzh2715");
		}
		if (PlayerPrefs.HasKey("accelerationIzh2715")) {
			accelerationIzh2715 = PlayerPrefs.GetFloat("accelerationIzh2715");
		}
		if (PlayerPrefs.HasKey("deaccelerationIzh2715")) {
			accelerationIzh2715 = PlayerPrefs.GetFloat("deaccelerationIzh2715");
		}
		if (PlayerPrefs.HasKey("brakeForceIzh2715")) {
			brakeForceIzh2715 = PlayerPrefs.GetFloat("brakeForceIzh2715");
		}

		//Uaz
		if (PlayerPrefs.HasKey("activeCar2")) {
			activeCar2 = PlayerPrefs.GetString("activeCar2");
		}
		if (PlayerPrefs.HasKey("kilometersUaz")) {
			kilometersUaz = PlayerPrefs.GetFloat("kilometersUaz");
		}
		if (PlayerPrefs.HasKey("fuelUaz")) {
			fuelUaz = PlayerPrefs.GetFloat("fuelUaz");
		}
		if (PlayerPrefs.HasKey("damageUaz")) {
			damageUaz = PlayerPrefs.GetFloat("damageUaz");
		}
		if (PlayerPrefs.HasKey("carryingUaz")) {
			carryingUaz = PlayerPrefs.GetFloat("carryingUaz");
		}
		if (PlayerPrefs.HasKey("maxSpeedUaz")) {
			maxSpeedUaz = PlayerPrefs.GetFloat("maxSpeedUaz");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedUaz")) {
			maxBackSpeedUaz = PlayerPrefs.GetFloat("maxBackSpeedUaz");
		}
		if (PlayerPrefs.HasKey("accelerationUaz")) {
			accelerationUaz = PlayerPrefs.GetFloat("accelerationUaz");
		}
		if (PlayerPrefs.HasKey("deaccelerationUaz")) {
			accelerationUaz = PlayerPrefs.GetFloat("deaccelerationUaz");
		}
		if (PlayerPrefs.HasKey("brakeForceUaz")) {
			brakeForceUaz = PlayerPrefs.GetFloat("brakeForceUaz");
		}

		//Uazkomandos
		if (PlayerPrefs.HasKey("activeCar3")) {
			activeCar3 = PlayerPrefs.GetString("activeCar3");
		}
		if (PlayerPrefs.HasKey("kilometersUazkomandos")) {
			kilometersUazkomandos = PlayerPrefs.GetFloat("kilometersUazkomandos");
		}
		if (PlayerPrefs.HasKey("fuelUazkomandos")) {
			fuelUazkomandos = PlayerPrefs.GetFloat("fuelUazkomandos");
		}
		if (PlayerPrefs.HasKey("damageUazkomandos")) {
			damageUazkomandos = PlayerPrefs.GetFloat("damageUazkomandos");
		}
		if (PlayerPrefs.HasKey("carryingUazkomandos")) {
			carryingUazkomandos = PlayerPrefs.GetFloat("carryingUazkomandos");
		}
		if (PlayerPrefs.HasKey("maxSpeedUazkomandos")) {
			maxSpeedUazkomandos = PlayerPrefs.GetFloat("maxSpeedUazkomandos");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedUazkomandos")) {
			maxBackSpeedUazkomandos = PlayerPrefs.GetFloat("maxBackSpeedUazkomandos");
		}
		if (PlayerPrefs.HasKey("accelerationUazkomandos")) {
			accelerationUazkomandos = PlayerPrefs.GetFloat("accelerationUazkomandos");
		}
		if (PlayerPrefs.HasKey("deaccelerationUazkomandos")) {
			accelerationUazkomandos = PlayerPrefs.GetFloat("deaccelerationUazkomandos");
		}
		if (PlayerPrefs.HasKey("brakeForceUazkomandos")) {
			brakeForceUazkomandos = PlayerPrefs.GetFloat("brakeForceUazkomandos");
		}

		//Gazel3302
		if (PlayerPrefs.HasKey("activeCar4")) {
			activeCar4 = PlayerPrefs.GetString("activeCar4");
		}
		if (PlayerPrefs.HasKey("kilometersGazel3302")) {
			kilometersGazel3302 = PlayerPrefs.GetFloat("kilometersGazel3302");
		}
		if (PlayerPrefs.HasKey("fuelGazel3302")) {
			fuelGazel3302 = PlayerPrefs.GetFloat("fuelGazel3302");
		}
		if (PlayerPrefs.HasKey("damageGazel3302")) {
			damageGazel3302 = PlayerPrefs.GetFloat("damageGazel3302");
		}
		if (PlayerPrefs.HasKey("carryingGazel3302")) {
			carryingGazel3302 = PlayerPrefs.GetFloat("carryingGazel3302");
		}
		if (PlayerPrefs.HasKey("maxSpeedGazel3302")) {
			maxSpeedGazel3302 = PlayerPrefs.GetFloat("maxSpeedGazel3302");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedGazel3302")) {
			maxBackSpeedGazel3302 = PlayerPrefs.GetFloat("maxBackSpeedGazel3302");
		}
		if (PlayerPrefs.HasKey("accelerationGazel3302")) {
			accelerationGazel3302 = PlayerPrefs.GetFloat("accelerationGazel3302");
		}
		if (PlayerPrefs.HasKey("deaccelerationGazel3302")) {
			accelerationGazel3302 = PlayerPrefs.GetFloat("deaccelerationGazel3302");
		}
		if (PlayerPrefs.HasKey("brakeForceGazel3302")) {
			brakeForceGazel3302 = PlayerPrefs.GetFloat("brakeForceGazel3302");
		}

		//Gaz53
		if (PlayerPrefs.HasKey("activeCar5")) {
			activeCar5 = PlayerPrefs.GetString("activeCar5");
		}
		if (PlayerPrefs.HasKey("kilometersGaz53")) {
			kilometersGaz53 = PlayerPrefs.GetFloat("kilometersGaz53");
		}
		if (PlayerPrefs.HasKey("fuelGaz53")) {
			fuelGaz53 = PlayerPrefs.GetFloat("fuelGaz53");
		}
		if (PlayerPrefs.HasKey("damageGaz53")) {
			damageGaz53 = PlayerPrefs.GetFloat("damageGaz53");
		}
		if (PlayerPrefs.HasKey("carryingGaz53")) {
			carryingGaz53 = PlayerPrefs.GetFloat("carryingGaz53");
		}
		if (PlayerPrefs.HasKey("maxSpeedGaz53")) {
			maxSpeedGaz53 = PlayerPrefs.GetFloat("maxSpeedGaz53");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedGaz53")) {
			maxBackSpeedGaz53 = PlayerPrefs.GetFloat("maxBackSpeedGaz53");
		}
		if (PlayerPrefs.HasKey("accelerationGaz53")) {
			accelerationGaz53 = PlayerPrefs.GetFloat("accelerationGaz53");
		}
		if (PlayerPrefs.HasKey("deaccelerationGaz53")) {
			accelerationGaz53 = PlayerPrefs.GetFloat("deaccelerationGaz53");
		}
		if (PlayerPrefs.HasKey("brakeForceGaz53")) {
			brakeForceGaz53 = PlayerPrefs.GetFloat("brakeForceGaz53");
		}

		//Zil130
		if (PlayerPrefs.HasKey("activeCar6")) {
			activeCar6 = PlayerPrefs.GetString("activeCar6");
		}
		if (PlayerPrefs.HasKey("kilometersZil130")) {
			kilometersZil130 = PlayerPrefs.GetFloat("kilometersZil130");
		}
		if (PlayerPrefs.HasKey("fuelZil130")) {
			fuelZil130 = PlayerPrefs.GetFloat("fuelZil130");
		}
		if (PlayerPrefs.HasKey("damageZil130")) {
			damageZil130 = PlayerPrefs.GetFloat("damageZil130");
		}
		if (PlayerPrefs.HasKey("carryingZil130")) {
			carryingZil130 = PlayerPrefs.GetFloat("carryingZil130");
		}
		if (PlayerPrefs.HasKey("maxSpeedZil130")) {
			maxSpeedZil130 = PlayerPrefs.GetFloat("maxSpeedZil130");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedZil130")) {
			maxBackSpeedZil130 = PlayerPrefs.GetFloat("maxBackSpeedZil130");
		}
		if (PlayerPrefs.HasKey("accelerationZil130")) {
			accelerationZil130 = PlayerPrefs.GetFloat("accelerationZil130");
		}
		if (PlayerPrefs.HasKey("deaccelerationZil130")) {
			accelerationZil130 = PlayerPrefs.GetFloat("deaccelerationZil130");
		}
		if (PlayerPrefs.HasKey("brakeForceZil130")) {
			brakeForceZil130 = PlayerPrefs.GetFloat("brakeForceZil130");
		}

		//Zil130b1
		if (PlayerPrefs.HasKey("activeCar7")) {
			activeCar7 = PlayerPrefs.GetString("activeCar7");
		}
		if (PlayerPrefs.HasKey("kilometersZil130b1")) {
			kilometersZil130b1 = PlayerPrefs.GetFloat("kilometersZil130b1");
		}
		if (PlayerPrefs.HasKey("fuelZil130b1")) {
			fuelZil130b1 = PlayerPrefs.GetFloat("fuelZil130b1");
		}
		if (PlayerPrefs.HasKey("damageZil130b1")) {
			damageZil130b1 = PlayerPrefs.GetFloat("damageZil130b1");
		}
		if (PlayerPrefs.HasKey("carryingZil130b1")) {
			carryingZil130b1 = PlayerPrefs.GetFloat("carryingZil130b1");
		}
		if (PlayerPrefs.HasKey("maxSpeedZil130b1")) {
			maxSpeedZil130b1 = PlayerPrefs.GetFloat("maxSpeedZil130b1");
		}
		if (PlayerPrefs.HasKey("maxBackSpeedZil130b1")) {
			maxBackSpeedZil130b1 = PlayerPrefs.GetFloat("maxBackSpeedZil130b1");
		}
		if (PlayerPrefs.HasKey("accelerationZil130b1")) {
			accelerationZil130b1 = PlayerPrefs.GetFloat("accelerationZil130b1");
		}
		if (PlayerPrefs.HasKey("deaccelerationZil130b1")) {
			accelerationZil130b1 = PlayerPrefs.GetFloat("deaccelerationZil130b1");
		}
		if (PlayerPrefs.HasKey("brakeForceZil130b1")) {
			brakeForceZil130b1 = PlayerPrefs.GetFloat("brakeForceZil130b1");
		}

		//pricepi
		if (PlayerPrefs.HasKey("activeCar8")) {
			activeCar8 = PlayerPrefs.GetString("activeCar8");
		}
		if (PlayerPrefs.HasKey("activeCar9")) {
			activeCar9 = PlayerPrefs.GetString("activeCar9");
		}
		if (PlayerPrefs.HasKey("activeCar10")) {
			activeCar10 = PlayerPrefs.GetString("activeCar10");
		}
		if (PlayerPrefs.HasKey("activeCar11")) {
			activeCar11 = PlayerPrefs.GetString("activeCar11");
		}
		if (PlayerPrefs.HasKey("activeCar12")) {
			activeCar12 = PlayerPrefs.GetString("activeCar12");
		}
		if (PlayerPrefs.HasKey("activeCar13")) {
			activeCar13 = PlayerPrefs.GetString("activeCar13");
		}
	}

	//смена языка change language
	public static int Language {
		get{
			return language;
		}
		set {
			language = value;
			PlayerPrefs.SetInt ("language", language);
		}
	}
	//KAS Seria
	//moped AMOF15
	public static string ActiveCarAMOF15
	{
		get
		{
			return activeCarAMOF15;
		}
		set
		{
			activeCarAMOF15 = value;
			PlayerPrefs.SetString("activeCarAMOF15", activeCarAMOF15);
		}
	}
	public static int PriceCarAMOF15
	{
		get
		{
			return priceCarAMOF15;
		}
		set
		{
			priceCarAMOF15 = value;
			PlayerPrefs.SetInt("priceCarAMOF15", priceCarAMOF15);
		}
	}
	public static int XP_KAS
	{
		get
		{
			return xp_kas;
		}
		set
		{
			xp_kas = value;
			PlayerPrefs.SetInt("xp_kas", xp_kas);
		}
	}
	public static float KilometersAMOF15
	{
		get
		{
			return kilometersAMOF15;
		}
		set
		{
			kilometersAMOF15 = (float)value;
			PlayerPrefs.SetFloat("kilometersAMOF15", kilometersAMOF15);
		}
	}
	public static float FuelAMOF15
	{
		get
		{
			return fuelAMOF15;
		}
		set
		{
			fuelAMOF15 = (float)value;
			PlayerPrefs.SetFloat("fuelAMOF15", fuelAMOF15);
		}
	}
	public static float DamageAMOF15
	{
		get
		{
			return damageAMOF15;
		}
		set
		{
			damageAMOF15 = (float)value;
			PlayerPrefs.SetFloat("damageAMOF15", damageAMOF15);
		}
	}
	public static float CarryingAMOF15
	{
		get
		{
			return carryingAMOF15;
		}
		set
		{
			carryingAMOF15 = (float)value;
			PlayerPrefs.SetFloat("carryingAMOF15", carryingAMOF15);
		}
	}
	public static float MaxSpeedAMOF15
	{
		get
		{
			return maxSpeedAMOF15;
		}
		set
		{
			maxSpeedAMOF15 = (float)value;
			PlayerPrefs.SetFloat("maxSpeedAMOF15", maxSpeedAMOF15);
		}
	}
	public static float MaxBackSpeedAMOF15
	{
		get
		{
			return maxBackSpeedAMOF15;
		}
		set
		{
			maxBackSpeedAMOF15 = (float)value;
			PlayerPrefs.SetFloat("maxBackSpeedAMOF15", maxBackSpeedAMOF15);
		}
	}
	public static float AccelerationAMOF15
	{
		get
		{
			return accelerationAMOF15;
		}
		set
		{
			accelerationAMOF15 = (float)value;
			PlayerPrefs.SetFloat("accelerationAMOF15", accelerationAMOF15);
		}
	}
	public static float DeaccelerationAMOF15
	{
		get
		{
			return deaccelerationAMOF15;
		}
		set
		{
			deaccelerationAMOF15 = (float)value;
			PlayerPrefs.SetFloat("deaccelerationAMOF15", deaccelerationAMOF15);
		}
	}
	public static float BrakeForceAMOF15
	{
		get
		{
			return brakeForceAMOF15;
		}
		set
		{
			brakeForceAMOF15 = (float)value;
			PlayerPrefs.SetFloat("brakeForceAMOF15", brakeForceAMOF15);
		}
	}
	public static float MotorResMaxAMOF15
	{
		get
		{
			return motorResMaxAMOF15;
		}
		set
		{
			motorResMaxAMOF15 = (float)value;
			PlayerPrefs.SetFloat("motorResMaxAMOF15", motorResMaxAMOF15);
		}
	}
	public static float MotorResCurrAMOF15
	{
		get
		{
			return motorResCurrAMOF15;
		}
		set
		{
			motorResCurrAMOF15 = (float)value;
			PlayerPrefs.SetFloat("motorResCurrAMOF15", motorResCurrAMOF15);
		}
	}
	public static float KolodkiResMaxAMOF15
	{
		get
		{
			return kolodkiResMaxAMOF15;
		}
		set
		{
			kolodkiResMaxAMOF15 = (float)value;
			PlayerPrefs.SetFloat("kolodkiResMaxAMOF15", kolodkiResMaxAMOF15);
		}
	}
	public static float KolodkiResCurrAMOF15
	{
		get
		{
			return kolodkiResCurrAMOF15;
		}
		set
		{
			kolodkiResCurrAMOF15 = (float)value;
			PlayerPrefs.SetFloat("kolodkiResCurrAMOF15", kolodkiResCurrAMOF15);
		}
	}
	public static float MaxaccelerationAMOF15
	{
		get
		{
			return maxaccelerationAMOF15;
		}
		set
		{
			maxaccelerationAMOF15 = (float)value;
			PlayerPrefs.SetFloat("maxaccelerationAMOF15", maxaccelerationAMOF15);
		}
	}
	public static float MaxbrakeForceAMOF15
	{
		get
		{
			return maxbrakeForceAMOF15;
		}
		set
		{
			maxbrakeForceAMOF15 = (float)value;
			PlayerPrefs.SetFloat("maxbrakeForceAMOF15", maxbrakeForceAMOF15);
		}
	}
	public static float MaxdamageAMOF15
	{
		get
		{
			return maxdamageAMOF15;
		}
		set
		{
			maxdamageAMOF15 = (float)value;
			PlayerPrefs.SetFloat("maxdamageAMOF15", maxdamageAMOF15);
		}
	}

	//moped click
	public static string ActiveCarclick
	{
		get
		{
			return activeCarclick;
		}
		set
		{
			activeCarclick = value;
			PlayerPrefs.SetString("activeCarclick", activeCarclick);
		}
	}
	public static int PriceCarclick
	{
		get
		{
			return priceCarclick;
		}
		set
		{
			priceCarclick = value;
			PlayerPrefs.SetInt("priceCarclick", priceCarclick);
		}
	}
	public static float Kilometersclick
	{
		get
		{
			return kilometersclick;
		}
		set
		{
			kilometersclick = (float)value;
			PlayerPrefs.SetFloat("kilometersclick", kilometersclick);
		}
	}
	public static float Fuelclick
	{
		get
		{
			return fuelclick;
		}
		set
		{
			fuelclick = (float)value;
			PlayerPrefs.SetFloat("fuelclick", fuelclick);
		}
	}
	public static float Damageclick
	{
		get
		{
			return damageclick;
		}
		set
		{
			damageclick = (float)value;
			PlayerPrefs.SetFloat("damageclick", damageclick);
		}
	}
	public static float Carryingclick
	{
		get
		{
			return carryingclick;
		}
		set
		{
			carryingclick = (float)value;
			PlayerPrefs.SetFloat("carryingclick", carryingclick);
		}
	}
	public static float MaxSpeedclick
	{
		get
		{
			return maxSpeedclick;
		}
		set
		{
			maxSpeedclick = (float)value;
			PlayerPrefs.SetFloat("maxSpeedclick", maxSpeedclick);
		}
	}
	public static float MaxBackSpeedclick
	{
		get
		{
			return maxBackSpeedclick;
		}
		set
		{
			maxBackSpeedclick = (float)value;
			PlayerPrefs.SetFloat("maxBackSpeedclick", maxBackSpeedclick);
		}
	}
	public static float Accelerationclick
	{
		get
		{
			return accelerationclick;
		}
		set
		{
			accelerationclick = (float)value;
			PlayerPrefs.SetFloat("accelerationclick", accelerationclick);
		}
	}
	public static float Deaccelerationclick
	{
		get
		{
			return deaccelerationclick;
		}
		set
		{
			deaccelerationclick = (float)value;
			PlayerPrefs.SetFloat("deaccelerationclick", deaccelerationclick);
		}
	}
	public static float BrakeForceclick
	{
		get
		{
			return brakeForceclick;
		}
		set
		{
			brakeForceclick = (float)value;
			PlayerPrefs.SetFloat("brakeForceclick", brakeForceclick);
		}
	}
	public static float MotorResMaxclick
	{
		get
		{
			return motorResMaxclick;
		}
		set
		{
			motorResMaxclick = (float)value;
			PlayerPrefs.SetFloat("motorResMaxclick", motorResMaxclick);
		}
	}
	public static float MotorResCurrclick
	{
		get
		{
			return motorResCurrclick;
		}
		set
		{
			motorResCurrclick = (float)value;
			PlayerPrefs.SetFloat("motorResCurrclick", motorResCurrclick);
		}
	}
	public static float KolodkiResMaxclick
	{
		get
		{
			return kolodkiResMaxclick;
		}
		set
		{
			kolodkiResMaxclick = (float)value;
			PlayerPrefs.SetFloat("kolodkiResMaxclick", kolodkiResMaxclick);
		}
	}
	public static float KolodkiResCurrclick
	{
		get
		{
			return kolodkiResCurrclick;
		}
		set
		{
			kolodkiResCurrclick = (float)value;
			PlayerPrefs.SetFloat("kolodkiResCurrclick", kolodkiResCurrclick);
		}
	}
	public static float Maxaccelerationclick
	{
		get
		{
			return maxaccelerationclick;
		}
		set
		{
			maxaccelerationclick = (float)value;
			PlayerPrefs.SetFloat("maxaccelerationclick", maxaccelerationclick);
		}
	}
	public static float MaxbrakeForceclick
	{
		get
		{
			return maxbrakeForceclick;
		}
		set
		{
			maxbrakeForceclick = (float)value;
			PlayerPrefs.SetFloat("maxbrakeForceclick", maxbrakeForceclick);
		}
	}
	public static float Maxdamageclick
	{
		get
		{
			return maxdamageclick;
		}
		set
		{
			maxdamageclick = (float)value;
			PlayerPrefs.SetFloat("maxdamageclick", maxdamageclick);
		}
	}

	//avtobus climber452
	public static string ActiveCarclimber452 {
		get {
			return activeCarclimber452;
		}
		set {
			activeCarclimber452 = value;
			PlayerPrefs.SetString ("activeCarclimber452", activeCarclimber452);
		}
	}
	public static int PriceCarclimber452 {
		get {
			return priceCarclimber452;
		}
		set {
			priceCarclimber452 = value;
			PlayerPrefs.SetInt ("priceCarclimber452", priceCarclimber452);
		}
	}
	public static float Kilometersclimber452 {
		get {
			return kilometersclimber452;
		}
		set {
			kilometersclimber452 = (float)value;
			PlayerPrefs.SetFloat ("kilometersclimber452", kilometersclimber452);
		}
	}
	public static float Fuelclimber452 {
		get {
			return fuelclimber452;
		}
		set {
			fuelclimber452 = (float)value;
			PlayerPrefs.SetFloat ("fuelclimber452", fuelclimber452);
		}
	}
	public static float Damageclimber452 {
		get {
			return damageclimber452;
		}
		set {
			damageclimber452 = (float)value;
			PlayerPrefs.SetFloat ("damageclimber452", damageclimber452);
		}
	}
	public static float Carryingclimber452 {
		get {
			return carryingclimber452;
		}
		set {
			carryingclimber452 = (float)value;
			PlayerPrefs.SetFloat ("carryingclimber452", carryingclimber452);
		}
	}
	public static float MaxSpeedclimber452 {
		get {
			return maxSpeedclimber452;
		}
		set {
			maxSpeedclimber452 = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedclimber452", maxSpeedclimber452);
		}
	}
	public static float MaxBackSpeedclimber452 {
		get {
			return maxBackSpeedclimber452;
		}
		set {
			maxBackSpeedclimber452 = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedclimber452", maxBackSpeedclimber452);
		}
	}
	public static float Accelerationclimber452 {
		get {
			return accelerationclimber452;
		}
		set {
			accelerationclimber452 = (float)value;
			PlayerPrefs.SetFloat ("accelerationclimber452", accelerationclimber452);
		}
	}
	public static float Deaccelerationclimber452 {
		get {
			return deaccelerationclimber452;
		}
		set {
			deaccelerationclimber452 = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationclimber452", deaccelerationclimber452);
		}
	}
	public static float BrakeForceclimber452 {
		get {
			return brakeForceclimber452;
		}
		set {
			brakeForceclimber452 = (float)value;
			PlayerPrefs.SetFloat ("brakeForceclimber452", brakeForceclimber452);
		}
	}
	public static float MotorResMaxclimber452 {
		get {
			return motorResMaxclimber452;
		}
		set {
			motorResMaxclimber452 = (float)value;
			PlayerPrefs.SetFloat ("motorResMaxclimber452", motorResMaxclimber452);
		}
	}
	public static float MotorResCurrclimber452 {
		get {
			return motorResCurrclimber452;
		}
		set {
			motorResCurrclimber452 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurrclimber452", motorResCurrclimber452);
		}
	}
	public static float KolodkiResMaxclimber452 {
		get {
			return kolodkiResMaxclimber452;
		}
		set {
			kolodkiResMaxclimber452 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMaxclimber452", kolodkiResMaxclimber452);
		}
	}
	public static float KolodkiResCurrclimber452 {
		get {
			return kolodkiResCurrclimber452;
		}
		set {
			kolodkiResCurrclimber452 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurrclimber452", kolodkiResCurrclimber452);
		}
	}
	public static float Maxaccelerationclimber452 {
		get {
			return maxaccelerationclimber452;
		}
		set {
			maxaccelerationclimber452 = (float)value;
			PlayerPrefs.SetFloat ("maxaccelerationclimber452", maxaccelerationclimber452);
		}
	}
	public static float MaxbrakeForceclimber452 {
		get {
			return maxbrakeForceclimber452;
		}
		set {
			maxbrakeForceclimber452 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForceclimber452", maxbrakeForceclimber452);
		}
	}
	public static float Maxdamageclimber452 {
		get {
			return maxdamageclimber452;
		}
		set {
			maxdamageclimber452 = (float)value;
			PlayerPrefs.SetFloat ("maxdamageclimber452", maxdamageclimber452);
		}
	}

	//avtobus Harker322
	public static string ActiveCarHarker322 {
		get {
			return activeCarHarker322;
		}
		set {
			activeCarHarker322 = value;
			PlayerPrefs.SetString ("activeCarHarker322", activeCarHarker322);
		}
	}
	public static int PriceCarHarker322 {
		get {
			return priceCarHarker322;
		}
		set {
			priceCarHarker322 = value;
			PlayerPrefs.SetInt ("priceCarHarker322", priceCarHarker322);
		}
	}
	public static float KilometersHarker322 {
		get {
			return kilometersHarker322;
		}
		set {
			kilometersHarker322 = (float)value;
			PlayerPrefs.SetFloat ("kilometersHarker322", kilometersHarker322);
		}
	}
	public static float FuelHarker322 {
		get {
			return fuelHarker322;
		}
		set {
			fuelHarker322 = (float)value;
			PlayerPrefs.SetFloat ("fuelHarker322", fuelHarker322);
		}
	}
	public static float DamageHarker322 {
		get {
			return damageHarker322;
		}
		set {
			damageHarker322 = (float)value;
			PlayerPrefs.SetFloat ("damageHarker322", damageHarker322);
		}
	}
	public static float CarryingHarker322 {
		get {
			return carryingHarker322;
		}
		set {
			carryingHarker322 = (float)value;
			PlayerPrefs.SetFloat ("carryingHarker322", carryingHarker322);
		}
	}
	public static float MaxSpeedHarker322 {
		get {
			return maxSpeedHarker322;
		}
		set {
			maxSpeedHarker322 = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedHarker322", maxSpeedHarker322);
		}
	}
	public static float MaxBackSpeedHarker322 {
		get {
			return maxBackSpeedHarker322;
		}
		set {
			maxBackSpeedHarker322 = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedHarker322", maxBackSpeedHarker322);
		}
	}
	public static float AccelerationHarker322 {
		get {
			return accelerationHarker322;
		}
		set {
			accelerationHarker322 = (float)value;
			PlayerPrefs.SetFloat ("accelerationHarker322", accelerationHarker322);
		}
	}
	public static float DeaccelerationHarker322 {
		get {
			return deaccelerationHarker322;
		}
		set {
			deaccelerationHarker322 = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationHarker322", deaccelerationHarker322);
		}
	}
	public static float BrakeForceHarker322 {
		get {
			return brakeForceHarker322;
		}
		set {
			brakeForceHarker322 = (float)value;
			PlayerPrefs.SetFloat ("brakeForceHarker322", brakeForceHarker322);
		}
	}
	public static float MotorResMaxHarker322 {
		get {
			return motorResMaxHarker322;
		}
		set {
			motorResMaxHarker322 = (float)value;
			PlayerPrefs.SetFloat ("motorResMaxHarker322", motorResMaxHarker322);
		}
	}
	public static float MotorResCurrHarker322 {
		get {
			return motorResCurrHarker322;
		}
		set {
			motorResCurrHarker322 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurrHarker322", motorResCurrHarker322);
		}
	}
	public static float KolodkiResMaxHarker322 {
		get {
			return kolodkiResMaxHarker322;
		}
		set {
			kolodkiResMaxHarker322 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMaxHarker322", kolodkiResMaxHarker322);
		}
	}
	public static float KolodkiResCurrHarker322 {
		get {
			return kolodkiResCurrHarker322;
		}
		set {
			kolodkiResCurrHarker322 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurrHarker322", kolodkiResCurrHarker322);
		}
	}
	public static float MaxaccelerationHarker322 {
		get {
			return maxaccelerationHarker322;
		}
		set {
			maxaccelerationHarker322 = (float)value;
			PlayerPrefs.SetFloat ("maxaccelerationHarker322", maxaccelerationHarker322);
		}
	}
	public static float MaxbrakeForceHarker322 {
		get {
			return maxbrakeForceHarker322;
		}
		set {
			maxbrakeForceHarker322 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForceHarker322", maxbrakeForceHarker322);
		}
	}
	public static float MaxdamageHarker322 {
		get {
			return maxdamageHarker322;
		}
		set {
			maxdamageHarker322 = (float)value;
			PlayerPrefs.SetFloat ("maxdamageHarker322", maxdamageHarker322);
		}
	}

	//avtobus zac3201
	public static string ActiveCarzac3201 {
		get {
			return activeCarzac3201;
		}
		set {
			activeCarzac3201 = value;
			PlayerPrefs.SetString ("activeCarzac3201", activeCarzac3201);
		}
	}
	public static int PriceCarzac3201 {
		get {
			return priceCarzac3201;
		}
		set {
			priceCarzac3201 = value;
			PlayerPrefs.SetInt ("priceCarzac3201", priceCarzac3201);
		}
	}
	public static float Kilometerszac3201 {
		get {
			return kilometerszac3201;
		}
		set {
			kilometerszac3201 = (float)value;
			PlayerPrefs.SetFloat ("kilometerszac3201", kilometerszac3201);
		}
	}
	public static float Fuelzac3201 {
		get {
			return fuelzac3201;
		}
		set {
			fuelzac3201 = (float)value;
			PlayerPrefs.SetFloat ("fuelzac3201", fuelzac3201);
		}
	}
	public static float Damagezac3201 {
		get {
			return damagezac3201;
		}
		set {
			damagezac3201 = (float)value;
			PlayerPrefs.SetFloat ("damagezac3201", damagezac3201);
		}
	}
	public static float Carryingzac3201 {
		get {
			return carryingzac3201;
		}
		set {
			carryingzac3201 = (float)value;
			PlayerPrefs.SetFloat ("carryingzac3201", carryingzac3201);
		}
	}
	public static float MaxSpeedzac3201 {
		get {
			return maxSpeedzac3201;
		}
		set {
			maxSpeedzac3201 = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedzac3201", maxSpeedzac3201);
		}
	}
	public static float MaxBackSpeedzac3201 {
		get {
			return maxBackSpeedzac3201;
		}
		set {
			maxBackSpeedzac3201 = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedzac3201", maxBackSpeedzac3201);
		}
	}
	public static float Accelerationzac3201 {
		get {
			return accelerationzac3201;
		}
		set {
			accelerationzac3201 = (float)value;
			PlayerPrefs.SetFloat ("accelerationzac3201", accelerationzac3201);
		}
	}
	public static float Deaccelerationzac3201 {
		get {
			return deaccelerationzac3201;
		}
		set {
			deaccelerationzac3201 = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationzac3201", deaccelerationzac3201);
		}
	}
	public static float BrakeForcezac3201 {
		get {
			return brakeForcezac3201;
		}
		set {
			brakeForcezac3201 = (float)value;
			PlayerPrefs.SetFloat ("brakeForcezac3201", brakeForcezac3201);
		}
	}
	public static float MotorResMaxzac3201 {
		get {
			return motorResMaxzac3201;
		}
		set {
			motorResMaxzac3201 = (float)value;
			PlayerPrefs.SetFloat ("motorResMaxzac3201", motorResMaxzac3201);
		}
	}
	public static float MotorResCurrzac3201 {
		get {
			return motorResCurrzac3201;
		}
		set {
			motorResCurrzac3201 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurrzac3201", motorResCurrzac3201);
		}
	}
	public static float KolodkiResMaxzac3201 {
		get {
			return kolodkiResMaxzac3201;
		}
		set {
			kolodkiResMaxzac3201 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMaxzac3201", kolodkiResMaxzac3201);
		}
	}
	public static float KolodkiResCurrzac3201 {
		get {
			return kolodkiResCurrzac3201;
		}
		set {
			kolodkiResCurrzac3201 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurrzac3201", kolodkiResCurrzac3201);
		}
	}
	public static float Maxaccelerationzac3201 {
		get {
			return maxaccelerationzac3201;
		}
		set {
			maxaccelerationzac3201 = (float)value;
			PlayerPrefs.SetFloat ("maxaccelerationzac3201", maxaccelerationzac3201);
		}
	}
	public static float MaxbrakeForcezac3201 {
		get {
			return maxbrakeForcezac3201;
		}
		set {
			maxbrakeForcezac3201 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForcezac3201", maxbrakeForcezac3201);
		}
	}
	public static float Maxdamagezac3201 {
		get {
			return maxdamagezac3201;
		}
		set {
			maxdamagezac3201 = (float)value;
			PlayerPrefs.SetFloat ("maxdamagezac3201", maxdamagezac3201);
		}
	}

	//avtobus Kzac685
	public static string ActiveCarKzac685 {
		get {
			return activeCarKzac685;
		}
		set {
			activeCarKzac685 = value;
			PlayerPrefs.SetString ("activeCarKzac685", activeCarKzac685);
		}
	}
	public static int PriceCarKzac685 {
		get {
			return priceCarKzac685;
		}
		set {
			priceCarKzac685 = value;
			PlayerPrefs.SetInt ("priceCarKzac685", priceCarKzac685);
		}
	}
	public static float KilometersKzac685 {
		get {
			return kilometersKzac685;
		}
		set {
			kilometersKzac685 = (float)value;
			PlayerPrefs.SetFloat ("kilometersKzac685", kilometersKzac685);
		}
	}
	public static float FuelKzac685 {
		get {
			return fuelKzac685;
		}
		set {
			fuelKzac685 = (float)value;
			PlayerPrefs.SetFloat ("fuelKzac685", fuelKzac685);
		}
	}
	public static float DamageKzac685 {
		get {
			return damageKzac685;
		}
		set {
			damageKzac685 = (float)value;
			PlayerPrefs.SetFloat ("damageKzac685", damageKzac685);
		}
	}
	public static float CarryingKzac685 {
		get {
			return carryingKzac685;
		}
		set {
			carryingKzac685 = (float)value;
			PlayerPrefs.SetFloat ("carryingKzac685", carryingKzac685);
		}
	}
	public static float MaxSpeedKzac685 {
		get {
			return maxSpeedKzac685;
		}
		set {
			maxSpeedKzac685 = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedKzac685", maxSpeedKzac685);
		}
	}
	public static float MaxBackSpeedKzac685 {
		get {
			return maxBackSpeedKzac685;
		}
		set {
			maxBackSpeedKzac685 = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedKzac685", maxBackSpeedKzac685);
		}
	}
	public static float AccelerationKzac685 {
		get {
			return accelerationKzac685;
		}
		set {
			accelerationKzac685 = (float)value;
			PlayerPrefs.SetFloat ("accelerationKzac685", accelerationKzac685);
		}
	}
	public static float DeaccelerationKzac685 {
		get {
			return deaccelerationKzac685;
		}
		set {
			deaccelerationKzac685 = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationKzac685", deaccelerationKzac685);
		}
	}
	public static float BrakeForceKzac685 {
		get {
			return brakeForceKzac685;
		}
		set {
			brakeForceKzac685 = (float)value;
			PlayerPrefs.SetFloat ("brakeForceKzac685", brakeForceKzac685);
		}
	}
	public static float MotorResMaxKzac685 {
		get {
			return motorResMaxKzac685;
		}
		set {
			motorResMaxKzac685 = (float)value;
			PlayerPrefs.SetFloat ("motorResMaxKzac685", motorResMaxKzac685);
		}
	}
	public static float MotorResCurrKzac685 {
		get {
			return motorResCurrKzac685;
		}
		set {
			motorResCurrKzac685 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurrKzac685", motorResCurrKzac685);
		}
	}
	public static float KolodkiResMaxKzac685 {
		get {
			return kolodkiResMaxKzac685;
		}
		set {
			kolodkiResMaxKzac685 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMaxKzac685", kolodkiResMaxKzac685);
		}
	}
	public static float KolodkiResCurrKzac685 {
		get {
			return kolodkiResCurrKzac685;
		}
		set {
			kolodkiResCurrKzac685 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurrKzac685", kolodkiResCurrKzac685);
		}
	}
	public static float MaxaccelerationKzac685 {
		get {
			return maxaccelerationKzac685;
		}
		set {
			maxaccelerationKzac685 = (float)value;
			PlayerPrefs.SetFloat ("maxaccelerationKzac685", maxaccelerationKzac685);
		}
	}
	public static float MaxbrakeForceKzac685 {
		get {
			return maxbrakeForceKzac685;
		}
		set {
			maxbrakeForceKzac685 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForceKzac685", maxbrakeForceKzac685);
		}
	}
	public static float MaxdamageKzac685 {
		get {
			return maxdamageKzac685;
		}
		set {
			maxdamageKzac685 = (float)value;
			PlayerPrefs.SetFloat ("maxdamageKzac685", maxdamageKzac685);
		}
	}

	//avtobus zac3205
	public static string ActiveCarzac3205 {
		get {
			return activeCarzac3205;
		}
		set {
			activeCarzac3205 = value;
			PlayerPrefs.SetString ("activeCarzac3205", activeCarzac3205);
		}
	}
	public static int PriceCarzac3205 {
		get {
			return priceCarzac3205;
		}
		set {
			priceCarzac3205 = value;
			PlayerPrefs.SetInt ("priceCarzac3205", priceCarzac3205);
		}
	}
	public static float Kilometerszac3205 {
		get {
			return kilometerszac3205;
		}
		set {
			kilometerszac3205 = (float)value;
			PlayerPrefs.SetFloat ("kilometerszac3205", kilometerszac3205);
		}
	}
	public static float Fuelzac3205 {
		get {
			return fuelzac3205;
		}
		set {
			fuelzac3205 = (float)value;
			PlayerPrefs.SetFloat ("fuelzac3205", fuelzac3205);
		}
	}
	public static float Damagezac3205 {
		get {
			return damagezac3205;
		}
		set {
			damagezac3205 = (float)value;
			PlayerPrefs.SetFloat ("damagezac3205", damagezac3205);
		}
	}
	public static float Carryingzac3205 {
		get {
			return carryingzac3205;
		}
		set {
			carryingzac3205 = (float)value;
			PlayerPrefs.SetFloat ("carryingzac3205", carryingzac3205);
		}
	}
	public static float MaxSpeedzac3205 {
		get {
			return maxSpeedzac3205;
		}
		set {
			maxSpeedzac3205 = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedzac3205", maxSpeedzac3205);
		}
	}
	public static float MaxBackSpeedzac3205 {
		get {
			return maxBackSpeedzac3205;
		}
		set {
			maxBackSpeedzac3205 = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedzac3205", maxBackSpeedzac3205);
		}
	}
	public static float Accelerationzac3205 {
		get {
			return accelerationzac3205;
		}
		set {
			accelerationzac3205 = (float)value;
			PlayerPrefs.SetFloat ("accelerationzac3205", accelerationzac3205);
		}
	}
	public static float Deaccelerationzac3205 {
		get {
			return deaccelerationzac3205;
		}
		set {
			deaccelerationzac3205 = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationzac3205", deaccelerationzac3205);
		}
	}
	public static float BrakeForcezac3205 {
		get {
			return brakeForcezac3205;
		}
		set {
			brakeForcezac3205 = (float)value;
			PlayerPrefs.SetFloat ("brakeForcezac3205", brakeForcezac3205);
		}
	}
	public static float MotorResMaxzac3205 {
		get {
			return motorResMaxzac3205;
		}
		set {
			motorResMaxzac3205 = (float)value;
			PlayerPrefs.SetFloat ("motorResMaxzac3205", motorResMaxzac3205);
		}
	}
	public static float MotorResCurrzac3205 {
		get {
			return motorResCurrzac3205;
		}
		set {
			motorResCurrzac3205 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurrzac3205", motorResCurrzac3205);
		}
	}
	public static float KolodkiResMaxzac3205 {
		get {
			return kolodkiResMaxzac3205;
		}
		set {
			kolodkiResMaxzac3205 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMaxzac3205", kolodkiResMaxzac3205);
		}
	}
	public static float KolodkiResCurrzac3205 {
		get {
			return kolodkiResCurrzac3205;
		}
		set {
			kolodkiResCurrzac3205 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurrzac3205", kolodkiResCurrzac3205);
		}
	}
	public static float Maxaccelerationzac3205 {
		get {
			return maxaccelerationzac3205;
		}
		set {
			maxaccelerationzac3205 = (float)value;
			PlayerPrefs.SetFloat ("maxaccelerationzac3205", maxaccelerationzac3205);
		}
	}
	public static float MaxbrakeForcezac3205 {
		get {
			return maxbrakeForcezac3205;
		}
		set {
			maxbrakeForcezac3205 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForcezac3205", maxbrakeForcezac3205);
		}
	}
	public static float Maxdamagezac3205 {
		get {
			return maxdamagezac3205;
		}
		set {
			maxdamagezac3205 = (float)value;
			PlayerPrefs.SetFloat ("maxdamagezac3205", maxdamagezac3205);
		}
	}

	//avtobus liaz
	public static string ActiveCarliaz {
		get {
			return activeCarliaz;
		}
		set {
			activeCarliaz = value;
			PlayerPrefs.SetString ("activeCarliaz", activeCarliaz);
		}
	}
	public static int PriceCarliaz {
		get {
			return priceCarliaz;
		}
		set {
			priceCarliaz = value;
			PlayerPrefs.SetInt ("priceCarliaz", priceCarliaz);
		}
	}
	public static float Kilometersliaz {
		get {
			return kilometersliaz;
		}
		set {
			kilometersliaz = (float)value;
			PlayerPrefs.SetFloat ("kilometersliaz", kilometersliaz);
		}
	}
	public static float Fuelliaz {
		get {
			return fuelliaz;
		}
		set {
			fuelliaz = (float)value;
			PlayerPrefs.SetFloat ("fuelliaz", fuelliaz);
		}
	}
	public static float Damageliaz {
		get {
			return damageliaz;
		}
		set {
			damageliaz = (float)value;
			PlayerPrefs.SetFloat ("damageliaz", damageliaz);
		}
	}
	public static float Carryingliaz {
		get {
			return carryingliaz;
		}
		set {
			carryingliaz = (float)value;
			PlayerPrefs.SetFloat ("carryingliaz", carryingliaz);
		}
	}
	public static float MaxSpeedliaz {
		get {
			return maxSpeedliaz;
		}
		set {
			maxSpeedliaz = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedliaz", maxSpeedliaz);
		}
	}
	public static float MaxBackSpeedliaz {
		get {
			return maxBackSpeedliaz;
		}
		set {
			maxBackSpeedliaz = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedliaz", maxBackSpeedliaz);
		}
	}
	public static float Accelerationliaz {
		get {
			return accelerationliaz;
		}
		set {
			accelerationliaz = (float)value;
			PlayerPrefs.SetFloat ("accelerationliaz", accelerationliaz);
		}
	}
	public static float Deaccelerationliaz {
		get {
			return deaccelerationliaz;
		}
		set {
			deaccelerationliaz = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationliaz", deaccelerationliaz);
		}
	}
	public static float BrakeForceliaz {
		get {
			return brakeForceliaz;
		}
		set {
			brakeForceliaz = (float)value;
			PlayerPrefs.SetFloat ("brakeForceliaz", brakeForceliaz);
		}
	}
	public static float MotorResMaxliaz {
		get {
			return motorResMaxliaz;
		}
		set {
			motorResMaxliaz = (float)value;
			PlayerPrefs.SetFloat ("motorResMaxliaz", motorResMaxliaz);
		}
	}
	public static float MotorResCurrliaz {
		get {
			return motorResCurrliaz;
		}
		set {
			motorResCurrliaz = (float)value;
			PlayerPrefs.SetFloat ("motorResCurrliaz", motorResCurrliaz);
		}
	}
	public static float KolodkiResMaxliaz {
		get {
			return kolodkiResMaxliaz;
		}
		set {
			kolodkiResMaxliaz = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMaxliaz", kolodkiResMaxliaz);
		}
	}
	public static float KolodkiResCurrliaz {
		get {
			return kolodkiResCurrliaz;
		}
		set {
			kolodkiResCurrliaz = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurrliaz", kolodkiResCurrliaz);
		}
	}
	public static float Maxaccelerationliaz {
		get {
			return maxaccelerationliaz;
		}
		set {
			maxaccelerationliaz = (float)value;
			PlayerPrefs.SetFloat ("maxaccelerationliaz", maxaccelerationliaz);
		}
	}
	public static float MaxbrakeForceliaz {
		get {
			return maxbrakeForceliaz;
		}
		set {
			maxbrakeForceliaz = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForceliaz", maxbrakeForceliaz);
		}
	}
	public static float Maxdamageliaz {
		get {
			return maxdamageliaz;
		}
		set {
			maxdamageliaz = (float)value;
			PlayerPrefs.SetFloat ("maxdamageliaz", maxdamageliaz);
		}
	}

	//avtobus ikarus
	public static string ActiveCarikarus {
		get {
			return activeCarikarus;
		}
		set {
			activeCarikarus = value;
			PlayerPrefs.SetString ("activeCarikarus", activeCarikarus);
		}
	}
	public static int PriceCarikarus {
		get {
			return priceCarikarus;
		}
		set {
			priceCarikarus = value;
			PlayerPrefs.SetInt ("priceCarikarus", priceCarikarus);
		}
	}
	public static float Kilometersikarus {
		get {
			return kilometersikarus;
		}
		set {
			kilometersikarus = (float)value;
			PlayerPrefs.SetFloat ("kilometersikarus", kilometersikarus);
		}
	}
	public static float Fuelikarus {
		get {
			return fuelikarus;
		}
		set {
			fuelikarus = (float)value;
			PlayerPrefs.SetFloat ("fuelikarus", fuelikarus);
		}
	}
	public static float Damageikarus {
		get {
			return damageikarus;
		}
		set {
			damageikarus = (float)value;
			PlayerPrefs.SetFloat ("damageikarus", damageikarus);
		}
	}
	public static float Carryingikarus {
		get {
			return carryingikarus;
		}
		set {
			carryingikarus = (float)value;
			PlayerPrefs.SetFloat ("carryingikarus", carryingikarus);
		}
	}
	public static float MaxSpeedikarus {
		get {
			return maxSpeedikarus;
		}
		set {
			maxSpeedikarus = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedikarus", maxSpeedikarus);
		}
	}
	public static float MaxBackSpeedikarus {
		get {
			return maxBackSpeedikarus;
		}
		set {
			maxBackSpeedikarus = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedikarus", maxBackSpeedikarus);
		}
	}
	public static float Accelerationikarus {
		get {
			return accelerationikarus;
		}
		set {
			accelerationikarus = (float)value;
			PlayerPrefs.SetFloat ("accelerationikarus", accelerationikarus);
		}
	}
	public static float Deaccelerationikarus {
		get {
			return deaccelerationikarus;
		}
		set {
			deaccelerationikarus = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationikarus", deaccelerationikarus);
		}
	}
	public static float BrakeForceikarus {
		get {
			return brakeForceikarus;
		}
		set {
			brakeForceikarus = (float)value;
			PlayerPrefs.SetFloat ("brakeForceikarus", brakeForceikarus);
		}
	}
	public static float MotorResMaxikarus {
		get {
			return motorResMaxikarus;
		}
		set {
			motorResMaxikarus = (float)value;
			PlayerPrefs.SetFloat ("motorResMaxikarus", motorResMaxikarus);
		}
	}
	public static float MotorResCurrikarus {
		get {
			return motorResCurrikarus;
		}
		set {
			motorResCurrikarus = (float)value;
			PlayerPrefs.SetFloat ("motorResCurrikarus", motorResCurrikarus);
		}
	}
	public static float KolodkiResMaxikarus {
		get {
			return kolodkiResMaxikarus;
		}
		set {
			kolodkiResMaxikarus = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMaxikarus", kolodkiResMaxikarus);
		}
	}
	public static float KolodkiResCurrikarus {
		get {
			return kolodkiResCurrikarus;
		}
		set {
			kolodkiResCurrikarus = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurrikarus", kolodkiResCurrikarus);
		}
	}
	public static float Maxaccelerationikarus {
		get {
			return maxaccelerationikarus;
		}
		set {
			maxaccelerationikarus = (float)value;
			PlayerPrefs.SetFloat ("maxaccelerationikarus", maxaccelerationikarus);
		}
	}
	public static float MaxbrakeForceikarus {
		get {
			return maxbrakeForceikarus;
		}
		set {
			maxbrakeForceikarus = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForceikarus", maxbrakeForceikarus);
		}
	}
	public static float Maxdamageikarus {
		get {
			return maxdamageikarus;
		}
		set {
			maxdamageikarus = (float)value;
			PlayerPrefs.SetFloat ("maxdamageikarus", maxdamageikarus);
		}
	}

	//Pr7
	public static string ActivePr7 {
		get {
			return activePr7;
		}
		set {
			activePr7 = value;
			PlayerPrefs.SetString ("activePr7", activePr7);
		}
	}
	public static int PricePr7 {
		get {
			return pricePr7;
		}
	}
	public static float CarryingPr7 {
		get {
			return carryingPr7;
		}
	}
	//Pr8
	public static string ActivePr8 {
		get {
			return activePr8;
		}
		set {
			activePr8 = value;
			PlayerPrefs.SetString ("activePr8", activePr8);
		}
	}
	public static int PricePr8 {
		get {
			return pricePr8;
		}
	}
	public static float CarryingPr8 {
		get {
			return carryingPr8;
		}
	}
	//Pr9
	public static string ActivePr9 {
		get {
			return activePr9;
		}
		set {
			activePr9 = value;
			PlayerPrefs.SetString ("activePr9", activePr9);
		}
	}
	public static int PricePr9 {
		get {
			return pricePr9;
		}
	}
	public static float CarryingPr9 {
		get {
			return carryingPr9;
		}
	}
	//Pr10
	public static string ActivePr10 {
		get {
			return activePr10;
		}
		set {
			activePr10 = value;
			PlayerPrefs.SetString ("activePr10", activePr10);
		}
	}
	public static int PricePr10 {
		get {
			return pricePr10;
		}
	}
	public static float CarryingPr10 {
		get {
			return carryingPr10;
		}
	}
	//Pr11
	public static string ActivePr11 {
		get {
			return activePr11;
		}
		set {
			activePr11 = value;
			PlayerPrefs.SetString ("activePr11", activePr11);
		}
	}
	public static int PricePr11 {
		get {
			return pricePr11;
		}
	}
	public static float CarryingPr11 {
		get {
			return carryingPr11;
		}
	}
	//Pr12
	public static string ActivePr12 {
		get {
			return activePr12;
		}
		set {
			activePr12 = value;
			PlayerPrefs.SetString ("activePr12", activePr12);
		}
	}
	public static int PricePr12 {
		get {
			return pricePr12;
		}
	}
	public static float CarryingPr12 {
		get {
			return carryingPr12;
		}
	}
    //Pr13
    public static string ActivePr13 {
        get {
            return activePr13;
        }
        set {
            activePr13 = value;
            PlayerPrefs.SetString("activePr13", activePr13);
        }
    }
    public static int PricePr13 {
        get {
            return pricePr13;
        }
    }
    public static float CarryingPr13 {
        get {
            return carryingPr13;
        }
    }

    //MAZ1
    public static string ActiveCarVIS500 {
		get {
			return activeCarVIS500;
		}
		set {
			activeCarVIS500 = value;
			PlayerPrefs.SetString ("activeCarVIS500", activeCarVIS500);
		}
	}
	public static int PriceCarVIS500 {
		get {
			return priceCarVIS500;
		}
		set {
			priceCarVIS500 = value;
			PlayerPrefs.SetInt ("priceCarVIS500", priceCarVIS500);
		}
	}
	public static float KilometersVIS500 {
		get {
			return kilometersVIS500;
		}
		set {
			kilometersVIS500 = (float)value;
			PlayerPrefs.SetFloat ("kilometersVIS500", kilometersVIS500);
		}
	}
	public static float FuelVIS500 {
		get {
			return fuelVIS500;
		}
		set {
			fuelVIS500 = (float)value;
			PlayerPrefs.SetFloat ("fuelVIS500", fuelVIS500);
		}
	}
	public static float DamageVIS500 {
		get {
			return damageVIS500;
		}
		set {
			damageVIS500 = (float)value;
			PlayerPrefs.SetFloat ("damageVIS500", damageVIS500);
		}
	}
	public static float CarryingVIS500 {
		get {
			return carryingVIS500;
		}
		set {
			carryingVIS500 = (float)value;
			PlayerPrefs.SetFloat ("carryingVIS500", carryingVIS500);
		}
	}
	public static float MaxSpeedVIS500 {
		get {
			return maxSpeedVIS500;
		}
		set {
			maxSpeedVIS500 = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedVIS500", maxSpeedVIS500);
		}
	}
	public static float MaxBackSpeedVIS500 {
		get {
			return maxBackSpeedVIS500;
		}
		set {
			maxBackSpeedVIS500 = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedVIS500", maxBackSpeedVIS500);
		}
	}
	public static float AccelerationVIS500 {
		get {
			return accelerationVIS500;
		}
		set {
			accelerationVIS500 = (float)value;
			PlayerPrefs.SetFloat ("accelerationVIS500", accelerationVIS500);
		}
	}
	public static float DeaccelerationVIS500 {
		get {
			return deaccelerationVIS500;
		}
		set {
			deaccelerationVIS500 = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationVIS500", deaccelerationVIS500);
		}
	}
	public static float BrakeForceVIS500 {
		get {
			return brakeForceVIS500;
		}
		set {
			brakeForceVIS500 = (float)value;
			PlayerPrefs.SetFloat ("brakeForceVIS500", brakeForceVIS500);
		}
	}
	public static float MotorResMaxVIS500 {
		get {
			return motorResMaxVIS500;
		}
		set {
			motorResMaxVIS500 = (float)value;
			PlayerPrefs.SetFloat ("motorResMaxVIS500", motorResMaxVIS500);
		}
	}
	public static float MotorResCurrVIS500 {
		get {
			return motorResCurrVIS500;
		}
		set {
			motorResCurrVIS500 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurrVIS500", motorResCurrVIS500);
		}
	}
	public static float KolodkiResMaxVIS500 {
		get {
			return kolodkiResMaxVIS500;
		}
		set {
			kolodkiResMaxVIS500 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMaxVIS500", kolodkiResMaxVIS500);
		}
	}
	public static float KolodkiResCurrVIS500 {
		get {
			return kolodkiResCurrVIS500;
		}
		set {
			kolodkiResCurrVIS500 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurrVIS500", kolodkiResCurrVIS500);
		}
	}
	public static float MaxaccelerationVIS500 {
		get {
			return maxaccelerationVIS500;
		}
		set {
			maxaccelerationVIS500 = (float)value;
			PlayerPrefs.SetFloat ("maxaccelerationVIS500", maxaccelerationVIS500);
		}
	}
	public static float MaxbrakeForceVIS500 {
		get {
			return maxbrakeForceVIS500;
		}
		set {
			maxbrakeForceVIS500 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForceVIS500", maxbrakeForceVIS500);
		}
	}
	public static float MaxdamageVIS500 {
		get {
			return maxdamageVIS500;
		}
		set {
			maxdamageVIS500 = (float)value;
			PlayerPrefs.SetFloat ("maxdamageVIS500", maxdamageVIS500);
		}
	}

	// MAZ2
	public static string ActiveCarVIS516 {
		get {
			return activeCarVIS516;
		}
		set {
			activeCarVIS516 = value;
			PlayerPrefs.SetString ("activeCarVIS516", activeCarVIS516);
		}
	}
	public static int PriceCarVIS516 {
		get {
			return priceCarVIS516;
		}
		set {
			priceCarVIS516 = value;
			PlayerPrefs.SetInt ("priceCarVIS516", priceCarVIS516);
		}
	}
	public static float KilometersVIS516 {
		get {
			return kilometersVIS516;
		}
		set {
			kilometersVIS516 = (float)value;
			PlayerPrefs.SetFloat ("kilometersVIS516", kilometersVIS516);
		}
	}
	public static float FuelVIS516 {
		get {
			return fuelVIS516;
		}
		set {
			fuelVIS516 = (float)value;
			PlayerPrefs.SetFloat ("fuelVIS516", fuelVIS516);
		}
	}
	public static float DamageVIS516 {
		get {
			return damageVIS516;
		}
		set {
			damageVIS516 = (float)value;
			PlayerPrefs.SetFloat ("damageVIS516", damageVIS516);
		}
	}
	public static float CarryingVIS516 {
		get {
			return carryingVIS516;
		}
		set {
			carryingVIS516 = (float)value;
			PlayerPrefs.SetFloat ("carryingVIS516", carryingVIS516);
		}
	}
	public static float MaxSpeedVIS516 {
		get {
			return maxSpeedVIS516;
		}
		set {
			maxSpeedVIS516 = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedVIS516", maxSpeedVIS516);
		}
	}
	public static float MaxBackSpeedVIS516 {
		get {
			return maxBackSpeedVIS516;
		}
		set {
			maxBackSpeedVIS516 = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedVIS516", maxBackSpeedVIS516);
		}
	}
	public static float AccelerationVIS516 {
		get {
			return accelerationVIS516;
		}
		set {
			accelerationVIS516 = (float)value;
			PlayerPrefs.SetFloat ("accelerationVIS516", accelerationVIS516);
		}
	}
	public static float DeaccelerationVIS516 {
		get {
			return deaccelerationVIS516;
		}
		set {
			deaccelerationVIS516 = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationVIS516", deaccelerationVIS516);
		}
	}
	public static float BrakeForceVIS516 {
		get {
			return brakeForceVIS516;
		}
		set {
			brakeForceVIS516 = (float)value;
			PlayerPrefs.SetFloat ("brakeForceVIS516", brakeForceVIS516);
		}
	}
	public static float MotorResMaxVIS516 {
		get {
			return motorResMaxVIS516;
		}
		set {
			motorResMaxVIS516 = (float)value;
			PlayerPrefs.SetFloat ("motorResMaxVIS516", motorResMaxVIS516);
		}
	}
	public static float MotorResCurrVIS516 {
		get {
			return motorResCurrVIS516;
		}
		set {
			motorResCurrVIS516 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurrVIS516", motorResCurrVIS516);
		}
	}
	public static float KolodkiResMaxVIS516 {
		get {
			return kolodkiResMaxVIS516;
		}
		set {
			kolodkiResMaxVIS516 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMaxVIS516", kolodkiResMaxVIS516);
		}
	}
	public static float KolodkiResCurrVIS516 {
		get {
			return kolodkiResCurrVIS516;
		}
		set {
			kolodkiResCurrVIS516 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurrVIS516", kolodkiResCurrVIS516);
		}
	}
	public static float MaxaccelerationVIS516 {
		get {
			return maxaccelerationVIS516;
		}
		set {
			maxaccelerationVIS516 = (float)value;
			PlayerPrefs.SetFloat ("maxaccelerationVIS516", maxaccelerationVIS516);
		}
	}
	public static float MaxbrakeForceVIS516 {
		get {
			return maxbrakeForceVIS516;
		}
		set {
			maxbrakeForceVIS516 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForceVIS516", maxbrakeForceVIS516);
		}
	}
	public static float MaxdamageVIS516 {
		get {
			return maxdamageVIS516;
		}
		set {
			maxdamageVIS516 = (float)value;
			PlayerPrefs.SetFloat ("maxdamageVIS516", maxdamageVIS516);
		}
	}

	//MAZ 3
	public static string ActiveCarVIS504 {
		get {
			return activeCarVIS504;
		}
		set {
			activeCarVIS504 = value;
			PlayerPrefs.SetString ("activeCarVIS504", activeCarVIS504);
		}
	}
	public static int PriceCarVIS504 {
		get {
			return priceCarVIS504;
		}
		set {
			priceCarVIS504 = value;
			PlayerPrefs.SetInt ("priceCarVIS504", priceCarVIS504);
		}
	}
	public static float KilometersVIS504 {
		get {
			return kilometersVIS504;
		}
		set {
			kilometersVIS504 = (float)value;
			PlayerPrefs.SetFloat ("kilometersVIS504", kilometersVIS504);
		}
	}
	public static float FuelVIS504 {
		get {
			return fuelVIS504;
		}
		set {
			fuelVIS504 = (float)value;
			PlayerPrefs.SetFloat ("fuelVIS504", fuelVIS504);
		}
	}
	public static float DamageVIS504 {
		get {
			return damageVIS504;
		}
		set {
			damageVIS504 = (float)value;
			PlayerPrefs.SetFloat ("damageVIS504", damageVIS504);
		}
	}
	public static float CarryingVIS504 {
		get {
			return carryingVIS504;
		}
		set {
			carryingVIS504 = (float)value;
			PlayerPrefs.SetFloat ("carryingVIS504", carryingVIS504);
		}
	}
	public static float MaxSpeedVIS504 {
		get {
			return maxSpeedVIS504;
		}
		set {
			maxSpeedVIS504 = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedVIS504", maxSpeedVIS504);
		}
	}
	public static float MaxBackSpeedVIS504 {
		get {
			return maxBackSpeedVIS504;
		}
		set {
			maxBackSpeedVIS504 = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedVIS504", maxBackSpeedVIS504);
		}
	}
	public static float AccelerationVIS504 {
		get {
			return accelerationVIS504;
		}
		set {
			accelerationVIS504 = (float)value;
			PlayerPrefs.SetFloat ("accelerationVIS504", accelerationVIS504);
		}
	}
	public static float DeaccelerationVIS504 {
		get {
			return deaccelerationVIS504;
		}
		set {
			deaccelerationVIS504 = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationVIS504", deaccelerationVIS504);
		}
	}
	public static float BrakeForceVIS504 {
		get {
			return brakeForceVIS504;
		}
		set {
			brakeForceVIS504 = (float)value;
			PlayerPrefs.SetFloat ("brakeForceVIS504", brakeForceVIS504);
		}
	}
	public static float MotorResMaxVIS504 {
		get {
			return motorResMaxVIS504;
		}
		set {
			motorResMaxVIS504 = (float)value;
			PlayerPrefs.SetFloat ("motorResMaxVIS504", motorResMaxVIS504);
		}
	}
	public static float MotorResCurrVIS504 {
		get {
			return motorResCurrVIS504;
		}
		set {
			motorResCurrVIS504 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurrVIS504", motorResCurrVIS504);
		}
	}
	public static float KolodkiResMaxVIS504 {
		get {
			return kolodkiResMaxVIS504;
		}
		set {
			kolodkiResMaxVIS504 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMaxVIS504", kolodkiResMaxVIS504);
		}
	}
	public static float KolodkiResCurrVIS504 {
		get {
			return kolodkiResCurrVIS504;
		}
		set {
			kolodkiResCurrVIS504 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurrVIS504", kolodkiResCurrVIS504);
		}
	}
	public static float MaxaccelerationVIS504 {
		get {
			return maxaccelerationVIS504;
		}
		set {
			maxaccelerationVIS504 = (float)value;
			PlayerPrefs.SetFloat ("maxaccelerationVIS504", maxaccelerationVIS504);
		}
	}
	public static float MaxbrakeForceVIS504 {
		get {
			return maxbrakeForceVIS504;
		}
		set {
			maxbrakeForceVIS504 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForceVIS504", maxbrakeForceVIS504);
		}
	}
	public static float MaxdamageVIS504 {
		get {
			return maxdamageVIS504;
		}
		set {
			maxdamageVIS504 = (float)value;
			PlayerPrefs.SetFloat ("maxdamageVIS504", maxdamageVIS504);
		}
	}

	// MAZ 4
	public static string ActiveCarVIS515 {
		get {
			return activeCarVIS515;
		}
		set {
			activeCarVIS515 = value;
			PlayerPrefs.SetString ("activeCarVIS515", activeCarVIS515);
		}
	}
	public static int PriceCarVIS515 {
		get {
			return priceCarVIS515;
		}
		set {
			priceCarVIS515 = value;
			PlayerPrefs.SetInt ("priceCarVIS515", priceCarVIS515);
		}
	}
	public static float KilometersVIS515 {
		get {
			return kilometersVIS515;
		}
		set {
			kilometersVIS515 = (float)value;
			PlayerPrefs.SetFloat ("kilometersVIS515", kilometersVIS515);
		}
	}
	public static float FuelVIS515 {
		get {
			return fuelVIS515;
		}
		set {
			fuelVIS515 = (float)value;
			PlayerPrefs.SetFloat ("fuelVIS515", fuelVIS515);
		}
	}
	public static float DamageVIS515 {
		get {
			return damageVIS515;
		}
		set {
			damageVIS515 = (float)value;
			PlayerPrefs.SetFloat ("damageVIS515", damageVIS515);
		}
	}
	public static float CarryingVIS515 {
		get {
			return carryingVIS515;
		}
		set {
			carryingVIS515 = (float)value;
			PlayerPrefs.SetFloat ("carryingVIS515", carryingVIS515);
		}
	}
	public static float MaxSpeedVIS515 {
		get {
			return maxSpeedVIS515;
		}
		set {
			maxSpeedVIS515 = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedVIS515", maxSpeedVIS515);
		}
	}
	public static float MaxBackSpeedVIS515 {
		get {
			return maxBackSpeedVIS515;
		}
		set {
			maxBackSpeedVIS515 = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedVIS515", maxBackSpeedVIS515);
		}
	}
	public static float AccelerationVIS515 {
		get {
			return accelerationVIS515;
		}
		set {
			accelerationVIS515 = (float)value;
			PlayerPrefs.SetFloat ("accelerationVIS515", accelerationVIS515);
		}
	}
	public static float DeaccelerationVIS515 {
		get {
			return deaccelerationVIS515;
		}
		set {
			deaccelerationVIS515 = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationVIS515", deaccelerationVIS515);
		}
	}
	public static float BrakeForceVIS515 {
		get {
			return brakeForceVIS515;
		}
		set {
			brakeForceVIS515 = (float)value;
			PlayerPrefs.SetFloat ("brakeForceVIS515", brakeForceVIS515);
		}
	}
	public static float MotorResMaxVIS515 {
		get {
			return motorResMaxVIS515;
		}
		set {
			motorResMaxVIS515 = (float)value;
			PlayerPrefs.SetFloat ("motorResMaxVIS515", motorResMaxVIS515);
		}
	}
	public static float MotorResCurrVIS515 {
		get {
			return motorResCurrVIS515;
		}
		set {
			motorResCurrVIS515 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurrVIS515", motorResCurrVIS515);
		}
	}
	public static float KolodkiResMaxVIS515 {
		get {
			return kolodkiResMaxVIS515;
		}
		set {
			kolodkiResMaxVIS515 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMaxVIS515", kolodkiResMaxVIS515);
		}
	}
	public static float KolodkiResCurrVIS515 {
		get {
			return kolodkiResCurrVIS515;
		}
		set {
			kolodkiResCurrVIS515 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurrVIS515", kolodkiResCurrVIS515);
		}
	}
	public static float MaxaccelerationVIS515 {
		get {
			return maxaccelerationVIS515;
		}
		set {
			maxaccelerationVIS515 = (float)value;
			PlayerPrefs.SetFloat ("maxaccelerationVIS515", maxaccelerationVIS515);
		}
	}
	public static float MaxbrakeForceVIS515 {
		get {
			return maxbrakeForceVIS515;
		}
		set {
			maxbrakeForceVIS515 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForceVIS515", maxbrakeForceVIS515);
		}
	}
	public static float MaxdamageVIS515 {
		get {
			return maxdamageVIS515;
		}
		set {
			maxdamageVIS515 = (float)value;
			PlayerPrefs.SetFloat ("maxdamageVIS515", maxdamageVIS515);
		}
	}


	//standart znacheniya acceleration brakeforce and damage
	public static float Maxacceleration1 {
		get {
			return maxacceleration1;
		}
		set {
			maxacceleration1 = (float)value;
			PlayerPrefs.SetFloat ("maxacceleration1", maxacceleration1);
		}
	}
	public static float MaxbrakeForce1 {
		get {
			return maxbrakeForce1;
		}
		set {
			maxbrakeForce1 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForce1", maxbrakeForce1);
		}
	}
	public static float Maxdamage1{
		get {
			return maxdamage1;
		}
		set {
			maxdamage1 = (float)value;
			PlayerPrefs.SetFloat ("maxdamage1", maxdamage1);
		}
	}

	public static float Maxacceleration2 {
		get {
			return maxacceleration2;
		}
		set {
			maxacceleration2 = (float)value;
			PlayerPrefs.SetFloat ("maxacceleration2", maxacceleration2);
		}
	}
	public static float MaxbrakeForce2 {
		get {
			return maxbrakeForce2;
		}
		set {
			maxbrakeForce2 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForce2", maxbrakeForce2);
		}
	}
	public static float Maxdamage2{
		get {
			return maxdamage2;
		}
		set {
			maxdamage2 = (float)value;
			PlayerPrefs.SetFloat ("maxdamage2", maxdamage2);
		}
	}

	public static float Maxacceleration3 {
		get {
			return maxacceleration3;
		}
		set {
			maxacceleration3 = (float)value;
			PlayerPrefs.SetFloat ("maxacceleration3", maxacceleration3);
		}
	}
	public static float MaxbrakeForce3 {
		get {
			return maxbrakeForce3;
		}
		set {
			maxbrakeForce3 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForce3", maxbrakeForce3);
		}
	}
	public static float Maxdamage3{
		get {
			return maxdamage3;
		}
		set {
			maxdamage3 = (float)value;
			PlayerPrefs.SetFloat ("maxdamage3", maxdamage3);
		}
	}

	public static float Maxacceleration4 {
		get {
			return maxacceleration4;
		}
		set {
			maxacceleration4 = (float)value;
			PlayerPrefs.SetFloat ("maxacceleration4", maxacceleration4);
		}
	}
	public static float MaxbrakeForce4 {
		get {
			return maxbrakeForce4;
		}
		set {
			maxbrakeForce4 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForce4", maxbrakeForce4);
		}
	}
	public static float Maxdamage4 {
		get {
			return maxdamage4;
		}
		set {
			maxdamage4 = (float)value;
			PlayerPrefs.SetFloat ("maxdamage4", maxdamage4);
		}
	}

	public static float Maxacceleration5 {
		get {
			return maxacceleration5;
		}
		set {
			maxacceleration5 = (float)value;
			PlayerPrefs.SetFloat ("maxacceleration5", maxacceleration5);
		}
	}
	public static float MaxbrakeForce5 {
		get {
			return maxbrakeForce5;
		}
		set {
			maxbrakeForce5 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForce5", maxbrakeForce5);
		}
	}
	public static float Maxdamage5{
		get {
			return maxdamage5;
		}
		set {
			maxdamage5 = (float)value;
			PlayerPrefs.SetFloat ("maxdamage5", maxdamage5);
		}
	}

	public static float Maxacceleration6 {
		get {
			return maxacceleration6;
		}
		set {
			maxacceleration6 = (float)value;
			PlayerPrefs.SetFloat ("maxacceleration6", maxacceleration6);
		}
	}
	public static float MaxbrakeForce6 {
		get {
			return maxbrakeForce6;
		}
		set {
			maxbrakeForce6 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForce6", maxbrakeForce6);
		}
	}
	public static float Maxdamage6{
		get {
			return maxdamage6;
		}
		set {
			maxdamage6 = (float)value;
			PlayerPrefs.SetFloat ("maxdamage6", maxdamage6);
		}
	}

	public static float Maxacceleration7 {
		get {
			return maxacceleration7;
		}
		set {
			maxacceleration7 = (float)value;
			PlayerPrefs.SetFloat ("maxacceleration7", maxacceleration7);
		}
	}
	public static float MaxbrakeForce7 {
		get {
			return maxbrakeForce7;
		}
		set {
			maxbrakeForce7 = (float)value;
			PlayerPrefs.SetFloat ("maxbrakeForce7", maxbrakeForce7);
		}
	}
	public static float Maxdamage7{
		get {
			return maxdamage7;
		}
		set {
			maxdamage7 = (float)value;
			PlayerPrefs.SetFloat ("maxdamage7", maxdamage7);
		}
	}


	//resurs dvigatelya i kolodok
	public static float MotorResMax1 {
		get {
			return motorResMax1;
		}
		set {
			motorResMax1 = (float)value;
			PlayerPrefs.SetFloat ("motorResMax1", motorResMax1);
		}
	}
	public static float MotorResCurr1 {
		get {
			return motorResCurr1;
		}
		set {
			motorResCurr1 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurr1", motorResCurr1);
		}
	}
	public static float KolodkiResMax1 {
		get {
			return kolodkiResMax1;
		}
		set {
			kolodkiResMax1 = value;
			PlayerPrefs.SetFloat ("kolodkiResMax1", kolodkiResMax1);
		}
	}
	public static float KolodkiResCurr1 {
		get {
			return kolodkiResCurr1;
		}
		set {
			kolodkiResCurr1 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurr1", kolodkiResCurr1);
		}
	}
	public static float MotorResMax2 {
		get {
			return motorResMax2;
		}
		set {
			motorResMax2 = (float)value;
			PlayerPrefs.SetFloat ("motorResMax2", motorResMax2);
		}
	}
	public static float MotorResCurr2 {
		get {
			return motorResCurr2;
		}
		set {
			motorResCurr2 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurr2", motorResCurr2);
		}
	}
	public static float KolodkiResMax2 {
		get {
			return kolodkiResMax2;
		}
		set {
			kolodkiResMax2 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMax2", kolodkiResMax2);
		}
	}
	public static float KolodkiResCurr2 {
		get {
			return kolodkiResCurr2;
		}
		set {
			kolodkiResCurr2 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurr2", kolodkiResCurr2);
		}
	}
	public static float MotorResMax3 {
		get {
			return motorResMax3;
		}
		set {
			motorResMax3 = (float)value;
			PlayerPrefs.SetFloat ("motorResMax3", motorResMax3);
		}
	}
	public static float MotorResCurr3 {
		get {
			return motorResCurr3;
		}
		set {
			motorResCurr3 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurr3", motorResCurr3);
		}
	}
	public static float KolodkiResMax3 {
		get {
			return kolodkiResMax3;
		}
		set {
			kolodkiResMax3 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMax3", kolodkiResMax3);
		}
	}
	public static float KolodkiResCurr3 {
		get {
			return kolodkiResCurr3;
		}
		set {
			kolodkiResCurr3 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurr3", kolodkiResCurr3);
		}
	}
	public static float MotorResMax4 {
		get {
			return motorResMax4;
		}
		set {
			motorResMax4 = (float)value;
			PlayerPrefs.SetFloat ("motorResMax4", motorResMax4);
		}
	}
	public static float MotorResCurr4 {
		get {
			return motorResCurr4;
		}
		set {
			motorResCurr4 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurr4", motorResCurr4);
		}
	}
	public static float KolodkiResMax4 {
		get {
			return kolodkiResMax4;
		}
		set {
			kolodkiResMax4 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMax4", kolodkiResMax4);
		}
	}
	public static float KolodkiResCurr4 {
		get {
			return kolodkiResCurr4;
		}
		set {
			kolodkiResCurr4 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurr4", kolodkiResCurr4);
		}
	}
	public static float MotorResMax5 {
		get {
			return motorResMax5;
		}
		set {
			motorResMax5 = (float)value;
			PlayerPrefs.SetFloat ("motorResMax5", motorResMax5);
		}
	}
	public static float MotorResCurr5 {
		get {
			return motorResCurr5;
		}
		set {
			motorResCurr5 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurr5", motorResCurr5);
		}
	}
	public static float KolodkiResMax5 {
		get {
			return kolodkiResMax5;
		}
		set {
			kolodkiResMax5 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMax5", kolodkiResMax5);
		}
	}
	public static float KolodkiResCurr5 {
		get {
			return kolodkiResCurr5;
		}
		set {
			kolodkiResCurr5 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurr5", kolodkiResCurr5);
		}
	}
	public static float MotorResMax6 {
		get {
			return motorResMax6;
		}
		set {
			motorResMax6 = (float)value;
			PlayerPrefs.SetFloat ("motorResMax6", motorResMax6);
		}
	}
	public static float MotorResCurr6 {
		get {
			return motorResCurr6;
		}
		set {
			motorResCurr6 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurr6", motorResCurr6);
		}
	}
	public static float KolodkiResMax6 {
		get {
			return kolodkiResMax6;
		}
		set {
			kolodkiResMax6 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMax6", kolodkiResMax6);
		}
	}
	public static float KolodkiResCurr6 {
		get {
			return kolodkiResCurr6;
		}
		set {
			kolodkiResCurr6 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurr6", kolodkiResCurr6);
		}
	}
	public static float MotorResMax7 {
		get {
			return motorResMax7;
		}
		set {
			motorResMax7 = (float)value;
			PlayerPrefs.SetFloat ("motorResMax7", motorResMax7);
		}
	}
	public static float MotorResCurr7 {
		get {
			return motorResCurr7;
		}
		set {
			motorResCurr7 = (float)value;
			PlayerPrefs.SetFloat ("motorResCurr7", motorResCurr7);
		}
	}
	public static float KolodkiResMax7 {
		get {
			return kolodkiResMax7;
		}
		set {
			kolodkiResMax7 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResMax7", kolodkiResMax7);
		}
	}
	public static float KolodkiResCurr7 {
		get {
			return kolodkiResCurr7;
		}
		set {
			kolodkiResCurr7 = (float)value;
			PlayerPrefs.SetFloat ("kolodkiResCurr7", kolodkiResCurr7);
		}
	}

	//kategorii
	public static int Actg {
		get {
			return actg;
		}
		set {
			actg = value;
			PlayerPrefs.SetInt ("actg", actg);
		}
	}

	public static int Bctg {
		get {
			return bctg;
		}
		set {
			bctg = value;
			PlayerPrefs.SetInt ("bctg", bctg);
		}
	}

	public static int Cctg {
		get {
			return cctg;
		}
		set {
			cctg = value;
			PlayerPrefs.SetInt ("cctg", cctg);
		}
	}

	public static int Dctg {
		get {
			return dctg;
		}
		set {
			dctg = value;
			PlayerPrefs.SetInt ("dctg", dctg);
		}
	}

	public static int Bectg {
		get {
			return bectg;
		}
		set {
			bectg = value;
			PlayerPrefs.SetInt ("bectg", bectg);
		}
	}

	public static int Cectg {
		get {
			return cectg;
		}
		set {
			cectg = value;
			PlayerPrefs.SetInt ("cectg", cectg);
		}
	}

	//BuyTrass
	public static int BuyT1
	{
		get{
			return buyT1;
		}
		set{
			buyT1 = value;
			PlayerPrefs.SetInt("buyT1", buyT1);
		}
	}
	public static int BuyT2
	{
		get{
			return buyT2;
		}
		set{
			buyT2 = value;
			PlayerPrefs.SetInt("buyT2", buyT2);
		}
	}
	public static int BuyT3
	{
		get{
			return buyT3;
		}
		set{
			buyT3 = value;
			PlayerPrefs.SetInt("buyT3", buyT3);
		}
	}
	public static int BuyT4
	{
		get{
			return buyT4;
		}
		set{
			buyT4 = value;
			PlayerPrefs.SetInt("buyT4", buyT4);
		}
	}
	public static int BuyT5
	{
		get{
			return buyT5;
		}
		set{
			buyT5 = value;
			PlayerPrefs.SetInt("buyT5", buyT5);
		}
	}

	public static int Music
	{
		get
		{
			return music;
		}
		set
		{
			music = value;
			PlayerPrefs.SetInt("music", music);
		}
	}

	public static int CargoCondition
	{
		get
		{
			return cargo_condition;
		}
		set
		{
			cargo_condition = value;
			PlayerPrefs.SetInt("cargo_condition", cargo_condition);
		}
	}

	public static int ContrGruz
	{
		get
		{
			return contrGruz;
		}
		set
		{
			contrGruz = value;
			PlayerPrefs.SetInt("contrGruz", contrGruz);
		}
	}

	public static int Motor {
		get {
			return motor;
		}
		set {
			motor = value;
			PlayerPrefs.SetInt ("motor", motor);
		}
	}


	public static int Money {
		get {
			return money;
		}
		set {
			money = value;
			PlayerPrefs.SetInt ("money", money);
		}
	}
	public static int BankXpKas
	{
		get
		{
			return bank_xp_kas;
		}
		set
		{
			bank_xp_kas = value;
			PlayerPrefs.SetInt("bank_xp_kas", bank_xp_kas);
		}
	}

	public static int CoinsDolg
	{
		get
		{
			return coinsDolg;
		}
		set
		{
			coinsDolg = value;
			PlayerPrefs.SetInt("coinsDolg", coinsDolg);
		}
	}

	public static float Cost {
		get {
			return cost;
		}
		set {
			cost = (float)value;
			PlayerPrefs.SetFloat ("cost", cost);
		}
	}

	public static int Score {
		get {
			return score;
		}
		set {
			score = value;
		}
	}

	public static string CarName {
		get {
			return carname;
		}
		set {
			carname = value;
			PlayerPrefs.SetString ("carname", carname);
		}
	}
	public static int CarNumber {
		get {
			return carnumber;
		}
		set {
			carnumber = value;
			PlayerPrefs.SetInt ("carnumber", carnumber);
		}
	}

	public static string NameCity {
		get {
			return nameCity;
		}
		set {
			nameCity = value;
			PlayerPrefs.SetString ("nameCity", nameCity);
		}
	}
	//pricepi
	public static string ActiveCar8 {
		get {
			return activeCar8;
		}
		set {
			activeCar8 = value;
			PlayerPrefs.SetString ("activeCar8", activeCar8);
		}
	}
	public static int PriceCar8 {
		get {
			return priceCar8;
		}
	}
	public static float Carryingpr1 {
		get {
			return carryingpr1;
		}
	}

	public static string ActiveCar9 {
		get {
			return activeCar9;
		}
		set {
			activeCar9 = value;
			PlayerPrefs.SetString ("activeCar9", activeCar9);
		}
	}
	public static int PriceCar9 {
		get {
			return priceCar9;
		}
	}
	public static float Carryingpr2 {
		get {
			return carryingpr2;
		}
	}

	public static string ActiveCar10 {
		get {
			return activeCar10;
		}
		set {
			activeCar10 = value;
			PlayerPrefs.SetString ("activeCar10", activeCar10);
		}
	}
	public static int PriceCar10 {
		get {
			return priceCar10;
		}
	}
	public static float Carryingpr3 {
		get {
			return carryingpr3;
		}
	}

	public static string ActiveCar11 {
		get {
			return activeCar11;
		}
		set {
			activeCar11 = value;
			PlayerPrefs.SetString ("activeCar11", activeCar11);
		}
	}
	public static int PriceCar11 {
		get {
			return priceCar11;
		}
	}
	public static float Carryingpr4 {
		get {
			return carryingpr4;
		}
	}

	public static string ActiveCar12 {
		get {
			return activeCar12;
		}
		set {
			activeCar12 = value;
			PlayerPrefs.SetString ("activeCar12", activeCar12);
		}
	}
	public static int PriceCar12 {
		get {
			return priceCar12;
		}
	}

	public static float Carryingpr5 {
		get {
			return carryingpr5;
		}
	}

	public static string ActiveCar13 {
		get {
			return activeCar13;
		}
		set {
			activeCar13 = value;
			PlayerPrefs.SetString ("activeCar13", activeCar13);
		}
	}
	public static int PriceCar13 {
		get {
			return priceCar13;
		}
	}
	public static float Carryingpr6 {
		get {
			return carryingpr6;
		}
	}

	//Izh2715
	public static string ActiveCar1 {
		get {
			return activeCar1;
		}
		set {
			activeCar1 = value;
			PlayerPrefs.SetString ("activeCar1", activeCar1);
		}
	}
	public static int PriceCar1 {
		get {
			return priceCar1;
		}
	}
	public static float KilometersIzh2715 {
		get {
			return kilometersIzh2715;
		}
		set {
			kilometersIzh2715 = (float)value;
			PlayerPrefs.SetFloat ("kilometersIzh2715", kilometersIzh2715);
		}
	}

	public static float FuelIzh2715 {
		get {
			return fuelIzh2715;
		}
		set {
			fuelIzh2715 = (float)value;
			PlayerPrefs.SetFloat ("fuelIzh2715", fuelIzh2715);
		}
	}

	public static float DamageIzh2715 {
		get {
			return damageIzh2715;
		}
		set {
			damageIzh2715 = (float)value;
			PlayerPrefs.SetFloat ("damageIzh2715", damageIzh2715);
		}
	}

	public static float CarryingIzh2715 {
		get {
			return carryingIzh2715;
		}
		set {
			carryingIzh2715 = (float)value;
			PlayerPrefs.SetFloat ("carryingIzh2715", carryingIzh2715);
		}
	}

	public static float MaxSpeedIzh2715 {
		get {
			return maxSpeedIzh2715;
		}
		set {
			maxSpeedIzh2715 = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedIzh2715", maxSpeedIzh2715);
		}
	}

	public static float MaxBackSpeedIzh2715 {
		get {
			return maxBackSpeedIzh2715;
		}
		set {
			maxBackSpeedIzh2715 = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedIzh2715", maxBackSpeedIzh2715);
		}
	}

	public static float AccelerationIzh2715 {
		get {
			return accelerationIzh2715;
		}
		set {
			accelerationIzh2715 = (float)value;
			PlayerPrefs.SetFloat ("accelerationIzh2715", accelerationIzh2715);
		}
	}

	public static float DeaccelerationIzh2715 {
		get {
			return deaccelerationIzh2715;
		}
		set {
			deaccelerationIzh2715 = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationIzh2715", deaccelerationIzh2715);
		}
	}

	public static float BrakeForceIzh2715 {
		get {
			return brakeForceIzh2715;
		}
		set {
			brakeForceIzh2715 = (float)value;
			PlayerPrefs.SetFloat ("brakeForceIzh2715", brakeForceIzh2715);
		}
	}


	//Uaz
	public static string ActiveCar2 {
		get {
			return activeCar2;
		}
		set {
			activeCar2 = value;
			PlayerPrefs.SetString ("activeCar2", activeCar2);
		}
	}
	public static int PriceCar2 {
		get {
			return priceCar2;
		}
	}
	public static float KilometersUaz {
		get {
			return kilometersUaz;
		}
		set {
			kilometersUaz = (float)value;
			PlayerPrefs.SetFloat ("kilometersUaz", kilometersUaz);
		}
	}

	public static float FuelUaz {
		get {
			return fuelUaz;
		}
		set {
			fuelUaz = (float)value;
			PlayerPrefs.SetFloat ("fuelUaz", fuelUaz);
		}
	}

	public static float DamageUaz {
		get {
			return damageUaz;
		}
		set {
			damageUaz = (float)value;
			PlayerPrefs.SetFloat ("damageUaz", damageUaz);
		}
	}

	public static float CarryingUaz {
		get {
			return carryingUaz;
		}
		set {
			carryingUaz = (float)value;
			PlayerPrefs.SetFloat ("carryingUaz", carryingUaz);
		}
	}

	public static float MaxSpeedUaz {
		get {
			return maxSpeedUaz;
		}
		set {
			maxSpeedUaz =(float)value;
			PlayerPrefs.SetFloat ("maxSpeedUaz", maxSpeedUaz);
		}
	}

	public static float MaxBackSpeedUaz {
		get {
			return maxBackSpeedUaz;
		}
		set {
			maxBackSpeedUaz = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedUaz", maxBackSpeedUaz);
		}
	}

	public static float AccelerationUaz {
		get {
			return accelerationUaz;
		}
		set {
			accelerationUaz = (float)value;
			PlayerPrefs.SetFloat ("accelerationUaz", accelerationUaz);
		}
	}

	public static float DeaccelerationUaz {
		get {
			return deaccelerationUaz;
		}
		set {
			deaccelerationUaz = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationUaz", deaccelerationUaz);
		}
	}

	public static float BrakeForceUaz {
		get {
			return brakeForceUaz;
		}
		set {
			brakeForceUaz = (float)value;
			PlayerPrefs.SetFloat ("brakeForceUaz", brakeForceUaz);
		}
	}


	//Uazkomandos

	public static string ActiveCar3 {
		get {
			return activeCar3;
		}
		set {
			activeCar3 = value;
			PlayerPrefs.SetString ("activeCar3", activeCar3);
		}
	}

    public static int PriceCar3 {
		get {
			return priceCar3;
		}
	}

	public static float KilometersUazkomandos {
		get {
			return kilometersUazkomandos;
		}
		set {
			kilometersUazkomandos = (float)value;
			PlayerPrefs.SetFloat ("kilometersUazkomandos", kilometersUazkomandos);
		}
	}

	public static float FuelUazkomandos {
		get {
			return fuelUazkomandos;
		}
		set {
			fuelUazkomandos = (float)value;
			PlayerPrefs.SetFloat ("fuelUazkomandos", fuelUazkomandos);
		}
	}

	public static float DamageUazkomandos {
		get {
			return damageUazkomandos;
		}
		set {
			damageUazkomandos = (float)value;
			PlayerPrefs.SetFloat ("damageUazkomandos", damageUazkomandos);
		}
	}

	public static float CarryingUazkomandos {
		get {
			return carryingUazkomandos;
		}
		set {
			carryingUazkomandos = (float)value;
			PlayerPrefs.SetFloat ("carryingUazkomandos", carryingUazkomandos);
		}
	}

	public static float MaxSpeedUazkomandos {
		get {
			return maxSpeedUazkomandos;
		}
		set {
			maxSpeedUazkomandos = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedUazkomandos", maxSpeedUazkomandos);
		}
	}

	public static float MaxBackSpeedUazkomandos {
		get {
			return maxBackSpeedUazkomandos;
		}
		set {
			maxBackSpeedUazkomandos = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedUazkomandos", maxBackSpeedUazkomandos);
		}
	}

	public static float AccelerationUazkomandos {
		get {
			return accelerationUazkomandos;
		}
		set {
			accelerationUazkomandos = (float)value;
			PlayerPrefs.SetFloat ("accelerationUazkomandos", accelerationUazkomandos);
		}
	}

	public static float DeaccelerationUazkomandos {
		get {
			return deaccelerationUazkomandos;
		}
		set {
			deaccelerationUazkomandos = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationUazkomandos", deaccelerationUazkomandos);
		}
	}

	public static float BrakeForceUazkomandos {
		get {
			return brakeForceUazkomandos;
		}
		set {
			brakeForceUazkomandos = (float)value;
			PlayerPrefs.SetFloat ("brakeForceUazkomandos", brakeForceUazkomandos);
		}
	}

	//Gazel3302
	public static string ActiveCar4 {
		get {
			return activeCar4;
		}
		set {
			activeCar4 = value;
			PlayerPrefs.SetString ("activeCar4", activeCar4);
		}
	}
	public static int PriceCar4 {
		get {
			return priceCar4;
		}
	}
	public static float KilometersGazel3302 {
		get {
			return kilometersGazel3302;
		}
		set {
			kilometersGazel3302 = (float)value;
			PlayerPrefs.SetFloat ("kilometersGazel3302", kilometersGazel3302);
		}
	}

	public static float FuelGazel3302 {
		get {
			return fuelGazel3302;
		}
		set {
			fuelGazel3302 = (float)value;
			PlayerPrefs.SetFloat ("fuelGazel3302", fuelGazel3302);
		}
	}

	public static float DamageGazel3302 {
		get {
			return damageGazel3302;
		}
		set {
			damageGazel3302 = (float)value;
			PlayerPrefs.SetFloat ("damageGazel3302", damageGazel3302);
		}
	}

	public static float CarryingGazel3302 {
		get {
			return carryingGazel3302;
		}
		set {
			carryingGazel3302 = (float)value;
			PlayerPrefs.SetFloat ("carryingGazel3302", carryingGazel3302);
		}
	}

	public static float MaxSpeedGazel3302 {
		get {
			return maxSpeedGazel3302;
		}
		set {
			maxSpeedGazel3302 = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedGazel3302", maxSpeedGazel3302);
		}
	}

	public static float MaxBackSpeedGazel3302 {
		get {
			return maxBackSpeedGazel3302;
		}
		set {
			maxBackSpeedGazel3302 = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedGazel3302", maxBackSpeedGazel3302);
		}
	}

	public static float AccelerationGazel3302 {
		get {
			return accelerationGazel3302;
		}
		set {
			accelerationGazel3302 = (float)value;
			PlayerPrefs.SetFloat ("accelerationGazel3302", accelerationGazel3302);
		}
	}

	public static float DeaccelerationGazel3302 {
		get {
			return deaccelerationGazel3302;
		}
		set {
			deaccelerationGazel3302 = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationGazel3302", deaccelerationGazel3302);
		}
	}

	public static float BrakeForceGazel3302 {
		get {
			return brakeForceGazel3302;
		}
		set {
			brakeForceGazel3302 = (float)value;
			PlayerPrefs.SetFloat ("brakeForceGazel3302", brakeForceGazel3302);
		}
	}

	//Gaz53
	public static string ActiveCar5 {
		get {
			return activeCar5;
		}
		set {
			activeCar5 = value;
			PlayerPrefs.SetString ("activeCar5", activeCar5);
		}
	}
	public static int PriceCar5 {
		get {
			return priceCar5;
		}
	}
	public static float KilometersGaz53 {
		get {
			return kilometersGaz53;
		}
		set {
			kilometersGaz53 = (float)value;
			PlayerPrefs.SetFloat ("kilometersGaz53", kilometersGaz53);
		}
	}

	public static float FuelGaz53 {
		get {
			return fuelGaz53;
		}
		set {
			fuelGaz53 = (float)value;
			PlayerPrefs.SetFloat ("fuelGaz53", fuelGaz53);
		}
	}

	public static float DamageGaz53 {
		get {
			return damageGaz53;
		}
		set {
			damageGaz53 = (float)value;
			PlayerPrefs.SetFloat ("damageGaz53", damageGaz53);
		}
	}

	public static float CarryingGaz53 {
		get {
			return carryingGaz53;
		}
		set {
			carryingGaz53 = (float)value;
			PlayerPrefs.SetFloat ("carryingGaz53", carryingGaz53);
		}
	}

	public static float MaxSpeedGaz53 {
		get {
			return maxSpeedGaz53;
		}
		set {
			maxSpeedGaz53 = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedGaz53", maxSpeedGaz53);
		}
	}

	public static float MaxBackSpeedGaz53 {
		get {
			return maxBackSpeedGaz53;
		}
		set {
			maxBackSpeedGaz53 = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedGaz53", maxBackSpeedGaz53);
		}
	}

	public static float AccelerationGaz53 {
		get {
			return accelerationGaz53;
		}
		set {
			accelerationGaz53 = (float)value;
			PlayerPrefs.SetFloat ("accelerationGaz53", accelerationGaz53);
		}
	}

	public static float DeaccelerationGaz53 {
		get {
			return deaccelerationGaz53;
		}
		set {
			deaccelerationGaz53 = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationGaz53", deaccelerationGaz53);
		}
	}

	public static float BrakeForceGaz53 {
		get {
			return brakeForceGaz53;
		}
		set {
			brakeForceGaz53 = (float)value;
			PlayerPrefs.SetFloat ("brakeForceGaz53", brakeForceGaz53);
		}
	}

	//Zil130
	public static string ActiveCar6 {
		get {
			return activeCar6;
		}
		set {
			activeCar6 = value;
			PlayerPrefs.SetString ("activeCar6", activeCar6);
		}
	}
	public static int PriceCar6 {
		get {
			return priceCar6;
		}
	}
	public static float KilometersZil130 {
		get {
			return kilometersZil130;
		}
		set {
			kilometersZil130 = (float)value;
			PlayerPrefs.SetFloat ("kilometersZil130", kilometersZil130);
		}
	}

	public static float FuelZil130 {
		get {
			return fuelZil130;
		}
		set {
			fuelZil130 = (float)value;
			PlayerPrefs.SetFloat ("fuelZil130", fuelZil130);
		}
	}

	public static float DamageZil130 {
		get {
			return damageZil130;
		}
		set {
			damageZil130 = (float)value;
			PlayerPrefs.SetFloat ("damageZil130", damageZil130);
		}
	}

	public static float CarryingZil130 {
		get {
			return carryingZil130;
		}
		set {
			carryingZil130 = (float)value;
			PlayerPrefs.SetFloat ("carryingZil130", carryingZil130);
		}
	}

	public static float MaxSpeedZil130 {
		get {
			return maxSpeedZil130;
		}
		set {
			maxSpeedZil130 = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedZil130", maxSpeedZil130);
		}
	}

	public static float MaxBackSpeedZil130 {
		get {
			return maxBackSpeedZil130;
		}
		set {
			maxBackSpeedZil130 = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedZil130", maxBackSpeedZil130);
		}
	}

	public static float AccelerationZil130 {
		get {
			return accelerationZil130;
		}
		set {
			accelerationZil130 = (float)value;
			PlayerPrefs.SetFloat ("accelerationZil130", accelerationZil130);
		}
	}

	public static float DeaccelerationZil130 {
		get {
			return deaccelerationZil130;
		}
		set {
			deaccelerationZil130 = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationZil130", deaccelerationZil130);
		}
	}

	public static float BrakeForceZil130 {
		get {
			return brakeForceZil130;
		}
		set {
			brakeForceZil130 = (float)value;
			PlayerPrefs.SetFloat ("brakeForceZil130", brakeForceZil130);
		}
	}

	//Zil130b1
	public static string ActiveCar7 {
		get {
			return activeCar7;
		}
		set {
			activeCar7 = value;
			PlayerPrefs.SetString ("activeCar7", activeCar7);
		}
	}
	public static int PriceCar7 {
		get {
			return priceCar7;
		}
	}
	public static float KilometersZil130b1 {
		get {
			return kilometersZil130b1;
		}
		set {
			kilometersZil130b1 = (float)value;
			PlayerPrefs.SetFloat ("kilometersZil130b1", kilometersZil130b1);
		}
	}

	public static float FuelZil130b1 {
		get {
			return fuelZil130b1;
		}
		set {
			fuelZil130b1 = (float)value;
			PlayerPrefs.SetFloat ("fuelZil130b1", fuelZil130b1);
		}
	}

	public static float DamageZil130b1 {
		get {
			return damageZil130b1;
		}
		set {
			damageZil130b1 = (float)value;
			PlayerPrefs.SetFloat ("damageZil130b1", damageZil130b1);
		}
	}

	public static float CarryingZil130b1 {
		get {
			return carryingZil130b1;
		}
		set {
			carryingZil130b1 = (float)value;
			PlayerPrefs.SetFloat ("carryingZil130b1", carryingZil130b1);
		}
	}

	public static float MaxSpeedZil130b1 {
		get {
			return maxSpeedZil130b1;
		}
		set {
			maxSpeedZil130b1 = (float)value;
			PlayerPrefs.SetFloat ("maxSpeedZil130b1", maxSpeedZil130b1);
		}
	}

	public static float MaxBackSpeedZil130b1 {
		get {
			return maxBackSpeedZil130b1;
		}
		set {
			maxBackSpeedZil130b1 = (float)value;
			PlayerPrefs.SetFloat ("maxBackSpeedZil130b1", maxBackSpeedZil130b1);
		}
	}

	public static float AccelerationZil130b1 {
		get {
			return accelerationZil130b1;
		}
		set {
			accelerationZil130b1 = (float)value;
			PlayerPrefs.SetFloat ("accelerationZil130b1", accelerationZil130b1);
		}
	}

	public static float DeaccelerationZil130b1 {
		get {
			return deaccelerationZil130b1;
		}
		set {
			deaccelerationZil130b1 = (float)value;
			PlayerPrefs.SetFloat ("deaccelerationZil130b1", deaccelerationZil130b1);
		}
	}

	public static float BrakeForceZil130b1 {
		get {
			return brakeForceZil130b1;
		}
		set {
			brakeForceZil130b1 = (float)value;
			PlayerPrefs.SetFloat ("brakeForceZil130b1", brakeForceZil130b1);
		}
		
	}
            
}
