using System;
using System.Collections.Generic;
using Cars;
using UnityEngine;
using UnityEngine.UI;

public class StoScript : MonoBehaviour
{
    [Header("префаб кнопок на панелях запчатей (конкретные маторы/колодки и прочее")]
    [SerializeField] private GameObject partButtonPrefab;
    
    [Header("Подвеска")]
    [SerializeField] private GameObject suspensionPanelParent;
    [SerializeField] private Image suspensionInfoPanel;
    [SerializeField] private Text suspensionInfoText;
    [SerializeField] private Button buySuspensionButton;
    
    [Header("Двигатели")]
    [SerializeField] private GameObject enginePanelParent;
    [SerializeField] private Image engineInfoPanel;
    [SerializeField] private Text engineInfoText;
    [SerializeField] private Button buyEngineButton;
    
    [Header("Тормозные колодки")]
    [SerializeField] private GameObject brakePanelParent;
    [SerializeField] private Image brakeInfoPanel;
    [SerializeField] private Text brakeInfoText;
    [SerializeField] private Button buyBrakeButton;
    
    [Header("Баки")]
    [SerializeField] private GameObject fuelTankPanelParent;
    [SerializeField] private Image fuelTankInfoPanel;
    [SerializeField] private Text fuelTankInfoText;
    [SerializeField] private Button buyfuelTankButton;
    
    [Header("Кнопки выбора панелей покупки")]
    [SerializeField] private Button engineButton;
    [SerializeField] private Button brakeButton;
    [SerializeField] private Button fuelTankButton;
    
    public Text motortextcur;
    public Text kolodkitextcur;
    public Text costmotorText;
    public Text costkolotdkiText;
    
    [Header("кнопки купить антирадар и куплено")]
    [SerializeField] private GameObject bBuyAntiradar;
    [SerializeField] private GameObject bBoughtAntiradar;
    
    [SerializeField] private GameObject notMoney;

    private VehicleRuntime _vehicle;
    private VehicleState _state;
    private VehicleEntry _entry;

    void OnEnable()
    {
        var db = VehicleDatabaseHolder.Instance.vehicleDatabase;
        _entry = db.vehicles.Find(v => v.carNumber == Main.CarNumber);
        _state = VehicleSaveSystem.LoadVehicleState(_entry.data.id);
        _vehicle = new VehicleRuntime(_entry.data, _state);
        _vehicle.ApplyInstalledParts();

        engineButton.onClick.AddListener(ShowEngineOptions);
        brakeButton.onClick.AddListener(ShowBrakeOptions);
        fuelTankButton.onClick.AddListener(ShowFuelTankOptions);
        Updater();
        
        // Выводим отладочную информацию
        //LogVehicleState(_state, _vehicle.vehicleData);
    }
    
    private void LogVehicleState(VehicleState state, VehicleData data)
    {
        var debugPanel = FindObjectOfType<DebugPanel>();
        if (debugPanel == null || state == null || data == null) return;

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

        debugPanel.Log(log);
        
        if (state.installedParts != null)
        {
            foreach (var part in state.installedParts)
            {
                debugPanel.Log($"Installed Part: {part.partId}, Durability: {part.currentDurability}");
            }
        }
    }
    
    void LoadVehicleRuntime()
    {
        var db = VehicleDatabaseHolder.Instance.vehicleDatabase;
        var entry = db.vehicles.Find(v => v.carNumber == Main.CarNumber);
        var state = VehicleSaveSystem.LoadVehicleState(entry.data.id);
        _vehicle = new VehicleRuntime(entry.data, state);
        _vehicle.ApplyInstalledParts();
    }
    
    void ShowPartOptions<T>(
        List<T> compatibleParts,
        Transform parentTransform,
        Action<T> onClickCallback
    ) where T : PartData
    {
        foreach (var part in compatibleParts)
        {
            var buttonGO = Instantiate(partButtonPrefab, parentTransform);
            var button = buttonGO.GetComponent<Button>();
            var label = buttonGO.GetComponentInChildren<Text>();
            label.text = $"{part.partName} ({part.price} R)";

            var iconImage = buttonGO.GetComponent<Image>();
            if (iconImage != null && part.icon != null)
            {
                iconImage.sprite = part.icon;
            }

            button.onClick.AddListener(() => onClickCallback(part));
        }
    }
    
    void ClearPartPanel(Transform container)
    {
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
    }
    
    void TryBuyPart<T>(T part, Action<T> onSuccess = null) where T : PartData
    {
        if (Main.Money >= part.price)
        {
            Main.Money -= part.price;
            _vehicle.InstallPart(part);
            VehicleSaveSystem.SaveVehicleState(_vehicle.ToSaveData());

            Debug.Log($"Установлена запчасть: {part.partName}");

            onSuccess?.Invoke(part);
        }
        else
        {
            Debug.Log("Недостаточно средств");
            notMoney.SetActive(true);
        }

        Updater();
    }
    
