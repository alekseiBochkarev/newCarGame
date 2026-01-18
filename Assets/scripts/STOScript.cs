using Cars;
using UnityEngine;
using UnityEngine.UI;

public class StoScript : MonoBehaviour
{
    [SerializeField] private SuspensionDatabase suspensionDatabase;
    [SerializeField] private Transform suspensionPanelParent;
    [SerializeField] private GameObject suspensionButtonPrefab;
    [SerializeField] private EngineDatabase engineDatabase;
    [SerializeField] private Transform enginePanelParent;
    [SerializeField] private GameObject engineButtonPrefab;
    [SerializeField] private BrakePadDatabase brakePadDatabase;
    [SerializeField] private Transform brakePanelParent;
    [SerializeField] private GameObject brakeButtonPrefab;
    [SerializeField] private FuelTankDatabase fuelTankDatabase;
    [SerializeField] private Transform fuelTankPanelParent;
    [SerializeField] private GameObject fuelTankButtonPrefab;
    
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

    void OnEnable()
    {
        var db = VehicleDatabaseHolder.Instance.vehicleDatabase;
        var entry = db.vehicles.Find(v => v.carNumber == Main.CarNumber);
        var state = VehicleSaveSystem.LoadVehicleState(entry.data.id);
        _vehicle = new VehicleRuntime(entry.data, state);
        _vehicle.ApplyInstalledParts();

        engineButton.onClick.AddListener(ShowEngineOptions);
        brakeButton.onClick.AddListener(ShowBrakeOptions);
        fuelTankButton.onClick.AddListener(ShowFuelTankOptions);
    }
    
    void ShowFuelTankOptions()
    {
        ClearFuelTankPanel();

        var compatible = fuelTankDatabase.GetCompatible(_vehicle.vehicleData);
        foreach (var tank in compatible)
        {
            var buttonGO = Instantiate(fuelTankButtonPrefab, fuelTankPanelParent);
            var button = buttonGO.GetComponent<Button>();
            var label = buttonGO.GetComponentInChildren<Text>();
            label.text = $"{tank.partName} ({tank.price} R)";

            button.onClick.AddListener(() => TryBuyFuelTank(tank));
        }
    }
    
    void TryBuyFuelTank(FuelTankData tank)
    {
        if (Main.Money >= tank.price)
        {
            Main.Money -= tank.price;
            _vehicle.InstallPart(tank);
            VehicleSaveSystem.SaveVehicleState(_vehicle.ToSaveData());
        }
        else
        {
            Debug.Log("Недостаточно средств");
            notMoney.SetActive(true);
        }

        UpdateFuelTankUI();
    }
    
    void ClearFuelTankPanel()
    {
        foreach (Transform child in fuelTankPanelParent)
        {
            Destroy(child.gameObject);
        }
    }
    
    void UpdateFuelTankUI()
    {
        var installed = _vehicle.GetInstalledPart<FuelTankData>();
        if (installed != null)
        {
            Debug.Log($"Установлен бак: {installed.partData.partName}");
        }
    }

    void ShowSuspensionOptions()
    {
        ClearSuspensionPanel();

        var compatible = suspensionDatabase.GetCompatible(_vehicle.vehicleData);
        foreach (var suspension in compatible)
        {
            var buttonGO = Instantiate(suspensionButtonPrefab, suspensionPanelParent);
            var button = buttonGO.GetComponent<Button>();
            var label = buttonGO.GetComponentInChildren<Text>();
            label.text = $"{suspension.partName} ({suspension.price} R)";

            button.onClick.AddListener(() => TryBuySuspension(suspension));
        }
    }

    void TryBuySuspension(SuspensionData suspension)
    {
        if (Main.Money >= suspension.price)
        {
            Main.Money -= suspension.price;
            _vehicle.InstallPart(suspension);
            VehicleSaveSystem.SaveVehicleState(_vehicle.ToSaveData());

            Debug.Log($"Установлены рессоры: {suspension.partName}");
        }
        else
        {
            Debug.Log("Недостаточно средств");
            notMoney.SetActive(true);
        }
    }

    void ClearSuspensionPanel()
    {
        foreach (Transform child in suspensionPanelParent)
        {
            Destroy(child.gameObject);
        }
    }

