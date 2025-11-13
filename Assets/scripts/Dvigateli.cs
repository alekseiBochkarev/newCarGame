using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dvigateli : MonoBehaviour {

	private static string toplivoAMOF15 = "B";
	private static string toplivoIzh = "B";
	private static string toplivoUaz = "B";
	private static string toplivoUazcomandos = "B";
	private static string toplivoGazel = "B";
	private static string toplivoGaz53 = "B";
	private static string toplivoZil = "D";
	private static string toplivoZilb1 = "D";
	private static string toplivoVIS500 = "D";
	private static string toplivoVIS516 = "D";
	private static string toplivoVIS504 = "D";
	private static string toplivoVIS515 = "D";
	private static string toplivoclick = "B";
	private static string toplivoclimber452 = "B";
	private static string toplivoHarker322 = "B";
	private static string toplivozac3201 = "B";
	private static string toplivoKzac685 = "B";
	private static string toplivozac3205 = "B";
	private static string toplivoliaz = "B";
	private static string toplivoikarus = "D";

	//cheni na toplivo
	private static float pricetoplivoM = 16f;
	private static float pricetoplivoB = 40f;
	private static float pricetoplivoG = 23f;
	private static float pricetoplivoD = 45f;

	//антирадар
	private static int antiradar;

	//vidi dvigateley
	private static int dvigIzh =1;
	private static int dvigUaz =4;
	private static int dvigUazcomandos =7;
	private static int dvigGazel = 10;
	private static int dvigGaz53 =13;
	private static int dvigZil = 16;
	private static int dvigZilb1 = 19;
	private static int dvigVIS500 = 22;
	private static int dvigVIS516 = 22;
	private static int dvigVIS504 =25;
	private static int dvigVIS515 = 28;
	private static int dvigclick = 31;
	private static int dvigclimber452 = 18;
	private static int dvigHarker322 = 19;
	private static int dvigzac3201 = 23;
	private static int dvigKzac685 = 24;
	private static int dvigzac3205 = 25;
	private static int dvigliaz = 30;
	private static int dvigikarus = 33;
	private static int dvigAMOF15 = 34;

	//vidi ressor
	private static int resIzh;
	private static int resUaz;
	private static int resUazcomandos;
	private static int resGazel;
	private static int resGaz53;
	private static int resZil;
	private static int resZilb1;
	private static int resVIS500;
	private static int resVIS516;
	private static int resVIS504;
	private static int resVIS515;

	//vidi toplivnoh bakov
	private static int bakAMOF15;
	private static int bakIzh;
	private static int bakUaz;
	private static int bakUazcomandos;
	private static int bakGazel;
	private static int bakGaz53;
	private static int bakZil;
	private static int bakZilb1;
	private static int bakVIS500;
	private static int bakVIS516;
	private static int bakVIS504;
	private static int bakVIS515;
	private static int bakclick;
	private static int bakclimber452;
	private static int bakHarker322;
	private static int bakzac3201;
	private static int bakKzac685;
	private static int bakzac3205;
	private static int bakliaz;
	private static int bakikarus;

	//vidi kolodok
	private static int kolAMOF15;
	private static int kolIzh;
	private static int kolUaz;
	private static int kolUazcomandos;
	private static int kolGazel;
	private static int kolGaz53;
	private static int kolZil;
	private static int kolZilb1;
	private static int kolVIS500;
	private static int kolVIS516;
	private static int kolVIS504;
	private static int kolVIS515;
	private static int kolclick;
	private static int kolclimber452;
	private static int kolHarker322;
	private static int kolzac3201;
	private static int kolKzac685;
	private static int kolzac3205;
	private static int kolliaz;
	private static int kolikarus;

	//razmer toplivnogo baka
	private static float maxfuelAMOF15 = 70f;
	private static float maxfuelIzh = 70f;
	private static float maxfuelUaz = 60f;
	private static float maxfuelUazcomandos = 100f;
	private static float maxfuelGazel = 100f;
	private static float maxfuelGaz53 = 120f;
	private static float maxfuelZil = 150f;
	private static float maxfuelZilb1 = 150f;
	private static float maxfuelVIS500 = 350f;
	private static float maxfuelVIS516 = 400f;
	private static float maxfuelVIS504 = 500f;
	private static float maxfuelVIS515 = 1000f;
	private static float maxfuelclick = 8f;
	private static float maxfuelclimber452 = 55f;
	private static float maxfuelHarker322 = 70f;
	private static float maxfuelzac3201 = 210f;
	private static float maxfuelKzac685 = 105f;
	private static float maxfuelzac3205 = 150f;
	private static float maxfuelliaz = 300f;
	private static float maxfuelikarus = 300f;

	void Awake () {
		//антирадар
		if (PlayerPrefs.HasKey("antiradar")) {
			antiradar = PlayerPrefs.GetInt("antiradar");
		}
		//виды топлива
		if (PlayerPrefs.HasKey("toplivoAMOF15"))
		{
			toplivoAMOF15 = PlayerPrefs.GetString("toplivoAMOF15");
		}
		if (PlayerPrefs.HasKey("toplivoIzh")) {
			toplivoIzh = PlayerPrefs.GetString("toplivoIzh");
		}
		if (PlayerPrefs.HasKey("toplivoUaz")) {
			toplivoUaz = PlayerPrefs.GetString("toplivoUaz");
		}
		if (PlayerPrefs.HasKey("toplivoUazcomandos")) {
			toplivoUazcomandos = PlayerPrefs.GetString("toplivoUazcomandos");
		}
		if (PlayerPrefs.HasKey("toplivoGazel")) {
			toplivoGazel = PlayerPrefs.GetString("toplivoGazel");
		}
		if (PlayerPrefs.HasKey("toplivoGaz53")) {
			toplivoGaz53 = PlayerPrefs.GetString("toplivoGaz53");
		}
		if (PlayerPrefs.HasKey("toplivoZil")) {
			toplivoZil = PlayerPrefs.GetString("toplivoZil");
		}
		if (PlayerPrefs.HasKey("toplivoZilb1")) {
			toplivoZilb1 = PlayerPrefs.GetString("toplivoZilb1");
		}
		if (PlayerPrefs.HasKey ("toplivoVIS500")) {
			toplivoVIS500 = PlayerPrefs.GetString ("toplivoVIS500");
		}
		if (PlayerPrefs.HasKey ("toplivoVIS516")) {
			toplivoVIS516 = PlayerPrefs.GetString ("toplivoVIS516");
		}
		if (PlayerPrefs.HasKey ("toplivoVIS504")) {
			toplivoVIS504 = PlayerPrefs.GetString ("toplivoVIS504");
		}
		if (PlayerPrefs.HasKey ("toplivoVIS515")) {
			toplivoVIS515 = PlayerPrefs.GetString ("toplivoVIS515");
		}
		if (PlayerPrefs.HasKey("toplivoclick"))
		{
			toplivoclick = PlayerPrefs.GetString("toplivoclick");
		}
		if (PlayerPrefs.HasKey ("toplivoclimber452")) {
			toplivoclimber452 = PlayerPrefs.GetString ("toplivoclimber452");
		}
		if (PlayerPrefs.HasKey ("toplivoHarker322")) {
			toplivoHarker322 = PlayerPrefs.GetString ("toplivoHarker322");
		}
		if (PlayerPrefs.HasKey ("toplivozac3201")) {
			toplivozac3201 = PlayerPrefs.GetString ("toplivozac3201");
		}
		if (PlayerPrefs.HasKey ("toplivoKzac685")) {
			toplivoKzac685 = PlayerPrefs.GetString ("toplivoKzac685");
		}
		if (PlayerPrefs.HasKey ("toplivozac3205")) {
			toplivozac3205 = PlayerPrefs.GetString ("toplivozac3205");
		}
		if (PlayerPrefs.HasKey ("toplivoliaz")) {
			toplivoliaz = PlayerPrefs.GetString ("toplivoliaz");
		}
		if (PlayerPrefs.HasKey ("toplivoikarus")) {
			toplivoikarus = PlayerPrefs.GetString ("toplivoikarus");
		}


		//dvigateli
		if (PlayerPrefs.HasKey("dvigAMOF15"))
		{
			dvigAMOF15 = PlayerPrefs.GetInt("dvigAMOF15");
		}
		if (PlayerPrefs.HasKey("dvigIzh")) {
			dvigIzh = PlayerPrefs.GetInt("dvigIzh");
		}
		if (PlayerPrefs.HasKey("dvigUaz")) {
			dvigUaz = PlayerPrefs.GetInt("dvigUaz");
		}
		if (PlayerPrefs.HasKey("dvigUazcomandos")) {
			dvigUazcomandos = PlayerPrefs.GetInt("dvigUazcomandos");
		}
		if (PlayerPrefs.HasKey("dvigGazel")) {
			dvigGazel = PlayerPrefs.GetInt("dvigGazel");
		}
		if (PlayerPrefs.HasKey("dvigGaz53")) {
			dvigGaz53 = PlayerPrefs.GetInt("dvigGaz53");
		}
		if (PlayerPrefs.HasKey("dvigZil")) {
			dvigZil = PlayerPrefs.GetInt("dvigZil");
		}
		if (PlayerPrefs.HasKey("dvigZilb1")) {
			dvigZilb1 = PlayerPrefs.GetInt("dvigZilb1");
		}
		if (PlayerPrefs.HasKey("dvigVIS500")) {
			dvigVIS500 = PlayerPrefs.GetInt("dvigVIS500");
		}
		if (PlayerPrefs.HasKey("dvigVIS516")) {
			dvigVIS516 = PlayerPrefs.GetInt("dvigVIS516");
		}
		if (PlayerPrefs.HasKey("dvigVIS504")) {
			dvigVIS504 = PlayerPrefs.GetInt("dvigVIS504");
		}
		if (PlayerPrefs.HasKey("dvigVIS515")) {
			dvigVIS515 = PlayerPrefs.GetInt("dvigVIS515");
		}
		if (PlayerPrefs.HasKey("dvigclick"))
		{
			dvigclick = PlayerPrefs.GetInt("dvigclick");
		}
		if (PlayerPrefs.HasKey("dvigclimber452")) {
			dvigclimber452 = PlayerPrefs.GetInt("dvigclimber452");
		}
		if (PlayerPrefs.HasKey("dvigHarker322")) {
			dvigHarker322 = PlayerPrefs.GetInt("dvigHarker322");
		}
		if (PlayerPrefs.HasKey("dvigzac3201")) {
			dvigzac3201 = PlayerPrefs.GetInt("dvigzac3201");
		}
		if (PlayerPrefs.HasKey("dvigKzac685")) {
			dvigKzac685 = PlayerPrefs.GetInt("dvigKzac685");
		}
		if (PlayerPrefs.HasKey("dvigzac3205")) {
			dvigzac3205 = PlayerPrefs.GetInt("dvigzac3205");
		}
		if (PlayerPrefs.HasKey("dvigliaz")) {
			dvigliaz = PlayerPrefs.GetInt("dvigliaz");
		}
		if (PlayerPrefs.HasKey("dvigikarus")) {
			dvigikarus = PlayerPrefs.GetInt("dvigikarus");
		}
		//ressor
		if (PlayerPrefs.HasKey("resIzh")) {
			resIzh = PlayerPrefs.GetInt("resIzh");
		}
		if (PlayerPrefs.HasKey("resUaz")) {
			resUaz = PlayerPrefs.GetInt("resUaz");
		}
		if (PlayerPrefs.HasKey("resUazcomandos")) {
			resUazcomandos = PlayerPrefs.GetInt("resUazcomandos");
		}
		if (PlayerPrefs.HasKey("resGazel")) {
			resGazel = PlayerPrefs.GetInt("resGazel");
		}
		if (PlayerPrefs.HasKey("resGaz53")) {
			resGaz53 = PlayerPrefs.GetInt("resGaz53");
		}
		if (PlayerPrefs.HasKey("resZil")) {
			resZil = PlayerPrefs.GetInt("resZil");
		}
		if (PlayerPrefs.HasKey("resZilb1")) {
			resZilb1 = PlayerPrefs.GetInt("resZilb1");
		}
		if (PlayerPrefs.HasKey("resVIS500")) {
			resVIS500 = PlayerPrefs.GetInt("resVIS500");
		}
		if (PlayerPrefs.HasKey("resVIS516")) {
			resVIS516 = PlayerPrefs.GetInt("resVIS516");
		}
		if (PlayerPrefs.HasKey("resVIS504")) {
			resVIS504 = PlayerPrefs.GetInt("resVIS504");
		}
		if (PlayerPrefs.HasKey("resVIS515")) {
			resVIS515 = PlayerPrefs.GetInt("resVIS515");
		}
		//vidi baki nomera
		if (PlayerPrefs.HasKey("bakAMOF15"))
		{
			bakAMOF15 = PlayerPrefs.GetInt("bakAMOF15");
		}
		if (PlayerPrefs.HasKey("bakIzh")) {
			bakIzh = PlayerPrefs.GetInt("bakIzh");
		}
		if (PlayerPrefs.HasKey("bakUaz")) {
			bakUaz = PlayerPrefs.GetInt("bakUaz");
		}
		if (PlayerPrefs.HasKey("bakUazcomandos")) {
			bakUazcomandos = PlayerPrefs.GetInt("bakUazcomandos");
		}
		if (PlayerPrefs.HasKey("bakGazel")) {
			bakGazel = PlayerPrefs.GetInt("bakGazel");
		}
		if (PlayerPrefs.HasKey("bakGaz53")) {
			bakGaz53 = PlayerPrefs.GetInt("bakGaz53");
		}
		if (PlayerPrefs.HasKey("bakZil")) {
			bakZil = PlayerPrefs.GetInt("bakZil");
		}
		if (PlayerPrefs.HasKey("bakZilb1")) {
			bakZilb1 = PlayerPrefs.GetInt("bakZilb1");
		}
		if (PlayerPrefs.HasKey("bakVIS500")) {
			bakVIS500 = PlayerPrefs.GetInt("bakVIS500");
		}
		if (PlayerPrefs.HasKey("bakVIS516")) {
			bakVIS516 = PlayerPrefs.GetInt("bakVIS516");
		}
		if (PlayerPrefs.HasKey("bakVIS504")) {
			bakVIS504 = PlayerPrefs.GetInt("bakVIS504");
		}
		if (PlayerPrefs.HasKey("bakVIS515")) {
			bakVIS515 = PlayerPrefs.GetInt("bakVIS515");
		}
		if (PlayerPrefs.HasKey("bakclick"))
		{
			bakclick = PlayerPrefs.GetInt("bakclick");
		}
		if (PlayerPrefs.HasKey("bakclimber452")) {
			bakclimber452 = PlayerPrefs.GetInt("bakclimber452");
		}
		if (PlayerPrefs.HasKey("bakHarker322")) {
			bakHarker322 = PlayerPrefs.GetInt("bakHarker322");
		}
		if (PlayerPrefs.HasKey("bakzac3201")) {
			bakzac3201 = PlayerPrefs.GetInt("bakzac3201");
		}
		if (PlayerPrefs.HasKey("bakKzac685")) {
			bakKzac685 = PlayerPrefs.GetInt("bakKzac685");
		}
		if (PlayerPrefs.HasKey("bakzac3205")) {
			bakzac3205 = PlayerPrefs.GetInt("bakzac3205");
		}
		if (PlayerPrefs.HasKey("bakliaz")) {
			bakliaz = PlayerPrefs.GetInt("bakliaz");
		}
		if (PlayerPrefs.HasKey("bakikarus")) {
			bakikarus = PlayerPrefs.GetInt("bakikarus");
		}

		//vidi kolodok nomera
		if (PlayerPrefs.HasKey("kolAMOF15"))
		{
			kolAMOF15 = PlayerPrefs.GetInt("kolAMOF15");
		}
		if (PlayerPrefs.HasKey("kolIzh")) {
			kolIzh = PlayerPrefs.GetInt("kolIzh");
		}
		if (PlayerPrefs.HasKey("kolUaz")) {
			kolUaz = PlayerPrefs.GetInt("kolUaz");
		}
		if (PlayerPrefs.HasKey("kolUazcomandos")) {
			kolUazcomandos = PlayerPrefs.GetInt("kolUazcomandos");
		}
		if (PlayerPrefs.HasKey("kolGazel")) {
			kolGazel = PlayerPrefs.GetInt("kolGazel");
		}
		if (PlayerPrefs.HasKey("kolGaz53")) {
			kolGaz53 = PlayerPrefs.GetInt("kolGaz53");
		}
		if (PlayerPrefs.HasKey("kolZil")) {
			kolZil = PlayerPrefs.GetInt("kolZil");
		}
		if (PlayerPrefs.HasKey("kolZilb1")) {
			kolZilb1 = PlayerPrefs.GetInt("kolZilb1");
		}
		if (PlayerPrefs.HasKey("kolVIS500")) {
			kolVIS500 = PlayerPrefs.GetInt("kolVIS500");
		}
		if (PlayerPrefs.HasKey("kolVIS516")) {
			kolVIS516 = PlayerPrefs.GetInt("kolVIS516");
		}
		if (PlayerPrefs.HasKey("kolVIS504")) {
			kolVIS504 = PlayerPrefs.GetInt("kolVIS504");
		}
		if (PlayerPrefs.HasKey("kolVIS515")) {
			kolVIS515 = PlayerPrefs.GetInt("kolVIS515");
		}
		if (PlayerPrefs.HasKey("kolclick"))
		{
			kolclick = PlayerPrefs.GetInt("kolclick");
		}
		if (PlayerPrefs.HasKey("kolclimber452")) {
			kolclimber452 = PlayerPrefs.GetInt("kolclimber452");
		}
		if (PlayerPrefs.HasKey("kolHarker322")) {
			kolHarker322 = PlayerPrefs.GetInt("kolHarker322");
		}
		if (PlayerPrefs.HasKey("kolzac3201")) {
			kolzac3201 = PlayerPrefs.GetInt("kolzac3201");
		}
		if (PlayerPrefs.HasKey("kolKzac685")) {
			kolKzac685 = PlayerPrefs.GetInt("kolKzac685");
		}
		if (PlayerPrefs.HasKey("kolzac3205")) {
			kolzac3205 = PlayerPrefs.GetInt("kolzac3205");
		}
		if (PlayerPrefs.HasKey("kolliaz")) {
			kolliaz = PlayerPrefs.GetInt("kolliaz");
		}
		if (PlayerPrefs.HasKey("kolikarus")) {
			kolikarus = PlayerPrefs.GetInt("kolikarus");
		}


		//topivnie baki
		if (PlayerPrefs.HasKey("maxfuelAMOF15"))
		{
			maxfuelAMOF15 = PlayerPrefs.GetFloat("maxfuelAMOF15");
		}
		if (PlayerPrefs.HasKey("maxfuelIzh")) {
			maxfuelIzh = PlayerPrefs.GetFloat("maxfuelIzh");
		}
		if (PlayerPrefs.HasKey("maxfuelUaz")) {
			maxfuelUaz = PlayerPrefs.GetFloat("maxfuelUaz");
		}
		if (PlayerPrefs.HasKey("maxfuelUazcomandos")) {
			maxfuelUazcomandos = PlayerPrefs.GetFloat("maxfuelUazcomandos");
		}
		if (PlayerPrefs.HasKey("maxfuelGazel")) {
			maxfuelGazel = PlayerPrefs.GetFloat("maxfuelGazel");
		}
		if (PlayerPrefs.HasKey("maxfuelGaz53")) {
			maxfuelGaz53 = PlayerPrefs.GetFloat("maxfuelGaz53");
		}
		if (PlayerPrefs.HasKey("maxfuelZil")) {
			maxfuelZil = PlayerPrefs.GetFloat("maxfuelZil");
		}
		if (PlayerPrefs.HasKey("maxfuelZilb1")) {
			maxfuelZilb1 = PlayerPrefs.GetFloat("maxfuelZilb1");
		}
		if (PlayerPrefs.HasKey("maxfuelVIS500")) {
			maxfuelVIS500 = PlayerPrefs.GetFloat("maxfuelVIS500");
		}
		if (PlayerPrefs.HasKey("maxfuelVIS516")) {
			maxfuelVIS516 = PlayerPrefs.GetFloat("maxfuelVIS516");
		}
		if (PlayerPrefs.HasKey("maxfuelVIS504")) {
			maxfuelVIS504 = PlayerPrefs.GetFloat("maxfuelVIS504");
		}
		if (PlayerPrefs.HasKey("maxfuelVIS515")) {
			maxfuelVIS515 = PlayerPrefs.GetFloat("maxfuelVIS515");
		}
		if (PlayerPrefs.HasKey("maxfuelclick"))
		{
			maxfuelclick = PlayerPrefs.GetFloat("maxfuelclick");
		}
		if (PlayerPrefs.HasKey("maxfuelclimber452")) {
			maxfuelclimber452 = PlayerPrefs.GetFloat("maxfuelclimber452");
		}
		if (PlayerPrefs.HasKey("maxfuelHarker322")) {
			maxfuelHarker322 = PlayerPrefs.GetFloat("maxfuelHarker322");
		}
		if (PlayerPrefs.HasKey("maxfuelzac3201")) {
			maxfuelzac3201 = PlayerPrefs.GetFloat("maxfuelzac3201");
		}
		if (PlayerPrefs.HasKey("maxfuelKzac685")) {
			maxfuelKzac685 = PlayerPrefs.GetFloat("maxfuelKzac685");
		}
		if (PlayerPrefs.HasKey("maxfuelzac3205")) {
			maxfuelzac3205 = PlayerPrefs.GetFloat("maxfuelzac3205");
		}
		if (PlayerPrefs.HasKey("maxfuelliaz")) {
			maxfuelliaz = PlayerPrefs.GetFloat("maxfuelliaz");
		}
		if (PlayerPrefs.HasKey("maxfuelikarus")) {
			maxfuelikarus = PlayerPrefs.GetFloat("maxfuelikarus");
		}
	}
	//антирадар
	public static int Antiradar  {
		get {
			return antiradar;
		} 
		set {
			antiradar = value;
			PlayerPrefs.SetInt ("antiradar", antiradar);
		}
	}

	//toplivo
	public static string ToplivoAMOF15
	{
		get
		{
			return toplivoAMOF15;
		}
		set
		{
			toplivoAMOF15 = value;
			PlayerPrefs.SetString("toplivoAMOF15", toplivoAMOF15);
		}
	}
	public static string ToplivoIzh  {
		get {
			return toplivoIzh;
		} 
		set {
			toplivoIzh = value;
			PlayerPrefs.SetString ("toplivoIzh", toplivoIzh);
		}
	}

	public static string ToplivoUaz  {
		get {
			return toplivoUaz;
		} 
		set {
			toplivoUaz = value;
			PlayerPrefs.SetString ("toplivoUaz", toplivoUaz);
		}
	}

	public static string ToplivoUazcomandos  {
		get {
			return toplivoUazcomandos;
		} 
		set {
			toplivoUazcomandos = value;
			PlayerPrefs.SetString ("toplivoUazcomandos", toplivoUazcomandos);
		}
	}

	public static string ToplivoGazel  {
		get {
			return toplivoGazel;
		} 
		set {
			toplivoGazel = value;
			PlayerPrefs.SetString ("toplivoGazel", toplivoGazel);
		}
	}

	public static string ToplivoGaz53  {
		get {
			return toplivoGaz53;
		} 
		set {
			toplivoGaz53 = value;
			PlayerPrefs.SetString ("toplivoGaz53", toplivoGaz53);
		}
	}

	public static string ToplivoZilb1  {
		get {
			return toplivoZilb1;
		} 
		set {
			toplivoZilb1 = value;
			PlayerPrefs.SetString ("toplivoZilb1", toplivoZilb1);
		}
	}

	public static string ToplivoZil  {
		get {
			return toplivoZil;
		} 
		set {
			toplivoZil = value;
			PlayerPrefs.SetString ("toplivoZil", toplivoZil);
		}
	}


	public static string ToplivoVIS500 {
		get {
			return toplivoVIS500;
		}
		set {
			toplivoVIS500 = value;
			PlayerPrefs.SetString ("toplivoVIS500", toplivoVIS500);
		}
	}

	public static string ToplivoVIS516 {
		get {
			return toplivoVIS516;
		}
		set {
			toplivoVIS516 = value;
			PlayerPrefs.SetString ("toplivoVIS516", toplivoVIS516);
		}
	}

	public static string ToplivoVIS504 {
		get {
			return toplivoVIS504;
		}
		set {
			toplivoVIS504 = value;
			PlayerPrefs.SetString ("toplivoVIS504", toplivoVIS504);
		}
	}

	public static string ToplivoVIS515 {
		get {
			return toplivoVIS515;
		}
		set {
			toplivoVIS515 = value;
			PlayerPrefs.SetString ("toplivoVIS515", toplivoVIS515);
		}
	}

	public static string Toplivoclick
	{
		get
		{
			return toplivoclick;
		}
		set
		{
			toplivoclick = value;
			PlayerPrefs.SetString("toplivoclick", toplivoclick);
		}
	}

	public static string Toplivoclimber452 {
		get {
			return toplivoclimber452;
		}
		set {
			toplivoclimber452 = value;
			PlayerPrefs.SetString ("toplivoclimber452", toplivoclimber452);
		}
	}

	public static string ToplivoHarker322 {
		get {
			return toplivoHarker322;
		}
		set {
			toplivoHarker322 = value;
			PlayerPrefs.SetString ("toplivoHarker322", toplivoHarker322);
		}
	}

	public static string Toplivozac3201 {
		get {
			return toplivozac3201;
		}
		set {
			toplivozac3201 = value;
			PlayerPrefs.SetString ("toplivozac3201", toplivozac3201);
		}
	}

	public static string ToplivoKzac685 {
		get {
			return toplivoKzac685;
		}
		set {
			toplivoKzac685 = value;
			PlayerPrefs.SetString ("toplivoKzac685", toplivoKzac685);
		}
	}

	public static string Toplivozac3205 {
		get {
			return toplivozac3205;
		}
		set {
			toplivozac3205 = value;
			PlayerPrefs.SetString ("toplivozac3205", toplivozac3205);
		}
	}

	public static string Toplivoliaz {
		get {
			return toplivoliaz;
		}
		set {
			toplivoliaz = value;
			PlayerPrefs.SetString ("toplivoliaz", toplivoliaz);
		}
	}

	public static string Toplivoikarus {
		get {
			return toplivoikarus;
		}
		set {
			toplivoikarus = value;
			PlayerPrefs.SetString ("toplivoikarus", toplivoikarus);
		}
	}


	//cheni toplivo
	public static float PricetoplivoM {
		get {
			return pricetoplivoM;
		}
	}
	public static float PricetoplivoB {
		get {
			return pricetoplivoB;
		}
	}
	public static float PricetoplivoG {
		get {
			return pricetoplivoG;
		}
	}
	public static float PricetoplivoD {
		get {
			return pricetoplivoD;
		}
	}



	//dvigateli
	public static int DvigAMOF15
	{
		get
		{
			return dvigAMOF15;
		}
		set
		{
			dvigAMOF15 = value;
			PlayerPrefs.SetInt("dvigAMOF15", dvigAMOF15);
		}
	}
	public static int DvigIzh {
		get {
			return dvigIzh;
		}
		set {
			dvigIzh = value;
			PlayerPrefs.SetInt ("dvigIzh", dvigIzh);
		}
	}

	public static int DvigUaz {
		get {
			return dvigUaz;
		}
		set {
			dvigUaz = value;
			PlayerPrefs.SetInt ("dvigUaz", dvigUaz);
		}
	}

	public static int DvigUazcomandos {
		get {
			return dvigUazcomandos;
		}
		set {
			dvigUazcomandos = value;
			PlayerPrefs.SetInt ("dvigUazcomandos", dvigUazcomandos);
		}
	}

	public static int DvigGazel {
		get {
			return dvigGazel;
		}
		set {
			dvigGazel = value;
			PlayerPrefs.SetInt ("dvigGazel", dvigGazel);
		}
	}

	public static int DvigGaz53 {
		get {
			return dvigGaz53;
		}
		set {
			dvigGaz53 = value;
			PlayerPrefs.SetInt ("dvigGaz53", dvigGaz53);
		}
	}

	public static int DvigZil {
		get {
			return dvigZil;
		}
		set {
			dvigZil = value;
			PlayerPrefs.SetInt ("dvigZil", dvigZil);
		}
	}

	public static int DvigZilb1 {
		get {
			return dvigZilb1;
		}
		set {
			dvigZilb1 = value;
			PlayerPrefs.SetInt ("dvigZilb1", dvigZilb1);
		}
	}

	public static int DvigVIS500 {
		get {
			return dvigVIS500;
		}
		set {
			dvigVIS500 = value;
			PlayerPrefs.SetInt ("dvigVIS500", dvigVIS500);
		}
	}

	public static int DvigVIS516 {
		get {
			return dvigVIS516;
		}
		set {
			dvigVIS516 = value;
			PlayerPrefs.SetInt ("dvigVIS516", dvigVIS516);
		}
	}

	public static int DvigVIS504 {
		get {
			return dvigVIS504;
		}
		set {
			dvigVIS504 = value;
			PlayerPrefs.SetInt ("dvigVIS504", dvigVIS504);
		}
	}

	public static int DvigVIS515 {
		get {
			return dvigVIS515;
		}
		set {
			dvigVIS515 = value;
			PlayerPrefs.SetInt ("dvigVIS515", dvigVIS515);
		}
	}

	public static int Dvigclick
	{
		get
		{
			return dvigclick;
		}
		set
		{
			dvigclick = value;
			PlayerPrefs.SetInt("dvigclick", dvigclick);
		}
	}

	public static int Dvigclimber452 {
		get {
			return dvigclimber452;
		}
		set {
			dvigclimber452 = value;
			PlayerPrefs.SetInt ("dvigclimber452", dvigclimber452);
		}
	}

	public static int DvigHarker322 {
		get {
			return dvigHarker322;
		}
		set {
			dvigHarker322 = value;
			PlayerPrefs.SetInt ("dvigHarker322", dvigHarker322);
		}
	}

	public static int Dvigzac3201 {
		get {
			return dvigzac3201;
		}
		set {
			dvigzac3201 = value;
			PlayerPrefs.SetInt ("dvigzac3201", dvigzac3201);
		}
	}

	public static int DvigKzac685 {
		get {
			return dvigKzac685;
		}
		set {
			dvigKzac685 = value;
			PlayerPrefs.SetInt ("dvigKzac685", dvigKzac685);
		}
	}

	public static int Dvigzac3205 {
		get {
			return dvigzac3205;
		}
		set {
			dvigzac3205 = value;
			PlayerPrefs.SetInt ("dvigzac3205", dvigzac3205);
		}
	}

	public static int Dvigliaz {
		get {
			return dvigliaz;
		}
		set {
			dvigliaz = value;
			PlayerPrefs.SetInt ("dvigliaz", dvigliaz);
		}
	}

	public static int Dvigikarus {
		get {
			return dvigikarus;
		}
		set {
			dvigikarus = value;
			PlayerPrefs.SetInt ("dvigikarus", dvigikarus);
		}
	}
	//vidi bakov
	public static int BakAMOF15
	{
		get
		{
			return bakAMOF15;
		}
		set
		{
			bakAMOF15 = value;
			PlayerPrefs.SetInt("bakAMOF15", bakAMOF15);
		}
	}
	public static int BakIzh {
		get {
			return bakIzh;
		}
		set {
			bakIzh = value;
			PlayerPrefs.SetInt ("bakIzh", bakIzh);
		}
	}

	public static int BakUaz {
		get {
			return bakUaz;
		}
		set {
			bakUaz = value;
			PlayerPrefs.SetInt ("bakUaz", bakUaz);
		}
	}

	public static int BakUazcomandos {
		get {
			return bakUazcomandos;
		}
		set {
			bakUazcomandos = value;
			PlayerPrefs.SetInt ("bakUazcomandos", bakUazcomandos);
		}
	}

	public static int BakGazel {
		get {
			return bakGazel;
		}
		set {
			bakGazel = value;
			PlayerPrefs.SetInt ("bakGazel", bakGazel);
		}
	}

	public static int BakGaz53 {
		get {
			return bakGaz53;
		}
		set {
			bakGaz53 = value;
			PlayerPrefs.SetInt ("bakGaz53", bakGaz53);
		}
	}

	public static int BakZil {
		get {
			return bakZil;
		}
		set {
			bakZil = value;
			PlayerPrefs.SetInt ("bakZil", bakZil);
		}
	}

	public static int BakZilb1 {
		get {
			return bakZilb1;
		}
		set {
			bakZilb1 = value;
			PlayerPrefs.SetInt ("bakZilb1", bakZilb1);
		}
	}

	public static int BakVIS500 {
		get {
			return bakVIS500;
		}
		set {
			bakVIS500 = value;
			PlayerPrefs.SetInt ("bakVIS500", bakVIS500);
		}
	}

	public static int BakVIS516 {
		get {
			return bakVIS516;
		}
		set {
			bakVIS516 = value;
			PlayerPrefs.SetInt ("bakVIS516", bakVIS516);
		}
	}

	public static int BakVIS504 {
		get {
			return bakVIS504;
		}
		set {
			bakVIS504 = value;
			PlayerPrefs.SetInt ("bakVIS504", bakVIS504);
		}
	}

	public static int BakVIS515 {
		get {
			return bakVIS515;
		}
		set {
			bakVIS515 = value;
			PlayerPrefs.SetInt ("bakVIS515", bakVIS515);
		}
	}

	public static int Bakclick
	{
		get
		{
			return bakclick;
		}
		set
		{
			bakclick = value;
			PlayerPrefs.SetInt("bakclick", bakclick);
		}
	}

	public static int Bakclimber452 {
		get {
			return bakclimber452;
		}
		set {
			bakclimber452 = value;
			PlayerPrefs.SetInt ("bakclimber452", bakclimber452);
		}
	}

	public static int BakHarker322 {
		get {
			return bakHarker322;
		}
		set {
			bakHarker322 = value;
			PlayerPrefs.SetInt ("bakHarker322", bakHarker322);
		}
	}

	public static int Bakzac3201 {
		get {
			return bakzac3201;
		}
		set {
			bakzac3201 = value;
			PlayerPrefs.SetInt ("bakzac3201", bakzac3201);
		}
	}

	public static int BakKzac685 {
		get {
			return bakKzac685;
		}
		set {
			bakKzac685 = value;
			PlayerPrefs.SetInt ("bakKzac685", bakKzac685);
		}
	}

	public static int Bakzac3205 {
		get {
			return bakzac3205;
		}
		set {
			bakzac3205 = value;
			PlayerPrefs.SetInt ("bakzac3205", bakzac3205);
		}
	}

	public static int Bakliaz {
		get {
			return bakliaz;
		}
		set {
			bakliaz = value;
			PlayerPrefs.SetInt ("bakliaz", bakliaz);
		}
	}

	public static int Bakikarus {
		get {
			return bakikarus;
		}
		set {
			bakikarus = value;
			PlayerPrefs.SetInt ("bakikarus", bakikarus);
		}
	}

	//vidi kolodok
	public static int KolAMOF15
	{
		get
		{
			return kolAMOF15;
		}
		set
		{
			kolAMOF15 = value;
			PlayerPrefs.SetInt("kolAMOF15", kolAMOF15);
		}
	}
	public static int KolIzh {
		get {
			return kolIzh;
		}
		set {
			kolIzh = value;
			PlayerPrefs.SetInt ("kolIzh", kolIzh);
		}
	}

	public static int KolUaz {
		get {
			return kolUaz;
		}
		set {
			kolUaz = value;
			PlayerPrefs.SetInt ("kolUaz", kolUaz);
		}
	}

	public static int KolUazcomandos {
		get {
			return kolUazcomandos;
		}
		set {
			kolUazcomandos = value;
			PlayerPrefs.SetInt ("kolUazcomandos", kolUazcomandos);
		}
	}

	public static int KolGazel {
		get {
			return kolGazel;
		}
		set {
			kolGazel = value;
			PlayerPrefs.SetInt ("kolGazel", kolGazel);
		}
	}

	public static int KolGaz53 {
		get {
			return kolGaz53;
		}
		set {
			kolGaz53 = value;
			PlayerPrefs.SetInt ("kolGaz53", kolGaz53);
		}
	}

	public static int KolZil {
		get {
			return kolZil;
		}
		set {
			kolZil = value;
			PlayerPrefs.SetInt ("kolZil", kolZil);
		}
	}

	public static int KolZilb1 {
		get {
			return kolZilb1;
		}
		set {
			kolZilb1 = value;
			PlayerPrefs.SetInt ("kolZilb1", kolZilb1);
		}
	}

	public static int KolVIS500 {
		get {
			return kolVIS500;
		}
		set {
			kolVIS500 = value;
			PlayerPrefs.SetInt ("kolVIS500", kolVIS500);
		}
	}

	public static int KolVIS516 {
		get {
			return kolVIS516;
		}
		set {
			kolVIS516 = value;
			PlayerPrefs.SetInt ("kolVIS516", kolVIS516);
		}
	}

	public static int KolVIS504 {
		get {
			return kolVIS504;
		}
		set {
			kolVIS504 = value;
			PlayerPrefs.SetInt ("kolVIS504", kolVIS504);
		}
	}

	public static int KolVIS515 {
		get {
			return kolVIS515;
		}
		set {
			kolVIS515 = value;
			PlayerPrefs.SetInt ("kolVIS515", kolVIS515);
		}
	}

	public static int Kolclick
	{
		get
		{
			return kolclick;
		}
		set
		{
			kolclick = value;
			PlayerPrefs.SetInt("kolclick", kolclick);
		}
	}

	public static int Kolclimber452 {
		get {
			return kolclimber452;
		}
		set {
			kolclimber452 = value;
			PlayerPrefs.SetInt ("kolclimber452", kolclimber452);
		}
	}

	public static int KolHarker322 {
		get {
			return kolHarker322;
		}
		set {
			kolHarker322 = value;
			PlayerPrefs.SetInt ("kolHarker322", kolHarker322);
		}
	}

	public static int Kolzac3201 {
		get {
			return kolzac3201;
		}
		set {
			kolzac3201 = value;
			PlayerPrefs.SetInt ("kolzac3201", kolzac3201);
		}
	}

	public static int KolKzac685 {
		get {
			return kolKzac685;
		}
		set {
			kolKzac685 = value;
			PlayerPrefs.SetInt ("kolKzac685", kolKzac685);
		}
	}

	public static int Kolzac3205 {
		get {
			return kolzac3205;
		}
		set {
			kolzac3205 = value;
			PlayerPrefs.SetInt ("kolzac3205", kolzac3205);
		}
	}

	public static int Kolliaz {
		get {
			return kolliaz;
		}
		set {
			kolliaz = value;
			PlayerPrefs.SetInt ("kolliaz", kolliaz);
		}
	}

	public static int Kolikarus {
		get {
			return kolikarus;
		}
		set {
			kolikarus = value;
			PlayerPrefs.SetInt ("kolikarus", kolikarus);
		}
	}


	//ressor
	public static int ResIzh {
		get {
			return resIzh;
		}
		set {
			resIzh = value;
			PlayerPrefs.SetInt ("resIzh", resIzh);
		}
	}

	public static int ResUaz {
		get {
			return resUaz;
		}
		set {
			resUaz = value;
			PlayerPrefs.SetInt ("resUaz", resUaz);
		}
	}

	public static int ResUazcomandos {
		get {
			return resUazcomandos;
		}
		set {
			resUazcomandos = value;
			PlayerPrefs.SetInt ("resUazcomandos", resUazcomandos);
		}
	}

	public static int ResGazel {
		get {
			return resGazel;
		}
		set {
			resGazel = value;
			PlayerPrefs.SetInt ("resGazel", resGazel);
		}
	}

	public static int ResGaz53 {
		get {
			return resGaz53;
		}
		set {
			resGaz53 = value;
			PlayerPrefs.SetInt ("resGaz53", resGaz53);
		}
	}

	public static int ResZil {
		get {
			return resZil;
		}
		set {
			resZil = value;
			PlayerPrefs.SetInt ("resZil", resZil);
		}
	}

	public static int ResZilb1 {
		get {
			return resZilb1;
		}
		set {
			resZilb1 = value;
			PlayerPrefs.SetInt ("resZilb1", resZilb1);
		}
	}

	public static int ResVIS500 {
		get {
			return resVIS500;
		}
		set {
			resVIS500 = value;
			PlayerPrefs.SetInt ("resVIS500", resVIS500);
		}
	}

	public static int ResVIS516 {
		get {
			return resVIS516;
		}
		set {
			resVIS516 = value;
			PlayerPrefs.SetInt ("resVIS516", resVIS516);
		}
	}

	public static int ResVIS504 {
		get {
			return resVIS504;
		}
		set {
			resVIS504 = value;
			PlayerPrefs.SetInt ("resVIS504", resVIS504);
		}
	}

	public static int ResVIS515 {
		get {
			return resVIS515;
		}
		set {
			resVIS515 = value;
			PlayerPrefs.SetInt ("resVIS515", resVIS515);
		}
	}


	//toplivnie baki
	public static float MaxfuelAMOF15
	{
		get
		{
			return maxfuelAMOF15;
		}
		set
		{
			maxfuelAMOF15 = value;
			PlayerPrefs.SetFloat("maxfuelAMOF15", maxfuelAMOF15);
		}
	}
	public static float MaxfuelIzh {
		get {
			return maxfuelIzh;
		}
		set {
			maxfuelIzh = value;
			PlayerPrefs.SetFloat ("maxfuelIzh", maxfuelIzh);
		}
	}
	public static float MaxfuelUaz {
		get {
			return maxfuelUaz;
		}
		set {
			maxfuelUaz = value;
			PlayerPrefs.SetFloat ("maxfuelUaz", maxfuelUaz);
		}
	}
	public static float MaxfuelUazcomandos {
		get {
			return maxfuelUazcomandos;
		}
		set {
			maxfuelUazcomandos = value;
			PlayerPrefs.SetFloat ("maxfuelUazcomandos", maxfuelUazcomandos);
		}
	}
	public static float MaxfuelGazel {
		get {
			return maxfuelGazel;
		}
		set {
			maxfuelGazel = value;
			PlayerPrefs.SetFloat ("maxfuelGazel", maxfuelGazel);
		}
	}
	public static float MaxfuelGaz53 {
		get {
			return maxfuelGaz53;
		}
		set {
			maxfuelGaz53 = value;
			PlayerPrefs.SetFloat ("maxfuelGaz53", maxfuelGaz53);
		}
	}
	public static float MaxfuelZil {
		get {
			return maxfuelZil;
		}
		set {
			maxfuelZil = value;
			PlayerPrefs.SetFloat ("maxfuelZil", maxfuelZil);
		}
	}
	public static float MaxfuelZilb1 {
		get {
			return maxfuelZilb1;
		}
		set {
			maxfuelZilb1 = value;
			PlayerPrefs.SetFloat ("maxfuelZilb1", maxfuelZilb1);
		}
	}
	public static float MaxfuelVIS500 {
		get {
			return maxfuelVIS500;
		}
		set {
			maxfuelVIS500 = value;
			PlayerPrefs.SetFloat ("maxfuelVIS500", maxfuelVIS500);
		}
	}
	public static float MaxfuelVIS516 {
		get {
			return maxfuelVIS516;
		}
		set {
			maxfuelVIS516 = value;
			PlayerPrefs.SetFloat ("maxfuelVIS516", maxfuelVIS516);
		}
	}
	public static float MaxfuelVIS504 {
		get {
			return maxfuelVIS504;
		}
		set {
			maxfuelVIS500 = value;
			PlayerPrefs.SetFloat ("maxfuelVIS504", maxfuelVIS504);
		}
	}
	public static float MaxfuelVIS515 {
		get {
			return maxfuelVIS515;
		}
		set {
			maxfuelVIS515 = value;
			PlayerPrefs.SetFloat ("maxfuelVIS515", maxfuelVIS515);
		}
	}

	public static float Maxfuelclick
	{
		get
		{
			return maxfuelclick;
		}
		set
		{
			maxfuelclick = value;
			PlayerPrefs.SetFloat("maxfuelclick", maxfuelclick);
		}
	}

	//avtobusi
	public static float Maxfuelclimber452 {
		get {
			return maxfuelclimber452;
		}
		set {
			maxfuelclimber452 = value;
			PlayerPrefs.SetFloat ("maxfuelclimber452", maxfuelclimber452);
		}
	}
	public static float MaxfuelHarker322 {
		get {
			return maxfuelHarker322;
		}
		set {
			maxfuelHarker322 = value;
			PlayerPrefs.SetFloat ("maxfuelHarker322", maxfuelHarker322);
		}
	}
	public static float Maxfuelzac3201 {
		get {
			return maxfuelzac3201;
		}
		set {
			maxfuelzac3201 = value;
			PlayerPrefs.SetFloat ("maxfuelzac3201", maxfuelzac3201);
		}
	}
	public static float MaxfuelKzac685 {
		get {
			return maxfuelKzac685;
		}
		set {
			maxfuelKzac685 = value;
			PlayerPrefs.SetFloat ("maxfuelKzac685", maxfuelKzac685);
		}
	}
	public static float Maxfuelzac3205 {
		get {
			return maxfuelzac3205;
		}
		set {
			maxfuelzac3205 = value;
			PlayerPrefs.SetFloat ("maxfuelzac3205", maxfuelzac3205);
		}
	}
	public static float Maxfuelliaz {
		get {
			return maxfuelliaz;
		}
		set {
			maxfuelliaz = value;
			PlayerPrefs.SetFloat ("maxfuelliaz", maxfuelliaz);
		}
	}
	public static float Maxfuelikarus {
		get {
			return maxfuelikarus;
		}
		set {
			maxfuelikarus = value;
			PlayerPrefs.SetFloat ("maxfuelikarus", maxfuelikarus);
		}
	}




	void Start () {
		
	}
	

}