    void ShowFuelTankOptions()
    {
        var compatible = VehicleDatabaseHolder.Instance.fuelTankDatabase.GetCompatible(_vehicle.vehicleData);
        
        fuelTankPanelParent.SetActive(true);

        var bBakiTransform = fuelTankPanelParent.transform.Find("Bbaki").transform;
        ClearPartPanel(bBakiTransform);

        ShowPartOptions(
            compatible,
            bBakiTransform,
            ShowFuelTankDetails
        );
    }
    
    void ShowFuelTankDetails(FuelTankData fuelTank)
    {
        fuelTankInfoPanel.gameObject.SetActive(true);

        // Установка изображения бака
        fuelTankInfoPanel.sprite = fuelTank.icon; 

        // Установка текста
        fuelTankInfoText.text =
            $"<b>{fuelTank.partName}</b>\n" +
            $"Объем: {fuelTank.maxFuel}\n" +
            $"Цена: {fuelTank.price} R";

        // Настройка кнопки
        buyfuelTankButton.gameObject.SetActive(true);
        buyfuelTankButton.onClick.RemoveAllListeners();
        buyfuelTankButton.onClick.AddListener(() => TryBuyPart(fuelTank, p => Debug.Log($"Установлен бак: {p.partName}" )));

        // Проверка, установлен ли уже этот двигатель
        if (_vehicle.HasPart(fuelTank))
        {
            buyfuelTankButton.interactable = false;
            buyfuelTankButton.GetComponentInChildren<Text>().text = "Установлен";
        }
        else
        {
            buyfuelTankButton.interactable = true;
            buyfuelTankButton.GetComponentInChildren<Text>().text = "Купить";
        }
    }
    
    void ShowSuspensionOptions()
    {
        var compatible = VehicleDatabaseHolder.Instance.suspensionDatabase.GetCompatible(_vehicle.vehicleData);
        
        suspensionPanelParent.SetActive(true);

        var bSuspensionTransform = suspensionPanelParent.transform.Find("Suspension").transform;
        ClearPartPanel(bSuspensionTransform);

        ShowPartOptions(
            compatible,
            bSuspensionTransform,
            ShowSuspensionDetails
        );
    }
    
    void ShowSuspensionDetails(SuspensionData suspension)
    {
        suspensionInfoPanel.gameObject.SetActive(true);

        // Установка изображения подвески
        suspensionInfoPanel.sprite = suspension.icon; 

        // Установка текста
        fuelTankInfoText.text =
            $"<b>{suspension.partName}</b>\n" +
            $"Грузоподъемность: {suspension.carrying}\n" +
            $"Цена: {suspension.price} R";

        // Настройка кнопки
        buySuspensionButton.gameObject.SetActive(true);
        buySuspensionButton.onClick.RemoveAllListeners();
        buySuspensionButton.onClick.AddListener(() => TryBuyPart(suspension, p => Debug.Log($"Установлена подвеска: {p.partName}" )));
        
        // Проверка, установлен ли уже этот двигатель
        if (_vehicle.HasPart(suspension))
        {
            buySuspensionButton.interactable = false;
            buySuspensionButton.GetComponentInChildren<Text>().text = "Установлен";
        }
        else
        {
            buySuspensionButton.interactable = true;
            buySuspensionButton.GetComponentInChildren<Text>().text = "Купить";
        }
    }
    
    void ShowEngineOptions()
    {
        var compatible = VehicleDatabaseHolder.Instance.engineDatabase.GetCompatible(_vehicle.vehicleData);
        enginePanelParent.SetActive(true);

        var bmotorsTransform = enginePanelParent.transform.Find("Bmotors").transform;
        ClearPartPanel(bmotorsTransform);

        ShowPartOptions(
            compatible,
            bmotorsTransform,
            ShowEngineDetails
        );
    }
    
    void ShowEngineDetails(EngineData engine)
    {
        engineInfoPanel.gameObject.SetActive(true);

        // Установка изображения мотора
        engineInfoPanel.sprite = engine.icon; // Предполагается, что в EngineData есть поле Sprite image

        // Установка текста
        engineInfoText.text =
            $"<b>{engine.partName}</b>\n" +
            $"Тип топлива: {engine.fuelType}\n" +
            $"Ускорение: {engine.acceleration} м/с²\n" +
            $"Макс. скорость: {engine.maxSpeed} км/ч\n" +
            $"Макс. мощность: {engine.maxDamage}\n" +
            $"Ресурс: {engine.motorResMax} км\n" +
            $"Цена: {engine.price} R";

        // Настройка кнопки
        buyEngineButton.gameObject.SetActive(true);
        buyEngineButton.onClick.RemoveAllListeners();
        buyEngineButton.onClick.AddListener(() => TryBuyPart(engine, p => Debug.Log($"Установлен двигатель: {p.partName}" )));
        
        // Проверка, установлен ли уже этот двигатель
        if (_vehicle.HasPart(engine))
        {
            buyEngineButton.interactable = false;
            buyEngineButton.GetComponentInChildren<Text>().text = "Установлен";
        }
        else
        {
            buyEngineButton.interactable = true;
            buyEngineButton.GetComponentInChildren<Text>().text = "Купить";
        }
    }
    
