using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SimulationManager : MonoBehaviour
{
    // --- 1. Population Variables ---
    [Header("Current Population Data")]
    public float P_SL;
    public float P_FS;
    public float P_RH;
    public float P_SW;
    public float P_GF;
    public float P_CB;
    public float W_Waste;
    public int turnCount = 0;

    // --- 2. UI/Input Links ---
    [Header("Environmental Value Displays")]
    public TextMeshProUGUI LightValueText;
    public TextMeshProUGUI WaterValueText;
    public TextMeshProUGUI TempValueText;

    [Header("Environmental Sliders")]
    public Slider LightSlider;
    public Slider WaterSlider;
    public Slider TempSlider;

    [Header("Population Display Text")]
    public TextMeshProUGUI LichenText;
    public TextMeshProUGUI RockhopperText;
    public TextMeshProUGUI SpongeText;
    public TextMeshProUGUI WormText;
    public TextMeshProUGUI FungiText;
    public TextMeshProUGUI BeetleText;
    public TextMeshProUGUI WasteText;

    [Header("Turn Tracking")]
    public TextMeshProUGUI TurnCounter;

    // --- 3. Simulation Control ---
    public float tickInterval = 5f; // Simulation step every 5 seconds
    private float timer;

    void Start()
    {
        // Randomize initial populations within a reasonable range (e.g., 20 to 80)
        P_SL = Random.Range(30f, 70f);
        P_FS = Random.Range(30f, 70f);
        P_RH = Random.Range(20f, 50f); // Keep consumers lower at start
        P_SW = Random.Range(20f, 50f);
        P_GF = Random.Range(10f, 30f); // Start regulators low
        P_CB = Random.Range(5f, 15f);  // Predators should be rare
        W_Waste = Random.Range(0f, 20f);

        // Reset the turn counter
        turnCount = 0;

        // Initial UI Update so it doesn't show "50" for a split second
        UpdatePopulationDisplay();
    }

    void Update()
    {
        UpdatePopulationDisplay();
    }

    public void RunSimulationTick()
    {
        
        // 1. Get Environmental Inputs (E)
        float E_L = LightSlider.value;
        float E_W = WaterSlider.value;
        float E_T = TempSlider.value;

        // --- 2. Calculate Delta (Δ) for all species and Waste ---

        // 1. Sun Lichen (P_SL): Base Growth + Light Bonus/Penalty - Rockhopper Consumption
        float delta_P_SL = (P_SL * 0.1f) + (E_L - 5f) - (P_RH * 0.2f);

        // 2. Filter Sponges (P_FS): Base Growth + Water Preference - Worm Consumption
        float delta_P_FS = (P_FS * 0.15f) + ((E_W - 7f) * 0.5f) - (P_SW * 0.3f);

        // 3. Rockhoppers (P_RH): Lichen Consumption - Beetle Predation - Environment Penalty
        float delta_P_RH = (P_SL * 0.1f) - (P_CB * 0.15f) - Mathf.Abs(E_W - 3f) - Mathf.Abs(E_T - 8f);

        // 4. Scuttle Worms (P_SW): Sponge Consumption - Environment Penalty
        float delta_P_SW = (P_FS * 0.2f) - Mathf.Abs(E_W - 8f) - Mathf.Abs(E_T - 3f);

        // 5. Gloom Fungi (P_GF): Waste Consumption - Environment Penalty
        float delta_P_GF = (W_Waste * 0.1f) - Mathf.Abs(E_L - 3f) - Mathf.Abs(E_W - 8f);

        // 6. Cinder Beetles (P_CB): Rockhopper Consumption - Starvation - Environment Penalty
        float delta_P_CB = (P_RH * 0.15f) - 0.5f - Mathf.Abs(E_T - 8f);

        // 7. Waste (W_Waste): Rockhopper Output - Fungi Removal - Worm Removal
        float delta_W = (P_RH * 0.05f) - (P_GF * 0.1f) - (P_SW * 0.05f);

        // --- 3. Apply Updates and Constraints (P_new = P_old + ΔP) ---

        // Use the Mathf.Max(0f, P) constraint to prevent negative populations.
        P_SL += delta_P_SL; P_SL = Mathf.Max(0f, P_SL);
        P_FS += delta_P_FS; P_FS = Mathf.Max(0f, P_FS);
        P_RH += delta_P_RH; P_RH = Mathf.Max(0f, P_RH);
        P_SW += delta_P_SW; P_SW = Mathf.Max(0f, P_SW);
        P_GF += delta_P_GF; P_GF = Mathf.Max(0f, P_GF);
        P_CB += delta_P_CB; P_CB = Mathf.Max(0f, P_CB);

        // Waste is clamped between a min (0) and max (200) value.
        W_Waste += delta_W; W_Waste = Mathf.Clamp(W_Waste, 0f, 200f);

        // Display Turn Count
        turnCount++;
    }

    void UpdatePopulationDisplay()
    {
        // Update all TextMeshProUGUI fields with the current rounded population data
        LichenText.text = $"Sun Lichen: {Mathf.RoundToInt(P_SL)}";
        SpongeText.text = $"Filter Sponges: {Mathf.RoundToInt(P_FS)}";
        RockhopperText.text = $"Rockhoppers: {Mathf.RoundToInt(P_RH)}";
        WormText.text = $"Scuttle Worms: {Mathf.RoundToInt(P_SW)}";
        FungiText.text = $"Gloom Fungi: {Mathf.RoundToInt(P_GF)}";
        BeetleText.text = $"Cinder Beetles: {Mathf.RoundToInt(P_CB)}";
        WasteText.text = $"Waste/Nutrients: {Mathf.RoundToInt(W_Waste)}";

        LightValueText.text = LightSlider.value.ToString("F1");
        WaterValueText.text = WaterSlider.value.ToString("F1");
        TempValueText.text = TempSlider.value.ToString("F1");

        TurnCounter.text = $"Turn: {turnCount}";
    }
}