    void ShowEngineOptions()
    {
        ClearEnginePanel();

        var compatible = engineDatabase.GetCompatible(_vehicle.vehicleData);
        foreach (var engine in compatible)
        {
            var buttonGO = Instantiate(engineButtonPrefab, enginePanelParent);
            var button = buttonGO.GetComponent<Button>();
            var label = buttonGO.GetComponentInChildren<Text>();
            label.text = $"{engine.partName} ({engine.price} R)";

            button.onClick.AddListener(() => TryBuyEngine(engine));
        }
    }

    void TryBuyEngine(EngineData engine)
    {
        if (Main.Money >= engine.price)
        {
            Main.Money -= engine.price;
            _vehicle.InstallPart(engine);
            VehicleSaveSystem.SaveVehicleState(_vehicle.ToSaveData());

            Debug.Log($"Установлен мотор: {engine.partName}");
        }
        else
        {
            Debug.Log("Недостаточно средств");
            notMoney.SetActive(true);
        }

        Updater();
    }

    void ClearEnginePanel()
    {
        foreach (Transform child in enginePanelParent)
        {
            Destroy(child.gameObject);
        }
    }
    
    void UpdateResourceTexts()
    {
        var engine = _vehicle.GetInstalledPart<EngineData>();
        var brakes = _vehicle.GetInstalledPart<BrakePadData>();

        int motorRes = (int)(engine?.currentDurability ?? 0);
        int kolodkiRes = (int)(brakes?.currentDurability ?? 0);

        float motorMax = engine?.partData.MaxDurability ?? 1f;
        float koeff = motorRes / motorMax;
        int costMotor = (int)((1 - koeff) * engine?.partData.price * 0.7f);

        if (Main.Language == 1)
        {
            motortextcur.text = $"Ресурс: {motorRes} km";
            kolodkitextcur.text = $"Ресурс: {kolodkiRes} km";
            costmotorText.text = $"Цена: {costMotor} R";
            costkolotdkiText.text = $"Цена: {brakes?.partData.price ?? 0} R";
        }
        else
        {
            motortextcur.text = $"Resource: {motorRes} km";
            kolodkitextcur.text = $"Resource: {kolodkiRes} km";
            costmotorText.text = $"Price: {costMotor} R";
            costkolotdkiText.text = $"Price: {brakes?.partData.price ?? 0} R";
        }
    }
    
    void UpdateAntiradarUI()
    {
        bool hasAntiradar = Dvigateli.Antiradar >= 1;
        bBuyAntiradar.SetActive(!hasAntiradar);
        bBoughtAntiradar.SetActive(hasAntiradar);
    }
    
    void LoadVehicleRuntime()
    {
        var db = VehicleDatabaseHolder.Instance.vehicleDatabase;
        var entry = db.vehicles.Find(v => v.carNumber == Main.CarNumber);
        var state = VehicleSaveSystem.LoadVehicleState(entry.data.id);
        _vehicle = new VehicleRuntime(entry.data, state);
        _vehicle.ApplyInstalledParts();
    }
    
    void ShowBrakeOptions()
    {
        ClearBrakePanel();

        var compatible = brakePadDatabase.GetCompatible(_vehicle.vehicleData);
        foreach (var pad in compatible)
        {
            var buttonGO = Instantiate(brakeButtonPrefab, brakePanelParent);
            var button = buttonGO.GetComponent<Button>();
            var label = buttonGO.GetComponentInChildren<Text>();
            label.text = $"{pad.partName} ({pad.price} R)";

            button.onClick.AddListener(() => TryBuyBrakePad(pad));
        }
    }
    
    void TryBuyBrakePad(BrakePadData pad)
    {
        if (Main.Money >= pad.price)
        {
            Main.Money -= pad.price;
            _vehicle.InstallPart(pad);
            VehicleSaveSystem.SaveVehicleState(_vehicle.ToSaveData());
            
            Debug.Log($"Установлена колодка: {pad.partName}");
        }
        else
        {
            Debug.Log("Недостаточно средств");
            notMoney.SetActive(true);
        }

        UpdateBrakeUI();
    }
    
    void ClearBrakePanel()
    {
        foreach (Transform child in brakePanelParent)
        {
            Destroy(child.gameObject);
        }
    }
    
    void UpdateBrakeUI()
    {
        var installed = _vehicle.GetInstalledPart<BrakePadData>();
        if (installed != null)
        {
            // Можно подсветить кнопку, показать "установлено", и т.д.
            Debug.Log($"Установлены колодки: {installed.partData.partName}");
        }
    }
    
    void Updater()
    {
        LoadVehicleRuntime();
        UpdateAntiradarUI();
        //ShowInstalledParts();
        UpdateResourceTexts();
    }
    
    
    
}
