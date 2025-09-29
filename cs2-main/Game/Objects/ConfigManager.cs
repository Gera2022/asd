using System.IO;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

public class Config
{
    public bool drawBox { get; set; }
    public bool drawLine { get; set; }
    public bool drawHealth { get; set; }
    public bool drawHealthBar { get; set; }
    [JsonIgnore]  // Add this attribute to ignore the IntPtr during serialization
    public IntPtr localPlayerPawn { get; set; }
    public bool enableVisibilityCheck { get; set; }
    public bool EnableName { get; set; }
    public bool boneEsp { get; set; }
    public bool drawHead { get; set; }
    public bool fillBox { get; set; }
    public bool weaponESP { get; set; }
    public bool cornerBox { get; set; }
    public bool ShowRank { get; set; }
    public bool drawArmor { get; set; }
    public bool drawArmorBar { get; set; }
    public bool meter { get; set; }
    public bool rainbowEsp { get; set; }
    public bool showScoped { get; set; }
    public bool showFlashed { get; set; }
    public bool showMoney { get; set; }
    public bool glow { get; set; }
    public bool directionalhint { get; set; }
    public bool fovChanger { get; set; }
    public bool HitMarker { get; set; }
    public bool antiFlash { get; set; }
    public bool radar { get; set; }
    public bool bhop { get; set; }
    public bool bombTimer { get; set; }
    public bool triggerbot { get; set; }
    public bool isCounting { get; set; }
    public bool bypassStream { get; set; }
    public bool show { get; set; }
    public bool bombPlanted { get; set; }
    public bool aimbot { get; set; }
    public bool silent { get; set; }
    public bool spottedCheck { get; set; }
    public bool aimOnClosestBone { get; set; }
    public bool aimonteammate { get; set; }
    public bool drawFOVCircle { get; set; }
    public bool RecoilControlSystem { get; set; }
    public bool jumpShot { get; set; }
    public bool customCrosshair { get; set; }
    public bool onlySnipers { get; set; }
    public bool showDuringScoped { get; set; }
    public bool isButtonPressed { get; set; }
    public bool captureInput { get; set; }
    public bool skinChanger { get; set; }
    public bool thirdperson { get; set; }
    public int headRadius { get; set; }
    public int FOV { get; set; }
    public int AimbotFOV { get; set; }
    public int aimSmoothing { get; set; }
    public int captureKey { get; set; }
    public int aimbotInput { get; set; }
    public int delayTime { get; set; }
    public int firecooldown { get; set; }
    public int minholdTime { get; set; }
    public uint colorValue { get; set; }
    public float r { get; set; }
    public float g { get; set; }
    public float b { get; set; }
    public float boneThickness { get; set; }
    public float timeLeft { get; set; }
    public float boxTransparency { get; set; }
    public float defuseTime { get; set; }
    public float crosshairSize { get; set; }
    public float crosshairStrokeSize { get; set; }
    public float crosshairThickness { get; set; }
    public float crosshairGap { get; set; }
    public string? Site { get; set; }
    public string? inputText { get; set; }
    public string? inputTextMultiline { get; set; }
    public string CrosshairColor { get; set; } = "1,1,1,1"; // Default white
    public string enemyColor { get; set; } = "1,0,0,1";     // Default red
    public string teamColor { get; set; } = "0,1,0,1";      // Default green
    public string textColor { get; set; } = "1,1,1,1";      // Default white
    public string hiddenColor { get; set; } = "0,0,0,1";    // Default black
    public string CircleColor { get; set; } = "0,0,1,1";    // Default blue
    public string CrosshairStrokeColor { get; set; } = "0,0,0,1"; // Default black
    public string enemySkeletonColor { get; set; } = "1,0,0,1";   // Default red
    public string _color { get; set; } = "1,1,1,1";         // Default white
}

public class ConfigManager
{
    private string configDirectoryPath;

    public ConfigManager(string directory)
    {
        // Get the full path to the Configs folder
        configDirectoryPath = Path.GetFullPath("Configs");

        // Ensure the directory exists
        if (!Directory.Exists(configDirectoryPath))
        {
            Directory.CreateDirectory(configDirectoryPath);
        }
    }

    // Save the config to a file with a custom name
    public void SaveConfig(Config config, string fileName)
    {
        string filePath = Path.Combine(configDirectoryPath, $"{fileName}.json");
        string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }

    // Load the config from a file with a custom name
    public Config LoadConfig(string configName)
    {
        string filePath = Path.Combine(configDirectoryPath, $"{configName}.json");

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<Config>(json);
        }
        else
        {
            return new Config(); // Return default config if file doesn't exist
        }
    }

    public List<string> GetAvailableConfigs()
    {
        if (Directory.Exists(configDirectoryPath))
        {
            return Directory.GetFiles(configDirectoryPath, "*.json")
                            .Select(Path.GetFileNameWithoutExtension)
                            .ToList();
        }
        return new List<string>();
    }
}
