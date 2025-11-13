using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Zagruzka : MonoBehaviour {

	public string nameCity;
	private int carnumber;
	public int rasstoyanie;
	public float carrying;

	public float priceGruzStolica;
	public float priceGruzStolicaC;
	public float priceGruzStolicaZ;

	public float priceGruzBlizkiy;
	public float priceGruzBlizkiyC;
	public float priceGruzBlizkiyZ;

	public float priceGruzTomsk;
	public float priceGruzTomskC;
	public float priceGruzTomskZ;

	public float priceGruzKemerovo;
	public float priceGruzKemerovoC;
	public float priceGruzKemerovoZ;

	public float priceGruzOmsk;
	public float priceGruzOmskC;
	public float priceGruzOmskZ;

	public float priceGruzKrasnoyarsk;
	public float priceGruzKrasnoyarskC;
	public float priceGruzKrasnoyarskZ;

	public float priceGruzYzhniy;
	public float priceGruzYzhniyC;
	public float priceGruzYzhniyZ;

	public float priceGruzSeverniy;
	public float priceGruzSeverniyC;
	public float priceGruzSeverniyZ;

	public float priceGruzPustosh;
	public float priceGruzPustoshC;
	public float priceGruzPustoshZ;

	public float priceGruzBolota;
	public float priceGruzBolotaC;
	public float priceGruzBolotaZ;

	public float priceGruzPribreghniy;
	public float priceGruzPribreghniyC;
	public float priceGruzPribreghniyZ;

	public float priceGruzBronto;
	public float priceGruzBrontoC;
	public float priceGruzBrontoZ;

	public float priceGruzTayga;
	public float priceGruzTaygaC;
	public float priceGruzTaygaZ;

	public float cost;
	public int CG;

	private int way;

	[Header("кнопки финишей")]
	public GameObject Stolica;//Stolica
	public GameObject StolicaZ;//Stolica
	public GameObject StolicaC;//Stolica
	public GameObject Blizkiy;//Blizkiy
	public GameObject BlizkiyZ;
	public GameObject BlizkiyC;
	public GameObject Tomsk;//Ozerniy
	public GameObject TomskZ;//Ozerniy
	public GameObject TomskC;//Ozerniy
	public GameObject Kemerovo;//Lesnoe
	public GameObject KemerovoZ;//Lesnoe
	public GameObject KemerovoC;//Lesnoe
	public GameObject Omsk;//Gorniy
	public GameObject OmskZ;//Gorniy
	public GameObject OmskC;//Gorniy
	public GameObject Krasnoyarsk;//Dalyniy
	public GameObject KrasnoyarskZ;//Dalyniy
	public GameObject KrasnoyarskC;//Dalyniy
	public GameObject Yzhniy;
	public GameObject YzhniyZ;
	public GameObject YzhniyC;
	public GameObject Severniy;
	public GameObject SeverniyZ;
	public GameObject SeverniyC;
	public GameObject Pustosh;
	public GameObject PustoshZ;
	public GameObject PustoshC;
	public GameObject Bolota;
	public GameObject BolotaZ;
	public GameObject BolotaC;
	public GameObject Pribreghniy;
	public GameObject PribreghniyZ;
	public GameObject PribreghniyC;
	public GameObject Bronto;
	public GameObject BrontoZ;
	public GameObject BrontoC;
	public GameObject Tayga;
	public GameObject TaygaZ;
	public GameObject TaygaC;

	[Header("панель для старта где указаны расстояние вес стоимость")]
	public GameObject PanelInfo;
	public Text costText;
	public Text carryingText;
	public Text rasstoyanieText;
	public GameObject GoButton;

	public Text pgStolica;
	public Text pgStolicaZ;
	public Text pgStolicaC;

	public Text pgBlizkiy;
	public Text pgBlizkiyZ;
	public Text pgBlizkiyC;

	public Text pgTomsk;
	public Text pgTomskZ;
	public Text pgTomskC;

	public Text pgKemerovo;
	public Text pgKemerovoZ;
	public Text pgKemerovoC;

	public Text pgOmsk;
	public Text pgOmskZ;
	public Text pgOmskC;

	public Text pgKrasnoyarsk;
	public Text pgKrasnoyarskZ;
	public Text pgKrasnoyarskC;

	public Text pgYzhniy;
	public Text pgYzhniyZ;
	public Text pgYzhniyC;

	public Text pgSeverniy;
	public Text pgSeverniyZ;
	public Text pgSeverniyC;

	public Text pgPustosh;
	public Text pgPustoshZ;
	public Text pgPustoshC;

	public Text pgBolota;
	public Text pgBolotaZ;
	public Text pgBolotaC;

	public Text pgPribreghniy;
	public Text pgPribreghniyZ;
	public Text pgPribreghniyC;

	public Text pgBronto;
	public Text pgBrontoZ;
	public Text pgBrontoC;

	public Text pgTayga;
	public Text pgTaygaZ;
	public Text pgTaygaC;


	//стрелки в города
	public GameObject goStolica;
	public GameObject goBlizkiy; 
	public GameObject goTomsk;
	public GameObject goKemerovo;
	public GameObject goOmsk;
	public GameObject goKrasnoyarsk;
	public GameObject goYzhniy;
	public GameObject goSeverniy;
	public GameObject goPustosh;
	public GameObject goBolota;
	public GameObject goBolota2;
	public GameObject goPribreghniy;
	public GameObject goBronto;
	public GameObject goPustosh2;
	public GameObject goTayga;
	public GameObject goSeverniy2;


	public GameObject finishStolica;
	public GameObject finishBlizkiy;
	public GameObject finishTomsk;
	public GameObject finishKemerovo;
	public GameObject finishOmsk;
	public GameObject finishKrasnoyarsk;
	public GameObject finishYzhniy;
	public GameObject finishSeverniy;
	public GameObject finishPustosh;
	public GameObject finishBolota;
	public GameObject finishPribreghniy;
	public GameObject finishBronto;
	public GameObject finishTayga;

	//public GameObject StolicaPanelInfo;
	//public GameObject BlizkiyPanelInfo;
	//public GameObject TomskPanelInfo;
	//public GameObject KemerovoPanelInfo;
	//public GameObject OmskPanelInfo;
	//public GameObject KrasnoyarskPanelInfo;
	//public GameObject YzhniyPanelInfo;
	//public GameObject SeverniyPanelInfo;
	//public GameObject PustoshPanelInfo;
	//public GameObject BolotaPanelInfo;

	public int contra = 0;

	//zacritie paneli dubl
	public void CloseAllpanelZagruzka () {
		PanelInfo.SetActive (false);
		goStolica.SetActive(false);
		goBlizkiy.SetActive(false);
		goTomsk.SetActive(false);
		goKemerovo.SetActive(false);
		goOmsk.SetActive(false);
		goKrasnoyarsk.SetActive(false);
		goYzhniy.SetActive(false);
		goSeverniy.SetActive(false);
		goPustosh.SetActive(false);
		goBolota.SetActive(false);
		goBolota2.SetActive(false);
		goTayga.SetActive(false);
		goSeverniy2.SetActive(false);
		finishTayga.SetActive(false);
		//StolicaPanelInfo.SetActive(false);
		//BlizkiyPanelInfo.SetActive(false);
		//TomskPanelInfo.SetActive(false);
		//KemerovoPanelInfo.SetActive(false);
		//OmskPanelInfo.SetActive(false);
		//KrasnoyarskPanelInfo.SetActive(false);
		//YzhniyPanelInfo.SetActive(false);
		//SeverniyPanelInfo.SetActive(false);
		//PustoshPanelInfo.SetActive(false);
		//BolotaPanelInfo.SetActive(false);
		finishStolica.SetActive(false);
		finishBlizkiy.SetActive(false);
		finishTomsk.SetActive(false);
		finishKemerovo.SetActive(false);
		finishOmsk.SetActive(false);
		finishKrasnoyarsk.SetActive(false);
		finishYzhniy.SetActive(false);
		finishSeverniy.SetActive(false);
		finishPustosh.SetActive(false);
		finishBolota.SetActive(false);
		finishPribreghniy.SetActive(false);
		finishBronto.SetActive(false);
		goPribreghniy.SetActive(false);
		goBronto.SetActive(false);
		goPustosh2.SetActive(false);
	}

	public void ClosePanelInfoGoroda()
	{
		PanelInfo.SetActive(false);
		goStolica.SetActive(false);		
		goBlizkiy.SetActive(false);
		goTomsk.SetActive(false);
		goKemerovo.SetActive(false);
		goOmsk.SetActive(false);
		goKrasnoyarsk.SetActive(false);
		goYzhniy.SetActive(false);
		goSeverniy.SetActive(false);
		goPustosh.SetActive(false);
		goBolota.SetActive(false);
		goBolota2.SetActive(false);
		goTayga.SetActive(false);
		finishTayga.SetActive(false);
		//StolicaPanelInfo.SetActive(false);
		//BlizkiyPanelInfo.SetActive(false);
		//TomskPanelInfo.SetActive(false);
		//KemerovoPanelInfo.SetActive(false);
		//OmskPanelInfo.SetActive(false);
		//KrasnoyarskPanelInfo.SetActive(false);
		//YzhniyPanelInfo.SetActive(false);
		//SeverniyPanelInfo.SetActive(false);
		//PustoshPanelInfo.SetActive(false);
		//BolotaPanelInfo.SetActive(false);		
		finishStolica.SetActive(false);
		finishBlizkiy.SetActive(false);
		finishTomsk.SetActive(false);
		finishKemerovo.SetActive(false);
		finishOmsk.SetActive(false);
		finishKrasnoyarsk.SetActive(false);
		finishYzhniy.SetActive(false);
		finishSeverniy.SetActive(false);
		finishPustosh.SetActive(false);
		finishBolota.SetActive(false);
		finishPribreghniy.SetActive(false);
		finishBronto.SetActive(false);
		goPribreghniy.SetActive(false);
		goBronto.SetActive(false);
		goPustosh2.SetActive(false);

	}

	public void ShowNovosibirsk ()
	{
		goBlizkiy.SetActive(false);
		goTomsk.SetActive(false);
		goKemerovo.SetActive(false);
		goOmsk.SetActive(false);
		goKrasnoyarsk.SetActive(false);
		goYzhniy.SetActive(false);
		goSeverniy.SetActive(false);
		goPustosh.SetActive(false);
		goBolota.SetActive(false);
		goBolota2.SetActive(false);
		goTayga.SetActive(false);
		finishTayga.SetActive(false);
		//BlizkiyPanelInfo.SetActive(false);
		//TomskPanelInfo.SetActive(false);
		//KemerovoPanelInfo.SetActive(false);
		//OmskPanelInfo.SetActive(false);
		//KrasnoyarskPanelInfo.SetActive(false);
		//YzhniyPanelInfo.SetActive(false);
		//SeverniyPanelInfo.SetActive(false);
		//PustoshPanelInfo.SetActive(false);
		//BolotaPanelInfo.SetActive(false);
		finishBlizkiy.SetActive(false);
		finishTomsk.SetActive(false);
		finishKemerovo.SetActive(false);
		finishOmsk.SetActive(false);
		finishKrasnoyarsk.SetActive(false);
		finishYzhniy.SetActive(false);
		finishSeverniy.SetActive(false);
		finishPustosh.SetActive(false);
		finishBolota.SetActive(false);
		finishPribreghniy.SetActive(false);
		finishBronto.SetActive(false);
		goPribreghniy.SetActive(false);
		goBronto.SetActive(false);
		goPustosh2.SetActive(false);
	}
	public void ShowBarnaul()
	{
		goStolica.SetActive(false);		
		goTomsk.SetActive(false);
		goKemerovo.SetActive(false);
		goOmsk.SetActive(false);
		goKrasnoyarsk.SetActive(false);
		goYzhniy.SetActive(false);
		goSeverniy.SetActive(false);
		goPustosh.SetActive(false);
		goBolota.SetActive(false);
		goBolota2.SetActive(false);
		goTayga.SetActive(false);
		finishTayga.SetActive(false);
		//StolicaPanelInfo.SetActive(false);
		//TomskPanelInfo.SetActive(false);
		//KemerovoPanelInfo.SetActive(false);
		//OmskPanelInfo.SetActive(false);
		//KrasnoyarskPanelInfo.SetActive(false);
		//YzhniyPanelInfo.SetActive(false);
		//SeverniyPanelInfo.SetActive(false);
		//PustoshPanelInfo.SetActive(false);
		//BolotaPanelInfo.SetActive(false);		
		finishStolica.SetActive(false);
		finishTomsk.SetActive(false);
		finishKemerovo.SetActive(false);
		finishOmsk.SetActive(false);
		finishKrasnoyarsk.SetActive(false);
		finishYzhniy.SetActive(false);
		finishSeverniy.SetActive(false);
		finishPustosh.SetActive(false);
		finishBolota.SetActive(false);
		finishPribreghniy.SetActive(false);
		finishBronto.SetActive(false);
		goPribreghniy.SetActive(false);
		goBronto.SetActive(false);
		goPustosh2.SetActive(false);
	}
	public void ShowTomsk()
	{
		goStolica.SetActive(false);		
		goBlizkiy.SetActive(false);
		goKemerovo.SetActive(false);
		goOmsk.SetActive(false);
		goKrasnoyarsk.SetActive(false);
		goYzhniy.SetActive(false);
		goSeverniy.SetActive(false);
		goPustosh.SetActive(false);
		goBolota.SetActive(false);
		goBolota2.SetActive(false);
		goTayga.SetActive(false);
		goSeverniy2.SetActive(false);
		finishTayga.SetActive(false);
		//StolicaPanelInfo.SetActive(false);
		//BlizkiyPanelInfo.SetActive(false);
		//KemerovoPanelInfo.SetActive(false);
		//OmskPanelInfo.SetActive(false);
		//KrasnoyarskPanelInfo.SetActive(false);
		//YzhniyPanelInfo.SetActive(false);
		//SeverniyPanelInfo.SetActive(false);
		//PustoshPanelInfo.SetActive(false);
		//BolotaPanelInfo.SetActive(false);		
		finishStolica.SetActive(false);
		finishBlizkiy.SetActive(false);
		finishKemerovo.SetActive(false);
		finishOmsk.SetActive(false);
		finishKrasnoyarsk.SetActive(false);
		finishYzhniy.SetActive(false);
		finishSeverniy.SetActive(false);
		finishPustosh.SetActive(false);
		finishBolota.SetActive(false);
		finishPribreghniy.SetActive(false);
		finishBronto.SetActive(false);
		goPribreghniy.SetActive(false);
		goBronto.SetActive(false);
		goPustosh2.SetActive(false);
	}
	public void ShowKemerovo()
	{
		goStolica.SetActive(false);		
		goBlizkiy.SetActive(false);
		goTomsk.SetActive(false);
		goOmsk.SetActive(false);
		goKrasnoyarsk.SetActive(false);
		goYzhniy.SetActive(false);
		goSeverniy.SetActive(false);
		goPustosh.SetActive(false);
		goBolota.SetActive(false);
		goBolota2.SetActive(false);
		goTayga.SetActive(false);
		finishTayga.SetActive(false);
		//StolicaPanelInfo.SetActive(false);
		//BlizkiyPanelInfo.SetActive(false);
		//TomskPanelInfo.SetActive(false);
		//OmskPanelInfo.SetActive(false);
		//KrasnoyarskPanelInfo.SetActive(false);
		//YzhniyPanelInfo.SetActive(false);
		//SeverniyPanelInfo.SetActive(false);
		//PustoshPanelInfo.SetActive(false);
		//BolotaPanelInfo.SetActive(false);		
		finishStolica.SetActive(false);
		finishBlizkiy.SetActive(false);
		finishTomsk.SetActive(false);
		finishOmsk.SetActive(false);
		finishKrasnoyarsk.SetActive(false);
		finishYzhniy.SetActive(false);
		finishSeverniy.SetActive(false);
		finishPustosh.SetActive(false);
		finishBolota.SetActive(false);
		finishPribreghniy.SetActive(false);
		finishBronto.SetActive(false);
		goPribreghniy.SetActive(false);
		goBronto.SetActive(false);
		goPustosh2.SetActive(false);
	}
	public void ShowOmsk()
	{
		goStolica.SetActive(false);		
		goBlizkiy.SetActive(false);
		goTomsk.SetActive(false);
		goKemerovo.SetActive(false);
		goKrasnoyarsk.SetActive(false);
		goYzhniy.SetActive(false);
		goSeverniy.SetActive(false);
		goPustosh.SetActive(false);
		goBolota.SetActive(false);
		goBolota2.SetActive(false);
		goTayga.SetActive(false);
		finishTayga.SetActive(false);
		//StolicaPanelInfo.SetActive(false);
		//BlizkiyPanelInfo.SetActive(false);
		//TomskPanelInfo.SetActive(false);
		//KemerovoPanelInfo.SetActive(false);
		//KrasnoyarskPanelInfo.SetActive(false);
		//YzhniyPanelInfo.SetActive(false);
		//SeverniyPanelInfo.SetActive(false);
		//PustoshPanelInfo.SetActive(false);
		//BolotaPanelInfo.SetActive(false);		
		finishStolica.SetActive(false);
		finishBlizkiy.SetActive(false);
		finishTomsk.SetActive(false);
		finishKemerovo.SetActive(false);
		finishKrasnoyarsk.SetActive(false);
		finishYzhniy.SetActive(false);
		finishSeverniy.SetActive(false);
		finishPustosh.SetActive(false);
		finishBolota.SetActive(false);
		finishPribreghniy.SetActive(false);
		finishBronto.SetActive(false);
		goPribreghniy.SetActive(false);
		goBronto.SetActive(false);
		goPustosh2.SetActive(false);
	}
	public void ShowKrasnoyarsk()
	{
		goStolica.SetActive(false);		
		goBlizkiy.SetActive(false);
		goTomsk.SetActive(false);
		goKemerovo.SetActive(false);
		goOmsk.SetActive(false);
		goYzhniy.SetActive(false);
		goSeverniy.SetActive(false);
		goPustosh.SetActive(false);
		goBolota.SetActive(false);
		goBolota2.SetActive(false);
		goTayga.SetActive(false);
		finishTayga.SetActive(false);
		//StolicaPanelInfo.SetActive(false);
		//BlizkiyPanelInfo.SetActive(false);
		//TomskPanelInfo.SetActive(false);
		//KemerovoPanelInfo.SetActive(false);
		//OmskPanelInfo.SetActive(false);
		//YzhniyPanelInfo.SetActive(false);
		//SeverniyPanelInfo.SetActive(false);
		//PustoshPanelInfo.SetActive(false);
		//BolotaPanelInfo.SetActive(false);		
		finishStolica.SetActive(false);
		finishBlizkiy.SetActive(false);
		finishTomsk.SetActive(false);
		finishKemerovo.SetActive(false);
		finishOmsk.SetActive(false);
		finishYzhniy.SetActive(false);
		finishSeverniy.SetActive(false);
		finishPustosh.SetActive(false);
		finishBolota.SetActive(false);
		finishPribreghniy.SetActive(false);
		finishBronto.SetActive(false);
		goPribreghniy.SetActive(false);
		goBronto.SetActive(false);
		goPustosh2.SetActive(false);
	}
	//public void ShowPribreghniy()
	//{
	//	finishStolica.SetActive(false);
	//	finishBlizkiy.SetActive(false);
	//	finishTomsk.SetActive(false);
	//	finishKemerovo.SetActive(false);
	//	finishOmsk.SetActive(false);
	//	finishKrasnoyarsk.SetActive(false);
	//	finishYzhniy.SetActive(false);
	//	finishSeverniy.SetActive(false);
	//	finishPustosh.SetActive(false);
	//	finishBolota.SetActive(false);
	//	goStolica.SetActive(false);
	//	goBlizkiy.SetActive(false);
	//	goTomsk.SetActive(false);
	//	goKemerovo.SetActive(false);
	//	goOmsk.SetActive(false);
	//	goKrasnoyarsk.SetActive(false);
	//	goYzhniy.SetActive(false);
	//	goSeverniy.SetActive(false);
	//	goPustosh.SetActive(false);
	//  goTayga.SetActive(false);
	//	finishTayga.SetActive(false);
	//	//StolicaPanelInfo.SetActive(false);
	//	//BarnaulPanelInfo.SetActive(false);
	//	//TomskPanelInfo.SetActive(false);
	//	//KemerovoPanelInfo.SetActive(false);
	//	//OmskPanelInfo.SetActive(false);
	//	//KrasnoyarskPanelInfo.SetActive(false);
	//	//YzhniyPanelInfo.SetActive(false);
	//	//SeverniyPanelInfo.SetActive(false);
	//	//PustoshPanelInfo.SetActive(false);
	//	//BolotaPanelInfo.SetActive(false);
	//	goBolota.SetActive(false);
	//	//finishPribreghniy.SetActive(false);
	//	finishBronto.SetActive(false);
	//	//goPribreghniy.SetActive(false);
	//	goBronto.SetActive(false);
	//	goPustosh2.SetActive(false);
	//}
	public void ShowYzhniy()
	{
		goStolica.SetActive(false);		
		goBlizkiy.SetActive(false);
		goTomsk.SetActive(false);
		goKemerovo.SetActive(false);
		goOmsk.SetActive(false);
		goKrasnoyarsk.SetActive(false);
		goSeverniy.SetActive(false);
		goPustosh.SetActive(false);
		goBolota.SetActive(false);
		goBolota2.SetActive(false);
		goTayga.SetActive(false);
		finishTayga.SetActive(false);
		//StolicaPanelInfo.SetActive(false);
		//BlizkiyPanelInfo.SetActive(false);
		//TomskPanelInfo.SetActive(false);
		//KemerovoPanelInfo.SetActive(false);
		//OmskPanelInfo.SetActive(false);
		//KrasnoyarskPanelInfo.SetActive(false);
		//SeverniyPanelInfo.SetActive(false);
		//PustoshPanelInfo.SetActive(false);
		//BolotaPanelInfo.SetActive(false);		
		finishStolica.SetActive(false);
		finishBlizkiy.SetActive(false);
		finishTomsk.SetActive(false);
		finishKemerovo.SetActive(false);
		finishOmsk.SetActive(false);
		finishKrasnoyarsk.SetActive(false);
		finishSeverniy.SetActive(false);
		finishPustosh.SetActive(false);
		finishBolota.SetActive(false);
		finishPribreghniy.SetActive(false);
		finishBronto.SetActive(false);
		goPribreghniy.SetActive(false);
		goBronto.SetActive(false);
		goPustosh2.SetActive(false);
	}
	public void ShowSeverniy()
	{
		goStolica.SetActive(false);		
		goBlizkiy.SetActive(false);
		goTomsk.SetActive(false);
		goKemerovo.SetActive(false);
		goOmsk.SetActive(false);
		goKrasnoyarsk.SetActive(false);
		goYzhniy.SetActive(false);
		goPustosh.SetActive(false);
		goBolota.SetActive(false);
		goBolota2.SetActive(false);
		goTayga.SetActive(false);
		finishTayga.SetActive(false);
		//StolicaPanelInfo.SetActive(false);
		//BlizkiyPanelInfo.SetActive(false);
		//TomskPanelInfo.SetActive(false);
		//KemerovoPanelInfo.SetActive(false);
		//OmskPanelInfo.SetActive(false);
		//KrasnoyarskPanelInfo.SetActive(false);
		//YzhniyPanelInfo.SetActive(false);
		//PustoshPanelInfo.SetActive(false);
		//BolotaPanelInfo.SetActive(false);		
		finishStolica.SetActive(false);
		finishBlizkiy.SetActive(false);
		finishTomsk.SetActive(false);
		finishKemerovo.SetActive(false);
		finishOmsk.SetActive(false);
		finishKrasnoyarsk.SetActive(false);
		finishYzhniy.SetActive(false);
		finishPustosh.SetActive(false);
		finishBolota.SetActive(false);
		finishPribreghniy.SetActive(false);
		finishBronto.SetActive(false);
		goPribreghniy.SetActive(false);
		goBronto.SetActive(false);
		goPustosh2.SetActive(false);
	}
	public void ShowPustosh()
	{
		goStolica.SetActive(false);		
		goBlizkiy.SetActive(false);
		goTomsk.SetActive(false);
		goKemerovo.SetActive(false);
		goOmsk.SetActive(false);
		goKrasnoyarsk.SetActive(false);
		goYzhniy.SetActive(false);
		goSeverniy.SetActive(false);
		goBolota.SetActive(false);
		goBolota2.SetActive(false);
		goTayga.SetActive(false);
		finishTayga.SetActive(false);
		//StolicaPanelInfo.SetActive(false);
		//BlizkiyPanelInfo.SetActive(false);
		//TomskPanelInfo.SetActive(false);
		//KemerovoPanelInfo.SetActive(false);
		//OmskPanelInfo.SetActive(false);
		//KrasnoyarskPanelInfo.SetActive(false);
		//YzhniyPanelInfo.SetActive(false);
		//SeverniyPanelInfo.SetActive(false);
		//BolotaPanelInfo.SetActive(false);		
		finishStolica.SetActive(false);
		finishBlizkiy.SetActive(false);
		finishTomsk.SetActive(false);
		finishKemerovo.SetActive(false);
		finishOmsk.SetActive(false);
		finishKrasnoyarsk.SetActive(false);
		finishYzhniy.SetActive(false);
		finishSeverniy.SetActive(false);
		finishBolota.SetActive(false);
		finishPribreghniy.SetActive(false);
		finishBronto.SetActive(false);
		goPribreghniy.SetActive(false);
		goBronto.SetActive(false);
		goPustosh2.SetActive(false);
	}
	public void ShowBolota()
	{
		goStolica.SetActive(false);		
		goBlizkiy.SetActive(false);
		goTomsk.SetActive(false);
		goKemerovo.SetActive(false);
		goOmsk.SetActive(false);
		goKrasnoyarsk.SetActive(false);
		goYzhniy.SetActive(false);
		goSeverniy.SetActive(false);
		goPustosh.SetActive(false);
		goBolota.SetActive(false);
		goBolota2.SetActive(false);
		goTayga.SetActive(false);
		finishTayga.SetActive(false);
		//StolicaPanelInfo.SetActive(false);
		//BlizkiyPanelInfo.SetActive(false);
		//TomskPanelInfo.SetActive(false);
		//KemerovoPanelInfo.SetActive(false);
		//OmskPanelInfo.SetActive(false);
		//KrasnoyarskPanelInfo.SetActive(false);
		//YzhniyPanelInfo.SetActive(false);
		//SeverniyPanelInfo.SetActive(false);
		//PustoshPanelInfo.SetActive(false);
		finishStolica.SetActive(false);
		finishBlizkiy.SetActive(false);
		finishTomsk.SetActive(false);
		finishKemerovo.SetActive(false);
		finishOmsk.SetActive(false);
		finishKrasnoyarsk.SetActive(false);
		finishYzhniy.SetActive(false);
		finishSeverniy.SetActive(false);
		finishPustosh.SetActive(false);
		finishPribreghniy.SetActive(false);
		finishBronto.SetActive(false);
		goPribreghniy.SetActive(false);
		goBronto.SetActive(false);
		goPustosh2.SetActive(false);
	}
	public void ShowPribreghniy()
	{
		finishStolica.SetActive(false);
	    finishBlizkiy.SetActive(false);
	    finishTomsk.SetActive(false);
	    finishKemerovo.SetActive(false);
	    finishOmsk.SetActive(false);
	    finishKrasnoyarsk.SetActive(false);
	    finishYzhniy.SetActive(false);
	    finishSeverniy.SetActive(false);
	    finishPustosh.SetActive(false);
	    finishBolota.SetActive(false);
	    goStolica.SetActive(false);		
		goBlizkiy.SetActive(false);
		goTomsk.SetActive(false);
		goKemerovo.SetActive(false);
		goOmsk.SetActive(false);
		goKrasnoyarsk.SetActive(false);
		goYzhniy.SetActive(false);
		goSeverniy.SetActive(false);
		goPustosh.SetActive(false);
		goBolota.SetActive(false);
		goBolota2.SetActive(false);
		goTayga.SetActive(false);
		finishTayga.SetActive(false);
		//StolicaPanelInfo.SetActive(false);
		//BarnaulPanelInfo.SetActive(false);
		//TomskPanelInfo.SetActive(false);
		//KemerovoPanelInfo.SetActive(false);
		//OmskPanelInfo.SetActive(false);
		//KrasnoyarskPanelInfo.SetActive(false);
		//YzhniyPanelInfo.SetActive(false);
		//SeverniyPanelInfo.SetActive(false);
		//PustoshPanelInfo.SetActive(false);
		//BolotaPanelInfo.SetActive(false);		
		//finishPribreghniy.SetActive(false);
		finishBronto.SetActive(false);
		//goPribreghniy.SetActive(false);
		goBronto.SetActive(false);
		goPustosh2.SetActive(false);
	}
	public void ShowBronto()
	{
		finishStolica.SetActive(false);
		finishBlizkiy.SetActive(false);
		finishTomsk.SetActive(false);
		finishKemerovo.SetActive(false);
		finishOmsk.SetActive(false);
		finishKrasnoyarsk.SetActive(false);
		finishYzhniy.SetActive(false);
		finishSeverniy.SetActive(false);
		finishPustosh.SetActive(false);
		finishBolota.SetActive(false);
		goStolica.SetActive(false);
		goBlizkiy.SetActive(false);
		goTomsk.SetActive(false);
		goKemerovo.SetActive(false);
		goOmsk.SetActive(false);
		goKrasnoyarsk.SetActive(false);
		goYzhniy.SetActive(false);
		goSeverniy.SetActive(false);
		goPustosh.SetActive(false);
		goBolota.SetActive(false);
		goBolota2.SetActive(false);
		goTayga.SetActive(false);
		finishTayga.SetActive(false);
		//StolicaPanelInfo.SetActive(false);
		//BarnaulPanelInfo.SetActive(false);
		//TomskPanelInfo.SetActive(false);
		//KemerovoPanelInfo.SetActive(false);
		//OmskPanelInfo.SetActive(false);
		//KrasnoyarskPanelInfo.SetActive(false);
		//YzhniyPanelInfo.SetActive(false);
		//SeverniyPanelInfo.SetActive(false);
		//PustoshPanelInfo.SetActive(false);
		//BolotaPanelInfo.SetActive(false);		
		finishPribreghniy.SetActive(false);
		//finishBronto.SetActive(false);
		goPribreghniy.SetActive(false);
		//goBronto.SetActive(false);
		goPustosh2.SetActive(false);
	}
	public void ShowTayga()
	{
		finishStolica.SetActive(false);
		finishBlizkiy.SetActive(false);
		finishTomsk.SetActive(false);
		finishKemerovo.SetActive(false);
		finishOmsk.SetActive(false);
		finishKrasnoyarsk.SetActive(false);
		finishYzhniy.SetActive(false);
		finishSeverniy.SetActive(false);
		finishPustosh.SetActive(false);
		finishBolota.SetActive(false);
		goStolica.SetActive(false);
		goBlizkiy.SetActive(false);
		goTomsk.SetActive(false);
		goKemerovo.SetActive(false);
		goOmsk.SetActive(false);
		goKrasnoyarsk.SetActive(false);
		goYzhniy.SetActive(false);
		goSeverniy.SetActive(false);
		goPustosh.SetActive(false);
		goTayga.SetActive(false);
		finishTayga.SetActive(false);
		//StolicaPanelInfo.SetActive(false);
		//BarnaulPanelInfo.SetActive(false);
		//TomskPanelInfo.SetActive(false);
		//KemerovoPanelInfo.SetActive(false);
		//OmskPanelInfo.SetActive(false);
		//KrasnoyarskPanelInfo.SetActive(false);
		//YzhniyPanelInfo.SetActive(false);
		//SeverniyPanelInfo.SetActive(false);
		//PustoshPanelInfo.SetActive(false);
		//BolotaPanelInfo.SetActive(false);
		goBolota.SetActive(false);
		finishPribreghniy.SetActive(false);
		finishBronto.SetActive(false);
		goPribreghniy.SetActive(false);
		goBronto.SetActive(false);
		goPustosh2.SetActive(false);
	}

	//кнопки которые висят на грузах - функции


	//методы при нажатии на кнопку финиш (с городом)
	public void PlayStolica() {
		Main.ContrGruz = 0;
		//StolicaPanelInfo.SetActive(true);
		if (nameCity == "BLIZKIY") { goBlizkiy.SetActive(true); }
		if (nameCity == "OZERNIY") { goTomsk.SetActive(true); }
		if (nameCity == "LESNOY") { goKemerovo.SetActive(true); }
		if (nameCity == "GORNIY") { goOmsk.SetActive(true); }
		finishStolica.SetActive(true);
		PanelInfo.SetActive (true);
		switch (nameCity) {
		case "STOLICA":
			break;
		case "BLIZKIY":
			rasstoyanie = 259;
			way = 5;
			break;
		case "OZERNIY":
			rasstoyanie = 342;
			way = 7;
			break;
		case "LESNOY":
			rasstoyanie = 238;
			way = 9;
			break;
		case "GORNIY":
			rasstoyanie = 542;
			way = 11;
			break;
        case "DALYNIY":
            break;
		case "SEVERNIY":			
			break;
		case "PUSTOSH":			
			break;
		case "BOLOTA":            
            break;
		case "PRIBREGHNIY":
				break;
		case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzStolica * carrying;
		costText.text = cost.ToString("0 " + "R ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString ("0 " + "П ");
	}
	public void PlayStolicaC()
	{
		Main.ContrGruz = 1;
		//StolicaPanelInfo.SetActive(true);
		if (nameCity == "BLIZKIY") { goBlizkiy.SetActive(true); }
		if (nameCity == "OZERNIY") { goTomsk.SetActive(true); }
		if (nameCity == "LESNOY") { goKemerovo.SetActive(true); }
		if (nameCity == "GORNIY") { goOmsk.SetActive(true); }
		finishStolica.SetActive(true);
		PanelInfo.SetActive(true);
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				rasstoyanie = 259;
				way = 5;
				break;
			case "OZERNIY":
				rasstoyanie = 342;
				way = 7;
				break;
			case "LESNOY":
				rasstoyanie = 238;
				way = 9;
				break;
			case "GORNIY":
				rasstoyanie = 542;
				way = 11;
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzStolicaC * carrying;
		costText.text = cost.ToString("0 " + "R ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayStolicaZ()
	{
		Main.ContrGruz = 0;
		//StolicaPanelInfo.SetActive(true);
		if (nameCity == "BLIZKIY") { goBlizkiy.SetActive(true); }
		if (nameCity == "OZERNIY") { goTomsk.SetActive(true); }
		if (nameCity == "LESNOY") { goKemerovo.SetActive(true); }
		if (nameCity == "GORNIY") { goOmsk.SetActive(true); }
		finishStolica.SetActive(true);
		PanelInfo.SetActive(true);
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				rasstoyanie = 259;
				way = 5;
				break;
			case "OZERNIY":
				rasstoyanie = 342;
				way = 7;
				break;
			case "LESNOY":
				rasstoyanie = 238;
				way = 9;
				break;
			case "GORNIY":
				rasstoyanie = 542;
				way = 11;
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzStolicaZ * carrying;
		costText.text = cost.ToString("0 " + "R ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	//Blizkiy
	public void PlayBarnaul() {
		Main.ContrGruz = 0;
		//BlizkiyPanelInfo.SetActive(true);
		if (nameCity == "STOLICA") { goBlizkiy.SetActive(true); }
		if (nameCity == "PUSTOSH") { goPustosh.SetActive(true); }
		if (nameCity == "PRIBREGHNIY") { goPribreghniy.SetActive(true); }
		finishBlizkiy.SetActive(true);
		PanelInfo.SetActive(true);
		switch (nameCity)
		{
			case "STOLICA":
				rasstoyanie = 259;
				way = 1;
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":				
				break;
			case "LESNOY":				
				break;
			case "GORNIY":				
				break;
			case "DALYNIY":				
				break;
			case "SEVERNIY":				
				break;
			case "PUSTOSH":
				rasstoyanie = 686;
				way = 15;
				break;
			case "BOLOTA":				
				break;
			case "PRIBREGHNIY":
				rasstoyanie = 275;
				way = 19;
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzBlizkiy * carrying;
		costText.text = cost.ToString("0 "+"R ");
		//pgBarnaul.text = priceGruzBarnaul.ToString("0.0 "+"R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 "+"KM ");
		carryingText.text = carrying.ToString ("0 "+"П ");
		
	}
	public void PlayBarnaulC()
	{
		Main.ContrGruz = 1;
		//BlizkiyPanelInfo.SetActive(true);
		if (nameCity == "STOLICA") { goBlizkiy.SetActive(true); }
		if (nameCity == "PUSTOSH") { goPustosh.SetActive(true); }
		if (nameCity == "PRIBREGHNIY") { goPribreghniy.SetActive(true); }
		finishBlizkiy.SetActive(true);
		PanelInfo.SetActive(true);
		switch (nameCity)
		{
			case "STOLICA":
				rasstoyanie = 259;
				way = 1;
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				rasstoyanie = 686;
				way = 15;
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				rasstoyanie = 275;
				way = 19;
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzBlizkiyC * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgBarnaul.text = priceGruzBarnaul.ToString("0.0 "+"R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayBarnaulZ()
	{
		Main.ContrGruz = 0;
		//BlizkiyPanelInfo.SetActive(true);
		if (nameCity == "STOLICA") { goBlizkiy.SetActive(true); }
		if (nameCity == "PUSTOSH") { goPustosh.SetActive(true); }
		if (nameCity == "PRIBREGHNIY") { goPribreghniy.SetActive(true); }
		finishBlizkiy.SetActive(true);
		PanelInfo.SetActive(true);
		switch (nameCity)
		{
			case "STOLICA":
				rasstoyanie = 259;
				way = 1;
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				rasstoyanie = 686;
				way = 15;
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				rasstoyanie = 275;
				way = 19;
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzBlizkiyZ * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgBarnaul.text = priceGruzBarnaul.ToString("0.0 "+"R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	//Ozersk
	public void PlayTomsk () {
		Main.ContrGruz = 0;
		//TomskPanelInfo.SetActive(true);
		if (nameCity == "STOLICA") { goTomsk.SetActive(true); }
		if (nameCity == "SEVERNIY") { goSeverniy.SetActive(true); }
		if (nameCity == "BOLOTA") { goBolota2.SetActive(true); }
		finishTomsk.SetActive(true);
		PanelInfo.SetActive(true);
		switch (nameCity)
		{
			case "STOLICA":
				rasstoyanie = 342;
				way = 2;
				break;
			case "BLIZKIY":				
				break;
			case "OZERNIY":
				break;
			case "LESNOY":				
				break;
			case "GORNIY":				
				break;
			case "DALYNIY":				
				break;
			case "SEVERNIY":
				rasstoyanie = 379;
				way = 14;
				break;
			case "PUSTOSH":				
				break;
			case "BOLOTA":
				rasstoyanie = 633;
				way = 23;
				break;
			case "PRIBREGHNIY":				
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzTomsk * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgTomsk.text = priceGruzTomsk.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayTomskC()
	{
		Main.ContrGruz = 1;
		//TomskPanelInfo.SetActive(true);
		if (nameCity == "STOLICA") { goTomsk.SetActive(true); }
		if (nameCity == "SEVERNIY") { goSeverniy.SetActive(true); }
		if (nameCity == "BOLOTA") { goBolota2.SetActive(true); }
		finishTomsk.SetActive(true);
		PanelInfo.SetActive(true);
		switch (nameCity)
		{
			case "STOLICA":
				rasstoyanie = 342;
				way = 2;
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				rasstoyanie = 379;
				way = 14;
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				rasstoyanie = 633;
				way = 24;
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzTomskC * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgTomsk.text = priceGruzTomsk.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayTomskZ()
	{
		Main.ContrGruz = 0;
		//TomskPanelInfo.SetActive(true);
		if (nameCity == "STOLICA") { goTomsk.SetActive(true); }
		if (nameCity == "SEVERNIY") { goSeverniy.SetActive(true); }
		if (nameCity == "BOLOTA") { goBolota2.SetActive(true); }
		finishTomsk.SetActive(true);
		PanelInfo.SetActive(true);
		switch (nameCity)
		{
			case "STOLICA":
				rasstoyanie = 342;
				way = 2;
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				rasstoyanie = 379;
				way = 14;
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				rasstoyanie = 633;
				way = 24;
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzTomskZ * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgTomsk.text = priceGruzTomsk.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	//Lesnoe
	public void PlayKemerovo () {
		Main.ContrGruz = 0;
		//KemerovoPanelInfo.SetActive(true);
		PanelInfo.SetActive (true);
		finishKemerovo.SetActive(true);
		if (nameCity == "STOLICA") { goKemerovo.SetActive(true); }
		if (nameCity == "DALYNIY") { goKrasnoyarsk.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				rasstoyanie = 238;
				way = 3;
				break;
			case "BLIZKIY":				
				break;
			case "OZERNIY":				
				break;
			case "LESNOY":
				break;
			case "GORNIY":				
				break;
			case "DALYNIY":
				rasstoyanie = 449;
				way = 12;
				break;
			case "SEVERNIY":				
				break;
			case "PUSTOSH":				
				break;
			case "BOLOTA":				
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzKemerovo * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgKemerovo.text = priceGruzKemerovo.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayKemerovoC()
	{
		Main.ContrGruz = 1;
		//KemerovoPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishKemerovo.SetActive(true);
		if (nameCity == "STOLICA") { goKemerovo.SetActive(true); }
		if (nameCity == "DALYNIY") { goKrasnoyarsk.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				rasstoyanie = 238;
				way = 3;
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				rasstoyanie = 449;
				way = 12;
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzKemerovoC * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgKemerovo.text = priceGruzKemerovo.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayKemerovoZ()
	{
		Main.ContrGruz = 0;
		//KemerovoPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishKemerovo.SetActive(true);
		if (nameCity == "STOLICA") { goKemerovo.SetActive(true); }
		if (nameCity == "DALYNIY") { goKrasnoyarsk.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				rasstoyanie = 238;
				way = 3;
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				rasstoyanie = 449;
				way = 12;
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzKemerovoZ * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgKemerovo.text = priceGruzKemerovo.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	// Gorniy
	public void PlayOmsk () {
		Main.ContrGruz = 0;
		//OmskPanelInfo.SetActive(true);
		PanelInfo.SetActive (true);
		finishOmsk.SetActive(true);
		if (nameCity == "STOLICA") { goOmsk.SetActive(true); }
		if (nameCity == "TAYGA") { goTayga.SetActive(true); }		
		switch (nameCity)
		{
			case "STOLICA":
				rasstoyanie = 542;
				way = 4;
				break;
			case "BLIZKIY":				
				break;
			case "OZERNIY":				
				break;
			case "LESNOY":				
				break;
			case "GORNIY":
				break;
			case "DALYNIY":				
				break;
			case "SEVERNIY":				
				break;
			case "PUSTOSH":				
				break;
			case "BOLOTA":				
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				rasstoyanie = 324;
				way = 27;
				break;
		}
		cost = rasstoyanie * (priceGruzOmsk * 1f) * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgOmsk.text = priceGruzOmsk.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayOmskC()
	{
		Main.ContrGruz = 1;
		//OmskPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishOmsk.SetActive(true);
		if (nameCity == "STOLICA") { goOmsk.SetActive(true); }
		if (nameCity == "TAYGA") { goTayga.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				rasstoyanie = 542;
				way = 4;
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				rasstoyanie = 324;
				way = 27;
				break;
		}
		cost = rasstoyanie * (priceGruzOmskC * 1f) * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgOmsk.text = priceGruzOmsk.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayOmskZ()
	{
		Main.ContrGruz = 0;
		//OmskPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishOmsk.SetActive(true);
		if (nameCity == "STOLICA") { goOmsk.SetActive(true); }
		if (nameCity == "TAYGA") { goTayga.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				rasstoyanie = 542;
				way = 4;
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				rasstoyanie = 324;
				way = 27;
				break;
		}
		cost = rasstoyanie * priceGruzOmskZ * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgOmsk.text = priceGruzOmsk.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	// Dalyniy
	public void PlayKrasnoyarsk () {
		Main.ContrGruz = 0;
		//KrasnoyarskPanelInfo.SetActive (true);
		PanelInfo.SetActive (true);
		finishKrasnoyarsk.SetActive(true);
		if (nameCity == "LESNOY") { goKrasnoyarsk.SetActive(true); }
		if (nameCity == "BOLOTA") { goBolota.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":				
				break;
			case "BLIZKIY":				
				break;
			case "OZERNIY":				
				break;
			case "LESNOY":
				rasstoyanie = 449;
				way = 10;
				break;
			case "GORNIY":				
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":				
				break;
			case "PUSTOSH":				
				break;
			case "BOLOTA":
				rasstoyanie = 180;
				way = 16;
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * (priceGruzKrasnoyarsk * 1f) * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgKrasnoyarsk.text = priceGruzKrasnoyarsk.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayKrasnoyarskC()
	{
		Main.ContrGruz = 1;
		//KrasnoyarskPanelInfo.SetActive (true);
		PanelInfo.SetActive(true);
		finishKrasnoyarsk.SetActive(true);
		if (nameCity == "LESNOY") { goKrasnoyarsk.SetActive(true); }
		if (nameCity == "BOLOTA") { goBolota.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				rasstoyanie = 449;
				way = 10;
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				rasstoyanie = 180;
				way = 16;
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzKrasnoyarskC * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgKrasnoyarsk.text = priceGruzKrasnoyarsk.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayKrasnoyarskZ()
	{
		Main.ContrGruz = 0;
		//KrasnoyarskPanelInfo.SetActive (true);
		PanelInfo.SetActive(true);
		finishKrasnoyarsk.SetActive(true);
		if (nameCity == "LESNOY") { goKrasnoyarsk.SetActive(true); }
		if (nameCity == "BOLOTA") { goBolota.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				rasstoyanie = 449;
				way = 10;
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				rasstoyanie = 180;
				way = 16;
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzKrasnoyarskZ * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgKrasnoyarsk.text = priceGruzKrasnoyarsk.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	//Bolota
	public void PlayBolota()
	{
		Main.ContrGruz = 0;
		//BolotaPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishBolota.SetActive(true);
		if (nameCity == "DALYNIY") { goBolota.SetActive(true); }
		if (nameCity == "OZERNIY") { goBolota2.SetActive(true); }		
		switch (nameCity)
		{
			case "STOLICA":				
				break;
			case "BLIZKIY":				
				break;
			case "OZERNIY":
				rasstoyanie = 633;
				way = 24;
				break;
			case "LESNOY":				
				break;
			case "GORNIY":				
				break;
			case "DALYNIY":
				rasstoyanie = 180;
				way = 13;
				break;
			case "SEVERNIY":				
				break;
			case "PUSTOSH":				
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * (priceGruzBolota * 1f) * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgYzhniy.text = priceGruzYzhniy.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayBolotaC()
	{
		Main.ContrGruz = 1;
		//BolotaPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishBolota.SetActive(true);
		if (nameCity == "DALYNIY") { goBolota.SetActive(true); }
		if (nameCity == "OZERNIY") { goBolota2.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				rasstoyanie = 633;
				way = 24;
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				rasstoyanie = 180;
				way = 13;
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzBolotaC * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgYzhniy.text = priceGruzYzhniy.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayBolotaZ()
	{
		Main.ContrGruz = 0;
		//BolotaPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishBolota.SetActive(true);
		if (nameCity == "DALYNIY") { goBolota.SetActive(true); }
		if (nameCity == "OZERNIY") { goBolota2.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				rasstoyanie = 633;
				way = 24;
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				rasstoyanie = 180;
				way = 13;
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzBolotaZ * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgYzhniy.text = priceGruzYzhniy.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	//Severniy
	public void PlaySeverniy()
	{
		Main.ContrGruz = 0;
		//SeverniyPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishSeverniy.SetActive(true);
		if (nameCity == "TAYGA") { goSeverniy2.SetActive(true); }
		if (nameCity == "OZERNIY") { goSeverniy.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":				
				break;
			case "BLIZKIY":				
				break;
			case "OZERNIY":
				rasstoyanie = 379;
				way = 8;
				break;
			case "LESNOY":				
				break;
			case "GORNIY":				
				break;
			case "DALYNIY":				
				break;
			case "SEVERNIY":				
				break;
			case "PUSTOSH":				
				break;
			case "BOLOTA":				
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				rasstoyanie = 589;
				way = 28;
				break;
		}
		cost = rasstoyanie * (priceGruzSeverniy * 1f) * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgSeverniy.text = priceGruzSeverniy.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlaySeverniyC()
	{
		Main.ContrGruz = 1;
		//SeverniyPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishSeverniy.SetActive(true);
		if (nameCity == "TAYGA") { goSeverniy2.SetActive(true); }
		if (nameCity == "OZERNIY") { goSeverniy.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				rasstoyanie = 379;
				way = 8;
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				rasstoyanie = 589;
				way = 28;
				break;
		}
		cost = rasstoyanie * priceGruzSeverniyC * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgSeverniy.text = priceGruzSeverniy.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlaySeverniyZ()
	{
		Main.ContrGruz = 0;
		//SeverniyPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishSeverniy.SetActive(true);
		if (nameCity == "TAYGA") { goSeverniy2.SetActive(true); }
		if (nameCity == "OZERNIY") { goSeverniy.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				rasstoyanie = 379;
				way = 8;
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				rasstoyanie = 589;
				way = 28;
				break;
		}
		cost = rasstoyanie * priceGruzSeverniyZ * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgSeverniy.text = priceGruzSeverniy.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	//Pustosh
	public void PlayPustosh()
	{
		Main.ContrGruz = 0;
		//PustoshPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishPustosh.SetActive(true);
		if (nameCity == "BLIZKIY") { goPustosh.SetActive(true); }
		if (nameCity == "BRONTO") { goPustosh2.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":				
				break;
			case "BLIZKIY":
				rasstoyanie = 686;
				way = 6;
				break;
			case "OZERNIY":				
				break;
			case "LESNOY":				
				break;
			case "GORNIY":				
				break;
			case "DALYNIY":				
				break;
			case "SEVERNIY":				
				break;
			case "PUSTOSH":				
				break;
			case "BOLOTA":				
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				rasstoyanie = 307;
				way = 21;
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzPustosh * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgPustosh.text = priceGruzPustosh.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayPustoshC()
	{
		Main.ContrGruz = 1;
		//PustoshPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishPustosh.SetActive(true);
		if (nameCity == "BLIZKIY") { goPustosh.SetActive(true); }
		if (nameCity == "BRONTO") { goPustosh2.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				rasstoyanie = 686;
				way = 6;
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				rasstoyanie = 307;
				way = 21;
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzPustoshC * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgPustosh.text = priceGruzPustosh.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayPustoshZ()
	{
		Main.ContrGruz = 0;
		//PustoshPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishPustosh.SetActive(true);
		if (nameCity == "BLIZKIY") { goPustosh.SetActive(true); }
		if (nameCity == "BRONTO") { goPustosh2.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				rasstoyanie = 686;
				way = 6;
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				rasstoyanie = 307;
				way = 21;
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzPustoshZ * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgPustosh.text = priceGruzPustosh.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	//Pribreghniy
	public void PlayPribreghniy()
	{
		Main.ContrGruz = 0;
		//PustoshPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishPribreghniy.SetActive(true);
		if (nameCity == "BLIZKIY") { goPribreghniy.SetActive(true); }
		if (nameCity == "BRONTO") { goBronto.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				rasstoyanie = 275;
				way = 17;
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				rasstoyanie = 471;
				way = 22;
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzPribreghniy * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgPustosh.text = priceGruzPustosh.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayPribreghniyC()
	{
		Main.ContrGruz = 1;
		//PustoshPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishPribreghniy.SetActive(true);
		if (nameCity == "BLIZKIY") { goPribreghniy.SetActive(true); }
		if (nameCity == "BRONTO") { goBronto.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				rasstoyanie = 275;
				way = 17;
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				rasstoyanie = 471;
				way = 22;
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzPribreghniyC * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgPustosh.text = priceGruzPustosh.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayPribreghniyZ()
	{
		Main.ContrGruz = 0;
		//PustoshPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishPribreghniy.SetActive(true);
		if (nameCity == "BLIZKIY") { goPribreghniy.SetActive(true); }
		if (nameCity == "BRONTO") { goBronto.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				rasstoyanie = 275;
				way = 17;
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				rasstoyanie = 471;
				way = 22;
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzPribreghniyZ * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgPustosh.text = priceGruzPustosh.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	//Bronto
	public void PlayBronto()
	{
		Main.ContrGruz = 0;
		//PustoshPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishBronto.SetActive(true);
		if (nameCity == "PUSTOSH") { goPustosh2.SetActive(true); }
		if (nameCity == "PRIBREGHNIY") { goBronto.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":				
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				rasstoyanie = 307;
				way = 18;
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				rasstoyanie = 471;
				way = 20;
				break;
			case "BRONTO":				
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzBronto * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgPustosh.text = priceGruzPustosh.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");	
	}
	public void PlayBrontoC()
	{
		Main.ContrGruz = 1;
		//PustoshPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishBronto.SetActive(true);
		if (nameCity == "PUSTOSH") { goPustosh2.SetActive(true); }
		if (nameCity == "PRIBREGHNIY") { goBronto.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				rasstoyanie = 307;
				way = 18;
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				rasstoyanie = 471;
				way = 20;
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzBrontoC * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgPustosh.text = priceGruzPustosh.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayBrontoZ()
	{
		Main.ContrGruz = 0;
		//PustoshPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishBronto.SetActive(true);
		if (nameCity == "PUSTOSH") { goPustosh2.SetActive(true); }
		if (nameCity == "PRIBREGHNIY") { goBronto.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				break;
			case "PUSTOSH":
				rasstoyanie = 307;
				way = 18;
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				rasstoyanie = 471;
				way = 20;
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzBrontoZ * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgPustosh.text = priceGruzPustosh.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	//Tayga
	public void PlayTayga()
	{
		Main.ContrGruz = 0;
		//PustoshPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishTayga.SetActive(true);
		if (nameCity == "GORNIY") { goTayga.SetActive(true); }
		if (nameCity == "SEVERNIY") { goSeverniy2.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				rasstoyanie = 324;
				way = 25;
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				rasstoyanie = 589;
				way = 26;
				break;
			case "PUSTOSH":				
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":				
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzTayga * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgPustosh.text = priceGruzPustosh.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayTaygaC()
	{
		Main.ContrGruz = 1;
		//PustoshPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishTayga.SetActive(true);
		if (nameCity == "GORNIY") { goTayga.SetActive(true); }
		if (nameCity == "SEVERNIY") { goSeverniy2.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				rasstoyanie = 324;
				way = 25;
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				rasstoyanie = 589;
				way = 26;
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzTaygaC * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgPustosh.text = priceGruzPustosh.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	public void PlayTaygaZ()
	{
		Main.ContrGruz = 0;
		//PustoshPanelInfo.SetActive(true);
		PanelInfo.SetActive(true);
		finishTayga.SetActive(true);
		if (nameCity == "GORNIY") { goTayga.SetActive(true); }
		if (nameCity == "SEVERNIY") { goSeverniy2.SetActive(true); }
		switch (nameCity)
		{
			case "STOLICA":
				break;
			case "BLIZKIY":
				break;
			case "OZERNIY":
				break;
			case "LESNOY":
				break;
			case "GORNIY":
				rasstoyanie = 324;
				way = 25;
				break;
			case "DALYNIY":
				break;
			case "SEVERNIY":
				rasstoyanie = 589;
				way = 26;
				break;
			case "PUSTOSH":
				break;
			case "BOLOTA":
				break;
			case "PRIBREGHNIY":
				break;
			case "BRONTO":
				break;
			case "TAYGA":
				break;
		}
		cost = rasstoyanie * priceGruzTaygaZ * carrying;
		costText.text = cost.ToString("0 " + "R ");
		//pgPustosh.text = priceGruzPustosh.ToString("0.0 " + "R ЗА КМ");
		rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
		carryingText.text = carrying.ToString("0 " + "П ");
	}
	//public void PlayYzhniy()
	//   {
	//	YzhniyPanelInfo.SetActive(true);
	//	PanelInfo.SetActive(true);
	//	goYzhniy.SetActive(true);
	//	switch (nameCity)
	//       {
	//           case "STOLICA":
	//               rasstoyanie = 1392;
	//               way = 9;
	//               break;
	//       }
	//       cost = rasstoyanie * (priceGruzYzhniy * 1f) * carrying;
	//	costText.text = cost.ToString("0 " + "R ");
	//	//pgYzhniy.text = priceGruzYzhniy.ToString("0.0 " + "R ЗА КМ");
	//	rasstoyanieText.text = rasstoyanie.ToString("0 " + "KM ");
	//	carryingText.text = carrying.ToString("0 " + "П ");
	//}


	public void GoToLevel () {
		GameMenedjer.levelName = way;
		SceneManager.LoadScene ("Loading");
		Main.Cost = cost;		
	}

	public int rtStolica = 0;
	public int rtBlizkiy = 0;
	public int rtTomsk = 0;
	public int rtKemerovo = 0;
	public int rtOmsk = 0;
	public int rtKrasnoyarsk = 0;
	public int rtSeverniy = 0;
	public int rtPustosh = 0;
	public int rtBolota = 0;
	public int rtPribreghniy = 0;
	public int rtBronto = 0;
	public int rtTayga = 0;
	public float rPriceGruz = 0f;
	public int cycleZruz = 0;

	void Start () {
		nameCity = Main.NameCity;	
		//Stolica
		while (cycleZruz == 0) {
			if (nameCity == "GORNIY" || nameCity == "LESNOY" || nameCity == "OZERNIY" || nameCity == "BLIZKIY") {
				rtStolica = Random.Range(0, 2);
				priceGruzStolica = Random.Range(3.5f, 4.9f);
				switch (rtStolica)
				{
					case 0:
						Stolica.SetActive(true);
						//priceGruzStolica = rPriceGruz;
						pgStolica.text = priceGruzStolica.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtStolica = Random.Range(0, 4);
				priceGruzStolicaC = Random.Range(10f, 15f);
				switch (rtStolica)
				{
				    case 1:
					    StolicaC.SetActive(true);
						//priceGruzStolica = rPriceGruz;
						pgStolicaC.text = priceGruzStolicaC.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtStolica = Random.Range(0, 4);
				priceGruzStolicaZ = Random.Range(5f, 8f);
				switch (rtStolica)
				{
					case 1:
						StolicaZ.SetActive(true);
						//priceGruzStolica = rPriceGruz;
						pgStolicaZ.text = priceGruzStolicaZ.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}			
			}
			//Blizkiy
		    if (nameCity == "PUSTOSH" || nameCity == "STOLICA" || nameCity == "PRIBREGHNIY") {
				rtBlizkiy = Random.Range(0, 2);
				priceGruzBlizkiy = Random.Range(3.5f, 4.9f);
				switch (rtBlizkiy)
				{
					case 0:
						Blizkiy.SetActive(true);
						//priceGruzBlizkiy = rPriceGruz;
						pgBlizkiy.text = priceGruzBlizkiy.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtBlizkiy = Random.Range(0, 4);
				priceGruzBlizkiyC = Random.Range(10f, 15f);
				switch (rtBlizkiy)
				{
					case 1:
						BlizkiyC.SetActive(true);
						//priceGruzBlizkiy = rPriceGruz;
						pgBlizkiyC.text = priceGruzBlizkiyC.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtBlizkiy = Random.Range(0, 4);
				priceGruzBlizkiyZ = Random.Range(5f, 8f);
				switch (rtBlizkiy) 
				{
					case 1:
						BlizkiyZ.SetActive(true);
						//priceGruzBlizkiy = rPriceGruz;
						pgBlizkiyZ.text = priceGruzBlizkiyZ.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
			}
			//Lesnoy
			if (nameCity == "STOLICA" || nameCity == "DALYNIY")
			{
				rtKemerovo = Random.Range(0, 2);
				priceGruzKemerovo = Random.Range(3.5f, 4.9f);
				switch (rtKemerovo)
				{
					case 0:
						Kemerovo.SetActive(true);
						//priceGruzBlizkiy = rPriceGruz;
						pgKemerovo.text = priceGruzKemerovo.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtKemerovo = Random.Range(0, 4);
				priceGruzKemerovoC = Random.Range(10f, 15f);
				switch (rtKemerovo)
				{
					case 1:
						KemerovoC.SetActive(true);
						//priceGruzBlizkiy = rPriceGruz;
						pgKemerovoC.text = priceGruzKemerovoC.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtKemerovo = Random.Range(0, 4);
				priceGruzKemerovoZ = Random.Range(5f, 8f);
				switch (rtKemerovo)
				{
					case 1:
						KemerovoZ.SetActive(true);
						//priceGruzBlizkiy = rPriceGruz;
						pgKemerovoZ.text = priceGruzKemerovoZ.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
			}
			//Ozerniy
			if (nameCity == "SEVERNIY" || nameCity == "STOLICA" || nameCity == "BOLOTA") {
				rtTomsk = Random.Range(0, 2);
				priceGruzTomsk = Random.Range(3.5f, 4.9f);
				switch (rtTomsk)
				{
					case 0:
						Tomsk.SetActive(true);
						//priceGruzTomsk = rPriceGruz;
						pgTomsk.text = priceGruzTomsk.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtTomsk = Random.Range(0, 4);
				priceGruzTomskC = Random.Range(10f, 15f);
				switch (rtTomsk)
				{
					case 1:
						TomskC.SetActive(true);
						//priceGruzTomsk = rPriceGruz;
						pgTomskC.text = priceGruzTomskC.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtTomsk = Random.Range(0, 4);
				priceGruzTomskZ = Random.Range(5f, 8f);
				switch (rtTomsk)
				{
				    case 1:
						TomskZ.SetActive(true);
						//priceGruzTomsk = rPriceGruz;
						pgTomskZ.text = priceGruzTomskZ.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}				
			}
			//Gorniy
			if (nameCity == "STOLICA" || nameCity == "TAYGA")
			{
				rtOmsk = Random.Range(0, 2);
				priceGruzOmsk = Random.Range(3.5f, 4.9f);
				switch (rtOmsk)
				{
					case 0:
						Omsk.SetActive(true);
						//priceGruzOmsk = rPriceGruz;
						pgOmsk.text = priceGruzOmsk.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}				
				rtOmsk = Random.Range(0, 4);
				priceGruzOmskC = Random.Range(10f, 15f);
				switch (rtOmsk)
				{
					case 1:
						OmskC.SetActive(true);
						//priceGruzOmsk = rPriceGruz;
						pgOmskC.text = priceGruzOmskC.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}						
				rtOmsk = Random.Range(0, 4);
				priceGruzOmskZ = Random.Range(5f, 8f);
				switch (rtOmsk)
				{
					case 1:
						OmskZ.SetActive(true);
						//priceGruzOmsk = rPriceGruz;
						pgOmskZ.text = priceGruzOmskZ.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}				
			}
			//Dalniy
			if (nameCity == "LESNOY" || nameCity == "BOLOTA")
			{
				rtKrasnoyarsk = Random.Range(0, 2);
				priceGruzKrasnoyarsk = Random.Range(3.5f, 4.9f);
				switch (rtKrasnoyarsk)
				{
					case 0:
						Krasnoyarsk.SetActive(true);
						//priceGruzKrasnoyarsk = rPriceGruz;
						pgKrasnoyarsk.text = priceGruzKrasnoyarsk.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtKrasnoyarsk = Random.Range(0, 4);
				priceGruzKrasnoyarskC = Random.Range(10f, 15f);
				switch (rtKrasnoyarsk)
				{
					case 1:
						KrasnoyarskC.SetActive(true);
						//priceGruzKrasnoyarsk = rPriceGruz;
						pgKrasnoyarskC.text = priceGruzKrasnoyarskC.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtKrasnoyarsk = Random.Range(0, 4);
				priceGruzKrasnoyarskZ = Random.Range(5f, 8f);
				switch (rtKrasnoyarsk)
				{
					case 1:
						KrasnoyarskZ.SetActive(true);
						//priceGruzKrasnoyarsk = rPriceGruz;
						pgKrasnoyarskZ.text = priceGruzKrasnoyarskZ.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}					
			}
			//Severniy
			if (nameCity == "OZERNIY" || nameCity == "TAYGA") {
				rtSeverniy = Random.Range(0, 2);
				priceGruzSeverniy = Random.Range(3.5f, 4.9f);
				switch (rtSeverniy)
				{
					case 0:
						Severniy.SetActive(true);
						//priceGruzSeverniy = rPriceGruz;
						pgSeverniy.text = priceGruzSeverniy.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtSeverniy = Random.Range(0, 4);
				priceGruzSeverniyC = Random.Range(10f, 15f);
				switch (rtSeverniy)
				{
					case 1:
						SeverniyC.SetActive(true);
						//priceGruzSeverniy = rPriceGruz;
						pgSeverniyC.text = priceGruzSeverniyC.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}				
				rtSeverniy = Random.Range(0, 4);
				priceGruzSeverniyZ = Random.Range(5f, 8f);
				switch (rtSeverniy)
				{
					case 1:
						SeverniyZ.SetActive(true);
						//priceGruzSeverniy = rPriceGruz;
						pgSeverniyZ.text = priceGruzSeverniyZ.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}	
			}
			//Pustosh
			if (nameCity == "BLIZKIY" || nameCity == "BRONTO") {
				rtPustosh = Random.Range(0, 2);
				priceGruzPustosh = Random.Range(3.5f, 4.9f);
				switch (rtPustosh)
				{
					case 0:
						Pustosh.SetActive(true);
						//priceGruzPustosh = rPriceGruz;
						pgPustosh.text = priceGruzPustosh.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtPustosh = Random.Range(0, 4);
				priceGruzPustoshC = Random.Range(10f, 15f);
				switch (rtPustosh)
				{
					case 1:
						PustoshC.SetActive(true);
						//priceGruzPustosh = rPriceGruz;
						pgPustoshC.text = priceGruzPustoshC.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}						
				rtPustosh = Random.Range(0, 4);
				priceGruzPustoshZ = Random.Range(5f, 8f);
				switch (rtPustosh)
				{
					case 1:
						PustoshZ.SetActive(true);
						//priceGruzPustosh = rPriceGruz;
						pgPustoshZ.text = priceGruzPustoshZ.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}									
			}
			//Bolota
			if (nameCity == "DALYNIY" || nameCity == "OZERNIY") {
				rtBolota = Random.Range(0, 2);
				priceGruzBolota = Random.Range(3.5f, 4.9f);
				switch (rtBolota)
				{
					case 0:
						Bolota.SetActive(true);
						//priceGruzBolota = rPriceGruz;
						pgBolota.text = priceGruzBolota.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtBolota = Random.Range(0, 4);
				priceGruzBolotaC = Random.Range(10f, 15f);
				switch (rtBolota)
				{
					case 1:
						BolotaC.SetActive(true);
						//priceGruzBolota = rPriceGruz;
						pgBolotaC.text = priceGruzBolotaC.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}				
				rtBolota = Random.Range(0, 4);
				priceGruzBolotaZ = Random.Range(5f, 8f);
				switch (rtBolota)
				{
					case 1:
						BolotaZ.SetActive(true);
						//priceGruzBolota = rPriceGruz;
						pgBolotaZ.text = priceGruzBolotaZ.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}					
			}
			//Pribreghniy
			if (nameCity == "BLIZKIY" || nameCity == "BRONTO")
			{
				rtPribreghniy = Random.Range(0, 2);
				priceGruzPribreghniy = Random.Range(3.5f, 4.9f);
				switch (rtPribreghniy)
				{
					case 0:
						Pribreghniy.SetActive(true);
						//priceGruzPribreghniy = rPriceGruz;
						pgPribreghniy.text = priceGruzPribreghniy.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}		
				rtPribreghniy = Random.Range(0, 4);
				priceGruzPribreghniyC = Random.Range(10f, 15f);
				switch (rtPribreghniy)
				{
					case 1:
						PribreghniyC.SetActive(true);
						//priceGruzPribreghniy = rPriceGruz;
						pgPribreghniyC.text = priceGruzPribreghniyC.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}						
				rtPribreghniy = Random.Range(0, 4);
				priceGruzPribreghniyZ = Random.Range(5f, 8f);
				switch (rtPribreghniy)
				{
					case 1:
						PribreghniyZ.SetActive(true);
						//priceGruzPribreghniy = rPriceGruz;
						pgPribreghniyZ.text = priceGruzPribreghniyZ.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}						
			}
			//Bronto
			if (nameCity == "PUSTOSH" || nameCity == "PRIBREGHNIY")
			{
				rtBronto = Random.Range(0, 2);
				priceGruzBronto = Random.Range(3.5f, 4.9f);
				switch (rtBronto)
				{
					case 0:
						Bronto.SetActive(true);
						//priceGruzBronto = rPriceGruz;
						pgBronto.text = priceGruzBronto.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}					
				rtBronto = Random.Range(0, 4);
				priceGruzBrontoC = Random.Range(10f, 15f);
				switch (rtBronto)
				{
					case 1:
						BrontoC.SetActive(true);
						//priceGruzBronto = rPriceGruz;
						pgBrontoC.text = priceGruzBrontoC.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}						
				rtBronto = Random.Range(0, 4);
				priceGruzBrontoZ = Random.Range(5f, 8f);
				switch (rtBronto)
				{
					case 1:
						BrontoZ.SetActive(true);
						//priceGruzBronto = rPriceGruz;
						pgBrontoZ.text = priceGruzBrontoZ.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}							
			}
			//Tayga
			if (nameCity == "GORNIY" || nameCity == "SEVERNIY")
			{
				rtTayga = Random.Range(0, 2);
				priceGruzTayga = Random.Range(3.5f, 4.9f);
				switch (rtTayga)
				{
					case 0:
						Tayga.SetActive(true);
						//priceGruzBronto = rPriceGruz;
						pgTayga.text = priceGruzTayga.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtTayga = Random.Range(0, 4);
				priceGruzTaygaC = Random.Range(10f, 15f);
				switch (rtTayga)
				{
					case 1:
						TaygaC.SetActive(true);
						//priceGruzBronto = rPriceGruz;
						pgTaygaC.text = priceGruzTaygaC.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
				rtTayga = Random.Range(0, 4);
				priceGruzTaygaZ = Random.Range(5f, 8f);
				switch (rtTayga)
				{
					case 1:
						TaygaZ.SetActive(true);
						//priceGruzBronto = rPriceGruz;
						pgTaygaZ.text = priceGruzTaygaZ.ToString("0.0 " + "R ЗА КМ");
						cycleZruz += 1;
						break;
				}
			}
		}
	}
	

	void Update () {
		nameCity = Main.NameCity;
		carnumber = Main.CarNumber;
		switch (carnumber) {
		case 0:
			GoButton.SetActive (false);
			break;
		case 1:
			carrying = Main.CarryingIzh2715;
			GoButton.SetActive (true);
			break;
		case 8:
			carrying = Main.CarryingIzh2715 + Main.Carryingpr1;
			GoButton.SetActive (true);
			break;
		case 9:
			carrying = Main.CarryingIzh2715 + Main.Carryingpr2;
			GoButton.SetActive (true);
			break;
		case 10:
			carrying = Main.CarryingIzh2715 + Main.Carryingpr3;
			GoButton.SetActive (true);
			break;
        case 54://picup + 13pricep
                carrying = Main.CarryingIzh2715 + Main.CarryingPr13;
                GoButton.SetActive(true);
                break;
            case 2:
			carrying = Main.CarryingUaz;
			GoButton.SetActive (true);
			break;
		case 11:
			carrying = Main.CarryingUaz + Main.Carryingpr1;
			GoButton.SetActive (true);
			break;
		case 12:
			carrying = Main.CarryingUaz + Main.Carryingpr2;
			GoButton.SetActive (true);
			break;
		case 13:
			carrying = Main.CarryingUaz + Main.Carryingpr3;
			GoButton.SetActive (true);
			break;
        case 55://
            carrying = Main.CarryingUaz + Main.CarryingPr13;
            GoButton.SetActive(true);
            break;
        case 3:
			carrying = Main.CarryingUazkomandos;
			GoButton.SetActive (true);
			break;
        case 50:
                carrying = Main.CarryingUazkomandos + Main.Carryingpr1;
                GoButton.SetActive(true);
                break;
        case 51:
                carrying = Main.CarryingUazkomandos + Main.Carryingpr2;
                GoButton.SetActive(true);
                break;
        case 52:
                carrying = Main.CarryingUazkomandos + Main.Carryingpr3;
                GoButton.SetActive(true);
                break;
        case 53:
                carrying = Main.CarryingUazkomandos + Main.CarryingPr13;
                GoButton.SetActive(true);
                break;
        case 4:
			carrying = Main.CarryingGazel3302;
			GoButton.SetActive (true);
			break;
		case 14:
			carrying = Main.CarryingGazel3302 + Main.Carryingpr1;
			GoButton.SetActive (true);
			break;
		case 15:
			carrying = Main.CarryingGazel3302 + Main.Carryingpr2;
			GoButton.SetActive (true);
			break;
		case 16:
			carrying = Main.CarryingGazel3302 + Main.Carryingpr3;
			GoButton.SetActive (true);
			break;
        case 56://furgon + 13pricep
             carrying = Main.CarryingGazel3302 + Main.CarryingPr13;
             GoButton.SetActive(true);
            break;
        case 5:
			carrying = Main.CarryingGaz53;
			GoButton.SetActive (true);
			break;
		case 17:
			carrying = Main.CarryingGaz53 + Main.Carryingpr4;
			GoButton.SetActive (true);
			break;
		case 18:
			carrying = Main.CarryingGaz53 + Main.Carryingpr5;
			GoButton.SetActive (true);
			break;
		case 6:
			carrying = Main.CarryingZil130;
			GoButton.SetActive (true);
			break;
		case 19:
			carrying = Main.CarryingZil130 + Main.Carryingpr4;
			GoButton.SetActive (true);
			break;
		case 20:
			carrying = Main.CarryingZil130 + Main.Carryingpr5;
			GoButton.SetActive (true);
			break;
		case 21:
			carrying = Main.CarryingZil130b1 + Main.Carryingpr6;
			GoButton.SetActive (true);
			break;
		case 22:
			carrying = Main.CarryingZil130b1 + Main.CarryingPr7;
			GoButton.SetActive (true);
			break;
		case 23:
			carrying = Main.CarryingVIS500;
			GoButton.SetActive (true);
			break;
		case 24:
			carrying = Main.CarryingVIS500 + Main.Carryingpr4;
			GoButton.SetActive (true);
			break;
		case 25:
			carrying = Main.CarryingVIS500 + Main.Carryingpr5;
			GoButton.SetActive (true);
			break;
		case 26:
			carrying = Main.CarryingVIS500 + Main.CarryingPr11;
			GoButton.SetActive (true);
			break;
		case 27:
			carrying = Main.CarryingVIS500 + Main.CarryingPr12;
			GoButton.SetActive (true);
			break;
		case 28:
			carrying = Main.CarryingVIS516;
			GoButton.SetActive (true);
			break;
		case 29:
			carrying = Main.CarryingVIS516 + Main.Carryingpr4;
			GoButton.SetActive (true);
			break;
		case 30:
			carrying = Main.CarryingVIS516 + Main.Carryingpr5;
			GoButton.SetActive (true);
			break;
		case 31:
			carrying = Main.CarryingVIS516 + Main.CarryingPr11;
			GoButton.SetActive (true);
			break;
		case 32:
			carrying = Main.CarryingVIS516 + Main.CarryingPr12;
			GoButton.SetActive (true);
			break;
		case 34:
			carrying = Main.CarryingVIS504 + Main.Carryingpr6;
			GoButton.SetActive (true);
			break;
		case 35:
			carrying = Main.CarryingVIS504 + Main.CarryingPr7;
			GoButton.SetActive (true);
			break;
		case 36:
			carrying = Main.CarryingVIS504 + Main.CarryingPr8;
			GoButton.SetActive (true);
			break;
		case 37:
			carrying = Main.CarryingVIS504 + Main.CarryingPr9;
			GoButton.SetActive (true);
			break;
		case 38:
			carrying = Main.CarryingVIS504 + Main.CarryingPr10;
			GoButton.SetActive (true);
			break;
		case 40:
			carrying = Main.CarryingVIS515 + Main.CarryingPr8;
			GoButton.SetActive (true);
			break;
		case 41:
			carrying = Main.CarryingVIS515 + Main.CarryingPr9;
			GoButton.SetActive (true);
			break;
		case 42:
			carrying = Main.CarryingVIS515 + Main.CarryingPr10;
			GoButton.SetActive (true);
			break;
		case 58:
			carrying = Main.Carryingclick;
			GoButton.SetActive(true);
			break;
		case 57:
			carrying = Main.CarryingAMOF15;
			GoButton.SetActive(true);
			break;
			default:
			GoButton.SetActive (false);
			break;

        }
		

		//if (carrying >= 1f) {
		//priceGruz = 4f;
		/*} else if (carrying > 6.5f) {
			priceGruz = 3f;
		} else if (carrying > 4f) {
			priceGruz = 3.5f;
		} else if (carrying > 3f) {
			priceGruz = 4f;
		} else if (carrying >= 2f) {
			priceGruz = 5f;*/
		//}
	}
}
