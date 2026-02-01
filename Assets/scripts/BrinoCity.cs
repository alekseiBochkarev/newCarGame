using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class BrinoCity : MonoBehaviour 
{
	public AudioSource click;

	public AudioSource musicFon;
	public GameObject btnMusicOn;
	[Header("города")]

	[Header("изображения стартового города")]
	public GameObject STOLICAStart;
	public GameObject BLIZKIYStart;
	public GameObject OZERNIYStart;
	public GameObject LESNOYStart;
	public GameObject GORNIYStart;
	public GameObject DALYNIYStart;
	public GameObject SEVERNIYStart;
	public GameObject PUSTOSHStart;
	public GameObject BOLOTAStart;
	public GameObject PRIBREGHNIYStart;
	public GameObject BRONTOStart;
	public GameObject TAYGAStart;

	[Header("панели городских сервисов")]
	public GameObject Menu;
	public GameObject Zagruzka;
	public GameObject AvtosalonRus;
	public GameObject Garag;
	public GameObject Avtoshk;
	public GameObject AvtoServise;
	public GameObject AZS;
	public GameObject PanelinfoRus;
	public GameObject Bank;

	public string nameCity;
	public int money;
	public int XPBankKAS;
	private string carname;
	private int carnumber;

	public Text moneytext;
	public Text XPBankKAStxt;

	void Awake() {
		nameCity = Main.NameCity;
	}

	//кнопки закрытия панелей
	public GameObject ExitPanel;

	public void MusicOff()
	{
		musicFon.Stop();
		btnMusicOn.SetActive(false);
		Main.Music -= 1;
	}
	public void MusicOn()
	{
		musicFon.Play();
		btnMusicOn.SetActive(true);
		Main.Music += 1;
	}
	public void OpenExitPanel() 
	{
		CloseExitPanel();
		click.Play();
		ExitPanel.SetActive(true); 
	}
	public void CloseExitPanel() 
	{ 
		ExitPanel.SetActive(false); 
	}
	public void QuitGame () {
		Application.Quit ();
	}
	public void CloseZagruzka() {
		click.Play();
		Zagruzka.SetActive (false);
		STOLICAStart.SetActive (false);
		BLIZKIYStart.SetActive (false);
		OZERNIYStart.SetActive (false);
		LESNOYStart.SetActive (false);
		GORNIYStart.SetActive (false);
		DALYNIYStart.SetActive (false);
		SEVERNIYStart.SetActive(false);
		PUSTOSHStart.SetActive(false);
		BOLOTAStart.SetActive(false);
		PRIBREGHNIYStart.SetActive(false);
		BRONTOStart.SetActive(false);
		TAYGAStart.SetActive(false);
	}
	public void CloseAvtosalon() {
		click.Play();
		AvtosalonRus.SetActive (false);
	}
	public void CloseGarag() {		
		click.Play();
		Main.CargoCondition = 1;
		Menu.SetActive(true);		
		Garag.SetActive (false);
	}
	public void CloseAvtoshk () {
		click.Play();
		Avtoshk.SetActive (false);
	}
	public void CloseAvtoServise () {
		click.Play();
		AvtoServise.SetActive (false);
	}
	public void CloseAZS () {
		click.Play();
		AZS.SetActive (false);
	}
	public void ShowZagruzka () {
		click.Play();
		Zagruzka.SetActive (true);
		nameCity = Main.NameCity;
		carnumber = Main.CarNumber;
		switch (nameCity) {
		case "STOLICA":
			STOLICAStart.SetActive (true);
                break;
		case "BLIZKIY":
			BLIZKIYStart.SetActive (true);
			break;
		case "OZERNIY":
			OZERNIYStart.SetActive (true);
			break;
		case "LESNOY":
			LESNOYStart.SetActive (true);
			break;
		case "GORNIY":
			GORNIYStart.SetActive (true);
			break;
		case "DALYNIY":
			DALYNIYStart.SetActive (true);
			break;
		case "SEVERNIY":
			SEVERNIYStart.SetActive(true);
			break;
		case "PUSTOSH":
			PUSTOSHStart.SetActive(true);
			break;
		case "BOLOTA":
			BOLOTAStart.SetActive(true);
			break;
		case "PRIBREGHNIY":
			PRIBREGHNIYStart.SetActive(true);
			break;
		case "BRONTO":
			BRONTOStart.SetActive(true);
			break;
		case "TAYGA":
			TAYGAStart.SetActive(true);
			break;
		}		
	}
	public void ShowAvtosalon () {
		click.Play();
		AvtosalonRus.SetActive(true);
	}
	public void ShowGarag () {
		click.Play();
		Garag.SetActive (true);
		Menu.SetActive(false);
		carnumber = Main.CarNumber;
		Main.CargoCondition = 0;
	}

	public void CloseAllPnl()
	{
		AZS.SetActive (false);
		Avtoshk.SetActive (false);
		Bank.SetActive (false);
		ExitPanel.SetActive (false);
	}

	public void ShowAZS () 
	{
		CloseAllPnl();
		click.Play();
		AZS.SetActive (true);
	}
	public void ShowAvtoservice() {
		click.Play();
		AvtoServise.SetActive (true);
	}
	public void ShowAvtoshkola () 
	{
        CloseAllPnl();
        click.Play();
		Avtoshk.SetActive (true);
	}
	public void ShowBank()
	{
        CloseAllPnl();
        click.Play();
		Bank.SetActive(true);
	}
	public void CloseBank()
	{
		click.Play();
		Bank.SetActive(false);
	}
	void Start () {
		carnumber = Main.CarNumber;
		if (nameCity == "brino") { Main.NameCity = "STOLICA"; }
		
		if (Main.Music == 0)
		{
			musicFon.Play();
			btnMusicOn.SetActive(true);
		}
		else
		{
			musicFon.Pause();
			btnMusicOn.SetActive(false);
		}

	}
	

	void Update () {		
		if (Input.GetKeyUp(KeyCode.Escape)) { ExitPanel.SetActive(true); }
		money = Main.Money;
		moneytext.text = "R " + money;
		XPBankKAS = Main.BankXpKas;
		XPBankKAStxt.text = XPBankKAS.ToString();
	}
}