    void ShowBrakeOptions()
    {
        var compatible = VehicleDatabaseHolder.Instance.brakePadDatabase.GetCompatible(_vehicle.vehicleData);
        brakePanelParent.SetActive(true);

        var bBrakesTransform = brakePanelParent.transform.Find("Bkol").transform;
        ClearPartPanel(bBrakesTransform);

        ShowPartOptions(
            compatible,
            bBrakesTransform,
            ShowBrakePadsDetails
        );
    }
    
    void ShowBrakePadsDetails(BrakePadData brakePad)
    {
        brakeInfoPanel.gameObject.SetActive(true);

        // Установка изображения мотора
        brakeInfoPanel.sprite = brakePad.icon; // Предполагается, что в EngineData есть поле Sprite image

        // Установка текста
        brakeInfoText.text =
            $"<b>{brakePad.partName}</b>\n" +
            $"Торможение: {brakePad.maxBrakeForce}\n" +
            $"Ресурс: {brakePad.kolodkiResMax} км\n" +
            $"Цена: {brakePad.price} R";

        // Настройка кнопки
        buyBrakeButton.gameObject.SetActive(true);
        buyBrakeButton.onClick.RemoveAllListeners();
        buyBrakeButton.onClick.AddListener(() => TryBuyPart(brakePad, p => Debug.Log($"Установлены колодки: {p.partName}" )));
        

        // Проверка, установлен ли уже этот двигатель
        if (_vehicle.HasPart(brakePad))
        {
            buyBrakeButton.interactable = false;
            buyBrakeButton.GetComponentInChildren<Text>().text = "Установлен";
        }
        else
        {
            buyBrakeButton.interactable = true;
            buyBrakeButton.GetComponentInChildren<Text>().text = "Купить";
        }
    }
    
    void Updater()
    {
        _state = VehicleSaveSystem.LoadVehicleState(_entry.data.id);
        LoadVehicleRuntime();
        UpdateAntiradarUI();
        UpdateResourceTexts();
    }
    
    void UpdateResourceTexts()
    {
        //надо это или нет????
        var engine = _vehicle.GetInstalledPart<EngineData>();
        var brakes = _vehicle.GetInstalledPart<BrakePadData>();

        int motorRes = (int)(engine?.currentDurability ?? 0);
        int kolodkiRes = (int)(brakes?.currentDurability ?? 0);

        float motorMax = engine?.partData.MaxDurability ?? 1f;
        float koeff = motorRes / motorMax;
        int costMotor = (int)((1 - koeff) * engine?.partData.price * 0.7f);
        
        motortextcur.text = $"Ресурс: {motorRes} km";
        kolodkitextcur.text = $"Ресурс: {kolodkiRes} km";
        costmotorText.text = $"Цена: {costMotor} R";
        costkolotdkiText.text = $"Цена: {brakes?.partData.price ?? 0} R";
    }
    
    void UpdateAntiradarUI()
    {
        bool hasAntiradar = Dvigateli.Antiradar >= 1;
        Debug.Log($"hasAntiradar {hasAntiradar}");
        bBuyAntiradar.SetActive(!hasAntiradar);
        bBoughtAntiradar.SetActive(hasAntiradar);
    }
    
    public void CloseNotmoney()
    {
        notMoney.SetActive(false);
        Updater();
    }

    public void ClosePanels()
    {
        fuelTankPanelParent.SetActive(false);
        enginePanelParent.SetActive(false);
        brakePanelParent.SetActive(false);
        //suspensionPanelParent.SetActive(false);
    }
    
    public void RemontMotor () {
        var engine = _vehicle.GetInstalledPart<EngineData>();
        int motorRes = (int)(engine?.currentDurability ?? 0);
        float motorMax = engine?.partData.MaxDurability ?? 1f;
        float koefficient = motorRes / motorMax;
        var costMotor = (int)((1 - koefficient) * engine?.partData.price * 0.7f);
        
        if(Main.Money >= costMotor) { 
            Main.Money -= costMotor;
            engine.currentDurability = motorMax;
            _vehicle.state.acceleration = _vehicle.state.maxAcceleration;
            _vehicle.state.damage = _vehicle.state.maxDamage;
            Updater ();
        }
        else {
            notMoney.SetActive(true);
            Updater();
        }
    }

    public void RemontKolodki () {
        var brakes = _vehicle.GetInstalledPart<BrakePadData>();

        float kolodkiMax = brakes?.partData.MaxDurability ?? 1f;
        var costkolodki = brakes.partData.price;
        
        if(Main.Money >= costkolodki) { 
            Main.Money -= costkolodki;
            brakes.currentDurability = kolodkiMax;
            _vehicle.state.brakeForce = _vehicle.state.maxBrakeForce;
            Updater ();
        }
        else {
            notMoney.SetActive(true);
            Updater();
        }
    }
    
    //купить антирадар
    public void BuyAntiradar () {
        if(Main.Money >= 50000) { 
            Main.Money -= 50000;
            Dvigateli.Antiradar = 1;
        }
        else {
            notMoney.SetActive(true);
            Updater();
        }
    }
    
}
