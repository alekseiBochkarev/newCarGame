using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class localization : MonoBehaviour
{
    public int RusEng;
    public GameObject btnRus;
    public GameObject btnEng;

    public GameObject LogoRus;
    public GameObject LogoEng;

    #region MenuFon
    [Header("МЕНЮ ФОН")]
    public Text StolicaTx;
    public Text BlizkiyTx;
    public Text OzerniyTx;
    public Text LesnoeTx;
    public Text GorniyTx;
    public Text DalniyTx;
    public Text YzhniyTx;
    public Text SeverniyTx;
    public Text PustoshTx;
    public Text BolotoTx;
    public Text PribreghniyTx;
    public Text BrontoTx;
    public Text TaygaTx;
    #endregion
    #region MenuPanel
    [Header("МЕНЮ ПАНЕЛИ")]
    public Text btnSkladTx;
    public Text SkladTxUp;
    public Text SkladTxDw;
    public Text btnGarageTx;
    public Text GarageTxUp;
    public Text GarageTxDw;
    public Text btnAzsTx;
    public Text AzsTxUp;
    public Text AzsTxDw;
    public Text btnAvtsalonTx;
    public Text AvtsalonTxUp;
    public Text AvtsalonTxDw;
    public Text btnAvtshcoolTx;
    public Text AvtshcoolTxUp;
    public Text AvtshcoolTxDw;
    public Text btnBankTx;
    public Text BankTxUp;
    public Text BankTxDw;
    public Text btnExitTx;
    public Text ExitTxUp;
    public Text ExitTxDw;
    #endregion
    #region Zagruzka
    [Header("ЗАГРУЗКИ")]
    public Text ZakazTx;
    [Header("ГОРОДА")]
    public Text zStolicaTx;
    public Text zBlizkiyTx;
    public Text zOzerskTx;
    public Text zLesnoeTx;
    public Text zGorniyTx;
    public Text zDalyniyTx;
    public Text zYzhniyTx;
    public Text zSeverniyTx;
    public Text zPustoshTx;
    public Text zBolotaTx;
    public Text zPribreghniyTx;
    public Text zBrontoTx;
    public Text zTaygaTx;
    [Header("СТОЛИЦА")]
    public Text StolicaKudaTx;
    public Text StolicaPriceTx;
    public Text StolicaKudaTxZ;
    public Text StolicaPriceTxZ;
    public Text StolicaKudaTxC;
    public Text StolicaPriceTxC;
    public Text NGtxStolica;
    [Header("БЛИЗКИЙ")]
    public Text BlizkiyKudaTx;
    public Text BlizkiyPriceTx;
    public Text BlizkiyKudaTxZ;
    public Text BlizkiyPriceTxZ;
    public Text BlizkiyKudaTxC;
    public Text BlizkiyPriceTxC;
    public Text NGtxBlizkiy;
    [Header("ОЗЕРНЫЙ")]
    public Text OzernyyKudaTx;
    public Text OzernyyPriceTx;
    public Text OzernyyKudaTxZ;
    public Text OzernyyPriceTxZ;
    public Text OzernyyKudaTxC;
    public Text OzernyyPriceTxC;
    public Text NGtxOzernyy;
    [Header("ЛЕСНОЕ")]
    public Text LesnoeKudaTx;
    public Text LesnoePriceTx;
    public Text LesnoeKudaTxZ;
    public Text LesnoePriceTxZ;
    public Text LesnoeKudaTxC;
    public Text LesnoePriceTxC;
    public Text NGtxLesnoe;
    [Header("ГОРНЫЙ")]
    public Text GornyyKudaTx;
    public Text GornyyPriceTx;
    public Text GornyyKudaTxZ;
    public Text GornyyPriceTxZ;
    public Text GornyyKudaTxC;
    public Text GornyyPriceTxC;
    public Text NGtxGornyy;
    [Header("ДАЛЬНИЙ")]
    public Text DalnyyKudaTx;
    public Text DalnyyPriceTx;
    public Text DalnyyKudaTxZ;
    public Text DalnyyPriceTxZ;
    public Text DalnyyKudaTxC;
    public Text DalnyyPriceTxC;
    public Text NGtxDalnyy;
    [Header("ЮЖНЫЙ")]
    public Text YzhniyKudaTx;
    public Text YzhniyPriceTx;
    public Text YzhniyKudaTxZ;
    public Text YzhniyPriceTxZ;
    public Text YzhniyKudaTxC;
    public Text YzhniyPriceTxC;
    public Text NGtxYzhniy;
    [Header("СЕВЕРНЫЙ")]
    public Text SeverniyKudaTx;
    public Text SeverniyPriceTx;
    public Text SeverniyKudaTxZ;
    public Text SeverniyPriceTxZ;
    public Text SeverniyKudaTxC;
    public Text SeverniyPriceTxC;
    public Text NGtxSeverniy;
    [Header("ПУСТОШЬ")]
    public Text PustoshKudaTx;
    public Text PustoshPriceTx;
    public Text PustoshKudaTxZ;
    public Text PustoshPriceTxZ;
    public Text PustoshKudaTxC;
    public Text PustoshPriceTxC;
    public Text NGtxPustosh;
    [Header("БОЛОТА")]
    public Text BolotaKudaTx;
    public Text BolotaPriceTx;
    public Text BolotaKudaTxZ;
    public Text BolotaPriceTxZ;
    public Text BolotaKudaTxC;
    public Text BolotaPriceTxC;
    public Text NGtxBolota;
    [Header("ПРИБРЕЖНЫЙ")]
    public Text PribreghniyKudaTx;
    public Text PribreghniyPriceTx;
    public Text PribreghniyKudaTxZ;
    public Text PribreghniyPriceTxZ;
    public Text PribreghniyKudaTxC;
    public Text PribreghniyPriceTxC;
    public Text NGtxPribreghniy;
    [Header("БРОНТО")]
    public Text BrontoKudaTx;
    public Text BrontoPriceTx;
    public Text BrontoKudaTxZ;
    public Text BrontoPriceTxZ;
    public Text BrontoKudaTxC;
    public Text BrontoPriceTxC;
    public Text NGtxBronto;
    [Header("ТАЙГА")]
    public Text TaygaKudaTx;
    public Text TaygaPriceTx;
    public Text TaygaKudaTxZ;
    public Text TaygaPriceTxZ;
    public Text TaygaKudaTxC;
    public Text TaygaPriceTxC;
    public Text NGtxTayga;
    [Header("СТАРТ")]
    public Text btnGoTx;
    #endregion
    #region Garage
    [Header("ГАРАЖ")]
    public Text btnSelectTx;
    public Text btnSelectTxOn;
    public Text btnUpgradeTx;
    public Text btnUpgradeTxOn;
    #endregion
    #region STO
    [Header("СТО")]
    public Text btnRemDvsTx;
    public Text btnZamenaDvsTx;
    public Text btnZamKolodkiTx;
    public Text btnNewKolodkiTx;
    public Text btnNewBakTx;
    public Text BakTx;
    public Text AntiradarTx;
    public Text btnAntiradarTx;
    public Text PriceAntiradarTx;
    public Text OpisanieAntiradarTx;
    [Header("ДВИГАТЕЛИ")]
    public Text Texhar1;
    public Text Texhar2;
    public Text Texhar3;
    public Text Texhar4;
    public Text Texhar5;
    public Text Texhar6;
    public Text Texhar7;
    public Text Texhar8;
    public Text Texhar9;
    public Text Texhar10;
    public Text Texhar11;
    public Text Texhar12;
    public Text Texhar13;
    public Text Texhar14;
    public Text Texhar15;
    public Text Texhar16;
    public Text Texhar17;
    public Text Texhar18;
    public Text Texhar19;
    public Text Texhar20;
    public Text Texhar21;
    public Text Texhar22;
    public Text Texhar23;
    public Text Texhar24;
    public Text Texhar25;
    public Text Texhar26;
    public Text Texhar27;
    public Text Texhar28;
    public Text Texhar29;
    public Text Texhar30;    
    public Text btnBuyNewDvsTx;
    public Text btnYouHaveDvsTx;
    [Header("КОЛОДКИ")]
    public Text TexharKolodki1;
    public Text TexharKolodki2;
    public Text TexharKolodki3;
    public Text TexharKolodki4;
    public Text TexharKolodki5;
    public Text TexharKolodki6;
    public Text TexharKolodki7;
    public Text TexharKolodki8;
    public Text TexharKolodki9;
    public Text TexharKolodki10;
    public Text TexharKolodki11;
    public Text TexharKolodki12;
    public Text TexharKolodki13;
    public Text TexharKolodki14;
    public Text TexharKolodki15;
    public Text TexharKolodki16;
    public Text TexharKolodki17;
    public Text TexharKolodki18;
    public Text TexharKolodki19;
    public Text TexharKolodki20;
    public Text TexharKolodki21;
    public Text TexharKolodki22;
    public Text TexharKolodki23;
    public Text TexharKolodki24;
    public Text TexharKolodki25;
    public Text TexharKolodki26;
    public Text TexharKolodki27;
    public Text TexharKolodki28;
    public Text TexharKolodki29;
    public Text TexharKolodki30;
   
    public Text btnBuyKolodkiTx;
    public Text btnYouHaveKolodkiTx;   
    [Header("БАКИ")]
    public Text ATTENTIONtx;
    public Text btnBuyBakTx;
    public Text btnYouHaveBakiTx;
    public Text NMBakiTx;
    public Text btnNMBakiTx;
    #endregion
    #region Bank
    [Header("БАНК")]
    public Text btnTakeMoneyTx;
    public Text btnReturnMoneyTx;
    public Text BankInfoTx;
    public Text ProcentInfoTx;
    public Text NMBankTx;
    public Text btnNMBankTx;
    #endregion
    #region AvtoSalon
    [Header("АВТОСАЛОН")]
    public Text PICUPtx;
    public Text VENtx;    
    public Text COMBItx;
    public Text FURGONtx;
    public Text CARGOtx;
    public Text FINOtx;
    public Text FORBtx;
    public Text Pricep1tx;
    public Text Pricep2tx;
    public Text pricep3tx;
    public Text pricep4tx;
    public Text pricep5tx;
    public Text pricep6tx;
    public Text pricep7tx;
    public Text MARCKtx;
    public Text FREDYtx;
    public Text MAGNAtx;
    public Text BIGTRUCKtx;
    public Text pricep8tx;
    public Text pricep9tx;
    public Text pricep10tx;
    public Text pricep11tx;
    public Text pricep12tx;
    public Text pricep13tx;

    public Text NoCategory;
    public Text YHAvtosalon;
    public Text BuyCar;
    public Text btnNMAvtosalon;
    public Text NMAvtosalon;
    #endregion
    #region AZS
    [Header("AZS")]
    public GameObject azsRUS;
    public GameObject AZSeng;
    public Text btnMetanTx;
    public GameObject ImgMetRus;
    public GameObject ImgMetEng;
    public Text btnBenzinTx;
    public GameObject ImgBenRus;
    public GameObject ImgBenEng;
    public Text btnGazTx;
    public GameObject ImgGazRus;
    public GameObject ImgGazEng;
    public Text btnDtTx;
    public GameObject ImgDtRus;
    public GameObject ImgDtEng;
    #endregion
    #region DRIVER'S LICENSE
    [Header("DRIVER'S LICENSE")]    
    public Text Bbuy;
    public Text Bclose;    
    public Text Bopen;

    public Text Cbuy;
    public Text Cclose;
    public Text Сopen;

    public Text BEbuy;
    public Text BEclose;
    public Text BEopen;

    public Text CEbuy;
    public Text CEclose;
    public Text CEopen;

    public Text NameTx;
    public Text NMDL;
    public Text btnNMDL;
    #endregion
    #region EXIT
    [Header("EXIT")]
    public Text ExitTx;
    public Text YesTx;
    public Text NoTx;    
    #endregion
    void Start()
    {
        RusEng = Main.Language;
        if (RusEng == 1)
        {
            btnRus.SetActive(true);
            btnEng.SetActive(false);
        }
        else
        {
            btnRus.SetActive(false);
            btnEng.SetActive(true);
        }
    }

    public void ActiveRus()
    {
        Main.Language = 1;
        btnRus.SetActive(true);
        btnEng.SetActive(false);       
    }
    public void ActiveEng()
    {
        Main.Language = 2;
        btnRus.SetActive(false);
        btnEng.SetActive(true);        
    }

    void Update()
    {
        if(Main.Language == 1)
        {
            LogoRus.SetActive(true);
            LogoEng.SetActive(false);
            #region Job
            StolicaTx.text = "СТОЛИЦА";
            BlizkiyTx.text = "БЛИЗКИЙ";
            OzerniyTx.text = "ОЗЕРНЫЙ";
            LesnoeTx.text = "ЛЕСНОЕ";
            GorniyTx.text = "ГОРНЫЙ";
            DalniyTx.text = "ДАЛЬНИЙ";
            YzhniyTx.text = "ЮЖНЫЙ";
            SeverniyTx.text = "СЕВЕРНЫЙ";
            PustoshTx.text = "ПУСТОШЬ";
            BolotoTx.text = "БОЛОТО";
            PribreghniyTx.text = "ПРИБРЕЖНЫЙ";
            BrontoTx.text = "БРОНТО";
            TaygaTx.text = "ТАЙГА";

            btnSkladTx.text = "ОТКРЫТЬ";
            SkladTxUp.text = "СКЛАД";
            SkladTxDw.text = "ЗДЕСЬ МОЖНО ЗАГРУЗИТЬСЯ И ОТПРАВИТЬСЯ В РЕЙС";
            btnGarageTx.text = "ОТКРЫТЬ";
            GarageTxUp.text = "ГАРАЖ";
            GarageTxDw.text = "ВЫБЕРИ МАШИНУ И ПРИЦЕП ДЛЯ ПОЕЗДКИ В РЕЙС";
            btnAzsTx.text = "ОТКРЫТЬ";
            AzsTxUp.text = "ЗАПРАВОЧНАЯ\nСТАНЦИЯ";
            AzsTxDw.text = "МОЖНО ЗАПРАВИТЬ ВЫБРАННЫЙ АВТОМОБИЛЬ";
            btnAvtsalonTx.text = "ОТКРЫТЬ";
            AvtsalonTxUp.text = "АВТОСАЛОН";
            AvtsalonTxDw.text = "ЗДЕСЬ МОЖНО КУПИТЬ АВТОМОБИЛЬ И ПРИЦЕП";
            btnAvtshcoolTx.text = "ОТКРЫТЬ";
            AvtshcoolTxUp.text = "АВТОШКОЛА";
            AvtshcoolTxDw.text = "ЗДЕСЬ МОЖНО ОТКРЫТЬ КАТЕГОРИИ";
            btnBankTx.text = "ОТКРЫТЬ";
            BankTxUp.text = "БАНК";
            BankTxDw.text = "ЗДЕСЬ МОЖНО ОДОЛЖИТЬ ДЕНЕГ";
            btnExitTx.text = "ОТКРЫТЬ";
            ExitTxUp.text = "ВЫХОД";
            ExitTxDw.text = "БЕЗОПАСНЫЙ ВЫХОД ИЗ ИГРЫ";

            ZakazTx.text = "  ЗАКАЗЫ:";

            zStolicaTx.text = "СТОЛИЦА";
            zBlizkiyTx.text = "БЛИЗКИЙ";
            zOzerskTx.text = "ОЗЁРНЫЙ";
            zLesnoeTx.text = "ЛЕСНОЙ";
            zGorniyTx.text = "ГОРНЫЙ";
            zDalyniyTx.text = "ДАЛЬНИЙ";
            zYzhniyTx.text = "ЮЖНЫЙ";
            zSeverniyTx.text = "СЕВЕРНЫЙ";
            zPustoshTx.text = "ПУСТОШЬ";
            zBolotaTx.text = "БОЛОТА";
            zPribreghniyTx.text = "ПРИБРЕЖНЫЙ";
            zBrontoTx.text = "БРОНТО";
            zTaygaTx.text = "ТАЙГА";

            StolicaKudaTx.text = "СТОЛИЦА";
            StolicaPriceTx.text = "ЦЕНА ЗА ПОДДОН";
            StolicaKudaTxZ.text = "СТОЛИЦА";
            StolicaPriceTxZ.text = "ЦЕНА ЗА ПОДДОН";
            StolicaKudaTxC.text = "СТОЛИЦА";
            StolicaPriceTxC.text = "ЦЕНА ЗА ПОДДОН";
            NGtxStolica.text = "НЕЛЕГАЛЬНЫЙ ГРУЗ";

            BlizkiyKudaTx.text = "БЛИЗКИЙ";
            BlizkiyPriceTx.text = "ЦЕНА ЗА ПОДДОН";
            BlizkiyKudaTxZ.text = "БЛИЗКИЙ";
            BlizkiyPriceTxZ.text = "ЦЕНА ЗА ПОДДОН";
            BlizkiyKudaTxC.text = "БЛИЗКИЙ";
            BlizkiyPriceTxC.text = "ЦЕНА ЗА ПОДДОН";
            NGtxBlizkiy.text = "НЕЛЕГАЛЬНЫЙ ГРУЗ";

            OzernyyKudaTx.text = "ОЗЁРНЫЙ";
            OzernyyPriceTx.text = "ЦЕНА ЗА ПОДДОН";
            OzernyyKudaTxZ.text = "ОЗЁРНЫЙ";
            OzernyyPriceTxZ.text = "ЦЕНА ЗА ПОДДОН";
            OzernyyKudaTxC.text = "ОЗЁРНЫЙ";
            OzernyyPriceTxC.text = "ЦЕНА ЗА ПОДДОН";
            NGtxOzernyy.text = "НЕЛЕГАЛЬНЫЙ ГРУЗ";

            LesnoeKudaTx.text = "ЛЕСНОЙ";
            LesnoePriceTx.text = "ЦЕНА ЗА ПОДДОН";
            LesnoeKudaTxZ.text = "ЛЕСНОЙ";
            LesnoePriceTxZ.text = "ЦЕНА ЗА ПОДДОН";
            LesnoeKudaTxC.text = "ЛЕСНОЙ";
            LesnoePriceTxC.text = "ЦЕНА ЗА ПОДДОН";
            NGtxLesnoe.text = "НЕЛЕГАЛЬНЫЙ ГРУЗ";

            GornyyKudaTx.text = "ГОРНЫЙ";
            GornyyPriceTx.text = "ЦЕНА ЗА ПОДДОН";
            GornyyKudaTxZ.text = "ГОРНЫЙ";
            GornyyPriceTxZ.text = "ЦЕНА ЗА ПОДДОН";
            GornyyKudaTxC.text = "ГОРНЫЙ";
            GornyyPriceTxC.text = "ЦЕНА ЗА ПОДДОН";
            NGtxGornyy.text = "НЕЛЕГАЛЬНЫЙ ГРУЗ";

            DalnyyKudaTx.text = "ДАЛЬНИЙ";
            DalnyyPriceTx.text = "ЦЕНА ЗА ПОДДОН";
            DalnyyKudaTxZ.text = "ДАЛЬНИЙ";
            DalnyyPriceTxZ.text = "ЦЕНА ЗА ПОДДОН";
            DalnyyKudaTxC.text = "ДАЛЬНИЙ";
            DalnyyPriceTxC.text = "ЦЕНА ЗА ПОДДОН";
            NGtxDalnyy.text = "НЕЛЕГАЛЬНЫЙ ГРУЗ";

            YzhniyKudaTx.text = "ЮЖНЫЙ";
            YzhniyPriceTx.text = "ЦЕНА ЗА ПОДДОН";
            YzhniyKudaTxZ.text = "ЮЖНЫЙ";
            YzhniyPriceTxZ.text = "ЦЕНА ЗА ПОДДОН";
            YzhniyKudaTxC.text = "ЮЖНЫЙ";
            YzhniyPriceTxC.text = "ЦЕНА ЗА ПОДДОН";
            NGtxYzhniy.text = "НЕЛЕГАЛЬНЫЙ ГРУЗ";

            SeverniyKudaTx.text = "СЕВЕРНЫЙ";
            SeverniyPriceTx.text = "ЦЕНА ЗА ПОДДОН";
            SeverniyKudaTxZ.text = "СЕВЕРНЫЙ";
            SeverniyPriceTxZ.text = "ЦЕНА ЗА ПОДДОН";
            SeverniyKudaTxC.text = "СЕВЕРНЫЙ";
            SeverniyPriceTxC.text = "ЦЕНА ЗА ПОДДОН";
            NGtxSeverniy.text = "НЕЛЕГАЛЬНЫЙ ГРУЗ";

            PustoshKudaTx.text = "ПУСТОШЬ";
            PustoshPriceTx.text = "ЦЕНА ЗА ПОДДОН";
            PustoshKudaTxZ.text = "ПУСТОШЬ";
            PustoshPriceTxZ.text = "ЦЕНА ЗА ПОДДОН";
            PustoshKudaTxC.text = "ПУСТОШЬ";
            PustoshPriceTxC.text = "ЦЕНА ЗА ПОДДОН";
            NGtxPustosh.text = "НЕЛЕГАЛЬНЫЙ ГРУЗ";

            BolotaKudaTx.text = "БОЛОТА";
            BolotaPriceTx.text = "ЦЕНА ЗА ПОДДОН";
            BolotaKudaTxZ.text = "БОЛОТА";
            BolotaPriceTxZ.text = "ЦЕНА ЗА ПОДДОН";
            BolotaKudaTxC.text = "БОЛОТА";
            BolotaPriceTxC.text = "ЦЕНА ЗА ПОДДОН";
            NGtxBolota.text = "НЕЛЕГАЛЬНЫЙ ГРУЗ";

            PribreghniyKudaTx.text = "ПРИБРЕЖНЫЙ";
            PribreghniyPriceTx.text = "ЦЕНА ЗА ПОДДОН";
            PribreghniyKudaTxZ.text = "ПРИБРЕЖНЫЙ";
            PribreghniyPriceTxZ.text = "ЦЕНА ЗА ПОДДОН";
            PribreghniyKudaTxC.text = "ПРИБРЕЖНЫЙ";
            PribreghniyPriceTxC.text = "ЦЕНА ЗА ПОДДОН";
            NGtxPribreghniy.text = "НЕЛЕГАЛЬНЫЙ ГРУЗ";

            BrontoKudaTx.text = "БРОНТО";
            BrontoPriceTx.text = "ЦЕНА ЗА ПОДДОН";
            BrontoKudaTxZ.text = "БРОНТО";
            BrontoPriceTxZ.text = "ЦЕНА ЗА ПОДДОН";
            BrontoKudaTxC.text = "БРОНТО";
            BrontoPriceTxC.text = "ЦЕНА ЗА ПОДДОН";
            NGtxBronto.text = "НЕЛЕГАЛЬНЫЙ ГРУЗ";

            TaygaKudaTx.text = "ТАЙГА";
            TaygaPriceTx.text = "ЦЕНА ЗА ПОДДОН";
            TaygaKudaTxZ.text = "ТАЙГА";
            TaygaPriceTxZ.text = "ЦЕНА ЗА ПОДДОН";
            TaygaKudaTxC.text = "ТАЙГА";
            TaygaPriceTxC.text = "ЦЕНА ЗА ПОДДОН";
            NGtxTayga.text = "НЕЛЕГАЛЬНЫЙ ГРУЗ";

            btnGoTx.text = "ПОЕХАЛИ";

            btnSelectTx.text = "ВЫБРАТЬ";
            btnSelectTxOn.text = "ВЫБРАТЬ";
            btnUpgradeTx.text = "УЛУЧШИТЬ";
            btnUpgradeTxOn.text = "УЛУЧШИТЬ";
            #endregion
            #region STO
            btnRemDvsTx.text = "РЕМОНТИРОВАТЬ";
            btnZamenaDvsTx.text = "ВЫБРАТЬ ДРУГОЙ";
            btnZamKolodkiTx.text = "ЗАМЕНИТЬ";
            btnNewKolodkiTx.text = "ВЫБРАТЬ ДРУГИЕ";
            btnNewBakTx.text = "ВЫБРАТЬ БАК";
            BakTx.text = "ЧТОБЫ НЕ ЗАЕЗЖАТЬ НА КАЖДУЮ ЗАПРАВКУ, КУПИ БАК ПОБОЛЬШЕ";
            AntiradarTx.text = "АНТИРАДАР";
            btnAntiradarTx.text = "КУПИТЬ";
            PriceAntiradarTx.text = "ЦЕНА: 50.000 R";
            OpisanieAntiradarTx.text = "Издает звуковой и световой сигнал при обнаружении камеры контроля скорости. Сэкономит кучу денег!";

            Texhar1.text = "ВИД ТОПЛИВА             БЕНЗИН\nМОЩНОСТЬ                  80 Л.С\nМАКС.СКОРОСТЬ         60 КМ / Ч\nРАСХОД ТОПЛИВА       8Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  5.000 КМ\nЦЕНА                            1.000 r";
            Texhar2.text = "ВИД ТОПЛИВА             БЕНЗИН\nМОЩНОСТЬ                  140 Л.С\nМАКС.СКОРОСТЬ         70 КМ / Ч\nРАСХОД ТОПЛИВА       7Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  8.000 КМ\nЦЕНА                            1.500 r";
            Texhar3.text = "ВИД ТОПЛИВА             ГАЗ\nМОЩНОСТЬ                  120 Л.С\nМАКС.СКОРОСТЬ         80 КМ / Ч\nРАСХОД ТОПЛИВА       10Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  10.000 КМ\nЦЕНА                            3.000 r";
            Texhar4.text = "ВИД ТОПЛИВА             БЕНЗИН\nМОЩНОСТЬ                  120 Л.С\nМАКС.СКОРОСТЬ         80 КМ / Ч\nРАСХОД ТОПЛИВА       15Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  6.000 КМ\nЦЕНА                            7.000 r";
            Texhar5.text = "ВИД ТОПЛИВА             БЕНЗИН\nМОЩНОСТЬ                  180 Л.С\nМАКС.СКОРОСТЬ         100 КМ / Ч\nРАСХОД ТОПЛИВА       14Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  7.000 КМ\nЦЕНА                            10.000 r";
            Texhar6.text = "ВИД ТОПЛИВА             ГАЗ\nМОЩНОСТЬ                  140 Л.С\nМАКС.СКОРОСТЬ         90 КМ / Ч\nРАСХОД ТОПЛИВА       20Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  10.000 КМ\nЦЕНА                            22.000 r";
            Texhar7.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  200 Л.С\nМАКС.СКОРОСТЬ         120 КМ / Ч\nРАСХОД ТОПЛИВА       12Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  10.000 КМ\nЦЕНА                            40.000 r";
            Texhar8.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  240 Л.С\nМАКС.СКОРОСТЬ         140 КМ / Ч\nРАСХОД ТОПЛИВА       10Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  12.000 КМ\nЦЕНА                            50.000 r";
            Texhar9.text = "ВИД ТОПЛИВА             МЕТАН\nМОЩНОСТЬ                  220 Л.С\nМАКС.СКОРОСТЬ         130 КМ / Ч\nРАСХОД ТОПЛИВА       17Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  12.000 КМ\nЦЕНА                            60.000 r";
            Texhar10.text = "ВИД ТОПЛИВА             БЕНЗИН\nМОЩНОСТЬ                  150 Л.С\nМАКС.СКОРОСТЬ         60 КМ / Ч\nРАСХОД ТОПЛИВА       25Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  5.000 КМ\nЦЕНА                            35.000 r";
            Texhar11.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  180 Л.С\nМАКС.СКОРОСТЬ         70 КМ / Ч\nРАСХОД ТОПЛИВА       17Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  8.000 КМ\nЦЕНА                            50.000 r";
            Texhar12.text = "ВИД ТОПЛИВА             БЕНЗИН\nМОЩНОСТЬ                  240 Л.С\nМАКС.СКОРОСТЬ         90 КМ / Ч\nРАСХОД ТОПЛИВА       18Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  10.000 КМ\nЦЕНА                            60.000 r";
            Texhar13.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  170 Л.С\nМАКС.СКОРОСТЬ         80 КМ / Ч\nРАСХОД ТОПЛИВА       15Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  8.000 КМ\nЦЕНА                            40.000 r";
            Texhar14.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  190 Л.С\nМАКС.СКОРОСТЬ         90 КМ / Ч\nРАСХОД ТОПЛИВА       13Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  12.000 КМ\nЦЕНА                            50.000 r";
            Texhar15.text = "ВИД ТОПЛИВА             МЕТАН\nМОЩНОСТЬ                  200 Л.С\nМАКС.СКОРОСТЬ         100 КМ / Ч\nРАСХОД ТОПЛИВА       18Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  15.000 КМ\nЦЕНА                            70.000 r";
            Texhar16.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  150 Л.С\nМАКС.СКОРОСТЬ         80 КМ / Ч\nРАСХОД ТОПЛИВА       18Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  8.000 КМ\nЦЕНА                            50.000 r";
            Texhar17.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  180 Л.С\nМАКС.СКОРОСТЬ         90 КМ / Ч\nРАСХОД ТОПЛИВА       15Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  11.000 КМ\nЦЕНА                            65.000 r";
            Texhar18.text = "ВИД ТОПЛИВА             МЕТАН\nМОЩНОСТЬ                  170 Л.С\nМАКС.СКОРОСТЬ         90 КМ / Ч\nРАСХОД ТОПЛИВА       20Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  12.000 КМ\nЦЕНА                            90.000 r";
            Texhar19.text = "ВИД ТОПЛИВА             БЕНЗИН\nМОЩНОСТЬ                  150 Л.С\nМАКС.СКОРОСТЬ         60 КМ / Ч\nРАСХОД ТОПЛИВА       25Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  3.000 КМ\nЦЕНА                            10.000 r";
            Texhar20.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  170 Л.С\nМАКС.СКОРОСТЬ         70 КМ / Ч\nРАСХОД ТОПЛИВА       18Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  6.000 КМ\nЦЕНА                            15.000 r";
            Texhar21.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  200 Л.С\nМАКС.СКОРОСТЬ         80 КМ / Ч\nРАСХОД ТОПЛИВА       14Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  10.000 КМ\nЦЕНА                            20.000 r";
            Texhar22.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  250 Л.С\nМАКС.СКОРОСТЬ         70 КМ / Ч\nРАСХОД ТОПЛИВА       30Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  10.000 КМ\nЦЕНА                            70.000 r";
            Texhar23.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  280 Л.С\nМАКС.СКОРОСТЬ         80 КМ / Ч\nРАСХОД ТОПЛИВА       25Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  12.000 КМ\nЦЕНА                            90.000 r";
            Texhar24.text = "ВИД ТОПЛИВА             МЕТАН\nМОЩНОСТЬ                  320 Л.С\nМАКС.СКОРОСТЬ         90 КМ / Ч\nРАСХОД ТОПЛИВА       35Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  15.000 КМ\nЦЕНА                            140.000 r";
            Texhar25.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  360 Л.С\nМАКС.СКОРОСТЬ         80 КМ / Ч\nРАСХОД ТОПЛИВА       28Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  10.000 КМ\nЦЕНА                            50.000 r";
            Texhar26.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  400 Л.С\nМАКС.СКОРОСТЬ         90 КМ / Ч\nРАСХОД ТОПЛИВА       25Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  12.000 КМ\nЦЕНА                            80.000 r";
            Texhar27.text = "ВИД ТОПЛИВА             МЕТАН\nМОЩНОСТЬ                  460 Л.С\nМАКС.СКОРОСТЬ         100 КМ / Ч\nРАСХОД ТОПЛИВА       35Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  15.000 КМ\nЦЕНА                            180.000 r";
            Texhar28.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  420 Л.С\nМАКС.СКОРОСТЬ         100 КМ / Ч\nРАСХОД ТОПЛИВА       40Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  8.000 КМ\nЦЕНА                            90.000 r";
            Texhar29.text = "ВИД ТОПЛИВА             ДТ\nМОЩНОСТЬ                  460 Л.С\nМАКС.СКОРОСТЬ         100 КМ / Ч\nРАСХОД ТОПЛИВА       35Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  10.000 КМ\nЦЕНА                            120.000 r";
            Texhar30.text = "ВИД ТОПЛИВА             МЕТАН\nМОЩНОСТЬ                  520 Л.С\nМАКС.СКОРОСТЬ         110 КМ / Ч\nРАСХОД ТОПЛИВА       50Л / 100КМ\nРЕССУРС ДВИГАТЕЛЯ  14.000 КМ\nЦЕНА                            200.000 r";

            btnBuyNewDvsTx.text = "КУПИТЬ";
            btnYouHaveDvsTx.text = "УСТАНОВЛЕН";

            TexharKolodki1.text = "ОБЫЧНЫЕ ТОРМОЗА\nРЕСУРС  3.000 km\nЦЕНА   500 R";
            TexharKolodki2.text = "ХОРОШИЕ ТОРМОЗА\nРЕСУРС  5.000 km\nЦЕНА   700 R";
            TexharKolodki3.text = "ОЧЕНЬ ЭФФЕКТИВНЫЕ ТОРМОЗА\nРЕСУРС  8.000 km\nЦЕНА   100 R";
            TexharKolodki4.text = "ОБЫЧНЫЕ ТОРМОЗА\nРЕСУРС  4.000 km\nЦЕНА   2.000 R";
            TexharKolodki5.text = "ХОРОШИЕ ТОРМОЗА\nРЕСУРС  7.000 km\nЦЕНА   2.500 R";
            TexharKolodki6.text = "ОЧЕНЬ ЭФФЕКТИВНЫЕ ТОРМОЗА\nРЕСУРС  9.000 km\nЦЕНА   3.000 R";
            TexharKolodki7.text = "ОБЫЧНЫЕ ТОРМОЗА\nРЕСУРС  5.000 km\nЦЕНА   3.000 R";
            TexharKolodki8.text = "ХОРОШИЕ ТОРМОЗА\nРЕСУРС  10.000 km\nЦЕНА   5.000 R";
            TexharKolodki9.text = "ОЧЕНЬ ЭФФЕКТИВНЫЕ ТОРМОЗА\nРЕСУРС  12.000 km\nЦЕНА   7.000 R";
            TexharKolodki10.text = "ОБЫЧНЫЕ ТОРМОЗА\nРЕСУРС  4.000 km\nЦЕНА   7.000 R";
            TexharKolodki11.text = "ХОРОШИЕ ТОРМОЗА\nРЕСУРС  6.000 km\nЦЕНА   9.000 R";
            TexharKolodki12.text = "ОЧЕНЬ ЭФФЕКТИВНЫЕ ТОРМОЗА\nРЕСУРС  10.000 km\nЦЕНА   11.000 R";
            TexharKolodki13.text = "ОБЫЧНЫЕ ТОРМОЗА\nРЕСУРС  5.000 km\nЦЕНА   3.000 R";
            TexharKolodki14.text = "ХОРОШИЕ ТОРМОЗА\nРЕСУРС  10.000 km\nЦЕНА   5.000 R";
            TexharKolodki15.text = "ОЧЕНЬ ЭФФЕКТИВНЫЕ ТОРМОЗА\nРЕСУРС  13.000 km\nЦЕНА   7.000 R";
            TexharKolodki16.text = "ОБЫЧНЫЕ ТОРМОЗА\nРЕСУРС  4.000 km\nЦЕНА   5.000 R";
            TexharKolodki17.text = "ХОРОШИЕ ТОРМОЗА\nРЕСУРС  7.000 km\nЦЕНА   7.000 R";
            TexharKolodki18.text = "ОЧЕНЬ ЭФФЕКТИВНЫЕ ТОРМОЗА\nРЕСУРС  10.000 km\nЦЕНА   9.000 R";
            TexharKolodki19.text = "ОБЫЧНЫЕ ТОРМОЗА\nРЕСУРС  5.000 km\nЦЕНА   8.000 R";
            TexharKolodki20.text = "ХОРОШИЕ ТОРМОЗА\nРЕСУРС  7.000 km\nЦЕНА   10.000 R";
            TexharKolodki21.text = "ОЧЕНЬ ЭФФЕКТИВНЫЕ ТОРМОЗА\nРЕСУРС  12.000 km\nЦЕНА   12.000 R";
            TexharKolodki22.text = "ОБЫЧНЫЕ ТОРМОЗА\nРЕСУРС  5.000 km\nЦЕНА   12.000 R";
            TexharKolodki23.text = "ХОРОШИЕ ТОРМОЗА\nРЕСУРС  7.000 km\nЦЕНА   16.000 R";
            TexharKolodki24.text = "ОЧЕНЬ ЭФФЕКТИВНЫЕ ТОРМОЗА\nРЕСУРС  10.000 km\nЦЕНА   20.000 R";
            TexharKolodki25.text = "ОБЫЧНЫЕ ТОРМОЗА\nРЕСУРС  6.000 km\nЦЕНА   9.000 R";
            TexharKolodki26.text = "ХОРОШИЕ ТОРМОЗА\nРЕСУРС  10.000 km\nЦЕНА   12.000 R";
            TexharKolodki27.text = "ОЧЕНЬ ЭФФЕКТИВНЫЕ ТОРМОЗА\nРЕСУРС  15.000 km\nЦЕНА   15.000 R";
            TexharKolodki28.text = "ОБЫЧНЫЕ ТОРМОЗА\nРЕСУРС  5.000 km\nЦЕНА   12.000 R";
            TexharKolodki29.text = "ХОРОШИЕ ТОРМОЗА\nРЕСУРС  8.000 km\nЦЕНА   18.000 R";
            TexharKolodki30.text = "ОЧЕНЬ ЭФФЕКТИВНЫЕ ТОРМОЗА\nРЕСУРС  12.000 km\nЦЕНА   22.000 R";

            btnBuyKolodkiTx.text = "КУПИТЬ";
            btnYouHaveKolodkiTx.text = "УСТАНОВЛЕНО";

            ATTENTIONtx.text = "!!! ВНИМАНИЕ !!!\nКУПИТЬ МОЖНО ТОЛЬКО ОДНУ ЕМКОСТЬ";
            btnBuyBakTx.text = "КУПИТЬ";
            btnYouHaveBakiTx.text = "УСТАНОВЛЕН";
            NMBakiTx.text = "НЕДОСТАТОЧНО\nДЕНЕГ";
            btnNMBakiTx.text = "ПОНЯЛ";
            #endregion
            #region Bank
            btnTakeMoneyTx.text = "ВЗЯТЬ ДЕНЬГИ В ДОЛГ";
            btnReturnMoneyTx.text = "ВЕРНУТЬ ДОЛГ";
            BankInfoTx.text = "ТУТ ТЕБЕ НЕ ДАДУТ ИПОТЕКУ ИЛИ КРЕДИТ НА НОВУЮ ТАЧКУ. ТУТ ТЕБЕ ПОМОГУТ ВЫБРАТЬСЯ ИЗ ДОЛГОВ, ВГОНЯЯ В ДОЛГИ ;)\n\nЕСЛИ У ТЕБЯ ОТРИЦАТЕЛЬНЫЙ ИЛИ НУЛЕВОЙ БАЛАНС, ТО НАЖАТИЕМ НА КНОПКУ (ВЗЯТЬ ДЕНЬГИ В ДОЛГ), БАНК ПОДНИМЕТ ЕГО ДО 10.000R.\n\nВЕРНУТЬ НУЖНО РОВНО ТУ СУММУ, КОТОРУЮ ТЕБЕ ВЫДАЛ БАНК.\n\nПОКА У ТЕБЯ ЕСТЬ ДОЛГ ПЕРЕД БАНКОМ, БАНК БУДЕТ ЗАБИРАТЬ СВОЙ ПРОЦЕНТ ОТ КАЖДОЙ ПОЕЗДКИ";
            ProcentInfoTx.text = "ТАБЛИЦА ПРОЦЕНТОВ\n\nДО 14.999 R:\n10 %\n\nОТ 15.000 r ДО 24.999 r:\n20 %\n\nОТ 25.000 r:\n30 % ";
            NMBankTx.text = "НЕДОСТАТОЧНО\nДЕНЕГ";
            btnNMBankTx.text = "ПОНЯЛ";
            #endregion
            #region Avtosalon
            PICUPtx.text = "Старый и ржавый пикап. Медленно едет, мало берет груза, большой расход топлива и часто ломается, но для начала подойдет!";
            VENtx.text = "Не мечта конечно, но своих денег стоит. Приятный на ходу и достаточно шустрый.";
            COMBItx.text = "В сочетании с прицепом - хорошая грузоподъемность, плюс, большая максимальная скорость, плюс, маленький расход топлива и безупречная надежность делает этот автомобиль лучшим! Купи, не пожалеешь!";
            FURGONtx.text = "Хорошая грузоподъемность делает этот автомобиль ценным в своем классе! ";
            CARGOtx.text = "Быстрый и надежный грузовичок! Стоит твоих денег! Надо брать!";
            FINOtx.text = "Хорошая грузоподъемность, хорошая надежность, приемлемый расход топлива. Да этот грузовик явно стоит твоих денег!";
            FORBtx.text = "Старый и ржавый тягач. Ели едет, но и стоит не дорого. Отговаривать не буду... купи и попробуй.";
            Pricep1tx.text = "Старый и ржавый прицеп. Всё лучше чем ничего.";
            Pricep2tx.text = "Самый обычный прицеп для не большого автомобиля.";
            pricep3tx.text = "Хороший прицеп. Наврядли найдешь лучше в этом классе.";
            pricep4tx.text = "Всё-таки ты нашел лучше... поздравляю!";
            pricep5tx.text = "Не плохой, не дорогой, не большой тандем. Подходит к многим авто в своем классе.";
            pricep6tx.text = "Большой бортовой прицеп. Бывают и лучше, но это не точно.";
            pricep7tx.text = "Старый и ржавый полуприцеп. Как говорят в этих краях - Купил FORB, купи и этот прицеп.";
            MARCKtx.text = "Серьезный грузовик! И сам много берет и прицепов много поддерживает. Надежный и достойный!";
            FREDYtx.text = "Такой же как MARCK только покрасивее, побольше и понадежнее. ";
            MAGNAtx.text = "Хороший тягач. Подходит любой полуприцеп. Надежный, комфортный, быстрый";
            BIGTRUCKtx.text = "Очень мощный и очень быстрый грузовик. ";
            pricep8tx.text = "Не плохой полуприцеп. Подходик к любому тягачу.";
            pricep9tx.text = "Красивый и вместительный! Я бы взял, но решать тебе!";
            pricep10tx.text = "Хороший европейский полуприцеп. Плавный ход.";
            pricep11tx.text = "Самый большой полуприцеп. Что тут думать!? Покупай!";
            pricep12tx.text = "Вместительный тандем. ";
            pricep13tx.text = "Лучший прицеп в этом классе.";

            NoCategory.text = "ОТКРОЙ КАТЕГОРИЮ";
            YHAvtosalon.text = "В ГАРАЖЕ";
            BuyCar.text = "КУПИТЬ";
            btnNMAvtosalon.text = "ПОНЯЛ";
            NMAvtosalon.text = "НЕДОСТАТОЧНО ДЕНЕГ";
            #endregion
            #region AZS
            azsRUS.SetActive(true);
            AZSeng.SetActive(false);
            ImgMetRus.SetActive(true);
            ImgMetEng.SetActive(false);
            ImgBenRus.SetActive(true);
            ImgBenEng.SetActive(false);
            ImgGazRus.SetActive(true);
            ImgGazEng.SetActive(false);
            ImgDtRus.SetActive(true);
            ImgDtEng.SetActive(false);
            btnMetanTx.text = "ЗАПРАВИТЬ";
            btnBenzinTx.text = "ЗАПРАВИТЬ";
            btnGazTx.text = "ЗАПРАВИТЬ";
            btnDtTx.text = "ЗАПРАВИТЬ";
            #endregion
            #region DRIVER'S LICENSE            
            Bbuy.text = "ОТКРЫТЬ 5000R";
            Bclose.text = "ЗАПРЕЩЕННО";
            Bopen.text = "РАЗРЕШЕННО";

            Cbuy.text = "ОТКРЫТЬ 30.000R";
            Cclose.text = "ЗАПРЕЩЕННО";
            Сopen.text = "РАЗРЕШЕННО";

            BEbuy.text = "ОТКРЫТЬ 1.000R";
            BEclose.text = "ЗАПРЕЩЕННО";
            BEopen.text = "РАЗРЕШЕННО";

            CEbuy.text = "ОТКРЫТЬ 50.000R";
            CEclose.text = "ЗАПРЕЩЕННО";
            CEopen.text = "РАЗРЕШЕННО";

            NameTx.text = "ВОДИТЕЛЬСКОЕ УДОСТОВЕРЕНИЕ";
            NMDL.text = "НЕДОСТАТОЧНО\nДЕНЕГ";
            btnNMDL.text = "ПОНЯЛ";
            #endregion
            #region EXIT            
            ExitTx.text = "уже уходишь?\nну и вали!";
            YesTx.text = "САМ ВАЛИ";
            NoTx.text = "ЕЩЁ ПОИГРАЮ";
            #endregion
        }
        else
        {
            LogoRus.SetActive(false);
            LogoEng.SetActive(true);
            #region Job
            StolicaTx.text = "STOLITSA";
            BlizkiyTx.text = "BLIZKIY";
            OzerniyTx.text = "OZERNYY";
            LesnoeTx.text = "LESNOYe";
            GorniyTx.text = "GORNYY";
            DalniyTx.text = "DAL'NIY";
            YzhniyTx.text = "YUZHNYY";
            SeverniyTx.text = "SEVERNYY";
            PustoshTx.text = "PUSTOS'";
            BolotoTx.text = "BOLOTO";
            PribreghniyTx.text = "PRIBREZHNYY";
            BrontoTx.text = "BRONTO";
            TaygaTx.text = "TAYGA";

            btnSkladTx.text = "OPEN";
            SkladTxUp.text = "WAREHOUSE";
            SkladTxDw.text = "HERE YOU CAN CHOOSE THE CARGO AND GO TO THE TRIP";
            btnGarageTx.text = "OPEN";
            GarageTxUp.text = "GARAGE";
            GarageTxDw.text = "CHOOSE A CAR AND TRAILER FOR RIDING";
            btnAzsTx.text = "OPEN";
            AzsTxUp.text = "GAS\nSTATION";
            AzsTxDw.text = "POSSIBILITY OF REFUELING THE SELECTED VEHICLE";
            btnAvtsalonTx.text = "OPEN";
            AvtsalonTxUp.text = "CAR SHOWROOM";
            AvtsalonTxDw.text = "HERE YOU CAN BUY A CAR AND A TRAILER";
            btnAvtshcoolTx.text = "OPEN";
            AvtshcoolTxUp.text = "DRIVING SCHOOL";
            AvtshcoolTxDw.text = "HERE YOU CAN OPEN CATEGORIES";
            btnBankTx.text = "OPEN";
            BankTxUp.text = "BANK";
            BankTxDw.text = "HERE YOU CAN TAKE MONEY IN DEBT";
            btnExitTx.text = "OPEN";
            ExitTxUp.text = "EXIT";
            ExitTxDw.text = "QUIT THE GAME SAFELY";

            ZakazTx.text = "  ORDERS:";

            zStolicaTx.text = "STOLITSA";
            zBlizkiyTx.text = "BLIZKIY";
            zOzerskTx.text = "OZERNYY";
            zLesnoeTx.text = "LESNOYe";
            zGorniyTx.text = "GORNYY";
            zDalyniyTx.text = "DAL'NIY";
            zYzhniyTx.text = "YUZHNYY";
            zSeverniyTx.text = "SEVERNYY";
            zPustoshTx.text = "PUSTOS'";
            zBolotaTx.text = "BOLOTO";
            zPribreghniyTx.text = "PRIBREZHNYY";
            zBrontoTx.text = "BRONTO";
            zTaygaTx.text = "TAYGA";

            StolicaKudaTx.text = "STOLITSA";
            StolicaPriceTx.text = "PRICE PER PALLET";
            StolicaKudaTxZ.text = "STOLITSA";
            StolicaPriceTxZ.text = "PRICE PER PALLET";
            StolicaKudaTxC.text = "STOLITSA";
            StolicaPriceTxC.text = "PRICE PER PALLET";
            NGtxStolica.text = "ILLEGAL CARGO";

            BlizkiyKudaTx.text = "BLIZKIY";
            BlizkiyPriceTx.text = "PRICE PER PALLET";
            BlizkiyKudaTxZ.text = "BLIZKIY";
            BlizkiyPriceTxZ.text = "PRICE PER PALLET";
            BlizkiyKudaTxC.text = "BLIZKIY";
            BlizkiyPriceTxC.text = "PRICE PER PALLET";
            NGtxBlizkiy.text = "ILLEGAL CARGO";

            OzernyyKudaTx.text = "OZERNYY";
            OzernyyPriceTx.text = "PRICE PER PALLET";
            OzernyyKudaTxZ.text = "OZERNYY";
            OzernyyPriceTxZ.text = "PRICE PER PALLET";
            OzernyyKudaTxC.text = "OZERNYY";
            OzernyyPriceTxC.text = "PRICE PER PALLET";
            NGtxOzernyy.text = "ILLEGAL CARGO";

            LesnoeKudaTx.text = "LESNOYe";
            LesnoePriceTx.text = "PRICE PER PALLET";
            LesnoeKudaTxZ.text = "LESNOYe";
            LesnoePriceTxZ.text = "PRICE PER PALLET";
            LesnoeKudaTxC.text = "LESNOYe";
            LesnoePriceTxC.text = "PRICE PER PALLET";
            NGtxLesnoe.text = "ILLEGAL CARGO";

            GornyyKudaTx.text = "GORNYY";
            GornyyPriceTx.text = "PRICE PER PALLET";
            GornyyKudaTxZ.text = "GORNYY";
            GornyyPriceTxZ.text = "PRICE PER PALLET";
            GornyyKudaTxC.text = "GORNYY";
            GornyyPriceTxC.text = "PRICE PER PALLET";
            NGtxGornyy.text = "ILLEGAL CARGO";

            DalnyyKudaTx.text = "DAL'NIY";
            DalnyyPriceTx.text = "PRICE PER PALLET";
            DalnyyKudaTxZ.text = "DAL'NIY";
            DalnyyPriceTxZ.text = "PRICE PER PALLET";
            DalnyyKudaTxC.text = "DAL'NIY";
            DalnyyPriceTxC.text = "PRICE PER PALLET";
            NGtxDalnyy.text = "ILLEGAL CARGO";

            YzhniyKudaTx.text = "YUZHNYY";
            YzhniyPriceTx.text = "PRICE PER PALLET";
            YzhniyKudaTxZ.text = "YUZHNYY";
            YzhniyPriceTxZ.text = "PRICE PER PALLET";
            YzhniyKudaTxC.text = "YUZHNYY";
            YzhniyPriceTxC.text = "PRICE PER PALLET";
            NGtxYzhniy.text = "ILLEGAL CARGO";

            SeverniyKudaTx.text = "SEVERNYY";
            SeverniyPriceTx.text = "PRICE PER PALLET";
            SeverniyKudaTxZ.text = "SEVERNYY";
            SeverniyPriceTxZ.text = "PRICE PER PALLET";
            SeverniyKudaTxC.text = "SEVERNYY";
            SeverniyPriceTxC.text = "PRICE PER PALLET";
            NGtxSeverniy.text = "ILLEGAL CARGO";

            PustoshKudaTx.text = "PUSTOS'";
            PustoshPriceTx.text = "PRICE PER PALLET";
            PustoshKudaTxZ.text = "PUSTOS'";
            PustoshPriceTxZ.text = "PRICE PER PALLET";
            PustoshKudaTxC.text = "PUSTOS'";
            PustoshPriceTxC.text = "PRICE PER PALLET";
            NGtxPustosh.text = "ILLEGAL CARGO";

            BolotaKudaTx.text = "BOLOTO";
            BolotaPriceTx.text = "PRICE PER PALLET";
            BolotaKudaTxZ.text = "BOLOTO";
            BolotaPriceTxZ.text = "PRICE PER PALLET";
            BolotaKudaTxC.text = "BOLOTO";
            BolotaPriceTxC.text = "PRICE PER PALLET";
            NGtxBolota.text = "ILLEGAL CARGO";

            PribreghniyKudaTx.text = "PRIBREZHNYY";
            PribreghniyPriceTx.text = "PRICE PER PALLET";
            PribreghniyKudaTxZ.text = "PRIBREZHNYY";
            PribreghniyPriceTxZ.text = "PRICE PER PALLET";
            PribreghniyKudaTxC.text = "PRIBREZHNYY";
            PribreghniyPriceTxC.text = "PRICE PER PALLET";
            NGtxPribreghniy.text = "ILLEGAL CARGO";

            BrontoKudaTx.text = "BRONTO";
            BrontoPriceTx.text = "PRICE PER PALLET";
            BrontoKudaTxZ.text = "BRONTO";
            BrontoPriceTxZ.text = "PRICE PER PALLET";
            BrontoKudaTxC.text = "BRONTO";
            BrontoPriceTxC.text = "PRICE PER PALLET";
            NGtxBronto.text = "ILLEGAL CARGO";

            TaygaKudaTx.text = "TAYGA";
            TaygaPriceTx.text = "PRICE PER PALLET";
            TaygaKudaTxZ.text = "TAYGA";
            TaygaPriceTxZ.text = "PRICE PER PALLET";
            TaygaKudaTxC.text = "TAYGA";
            TaygaPriceTxC.text = "PRICE PER PALLET";
            NGtxTayga.text = "ILLEGAL CARGO";

            btnGoTx.text = "START";
            
            btnSelectTx.text = "SELECT";
            btnSelectTxOn.text = "SELECT";
            btnUpgradeTx.text = "UPGRADE";
            btnUpgradeTxOn.text = "UPGRADE";
            #endregion
            #region STO
            btnRemDvsTx.text = "REPAIR";
            btnZamenaDvsTx.text = "CHOOSE ANOTHER";
            btnZamKolodkiTx.text = "REPLACE";
            btnNewKolodkiTx.text = "SELECT OTHER";
            btnNewBakTx.text = "CHOOSE TANK";
            BakTx.text = "IN ORDER NOT TO RUN ON EACH STATION, BUY A LARGE TANK";
            AntiradarTx.text = "ANTI-RADAR";
            btnAntiradarTx.text = "BUY";
            PriceAntiradarTx.text = "PRICE: 50.000 R";
            OpisanieAntiradarTx.text = "Emits a sound and light signal when a speed camera is detected. Saves tons of money!";

            Texhar1.text = "FUEL TYPE             PETROL\nPOWER                  80 Л.С\nMAX SPEED         60 КМ / H\nFUEL CONSUMPTION       8Л / 100КМ\nENGINE RESOURCE  5.000 КМ\nPRICE                            1.000 r";
            Texhar2.text = "FUEL TYPE             PETROL\nPOWER                  140 Л.С\nMAX SPEED         70 KM / H\nFUEL CONSUMPTION       7Л / 100КМ\nENGINE RESOURCE  8.000 КМ\nPRICE                            1.500 r";
            Texhar3.text = "FUEL TYPE             GAZ\nPOWER                  120 Л.С\nMAX SPEED         80 КМ / H\nFUEL CONSUMPTION       10Л / 100КМ\nENGINE RESOURCE  10.000 КМ\nPRICE                            3.000 r";
            Texhar4.text = "FUEL TYPE             PETROL\nPOWER                  120 Л.С\nMAX SPEED         80 КМ / H\nFUEL CONSUMPTION       15Л / 100КМ\nENGINE RESOURCE  6.000 КМ\nPRICE                            7.000 r";
            Texhar5.text = "FUEL TYPE             PETROL\nPOWER                  180 Л.С\nMAX SPEED         100 КМ / H\nFUEL CONSUMPTION       14Л / 100КМ\nENGINE RESOURCE  7.000 КМ\nPRICE                            10.000 r";
            Texhar6.text = "FUEL TYPE             GAZ\nPOWER                  140 Л.С\nMAX SPEED         90 КМ / H\nFUEL CONSUMPTION       20Л / 100КМ\nENGINE RESOURCE  10.000 КМ\nPRICE                            22.000 r";
            Texhar7.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  200 Л.С\nMAX SPEED         120 КМ / H\nFUEL CONSUMPTION       12Л / 100КМ\nENGINE RESOURCE  10.000 КМ\nPRICE                            40.000 r";
            Texhar8.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  240 Л.С\nMAX SPEED         140 КМ / H\nFUEL CONSUMPTION       10Л / 100КМ\nENGINE RESOURCE  12.000 КМ\nPRICE                            50.000 r";
            Texhar9.text = "FUEL TYPE             METHANE\nPOWER                  220 Л.С\nMAX SPEED         130 КМ / H\nFUEL CONSUMPTION       17Л / 100КМ\nENGINE RESOURCE  12.000 КМ\nPRICE                            60.000 r";
            Texhar10.text = "FUEL TYPE             PETROL\nPOWER                  150 Л.С\nMAX SPEED         60 КМ / H\nFUEL CONSUMPTION       25Л / 100КМ\nENGINE RESOURCE  5.000 КМ\nPRICE                            35.000 r";
            Texhar11.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  180 Л.С\nMAX SPEED         70 КМ / H\nFUEL CONSUMPTION       17Л / 100КМ\nENGINE RESOURCE  8.000 КМ\nPRICE                            50.000 r";
            Texhar12.text = "FUEL TYPE             PETROL\nPOWER                  240 Л.С\nMAX SPEED         90 КМ / H\nFUEL CONSUMPTION       18Л / 100КМ\nENGINE RESOURCE  10.000 КМ\nPRICE                            60.000 r";
            Texhar13.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  170 Л.С\nMAX SPEED         80 КМ / H\nFUEL CONSUMPTION       15Л / 100КМ\nENGINE RESOURCE  8.000 КМ\nPRICE                            40.000 r";
            Texhar14.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  190 Л.С\nMAX SPEED         90 КМ / H\nFUEL CONSUMPTION       13Л / 100КМ\nENGINE RESOURCE  12.000 КМ\nPRICE                            50.000 r";
            Texhar15.text = "FUEL TYPE             METHANE\nPOWER                  200 Л.С\nMAX SPEED         100 КМ / H\nFUEL CONSUMPTION       18Л / 100КМ\nENGINE RESOURCE  15.000 КМ\nPRICE                            70.000 r";
            Texhar16.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  150 Л.С\nMAX SPEED         80 КМ / H\nFUEL CONSUMPTION       18Л / 100КМ\nENGINE RESOURCE  8.000 КМ\nPRICE                            50.000 r";
            Texhar17.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  180 Л.С\nMAX SPEED         90 КМ / H\nFUEL CONSUMPTION       15Л / 100КМ\nENGINE RESOURCE  11.000 КМ\nPRICE                            65.000 r";
            Texhar18.text = "FUEL TYPE             METHANE\nPOWER                  170 Л.С\nMAX SPEED         90 КМ / H\nFUEL CONSUMPTION       20Л / 100КМ\nENGINE RESOURCE  12.000 КМ\nPRICE                            90.000 r";
            Texhar19.text = "FUEL TYPE             PETROL\nPOWER                  150 Л.С\nMAX SPEED         60 КМ / H\nFUEL CONSUMPTION       25Л / 100КМ\nENGINE RESOURCE  3.000 КМ\nPRICE                            10.000 r";
            Texhar20.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  170 Л.С\nMAX SPEED         70 КМ / H\nFUEL CONSUMPTION       18Л / 100КМ\nENGINE RESOURCE  6.000 КМ\nPRICE                            15.000 r";
            Texhar21.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  200 Л.С\nMAX SPEED         80 КМ / H\nFUEL CONSUMPTION       14Л / 100КМ\nENGINE RESOURCE  10.000 КМ\nPRICE                            20.000 r";
            Texhar22.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  250 Л.С\nMAX SPEED         70 КМ / H\nFUEL CONSUMPTION       30Л / 100КМ\nENGINE RESOURCE  10.000 КМ\nPRICE                            70.000 r";
            Texhar23.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  280 Л.С\nMAX SPEED         80 КМ / H\nFUEL CONSUMPTION       25Л / 100КМ\nENGINE RESOURCE  12.000 КМ\nPRICE                            90.000 r";
            Texhar24.text = "FUEL TYPE             METHANE\nPOWER                  320 Л.С\nMAX SPEED         90 КМ / H\nFUEL CONSUMPTION       35Л / 100КМ\nENGINE RESOURCE  15.000 КМ\nPRICE                            140.000 r";
            Texhar25.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  360 Л.С\nMAX SPEED         80 КМ / H\nFUEL CONSUMPTION       28Л / 100КМ\nENGINE RESOURCE  10.000 КМ\nPRICE                            50.000 r";
            Texhar26.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  400 Л.С\nMAX SPEED         90 КМ / H\nFUEL CONSUMPTION       25Л / 100КМ\nENGINE RESOURCE  12.000 КМ\nPRICE                            80.000 r";
            Texhar27.text = "FUEL TYPE             METHANE\nPOWER                  460 Л.С\nMAX SPEED         100 КМ / H\nFUEL CONSUMPTION       35Л / 100КМ\nENGINE RESOURCE  15.000 КМ\nPRICE                            180.000 r";
            Texhar28.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  420 Л.С\nMAX SPEED         100 КМ / H\nFUEL CONSUMPTION       40Л / 100КМ\nENGINE RESOURCE  8.000 КМ\nPRICE                            90.000 r";
            Texhar29.text = "FUEL TYPE             DIESEL FUEL\nPOWER                  460 Л.С\nMAX SPEED         100 КМ / H\nFUEL CONSUMPTION       35Л / 100КМ\nENGINE RESOURCE  10.000 КМ\nPRICE                            120.000 r";
            Texhar30.text = "FUEL TYPE             METHANE\nPOWER                  520 Л.С\nMAX SPEED         110 КМ / H\nFUEL CONSUMPTION       50Л / 100КМ\nENGINE RESOURCE  14.000 КМ\nPRICE                            200.000 r";

            btnBuyNewDvsTx.text = "BUY";
            btnYouHaveDvsTx.text = "INSTALLED";

            TexharKolodki1.text = "STANDARD BRAKES\nRESOURCE  3.000 km\nPRICE   500 R";
            TexharKolodki2.text = "GOOD BRAKES\nRESOURCE  5.000 km\nPRICE   700 R";
            TexharKolodki3.text = "VERY EFFECTIVE BRAKES\nRESOURCE  8.000 km\nPRICE   100 R";
            TexharKolodki4.text = "STANDARD BRAKES\nRESOURCE  4.000 km\nPRICE   2.000 R";
            TexharKolodki5.text = "GOOD BRAKES\nRESOURCE  7.000 km\nPRICE   2.500 R";
            TexharKolodki6.text = "VERY EFFECTIVE BRAKES\nRESOURCE  9.000 km\nPRICE   3.000 R";
            TexharKolodki7.text = "STANDARD BRAKES\nRESOURCE  5.000 km\nPRICE   3.000 R";
            TexharKolodki8.text = "GOOD BRAKES\nRESOURCE  10.000 km\nPRICE   5.000 R";
            TexharKolodki9.text = "VERY EFFECTIVE BRAKES\nRESOURCE  12.000 km\nPRICE   7.000 R";
            TexharKolodki10.text = "STANDARD BRAKES\nRESOURCE  4.000 km\nPRICE   7.000 R";
            TexharKolodki11.text = "GOOD BRAKES\nRESOURCE  6.000 km\nPRICE   9.000 R";
            TexharKolodki12.text = "VERY EFFECTIVE BRAKES\nRESOURCE  10.000 km\nPRICE   11.000 R";
            TexharKolodki13.text = "STANDARD BRAKES\nRESOURCE  5.000 km\nPRICE   3.000 R";
            TexharKolodki14.text = "GOOD BRAKES\nRESOURCE  10.000 km\nPRICE   5.000 R";
            TexharKolodki15.text = "VERY EFFECTIVE BRAKES\nRESOURCE  13.000 km\nPRICE   7.000 R";
            TexharKolodki16.text = "STANDARD BRAKES\nRESOURCE  4.000 km\nPRICE   5.000 R";
            TexharKolodki17.text = "GOOD BRAKES\nRESOURCE  7.000 km\nPRICE   7.000 R";
            TexharKolodki18.text = "VERY EFFECTIVE BRAKES\nRESOURCE  10.000 km\nPRICE   9.000 R";
            TexharKolodki19.text = "STANDARD BRAKES\nRESOURCE  5.000 km\nPRICE   8.000 R";
            TexharKolodki20.text = "GOOD BRAKES\nRESOURCE  7.000 km\nPRICE   10.000 R";
            TexharKolodki21.text = "VERY EFFECTIVE BRAKES\nRESOURCE  12.000 km\nPRICE   12.000 R";
            TexharKolodki22.text = "STANDARD BRAKES\nRESOURCE  5.000 km\nPRICE   12.000 R";
            TexharKolodki23.text = "GOOD BRAKES\nRESOURCE  7.000 km\nPRICE   16.000 R";
            TexharKolodki24.text = "VERY EFFECTIVE BRAKES\nRESOURCE  10.000 km\nPRICE   20.000 R";
            TexharKolodki25.text = "STANDARD BRAKES\nRESOURCE  6.000 km\nPRICE   9.000 R";
            TexharKolodki26.text = "GOOD BRAKES\nRESOURCE  10.000 km\nPRICE   12.000 R";
            TexharKolodki27.text = "VERY EFFECTIVE BRAKES\nRESOURCE  15.000 km\nPRICE   15.000 R";
            TexharKolodki28.text = "STANDARD BRAKES\nRESOURCE  5.000 km\nPRICE   12.000 R";
            TexharKolodki29.text = "GOOD BRAKES\nRESOURCE  8.000 km\nPRICE   18.000 R";
            TexharKolodki30.text = "VERY EFFECTIVE BRAKES\nRESOURCE  12.000 km\nPRICE   22.000 R";

            btnBuyKolodkiTx.text = "BUY";
            btnYouHaveKolodkiTx.text = "INSTALLED";

            ATTENTIONtx.text = "!!! ATTENTION !!!\nIT IS POSSIBLE TO BUY ONLY ONE FUEL TANK";
            btnBuyBakTx.text = "BUY";
            btnYouHaveBakiTx.text = "INSTALLED";
            NMBakiTx.text = "NOT ENOUGH\nMONEY";
            btnNMBakiTx.text = "OK";
            #endregion
            #region Bank
            btnTakeMoneyTx.text = "TAKE MONEY IN DEBT";
            btnReturnMoneyTx.text = "REPAY";
            BankInfoTx.text = "IF YOU HAVE A NEGATIVE OR ZERO BALANCE, THE BANK WILL INCREASE IT UP TO 10.000R\n\nYOU MUST RETURN THE DEBT\n\nELSE, THE BANK HAS ITS PERCENTAGE FROM EACH TRIP";
            ProcentInfoTx.text = "PERCENT TABLE\n\nBEFORE 14.999 R:\n10 %\n\nFROM  15.000 r TO  24.999 r:\n20 %\n\nFROM 25.000 r:\n30 % ";
            NMBankTx.text = "NOT ENOUGH\nMONEY";
            btnNMBankTx.text = "OK";
            #endregion
            #region Avtosalon
            PICUPtx.text = "Old and rusty pickup truck. Drives slowly, takes little load, high fuel consumption and often breaks down, but for a start it will work!";
            VENtx.text = "Not a dream, of course, but worth the money. Nice on the go and nimble.";
            COMBItx.text = "In combination with a trailer - good carrying capacity, plus high top speed, plus low fuel consumption and impeccable reliability makes this car the best! Buy it, you won't regret it!";
            FURGONtx.text = "Good payload makes this vehicle a valuable asset in its class!";
            CARGOtx.text = "Fast and reliable truck! Worth your money! We must take!";
            FINOtx.text = "Good lifting capacity, good reliability, acceptable fuel consumption. This truck is clearly worth your money!";
            FORBtx.text = "Old and rusty tractor. Ate goes, but it's not expensive either. I will not dissuade ... buy and try.";
            Pricep1tx.text = "Old and rusty trailer. Everything is better than nothing.";
            Pricep2tx.text = "The most common trailer for a small car.";
            pricep3tx.text = "Nice trailer. You can hardly find it better in this class.";
            pricep4tx.text = "Not. This is the best trailer!";
            pricep5tx.text = "Not bad, not expensive, not a big tandem. Suitable for many cars in its class.";
            pricep6tx.text = "Large flatbed trailer. There are better ones, but this is not certain.";
            pricep7tx.text = "An old and rusty semi-trailer. As they say in these parts - I bought FORB, buy this trailer too.";
            MARCKtx.text = "Serious truck! And he takes a lot and supports a lot of trailers. Reliable and worthy!";
            FREDYtx.text = "The same as MARCK only more beautiful, bigger and more reliable.";
            MAGNAtx.text = "Good tractor. Any semi-trailer is suitable. Reliable, comfortable, fast";
            BIGTRUCKtx.text = "A very powerful and very fast truck.";
            pricep8tx.text = "Not a bad semi-trailer. Suitable for any tractor.";
            pricep9tx.text = "Nice and roomy! I would take it, but it's up to you!";
            pricep10tx.text = "Nice European semi-trailer. Smooth running.";
            pricep11tx.text = "The largest semi-trailer. What is there to think !? Buy it!";
            pricep12tx.text = "Roomy tandem. ";
            pricep13tx.text = "The best trailer in this class.";

            NoCategory.text = "DISCOVER THE CATEGORY";
            YHAvtosalon.text = "IN THE GARAGE";
            BuyCar.text = "BUY";
            btnNMAvtosalon.text = "OK";
            NMAvtosalon.text = "NOT MONEY";
            #endregion
            #region AZS
            azsRUS.SetActive(false);
            AZSeng.SetActive(true);
            ImgMetRus.SetActive(false);
            ImgMetEng.SetActive(true);
            ImgBenRus.SetActive(false);
            ImgBenEng.SetActive(true);
            ImgGazRus.SetActive(false);
            ImgGazEng.SetActive(true);
            ImgDtRus.SetActive(false);
            ImgDtEng.SetActive(true);
            btnMetanTx.text = "Refuel";
            btnBenzinTx.text = "Refuel";
            btnGazTx.text = "Refuel";
            btnDtTx.text = "Refuel";
            #endregion
            #region DRIVER'S LICENSE            
            Bbuy.text = "OPEN FOR 5000R";
            Bclose.text = "CLOSED";
            Bopen.text = "OPEN";

            Cbuy.text = "OPEN FOR 30.000R";
            Cclose.text = "CLOSED";
            Сopen.text = "OPEN";

            BEbuy.text = "OPEN FOR 1.000R";
            BEclose.text = "CLOSED";
            BEopen.text = "OPEN";

            CEbuy.text = "OPEN FOR 50.000R";
            CEclose.text = "CLOSED";
            CEopen.text = "OPEN";

            NameTx.text = "DRIVER'S LICENSE";
            NMDL.text = "NOT ENOUGH\nMONEY";
            btnNMDL.text = "OK";
            #endregion
            #region EXIT            
            ExitTx.text = "Already leaving?";
            YesTx.text = "Yes";
            NoTx.text = "Not";
            #endregion
        }
    }
}
