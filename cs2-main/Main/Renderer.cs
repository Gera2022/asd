using ClickableTransparentOverlay;
using cs2.Game.Objects;
using ImGuiNET;
using Swed64;
using System.Collections.Concurrent;
using System.Numerics;
using System.Runtime.InteropServices;
using cs2;
using System;
using static cs2.Main.Renderer;
using cs2.Game.Structs;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace cs2.Main
{
    public class Renderer : Overlay
    {
        string fontPath = "C:\\Windows\\Fonts\\Arial.ttf";
        public Vector2 screenSize = new Vector2(1920,1080);

        public ConcurrentQueue<Entity> entities = new ConcurrentQueue<Entity>();
        private Entity localPlayer = new Entity();
        private readonly object entityLock = new object();

        private ConfigManager configManager = new ConfigManager("");

        Config currentConfig = new Config();

        //  ESP BOOLS

        public class VisualBools
        {
            public static bool drawBox = false;
            public static bool drawLine = false;
            public static bool drawHealth = false;
            public static bool drawHealthBar = false;
            public static bool enableVisibilityCheck = false;
            public static bool EnableName = false;
            public static bool boneEsp = false;
            public static bool drawHead = false;
            public static bool fillBox = false;
            public static bool weaponESP = false;
            public static bool cornerBox = false;
            public static bool ShowRank = false;
            public static bool drawArmor = false;
            public static bool drawArmorBar = false;
            public static bool meter = false;
            public static bool rainbowEsp = false;
            public static bool showScoped = false;
            public static bool showFlashed = false;
            public static bool showMoney = false;
            public static bool glow = false;          
            public static bool drawWeaponIcon = false;
            public static bool draw3dbox = false;
        }

        public class MiscBools
        {
            public static bool fovChanger = false;
            public static bool HitMarker = false;
            public static bool HitSound = false;
            public static bool antiFlash = false;
            public static bool bhop = false;
            public static bool bombTimer = false;
            public static bool triggerbot = false;
            public static bool bypassStream = false;
            public static bool skinChanger = false;
            public static bool grenadeTrajectory = false;
            public static bool noSky = false;
            public static bool jumpShot = false;
            public static bool RecoilControlSystem = false;
            public static bool directionalhint = false;
            public static bool soundEsp = false;
            public static bool nightMode = false;
        }

        public class MiscNumbers
        {
            public static float pitch = 0f;
            public static float yaw = 0f;
        }

        public class AimbotBools
        {
            public static bool aimOnClosestBone = false;
            public static bool aimonteammate = false;
            public static bool drawFOVCircle = false;
            public static bool aimbot = false;
            public static bool silent = false;
            public static bool spottedCheck = false;
            public static bool immunityCheck = false;
        }
        
        public class CrosshairBools
        {
            public static bool customCrosshair = false;
            public static bool onlySnipers = false;
            public static bool showDuringScoped = true;
        }

        public class RageBools
        {
            public static bool noSpread = false;         
            public static bool movementCorrection = false;
            public static bool fakeDuck = false;
            public static bool spinBot = false;
            public static bool rageAim = false;
        }

        public bool show = true;
        public bool markerActive = false;

        public bool bombPlanted = false;

        public bool isButtonPressed = false;
        public bool captureInput = false;

        public bool skinChanger = false;

        public bool thirdperson = false;   

        public bool showVisualWindow = false;
        public bool showAimbotWindow = false;
        public bool showMiscWindow = false;
        public bool showConfigWindow = false;
        public bool showSkinChangerWindow = false;
        public bool showCustomCrosshairWindow = false;
        public bool showColorWindow = false;

        public bool isVisualTabOpen = false;
        public bool isAimTabOpen = false;
        public bool isMiscTabOpen = false;
        public bool isColorTabOpen = false;
        public bool isConfigTabOpen = false;
        public bool isSkinchangerTabOpen = false;
        public bool isCrosshairTabOpen = false;

        public int headRadius = 1;
        public int FOV = 60;
        public int AimbotFOV = 50;
        public int aimSmoothing = 1;       
       
        public int captureKey = -1;
        public int aimbotInput = 0x05;

        public static int currentTab = 0;
        public int selectedHitSoundIndex = 0;

        public int delayTime = 150;
        public int firecooldown = 200;
        public int minholdTime = 50;
        public int rcsBullet = 1;
        public int HitmarkerTime = 200;

        public uint colorValue;

        public float r = 1.0f;
        public float g = 1.0f;
        public float b = 0.0f;

        public float boneThickness = 200;
        public float timeLeft = 0.00f;
        public float boxTransparency = 0.1f;
        public float defuseTime = 0.00f;

        public float crosshairSize = 14.00f;
        public float crosshairStrokeSize = 1.00f;
        public float crosshairThickness = 1.00f;
        public float crosshairGap = 6.00f;

        public float NightModeVal = 100.0f;

        public float pitch = 0.022000f;
        public float yaw = 0.022000f;

        public float[]? viewMatrix;

        public string? Site;
        public string inputText = "";
        private string customConfigName = "default";
        private string selectedConfigName = "";
        private bool showConfigDropdown = false;

        public Vector2 c4Pos;

        public IntPtr localPlayerPawn;
        //  COLORS

        public Vector4 enemyColor = new Vector4(1, 0, 0, 1); //default red
        public Vector4 teamColor = new Vector4(0, 1, 0, 1); //default green
        public Vector4 textColor = new Vector4(1, 1, 1, 1); //default white
        public Vector4 hiddenColor = new Vector4(0, 0, 0, 1);// default black
        public Vector4 CircleColor = new Vector4(1, 1, 1, 1);// default white
        public Vector4 CrosshairColor = new Vector4(0, 1, 0, 1);// default green
        public Vector4 CrosshairStrokeColor = new Vector4(0, 0, 0, 1);// default black
        public Vector4 enemySkeletonColor = new Vector4(1, 1, 1, 1); //default white
        public Vector4 _color = new Vector4(0.35f, 0.54f, 1.0f, 1.0f); // Default color: Whiteish blue

        public enum LinePosition
        {
            Bottom,
            Top,
            Middle,
            Left,
            Right
        }

        private static readonly string[] linePositionOptions = { "Bottom", "Top", "Middle", "Left", "Right" };
        public string[] hitSoundOptions = { "skeet.wav", "metal.wav", "cod.wav", "neverlose.wav", "minecraft.wav", "slap.wav", "tf2spy.wav", "waltuh.wav", "minicrit.wav", "allah.wav", "csodasnap.wav", "custom.wav" };

        public List<boneIds> selectedBones { get; set; } = new List<boneIds>();
        List<boneIds> availableBones = Enum.GetValues(typeof(boneIds)).Cast<boneIds>().ToList();
        private List<string> availableConfigs = new List<string>();

        Dictionary<string, IntPtr> weaponIcons = new Dictionary<string, IntPtr>();

        private LinePosition selectedLinePosition = LinePosition.Bottom;

        ImDrawListPtr drawList;

        public enum VirtualKeys
        {
            VK_LBUTTON = 0x01,
            VK_RBUTTON = 0x02,
            VK_CANCEL = 0x03,
            VK_MBUTTON = 0x04,
            VK_XBUTTON1 = 0x05,
            VK_XBUTTON2 = 0x06,
            VK_BACK = 0x08,
            VK_TAB = 0x09,
            VK_CLEAR = 0x0C,
            VK_RETURN = 0x0D,
            VK_SHIFT = 0x10,
            VK_CONTROL = 0x11,
            VK_MENU = 0x12,
            VK_PAUSE = 0x13,
            VK_CAPITAL = 0x14,
            VK_KANA = 0x15,
            VK_HANGUEL = 0x15,
            VK_HANGUL = 0x15,
            VK_IME_ON = 0x16,
            VK_JUNJA = 0x17,
            VK_FINAL = 0x18,
            VK_HANJA = 0x19,
            VK_KANJI = 0x19,
            VK_IME_OFF = 0x1A,
            VK_ESCAPE = 0x1B,
            VK_CONVERT = 0x1C,
            VK_NONCONVERT = 0x1D,
            VK_ACCEPT = 0x1E,
            VK_MODECHANGE = 0x1F,
            VK_SPACE = 0x20,
            VK_PRIOR = 0x21,
            VK_NEXT = 0x22,
            VK_END = 0x23,
            VK_HOME = 0x24,
            VK_LEFT = 0x25,
            VK_UP = 0x26,
            VK_RIGHT = 0x27,
            VK_DOWN = 0x28,
            VK_SELECT = 0x29,
            VK_PRINT = 0x2A,
            VK_EXECUTE = 0x2B,
            VK_SNAPSHOT = 0x2C,
            VK_INSERT = 0x2D,
            VK_DELETE = 0x2E,
            VK_HELP = 0x2F,
            VK_0 = 0x30,
            VK_1 = 0x31,
            VK_2 = 0x32,
            VK_3 = 0x33,
            VK_4 = 0x34,
            VK_5 = 0x35,
            VK_6 = 0x36,
            VK_7 = 0x37,
            VK_8 = 0x38,
            VK_9 = 0x39,
            VK_A = 0x41,
            VK_B = 0x42,
            VK_C = 0x43,
            VK_D = 0x44,
            VK_E = 0x45,
            VK_F = 0x46,
            VK_G = 0x47,
            VK_H = 0x48,
            VK_I = 0x49,
            VK_J = 0x4A,
            VK_K = 0x4B,
            VK_L = 0x4C,
            VK_M = 0x4D,
            VK_N = 0x4E,
            VK_O = 0x4F,
            VK_P = 0x50,
            VK_Q = 0x51,
            VK_R = 0x52,
            VK_S = 0x53,
            VK_T = 0x54,
            VK_U = 0x55,
            VK_V = 0x56,
            VK_W = 0x57,
            VK_X = 0x58,
            VK_Y = 0x59,
            VK_Z = 0x5A,
            VK_LWIN = 0x5B,
            VK_RWIN = 0x5C,
            VK_APPS = 0x5D,
            VK_SLEEP = 0x5F,
            VK_NUMPAD0 = 0x60,
            VK_NUMPAD1 = 0x61,
            VK_NUMPAD2 = 0x62,
            VK_NUMPAD3 = 0x63,
            VK_NUMPAD4 = 0x64,
            VK_NUMPAD5 = 0x65,
            VK_NUMPAD6 = 0x66,
            VK_NUMPAD7 = 0x67,
            VK_NUMPAD8 = 0x68,
            VK_NUMPAD9 = 0x69,
            VK_MULTIPLY = 0x6A,
            VK_ADD = 0x6B,
            VK_SEPARATOR = 0x6C,
            VK_SUBTRACT = 0x6D,
            VK_DECIMAL = 0x6E,
            VK_DIVIDE = 0x6F,
            VK_F1 = 0x70,
            VK_F2 = 0x71,
            VK_F3 = 0x72,
            VK_F4 = 0x73,
            VK_F5 = 0x74,
            VK_F6 = 0x75,
            VK_F7 = 0x76,
            VK_F8 = 0x77,
            VK_F9 = 0x78,
            VK_F10 = 0x79,
            VK_F11 = 0x7A,
            VK_F12 = 0x7B,
            VK_F13 = 0x7C,
            VK_F14 = 0x7D,
            VK_F15 = 0x7E,
            VK_F16 = 0x7F,
            VK_F17 = 0x80,
            VK_F18 = 0x81,
            VK_F19 = 0x82,
            VK_F20 = 0x83,
            VK_F21 = 0x84,
            VK_F22 = 0x85,
            VK_F23 = 0x86,
            VK_F24 = 0x87,
            VK_NUMLOCK = 0x90,
            VK_SCROLL = 0x91,
            VK_LSHIFT = 0xA0,
            VK_RSHIFT = 0xA1,
            VK_LCONTROL = 0xA2,
            VK_RCONTROL = 0xA3,
            VK_LMENU = 0xA4,
            VK_RMENU = 0xA5,
            VK_BROWSER_BACK = 0xA6,
            VK_BROWSER_FORWARD = 0xA7,
            VK_BROWSER_REFRESH = 0xA8,
            VK_BROWSER_STOP = 0xA9,
            VK_BROWSER_SEARCH = 0xAA,
            VK_BROWSER_FAVORITES = 0xAB,
            VK_BROWSER_HOME = 0xAC,
            VK_VOLUME_MUTE = 0xAD,
            VK_VOLUME_DOWN = 0xAE,
            VK_VOLUME_UP = 0xAF,
            VK_MEDIA_NEXT_TRACK = 0xB0,
            VK_MEDIA_PREV_TRACK = 0xB1,
            VK_MEDIA_STOP = 0xB2,
            VK_MEDIA_PLAY_PAUSE = 0xB3,
            VK_LAUNCH_MAIL = 0xB4,
            VK_LAUNCH_MEDIA_SELECT = 0xB5,
            VK_LAUNCH_APP1 = 0xB6,
            VK_LAUNCH_APP2 = 0xB7,
            VK_OEM_1 = 0xBA,
            VK_OEM_PLUS = 0xBB,
            VK_OEM_COMMA = 0xBC,
            VK_OEM_MINUS = 0xBD,
            VK_OEM_PERIOD = 0xBE,
            VK_OEM_2 = 0xBF,
            VK_OEM_3 = 0xC0,
            VK_OEM_4 = 0xDB,
            VK_OEM_5 = 0xDC,
            VK_OEM_6 = 0xDD,
            VK_OEM_7 = 0xDE,
            VK_OEM_8 = 0xDF,
            VK_OEM_102 = 0xE2,
            VK_PROCESSKEY = 0xE5,
            VK_PACKET = 0xE7,
            VK_ATTN = 0xF6,
            VK_CRSEL = 0xF7,
            VK_EXSEL = 0xF8,
            VK_EREOF = 0xF9,
            VK_PLAY = 0xFA,
            VK_ZOOM = 0xFB,
            VK_NONAME = 0xFC,
            VK_PA1 = 0xFD,
            VK_OEM_CLEAR = 0xFE
        }

        protected override void Render()
        {

            if (GetAsyncKeyState(0x2D) < 0)
            {
                show = !show;
                Thread.Sleep(500);
            }

            if (GetAsyncKeyState(0x23) < 0)
            {
                Environment.Exit(0);
            }

            if (show)
            {
                // Setting up ImGui style
                ImGuiStylePtr style = ImGui.GetStyle();
                style.AntiAliasedLines = true;
                style.WindowRounding = 4.0f;
                style.FrameRounding = 4.0f;
                style.GrabRounding = 4.0f;
                style.ScrollbarRounding = 4.0f;
                style.TabRounding = 4.0f;
                style.WindowPadding = new Vector2(10, 10);
                style.FramePadding = new Vector2(10, 4);
                style.ItemSpacing = new Vector2(10, 10);

                // Colors
                style.Colors[(int)ImGuiCol.WindowBg] = new Vector4(0.13f, 0.14f, 0.17f, 1.00f);
                style.Colors[(int)ImGuiCol.ChildBg] = new Vector4(0.16f, 0.17f, 0.20f, 1.00f);

                // Replace the font with a custom one
                ReplaceFont(fontPath, 15, FontGlyphRangeType.English);

                // Main overlay window
                ImGui.SetNextWindowPos(new Vector2(50, 50));
                ImGui.SetNextWindowSize(new Vector2(650, 450));

                if (ImGui.Begin("KEBAB OVERLAY - CS2", ImGuiWindowFlags.NoCollapse))
                {
                    // Tab bar for navigating sections
                    if (ImGui.BeginTabBar("MainTabBar"))
                    {
                        // Visual Tab
                        if (ImGui.BeginTabItem("Visual"))
                        {
                            ImGui.BeginChild("VisualSettings", new Vector2(0, 0), ImGuiChildFlags.Border);
                            ImGui.Text("Bounding Box");
                            AnimatedSwitch("Bounding Box", ref VisualBools.drawBox);
                            ImGui.SameLine();
                            AnimatedSwitch("3D Box", ref VisualBools.draw3dbox);
                            AnimatedSwitch("Rainbow ESP", ref VisualBools.rainbowEsp);
                            AnimatedSwitch("Corner Box", ref VisualBools.cornerBox);
                            AnimatedSwitch("Fill Box", ref VisualBools.fillBox);
                            CustomSliderFloat("Box Opacity", ref boxTransparency, 0.1f, 0.5f);
                            AnimatedSwitch("Draw Line", ref VisualBools.drawLine);
                            ImGui.Text("Draw Line Position");
                            int selectedPositionIndex = (int)selectedLinePosition; // Create a temporary variable
                            if (ImGui.Combo("##drawLinePosition", ref selectedPositionIndex, linePositionOptions, linePositionOptions.Length))
                            {
                                selectedLinePosition = (LinePosition)selectedPositionIndex; // Update the enum value
                            }
                            ImGui.Text("Box Options");
                            AnimatedSwitch("Show Rank", ref VisualBools.ShowRank);
                            AnimatedSwitch("Armor ESP", ref VisualBools.drawArmor);
                            ImGui.SameLine();
                            AnimatedSwitch("Armor Bar", ref VisualBools.drawArmorBar);
                            AnimatedSwitch("Player Health", ref VisualBools.drawHealth);
                            ImGui.SameLine();
                            AnimatedSwitch("Health Bar", ref VisualBools.drawHealthBar);
                            AnimatedSwitch("Name", ref VisualBools.EnableName);
                            ImGui.SameLine();
                            AnimatedSwitch("Distance", ref VisualBools.meter);
                            AnimatedSwitch("Spotted ESP", ref VisualBools.enableVisibilityCheck);
                            AnimatedSwitch("Weapon Name", ref VisualBools.weaponESP);
                            ImGui.SameLine();
                            AnimatedSwitch("Weapon Icon", ref VisualBools.drawWeaponIcon);
                            AnimatedSwitch("Money ESP", ref VisualBools.showMoney);
                            AnimatedSwitch("Flashed Check", ref VisualBools.showFlashed);
                            AnimatedSwitch("Scoped Check", ref VisualBools.showScoped);
                            ImGui.Text("Glow & Skeleton");
                            ImGui.Text("Note:To see the glow lower your brightness");
                            AnimatedSwitch("Glow", ref VisualBools.glow);
                            AnimatedSwitch("Skeleton", ref VisualBools.boneEsp);
                            ImGui.SameLine();
                            AnimatedSwitch("Head Bone", ref VisualBools.drawHead);
                            CustomSliderFloat("Bone Thickness", ref boneThickness, 4, 500);
                            CustomSliderInt("Head Radius", ref headRadius, 1, 20);
                            ImGui.EndChild();
                            ImGui.EndTabItem();
                        }

                        // Misc Tab
                        if (ImGui.BeginTabItem("Misc"))
                        {
                            ImGui.BeginChild("MiscSettings", new Vector2(0, 0), ImGuiChildFlags.Border);
                            ImGui.Text("FOV Changer");
                            AnimatedSwitch("FOV Changer", ref MiscBools.fovChanger);
                            ImGui.SameLine();
                            if (ImGui.Button("Reset FOV"))
                            {
                                FOV = 0;
                            }
                            CustomSliderInt("Field Of View", ref FOV, 0, 179);
                            ImGui.Text("Miscellaneous");
                            AnimatedSwitch("Anti Flash", ref MiscBools.antiFlash);
                            AnimatedSwitch("Bunnyhop", ref MiscBools.bhop);
                            AnimatedSwitch("Bomb Timer", ref MiscBools.bombTimer);
                            AnimatedSwitch("Jumpshot", ref MiscBools.jumpShot);
                            AnimatedSwitch("Bypass Streaming Software", ref MiscBools.bypassStream);
                            AnimatedSwitch("Directional hint", ref MiscBools.directionalhint);
                            AnimatedSwitch("Hitmarker", ref MiscBools.HitMarker);
                            AnimatedSwitch("Hitsounds", ref MiscBools.HitSound);
                            CustomSliderInt("Hitmarker Time", ref HitmarkerTime, 1, 1000);

                            // Combo box for selecting hit sounds
                            ImGui.Text("Select Hit Sound");
                            ImGui.Combo("##hitsoundCombo", ref selectedHitSoundIndex, hitSoundOptions, hitSoundOptions.Length);

                            AnimatedSwitch("Sound Esp", ref MiscBools.soundEsp);
                            if (ImGui.Button("Unload Cheats"))
                            {
                                Environment.Exit(0);
                            }
                            ImGui.Text("Auto shoot");
                            AnimatedSwitch("Trigger bot", ref MiscBools.triggerbot);
                            CustomSliderInt("Delay Time", ref delayTime, 1, 300);
                            CustomSliderInt("Minimum Hold Time", ref minholdTime, 1, 200);
                            CustomSliderInt("Fire Cooldown", ref firecooldown, 1, 300);
                            ImGui.Text("Recoil Control System");
                            AnimatedSwitch("RCS", ref MiscBools.RecoilControlSystem);
                            CustomSliderFloat("Yaw", ref yaw, 0.022000f, 1f);
                            CustomSliderFloat("Pitch", ref pitch, 0.022000f, 1f);
                            CustomSliderInt("RCS Bullet", ref rcsBullet, 1, 5);
                            ImGui.EndChild();
                            ImGui.EndTabItem();
                        }

                        // Aim Tab
                        if (ImGui.BeginTabItem("Aim"))
                        {
                            ImGui.BeginChild("AimSettings", new Vector2(0, 0), ImGuiChildFlags.Border);
                            ImGui.Text("Aimbot");
                            AnimatedSwitch("Aimbot", ref AimbotBools.aimbot);
                            AnimatedSwitch("Legitbot", ref AimbotBools.silent);
                            AnimatedSwitch("Spotted Check", ref AimbotBools.spottedCheck);
                            AnimatedSwitch("Friendly fire", ref AimbotBools.aimonteammate);
                            AnimatedSwitch("Immunity Check", ref AimbotBools.immunityCheck);
                            AnimatedSwitch("Circle", ref AimbotBools.drawFOVCircle);
                            if (ImGui.Button("Hotkey input"))
                            {
                                isButtonPressed = true;
                                captureInput = true;
                                inputText = "";
                                captureKey = -1;
                            }
                            if (isButtonPressed)
                            {
                                if (captureInput)
                                {
                                    ImGui.Text("Press any key ...");
                                }
                                else
                                {
                                    if (captureKey != -1)
                                    {
                                        string? captureKeyName = Enum.GetName(typeof(VirtualKeys), captureKey);
                                        aimbotInput = captureKey;

                                        ImGui.Text("Hotkey input: " + captureKeyName);
                                    }
                                    else
                                    {
                                        ImGui.Text("Hotkey input: None");
                                    }
                                }
                            }
                            CustomSliderInt("Field Of View", ref AimbotFOV, 10, 300);
                            CustomSliderInt("Smoothness", ref aimSmoothing, 0, 20);
                            ImGui.Text("Aiming");
                            AnimatedSwitch("Aim On Closest Bone", ref AimbotBools.aimOnClosestBone);
                            // Dropdown menu for bone selection
                            if (!AimbotBools.aimOnClosestBone)
                            {
                                // Generate the label with the selected bones, separated by commas
                                string selectedBoneLabel = selectedBones.Count > 0
                                    ? string.Join(",", selectedBones.Select(b => Enum.GetName(typeof(boneIds), b) ?? "Unknown Bone"))
                                    : "None"; // If no bones are selected, display "None"

                                // Dropdown menu for bone selection
                                if (ImGui.BeginCombo("Selected Bones", selectedBoneLabel))
                                {
                                    foreach (var bone in availableBones)
                                    {
                                        string boneName = Enum.GetName(typeof(boneIds), bone) ?? "Unknown Bone"; // Fallback to "Unknown Bone" if name is null
                                        bool isSelected = selectedBones.Contains(bone);

                                        if (ImGui.Selectable(boneName, isSelected))
                                        {
                                            if (isSelected)
                                                selectedBones.Remove(bone); // Use the enum type directly
                                            else
                                                selectedBones.Add(bone);
                                        }

                                        if (isSelected)
                                            ImGui.SetItemDefaultFocus();

                                    }
                                    ImGui.EndCombo();
                                }
                            }
                            AnimatedSwitch("Rage Aimbot", ref RageBools.rageAim);
                            //AnimatedSwitch("No Spread", ref RageBools.noSpread);
                            AnimatedSwitch("Movement Correction", ref RageBools.movementCorrection);
                            // AnimatedSwitch("Fake duck", ref RageBools.fakeDuck);
                            // AnimatedSwitch("Spinbot", ref RageBools.spinBot); 
                            AnimatedSwitch("Nightmode", ref MiscBools.nightMode);
                            CustomSliderFloat("Nightmode Darkness", ref NightModeVal, 0.1f, 255f);
                            ImGui.EndChild();
                            ImGui.EndTabItem();
                        }

                        // Color Tab
                        if (ImGui.BeginTabItem("Color"))
                        {
                            ImGui.BeginChild("ColorSettings", new Vector2(0, 0), ImGuiChildFlags.Border);
                            ImGui.Text("Colors");
                            ImGui.ColorEdit4("Team color", ref teamColor);
                            ImGui.ColorEdit4("Enemy color", ref enemyColor);
                            ImGui.ColorEdit4("Text color", ref textColor);
                            ImGui.ColorEdit4("Aimbot circle color", ref CircleColor);
                            ImGui.ColorEdit4("Enemy skeleton color", ref enemySkeletonColor);
                            Vector4 colorArray = new Vector4(_color.X, _color.Y, _color.Z, _color.W);
                            if (ImGui.ColorEdit4("Color", ref colorArray))
                            {
                                _color = new Vector4(colorArray[0], colorArray[1], colorArray[2], colorArray[3]);
                            }

                            colorValue = ColorToUint(_color);
                            ImGui.EndChild();
                            ImGui.EndTabItem();
                        }

                        // Custom Crosshair Tab
                        if (ImGui.BeginTabItem("Custom Crosshair"))
                        {
                            ImGui.BeginChild("CrosshairSettings", new Vector2(0, 0), ImGuiChildFlags.Border);
                            ImGui.Text("Crosshair");
                            AnimatedSwitch("Custom Crosshair", ref CrosshairBools.customCrosshair);
                            AnimatedSwitch("Only on snipers", ref CrosshairBools.onlySnipers);
                            AnimatedSwitch("Only show while scoped", ref CrosshairBools.showDuringScoped);
                            CustomSliderFloat("Size", ref crosshairSize, 1, 100);
                            CustomSliderFloat("Thickness", ref crosshairThickness, 1, 100);
                            CustomSliderFloat("Gap", ref crosshairGap, 1, 100);
                            CustomSliderFloat("Stroke Thickness", ref crosshairStrokeSize, 1, 100);
                            ImGui.ColorEdit4("Crosshair Color", ref CrosshairColor);
                            ImGui.ColorEdit4("Crosshair Stroke Color", ref CrosshairStrokeColor);
                            ImGui.EndChild();
                            ImGui.EndTabItem();
                        }

                        if (ImGui.BeginTabItem("Skin changer"))
                        {
                            AnimatedSwitch("Skinchanger", ref MiscBools.skinChanger);
                            CustomSliderFloat("Yaw", ref MiscNumbers.yaw, 0, 180);
                            CustomSliderFloat("Pitch", ref MiscNumbers.pitch, 0, 180);
                        }

                        // Configs Tab
                        if (ImGui.BeginTabItem("Configs"))
                        {
                            ImGui.BeginChild("ConfigSettings", new Vector2(0, 0), ImGuiChildFlags.Border);
                            ImGui.Text("Configs");

                            // Input text field for custom config name
                            ImGui.InputText("Config Name", ref customConfigName, 256);

                            if (ImGui.Button("Save Config"))
                            {
                                if (!string.IsNullOrEmpty(customConfigName))
                                {
                                    SaveCurrentConfig(customConfigName);
                                }
                                else
                                {
                                    ImGui.Text("Please enter a config name.");
                                }
                            }

                            // "Load Config" button
                            if (ImGui.Button("Load Config"))
                            {
                                availableConfigs = configManager.GetAvailableConfigs();
                                showConfigDropdown = true;
                            }

                            // Display dropdown if "Load Config" button is pressed
                            if (showConfigDropdown)
                            {
                                if (ImGui.BeginCombo("Select Config", selectedConfigName))
                                {
                                    foreach (var configName in availableConfigs)
                                    {
                                        bool isSelected = (configName == selectedConfigName);

                                        if (ImGui.Selectable(configName, isSelected))
                                        {
                                            selectedConfigName = configName;
                                            LoadSelectedConfig(selectedConfigName);
                                            showConfigDropdown = false; // Close the dropdown after selection
                                        }

                                        if (isSelected)
                                        {
                                            ImGui.SetItemDefaultFocus();
                                        }
                                    }
                                    ImGui.EndCombo();
                                }
                            }
                            ImGui.EndChild();
                            ImGui.EndTabItem();
                        }

                        // Unload Cheats Tab
                        if (ImGui.BeginTabItem("Unload Cheats"))
                        {
                            ImGui.BeginChild("UnloadSettings", new Vector2(0, 0));
                            Environment.Exit(0); // Unload cheats immediately
                            ImGui.EndChild();
                            ImGui.EndTabItem();
                        }

                        ImGui.EndTabBar();
                    }
                    ImGui.End();
                }
            }

            DrawOverlay(screenSize);
            drawList = ImGui.GetWindowDrawList();

            if (captureKey == 0x0 || captureKey == 0 || captureKey == -1)
                captureKey = 0x05;

            if (isButtonPressed && captureInput)
            {
                for (int key = 0; key < 256; key++)
                {
                    if ((GetAsyncKeyState(key) & 0x8000) != 0)
                    {
                        captureKey = key;
                        captureInput = false;
                    }
                }
            }

            if (VisualBools.drawLine)
            {
                foreach (var entity in entities)
                {
                    if (EntityOnScreen(entity))
                    {
                        DrawLineBasedOnPosition(entity); // Use the new method
                    }
                }
            }

            if (VisualBools.drawBox && !VisualBools.cornerBox && !VisualBools.draw3dbox)
            {
                foreach (var entity in entities)
                {
                    if (EntityOnScreen(entity))
                    {
                        DrawBox(entity);
                    }
                }
            }

            if (VisualBools.drawHealth)
            {
                foreach (var entity in entities)
                {
                    if (EntityOnScreen(entity))
                    {
                        DrawHealthBar(entity);
                    }
                }
            }

            if (VisualBools.weaponESP)
            {
                foreach (var entity in entities)
                {
                    if (EntityOnScreen(entity))
                    {
                        DrawWeapons(entity, 10);
                    }
                }
            }

            if (VisualBools.boneEsp)
            {
                foreach (var entity in entities)
                {
                    if (EntityOnScreen(entity))
                    {
                        DrawSkeletons(entity);
                    }
                }
            }

            if (VisualBools.EnableName)
            {
                foreach (var entity in entities)
                {
                    if (EntityOnScreen(entity))
                    {
                        DrawName(entity, 30);
                    }
                }
            }

            if (AimbotBools.drawFOVCircle)
            {
                DrawCircle();
            }

            if (VisualBools.fillBox && !VisualBools.draw3dbox)
            {
                foreach (var entity in entities)
                {
                    if (EntityOnScreen(entity))
                    {
                        FillBox(entity, boxTransparency);
                    }
                }
            }

            if (MiscBools.bombTimer)
            {
                BombTimer();
            }

            if (VisualBools.cornerBox && !VisualBools.draw3dbox)
            {
                foreach (var entity in entities)
                {
                    if (EntityOnScreen(entity))
                    {
                        CorneredBox(entity);
                    }
                }
            }

            if (VisualBools.ShowRank)
            {
                foreach (var entity in entities)
                {
                    if (EntityOnScreen(entity))
                    {
                        DrawRank(entity);
                    }
                }
            }

            if (VisualBools.drawArmor)
            {
                foreach (var entity in entities)
                {
                    if (EntityOnScreen(entity))
                    {
                        DrawArmor(entity);
                    }
                }
            }

            if (CrosshairBools.customCrosshair)
            {
                CustomCrosshair(crosshairSize, CrosshairColor, crosshairThickness, crosshairGap, CrosshairStrokeColor, crosshairStrokeSize);
            }

            if (VisualBools.showFlashed)
            {
                foreach (var entity in entities)
                {
                    if (EntityOnScreen(entity))
                    {
                        DrawFlashed(entity);
                    }
                }
            }

            if (VisualBools.showScoped)
            {
                foreach (var entity in entities)
                {
                    if (EntityOnScreen(entity))
                    {
                        DrawScoped(entity);
                    }
                }
            }             

            if (VisualBools.showMoney)
            {
                foreach (var entity in entities)
                {
                    if (EntityOnScreen(entity))
                    {
                        DrawMoney(entity);
                    }
                }
            }

            if (MiscBools.directionalhint)
            {
                foreach (var entity in entities)
                {
                    DrawHintArrow(entity, new Vector2(screenSize.X / 2, screenSize.Y / 2), 250);
                }
            }

            if (MiscBools.HitMarker && markerActive)
            {
                //draw method marker
                DrawMarker();
            }

            if (localPlayer.scoped && thirdperson)
            {
                DrawThirdpersonScope();
            }

            if (MiscBools.nightMode)
            {
                NightMode();           
            }
             
            if (VisualBools.draw3dbox)
            {
                foreach (var entity in entities)
                {
                    Draw3DBox(entity, entity.isCrouched, screenSize, viewMatrix);
                }
            }

        }

        bool EntityOnScreen(Entity entity)
        {
            if (entity.position2D.X > 0 && entity.position2D.X < screenSize.X && entity.position2D.Y > 0 && entity.position2D.Y < screenSize.Y)
            {
                return true;
            }
            return false;
        }

        private void DrawHealthBar(Entity entity)
        {
            if (entity != null)
            {
                // Calculate entity height and scaling factor
                float entityHeight = entity.position2D.Y - entity.viewPosition2D.Y;
                float textScaleFactor = Math.Min(entityHeight / 50.0f, 1.0f); // Cap the scale factor to avoid large text
                ImGui.SetWindowFontScale(textScaleFactor);

                float boxLeft = entity.viewPosition2D.X - entityHeight / 3;
                float boxRight = entity.position2D.X + entityHeight / 3;
                float barPercentWidth = 0.0199f;
                float barPixelWidth = barPercentWidth * (boxRight - boxLeft);

                float entityHp = (float)Math.Round(entity.health / 100f * 100);
                float barHeight = entityHeight;

                Vector2 barTop = new Vector2(boxLeft - barPixelWidth, entity.position2D.Y - barHeight);
                Vector2 barBottom = new Vector2(boxLeft, entity.position2D.Y);

                // Calculate the health text and its size
                string healthText = $"{entityHp} HP";
                Vector2 textSize = ImGui.CalcTextSize(healthText);

                // Adjust the X position based on the width of the text
                Vector2 textLocation = new Vector2(barTop.X - textSize.X - 10, barTop.Y + 12);

                Vector4 barColor = GetHealthBarColor(entityHp);
                Vector4 blackColor = new Vector4(0, 0, 0, 1); // Black color for the stroke

                Vector2[] offsets = new Vector2[]
                {
            new Vector2(-1, 0),
            new Vector2(1, 0),
            new Vector2(0, -1),
            new Vector2(0, 1),
            new Vector2(-1, -1),
            new Vector2(1, -1),
            new Vector2(-1, 1),
            new Vector2(1, 1)
                };

                // Draw the stroke for the text
                foreach (var offset in offsets)
                {
                    drawList.AddText(textLocation + offset, ImGui.ColorConvertFloat4ToU32(blackColor), healthText);
                }

                // Draw the actual health text
                drawList.AddText(textLocation, ImGui.ColorConvertFloat4ToU32(barColor), healthText);

                if (VisualBools.drawHealthBar)
                {
                    // Draw the stroke for the health bar
                    foreach (var offset in offsets)
                    {
                        drawList.AddRectFilled(barTop + offset, barBottom + offset, ImGui.ColorConvertFloat4ToU32(blackColor));
                    }

                    // Draw the actual health bar
                    drawList.AddRectFilled(barTop, barBottom, ImGui.ColorConvertFloat4ToU32(barColor));
                }

                // Reset font scale to default
                ImGui.SetWindowFontScale(1.0f);
            }
        }

        private Vector4 GetHealthBarColor(float healthPercentage)
        {
            if (healthPercentage >= 60f)
                return new Vector4(0, 1, 0, 1);
            else if (healthPercentage >= 25f)
                return new Vector4(1f, 0.647f, 0, 1);
            else
                return new Vector4(1, 0, 0, 1);
        }

        private void DrawName(Entity entity, int yOffset)   
        {
            if (VisualBools.EnableName)
            {
                // Calculate the height and scaling factor
                float entityHeight = entity.position2D.Y - entity.viewPosition2D.Y;
                float textScaleFactor = Math.Min(entityHeight / 50.0f, 1.0f); // Cap the scale factor to avoid large text
                ImGui.SetWindowFontScale(textScaleFactor);

                // Calculate the text size and position
                var textSize = ImGui.CalcTextSize(entity.name);
                var textSize2 = ImGui.CalcTextSize(entity.nameMeter);
                var centeredX = entity.viewPosition2D.X - textSize.X / 2;
                var centeredX2 = entity.viewPosition2D.X - textSize2.X / 2;
                Vector2 textLocation = new Vector2(centeredX, entity.viewPosition2D.Y - yOffset);
                Vector2 textLocation2 = new Vector2(centeredX2, entity.viewPosition2D.Y - yOffset);

                Vector4 blackColor = new Vector4(0, 0, 0, 1); // Black color for the stroke
                Vector4 textColor = new Vector4(1f, 1f, 1f, 1f); // White color for the text

                // Offsets to create the stroke effect
                Vector2[] offsets = new Vector2[]
                {
            new Vector2(-1, 0),
            new Vector2(1, 0),
            new Vector2(0, -1),
            new Vector2(0, 1),
            new Vector2(-1, -1),
            new Vector2(1, -1),
            new Vector2(-1, 1),
            new Vector2(1, 1)
                };

                // Draw the stroke and the main text
                if (VisualBools.meter)
                {
                    foreach (var offset in offsets)
                    {
                        drawList.AddText(textLocation2 + offset, ImGui.ColorConvertFloat4ToU32(blackColor), entity.nameMeter);
                    }
                    drawList.AddText(textLocation2, ImGui.ColorConvertFloat4ToU32(textColor), entity.nameMeter);
                }
                else
                {
                    foreach (var offset in offsets)
                    {
                        drawList.AddText(textLocation + offset, ImGui.ColorConvertFloat4ToU32(blackColor), entity.name);
                    }
                    drawList.AddText(textLocation, ImGui.ColorConvertFloat4ToU32(textColor), entity.name);
                }

                // Reset the font scale to default
                ImGui.SetWindowFontScale(1.0f);
            }
        }

        private void DrawWeapons(Entity entity, int yOffset)
        {
            if (VisualBools.weaponESP && entity.currentWeaponName != null)
            {
                // Calculate the height and scaling factor based on distance
                float entityHeight = entity.position2D.Y - entity.viewPosition2D.Y;
                float textScaleFactor = Math.Min(entityHeight / 50.0f, 1.0f); // Cap the scale factor to avoid large text
                ImGui.SetWindowFontScale(textScaleFactor);

                // Determine the weapon name and check if an icon exists for it
                string weaponName = entity.currentWeaponName;

                // Calculate the text/icon position
                Vector2 iconPosition = new Vector2(entity.position2D.X, entity.position2D.Y - yOffset);

                if (VisualBools.drawWeaponIcon && weaponIcons.ContainsKey(weaponName))
                {
                    // Get the weapon icon texture from the dictionary
                    IntPtr icon = weaponIcons[weaponName];

                    // Adjust icon size based on scale factor
                    Vector2 iconSize = new Vector2(32, 32) * textScaleFactor;

                    // Render the weapon icon
                    ImGui.SetCursorPos(iconPosition);
                    ImGui.Image(icon, iconSize); // Adjust size as needed
                }
                else
                {
                    // Fallback to rendering weapon name if icon not available or drawWeaponIcon is false

                    // Calculate the bottom rectangle position and the text location
                    Vector2 rectBottom = new Vector2(entity.position2D.X + entityHeight / 3, entity.position2D.Y);
                    Vector2 textLocation = new Vector2(rectBottom.X + 5, entity.position2D.Y - yOffset);

                    Vector4 blackColor = new Vector4(0, 0, 0, 1); // Black color for the stroke
                    Vector4 textColor = new Vector4(1f, 1f, 1f, 1f); // White color for the main text

                    // Offsets to create the stroke effect
                    Vector2[] offsets = new Vector2[]
                    {
                new Vector2(-1, 0) * textScaleFactor,
                new Vector2(1, 0) * textScaleFactor,
                new Vector2(0, -1) * textScaleFactor,
                new Vector2(0, 1) * textScaleFactor,
                new Vector2(-1, -1) * textScaleFactor,
                new Vector2(1, -1) * textScaleFactor,
                new Vector2(-1, 1) * textScaleFactor,
                new Vector2(1, 1) * textScaleFactor
                    };

                    // Get the draw list
                    ImDrawListPtr drawList = ImGui.GetWindowDrawList();

                    // Draw the stroke around the text
                    foreach (var offset in offsets)
                    {
                        drawList.AddText(textLocation + offset, ImGui.ColorConvertFloat4ToU32(blackColor), weaponName);
                    }

                    // Draw the main weapon name text
                    drawList.AddText(textLocation, ImGui.ColorConvertFloat4ToU32(textColor), weaponName);
                }

                // Reset the font scale to default
                ImGui.SetWindowFontScale(1.0f);
            }
        }

        private void DrawBox(Entity entity)
        {
            float entityHeight = entity.position2D.Y - entity.viewPosition2D.Y;
            Vector2 rectTop = new Vector2(entity.viewPosition2D.X - entityHeight / 3, entity.viewPosition2D.Y);
            Vector2 rectBottom = new Vector2(entity.position2D.X + entityHeight / 3, entity.position2D.Y);

            Vector4 boxColor = GetBoxColor(entity);
            Vector4 blackColor = new Vector4(0, 0, 0, 1);

            Vector2[] offsets = new Vector2[]
            {
             new Vector2(-1, 0),
                new Vector2(1, 0),
                new Vector2(0, -1),
                new Vector2(0, 1),
                new Vector2(-1, -1),
                new Vector2(1, -1),
                new Vector2(-1, 1),
                new Vector2(1, 1)
            };

            foreach (var offset in offsets)
            {
                drawList.AddRect(rectTop + offset, rectBottom + offset, ImGui.ColorConvertFloat4ToU32(blackColor));
            }

            drawList.AddRect(rectTop, rectBottom, ImGui.ColorConvertFloat4ToU32(boxColor));
        }

        private void FillBox(Entity entity, float alpha)
        {
            float entityHeight = entity.position2D.Y - entity.viewPosition2D.Y;
            Vector2 rectTop = new Vector2(entity.viewPosition2D.X - entityHeight / 3, entity.viewPosition2D.Y);
            Vector2 rectBottom = new Vector2(entity.position2D.X + entityHeight / 3, entity.position2D.Y);

            Vector4 boxColor = GetBoxColor(entity);
            boxColor.W = alpha; // Set the alpha value for transparency

            drawList.AddRectFilled(rectTop, rectBottom, ImGui.ColorConvertFloat4ToU32(boxColor));
        }

        private Vector4 GetBoxColor(Entity entity)
        {
            if (VisualBools.rainbowEsp)
            {
                Vector4 boxColor = localPlayer.team == entity.team ? teamColor : new Vector4(r, g, b, 1);
                if (VisualBools.enableVisibilityCheck && !entity.spotted)
                    boxColor = hiddenColor;
                return boxColor;
            }
            else
            {
                Vector4 boxColor = localPlayer.team == entity.team ? teamColor : enemyColor;
                if (VisualBools.enableVisibilityCheck && !entity.spotted)
                    boxColor = hiddenColor;
                return boxColor;
            }
        }

        private void DrawSkeletons(Entity entity)
        {
            if (VisualBools.boneEsp && entity.bones2d != null)
            {
                uint uintColor = localPlayer.team == entity.team ? ImGui.ColorConvertFloat4ToU32(teamColor) : ImGui.ColorConvertFloat4ToU32(enemySkeletonColor);
                float entityHeight = entity.position2D.Y - entity.viewPosition2D.Y;
                float currentBoneThickness = boneThickness / entity.distance;

                float textScaleFactor = Math.Min(entityHeight / 50.0f, 1.0f); // Cap the scale factor to avoid large text
                ImGui.SetWindowFontScale(textScaleFactor);

                if (entity.bones2d[2].X > 0 && entity.bones2d[2].Y > 0 && entity.bones2d[2].X < screenSize.X && entity.bones2d[2].Y < screenSize.Y)
                {
                    drawList.AddLine(entity.bones2d[1], entity.bones2d[3], uintColor, currentBoneThickness);// neck to left shoulder
                    drawList.AddLine(entity.bones2d[1], entity.bones2d[6], uintColor, currentBoneThickness);// neck to right shoulder
                    drawList.AddLine(entity.bones2d[3], entity.bones2d[4], uintColor, currentBoneThickness);// left shoulder to left arm
                    drawList.AddLine(entity.bones2d[6], entity.bones2d[7], uintColor, currentBoneThickness);// right shoulder to right arm
                    drawList.AddLine(entity.bones2d[4], entity.bones2d[5], uintColor, currentBoneThickness);// left arm to left hand
                    drawList.AddLine(entity.bones2d[7], entity.bones2d[8], uintColor, currentBoneThickness);// right arm to right hand
                    drawList.AddLine(entity.bones2d[1], entity.bones2d[0], uintColor, currentBoneThickness);// neck to waist
                    drawList.AddLine(entity.bones2d[0], entity.bones2d[9], uintColor, currentBoneThickness);// waist to left knee
                    drawList.AddLine(entity.bones2d[0], entity.bones2d[11], uintColor, currentBoneThickness);// waist to right knee
                    drawList.AddLine(entity.bones2d[9], entity.bones2d[10], uintColor, currentBoneThickness);// left knee to left foot
                    drawList.AddLine(entity.bones2d[11], entity.bones2d[12], uintColor, currentBoneThickness);// right knee to right foot

                    if (VisualBools.drawHead)
                    {
                        // Adjust the head circle radius based on scale factor
                        drawList.AddCircle(entity.bones2d[2], (5 + currentBoneThickness) * headRadius, uintColor); // circle on head
                    }
                }
                ImGui.SetWindowFontScale(1.0f);
            }
        }

        public void updateColor()
        {
            if (r == 1.0f && g >= 0.0f && b <= 0.0f)
            {
                g += 0.005f;
                b = 0.0f;
            }
            if (r <= 1.0f && g >= 1.0f && b == 0.0f)
            {
                g = 1.0f;
                r -= 0.005f;
            }
            if (r <= 0.0f && g == 1.0f && b >= 0.0f)
            {
                r = 0.0f;
                b += 0.005f;
            }
            if (r == 0.0f && g <= 1.0f && b >= 1.0f)
            {
                b = 1.0f;
                g -= 0.005f;
            }
            if (r >= 0.0f && g <= 0.0f && b == 1.0f)
            {
                g = 0.0f;
                r += 0.005f;
            }
            if (r >= 1.0f && g <= 0.0f && b <= 1.0f)
            {
                r = 1.0f;
                b -= 0.005f;
            }
            Thread.Sleep(1);
        }

        private void DrawCircle()
        {
            if (VisualBools.rainbowEsp)
            {
                drawList.AddCircle(new Vector2(screenSize.X / 2, screenSize.Y / 2), AimbotFOV, ImGui.ColorConvertFloat4ToU32(new Vector4(r, g, b, 1)));
            }
            else
            {
                drawList.AddCircle(new Vector2(screenSize.X / 2, screenSize.Y / 2), AimbotFOV, ImGui.ColorConvertFloat4ToU32(CircleColor));
            }
        }

        private void BombTimer()
        {
            if (MiscBools.bombTimer)
            {
                float screenWidth = 1920;
                float screenHeight = 1080;
                float rectWidth = 200;
                float rectHeight = 125;
                float offsetX = 850;
                float strokeWidth = 3.0f; // Adjust this value for the stroke width
                float textBgYOffset = 0.0f; // Adjust this value to move the text background lower
                float textOffsetY = textBgYOffset + 12.5f; // Adjust this value to move text lower
                float rounding = 15.0f;
                float circleRadius = 60; // Adjust the size of the circle

                Vector2 rectMin = new Vector2((screenWidth - rectWidth) / 2 + offsetX, (screenHeight - rectHeight) / 2);
                Vector2 rectMax = new Vector2((screenWidth + rectWidth) / 2 + offsetX, (screenHeight + rectHeight) / 2);
                Vector4 fillColor = new Vector4(0.109f, 0.109f, 0.109f, 1f);
                Vector4 strokeColor = new Vector4(0.376f, 0.76f, 0.37f, 0.75f);
                Vector4 textBackgroundColor = new Vector4(0.159f, 0.159f, 0.159f, 1f); // Slightly lighter tone
                Vector4 progressBarBackgroundColor = new Vector4(0.0f, 0.0f, 0.0f, 1f); // Black background
                Vector2 circleCenter = new Vector2(screenWidth / 2, screenHeight / 4); // Position the circle at the top center


                // Calculate the position of the text
                Vector2 textPosition = new Vector2((rectMin.X + rectMax.X) / 2, rectMin.Y + textOffsetY); // Centered horizontally, below the top

                // Draw the stroke (outer rectangle)
                drawList.AddRectFilled(rectMin - new Vector2(strokeWidth, strokeWidth), rectMax + new Vector2(strokeWidth, strokeWidth), ImGui.ColorConvertFloat4ToU32(strokeColor), rounding + strokeWidth);

                // Draw the filled rectangle (inner rectangle)
                drawList.AddRectFilled(rectMin, rectMax, ImGui.ColorConvertFloat4ToU32(fillColor), rounding);

                // Draw background rectangle for the text with rounded edges on top
                Vector2 textBgMin = new Vector2(rectMin.X, rectMin.Y + textBgYOffset);
                Vector2 textBgMax = new Vector2(rectMax.X, rectMin.Y + textBgYOffset + 25.0f); // Adjust the height as needed
                drawList.AddRectFilled(textBgMin, textBgMax, ImGui.ColorConvertFloat4ToU32(textBackgroundColor), rounding, ImDrawFlags.RoundCornersTop);

                // Draw the bottom part of the text background rectangle with flat bottom
                Vector2 textBgFlatMin = new Vector2(textBgMin.X, textBgMin.Y + (textBgMax.Y - textBgMin.Y) / 2);
                Vector2 textBgFlatMax = new Vector2(textBgMax.X, textBgMax.Y - 2.0f); // Make it a bit smaller on the bottom
                drawList.AddRectFilled(textBgFlatMin, textBgFlatMax, ImGui.ColorConvertFloat4ToU32(textBackgroundColor), 0, ImDrawFlags.RoundCornersNone);

                // Draw "Bomb Timer" text with black stroke
                string customText = "Bomb Timer";
                var textSize = ImGui.CalcTextSize(customText);
                Vector2 textPositionCentered = new Vector2(textPosition.X - textSize.X / 2, textPosition.Y - textSize.Y / 2);

                Vector4 blackColor = new Vector4(0, 0, 0, 1); // Black color for the stroke
                Vector2[] offsets = new Vector2[]
                {
            new Vector2(-1, 0),
            new Vector2(1, 0),
            new Vector2(0, -1),
            new Vector2(0, 1),
            new Vector2(-1, -1),
            new Vector2(1, -1),
            new Vector2(-1, 1),
            new Vector2(1, 1)
                };

                // Draw the stroke for "Bomb Timer" text
                foreach (var offset in offsets)
                {
                    drawList.AddText(textPositionCentered + offset, ImGui.ColorConvertFloat4ToU32(blackColor), customText);
                }
                // Draw the actual "Bomb Timer" text
                drawList.AddText(textPositionCentered, ImGui.ColorConvertFloat4ToU32(Vector4.One), customText);

                // Draw progress bar inside the frame
                float progressBarWidth = rectWidth - 20.0f; // Adjust to fit inside the frame with padding
                float progressBarHeight = 20.0f;
                float progress = timeLeft / 40.0f; // Normalize timeLeft to 0-1 range
                progress = Math.Clamp(progress, 0.0f, 1.0f); // Ensure progress is between 0 and 1
                Vector2 progressBarMin = new Vector2(rectMin.X + (rectWidth - progressBarWidth) / 2, rectMin.Y + (rectHeight - progressBarHeight) / 2);
                Vector2 progressBarMax = new Vector2(progressBarMin.X + progressBarWidth, progressBarMin.Y + progressBarHeight);

                // Draw the stroke for the progress bar
                drawList.AddRect(progressBarMin - new Vector2(1, 1), progressBarMax + new Vector2(1, 1), ImGui.ColorConvertFloat4ToU32(strokeColor), rounding, ImDrawFlags.RoundCornersAll, 1.0f);

                // Set the progress bar color and text color based on timeLeft
                Vector4 progressBarColor;
                Vector4 textColor;
                if (timeLeft > 25)
                {
                    progressBarColor = new Vector4(0.0f, 1.0f, 0.0f, 1.0f); // Green
                    textColor = new Vector4(1.0f, 1.0f, 1.0f, 1.0f); // Green
                }
                else if (timeLeft > 11)
                {
                    progressBarColor = new Vector4(1.0f, 0.65f, 0.0f, 1.0f); // Orange 0.65f
                    textColor = new Vector4(1.0f, 1.0f, 1.0f, 1.0f); // Orange 0.65f
                }
                else if (timeLeft > 0)
                {
                    progressBarColor = new Vector4(1.0f, 0.0f, 0.0f, 1.0f); // Red
                    textColor = new Vector4(1.0f, 1.0f, 1.0f, 1.0f); // Red
                }
                else
                {
                    progressBarColor = new Vector4(0.0f, 0.0f, 0.0f, 1.0f); // Black
                    textColor = new Vector4(1.0f, 1.0f, 1.0f, 1.0f); // White
                }

                // Draw the black background behind the progress bar
                drawList.AddRectFilled(progressBarMin, progressBarMax, ImGui.ColorConvertFloat4ToU32(progressBarBackgroundColor), rounding);

                // Draw the progress bar fill
                Vector2 progressFillMax = new Vector2(progressBarMin.X + progressBarWidth * progress, progressBarMax.Y);
                if (progress > 0)
                {
                    drawList.AddRectFilled(progressBarMin, progressFillMax, ImGui.ColorConvertFloat4ToU32(progressBarColor), rounding);
                }

                // Draw "Blowing up in" text with dynamic color and black stroke
                string progressText = $"Blowing up in: {timeLeft.ToString("0.00")}s";
                var progressTextSize = ImGui.CalcTextSize(progressText);
                Vector2 progressTextPosition = new Vector2(progressBarMin.X + progressBarWidth / 2 - progressTextSize.X / 2, progressBarMin.Y + progressBarHeight / 2 - progressTextSize.Y / 2);

                // Draw the stroke for "Blowing up in" text
                foreach (var offset in offsets)
                {
                    drawList.AddText(progressTextPosition + offset, ImGui.ColorConvertFloat4ToU32(blackColor), progressText);
                }
                // Draw the actual "Blowing up in" text
                drawList.AddText(progressTextPosition, ImGui.ColorConvertFloat4ToU32(textColor), progressText);

                // Draw second progress bar below the first one
                float secondProgressBarYOffset = 10.0f; // Spacing between the two progress bars
                Vector2 progressBar2Min = new Vector2(progressBarMin.X, progressBarMax.Y + secondProgressBarYOffset);
                Vector2 progressBar2Max = new Vector2(progressBarMax.X, progressBarMax.Y + secondProgressBarYOffset + progressBarHeight);

                // Draw the stroke for the second progress bar
                drawList.AddRect(progressBar2Min - new Vector2(1, 1), progressBar2Max + new Vector2(1, 1), ImGui.ColorConvertFloat4ToU32(strokeColor), rounding, ImDrawFlags.RoundCornersAll, 1.0f);

                // Draw the black background behind the second progress bar
                drawList.AddRectFilled(progressBar2Min, progressBar2Max, ImGui.ColorConvertFloat4ToU32(progressBarBackgroundColor), rounding);

                // Set the progress for the second progress bar (example: using a different metric or fixed value)
                float progress2 = defuseTime; // Example progress value for the second bar

                // Draw the second progress bar fill
                Vector2 progressFillMax2 = new Vector2(progressBar2Min.X + progressBarWidth * progress2, progressBar2Max.Y);
                if (progress2 > 0)
                {
                    drawList.AddRectFilled(progressBar2Min, progressFillMax2, ImGui.ColorConvertFloat4ToU32(progressBarColor), rounding);
                }

                // Draw the text for the second progress bar
                string progressText2 = $"Defuse Time: {progress2.ToString("0.00")}s";
                var progressTextSize2 = ImGui.CalcTextSize(progressText2);
                Vector2 progressTextPosition2 = new Vector2(progressBar2Min.X + progressBarWidth / 2 - progressTextSize2.X / 2, progressBar2Min.Y + progressBarHeight / 2 - progressTextSize2.Y / 2);

                // Draw the stroke for the second progress bar text
                foreach (var offset in offsets)
                {
                    drawList.AddText(progressTextPosition2 + offset, ImGui.ColorConvertFloat4ToU32(blackColor), progressText2);
                }
                // Draw the actual text for the second progress bar
                drawList.AddText(progressTextPosition2, ImGui.ColorConvertFloat4ToU32(textColor), progressText2);

                // Draw additional text below the "Bomb Timer" text
                string additionalText = $"Bomb Planted On: {Site}";
                var additionalTextSize = ImGui.CalcTextSize(additionalText);
                Vector2 additionalTextPosition = new Vector2(textPositionCentered.X + textSize.X / 2 - additionalTextSize.X / 2, textPositionCentered.Y + textSize.Y + 10.0f); // Adjust 10.0f for spacing

                // Draw the stroke for the additional text
                foreach (var offset in offsets)
                {
                    drawList.AddText(additionalTextPosition + offset, ImGui.ColorConvertFloat4ToU32(blackColor), additionalText);
                }
                // Draw the actual additional text
                drawList.AddText(additionalTextPosition, ImGui.ColorConvertFloat4ToU32(Vector4.One), additionalText);

               // Vector4 c4Color = new Vector4(1f,1f,1f,1f);

                //if (bombPlanted)
                    //c4Color = new Vector4(1f, 1f, 1f, 1f);
                //else
                    //c4Color = new Vector4(1f, 1f, 1f, 0f);

                float normalizedProgress = Math.Clamp(timeLeft / 40.0f, 0.0f, 1.0f);
                Vector4 progressColor = Vector4.One;
                Vector4 backgroundColor = Vector4.Zero;

                drawList.AddCircleFilled(c4Pos + new Vector2(0, 10), circleRadius, ImGui.ColorConvertFloat4ToU32(backgroundColor), 100);

                // Draw the circular progress
                float angleStart = -MathF.PI / 2; // Start at the top (12 o'clock)
                float angleEnd = angleStart + (MathF.PI * 2 * normalizedProgress);
                drawList.PathArcTo(circleCenter, circleRadius - 5, angleStart, angleEnd, 100); // Adjust thickness by changing the radius offset
                drawList.PathStroke(ImGui.ColorConvertFloat4ToU32(progressColor), ImDrawFlags.None, 10); // 10 is the thickness of the progress arc

                // Draw the bomb timer text (e.g., "Blowing up in X.XXs")
                string timerText = $"{timeLeft.ToString("0.0")}s"; // Timer text
                var timerTextSize = ImGui.CalcTextSize(timerText);
                Vector2 timerTextPos = new Vector2(circleCenter.X - timerTextSize.X / 2, circleCenter.Y - timerTextSize.Y / 2);
                drawList.AddText(timerTextPos, ImGui.ColorConvertFloat4ToU32(Vector4.One), timerText);

                // Draw the bombsite text below the circle
                string bombsiteText = "BOMBSITE A"; // Or dynamically determine the site
                var bombsiteTextSize = ImGui.CalcTextSize(bombsiteText);
                Vector2 bombsiteTextPos = new Vector2(circleCenter.X - bombsiteTextSize.X / 2, circleCenter.Y + circleRadius + 10); // 10px below the circle
                drawList.AddText(bombsiteTextPos, ImGui.ColorConvertFloat4ToU32(Vector4.One), bombsiteText);

                // Draw "HP: 0" text above the circle (example to match image)

                // Add C4 text if bomb is planted
                Vector4 c4Color = bombPlanted ? new Vector4(1f, 1f, 1f, 1f) : new Vector4(1f, 1f, 1f, 0f);
                drawList.AddText(new Vector2(circleCenter.X, circleCenter.Y + 100), ImGui.ColorConvertFloat4ToU32(c4Color), "C4 PLANTED");

            }
        }

        private void CorneredBox(Entity entity)
        {
            if (VisualBools.cornerBox)
            {
                float entityHeight = entity.position2D.Y - entity.viewPosition2D.Y;
                Vector2 rectTop = new Vector2(entity.viewPosition2D.X - entityHeight / 3, entity.viewPosition2D.Y);
                Vector2 rectBottom = new Vector2(entity.position2D.X + entityHeight / 3, entity.position2D.Y);
                Vector2 rectTopLeft = new Vector2(entity.viewPosition2D.X - entityHeight / 3, entity.viewPosition2D.Y);
                Vector2 rectBottomRight = new Vector2(entity.position2D.X + entityHeight / 3, entity.position2D.Y);
                Vector2 rectTopRight = new Vector2(rectBottomRight.X, rectTopLeft.Y);
                Vector2 rectBottomLeft = new Vector2(rectTopLeft.X, rectBottomRight.Y);

                Vector4 boxColor = GetBoxColor(entity);
                Vector4 cornerBoxColor = GetBoxColor(entity);

                uint colorU32 = ImGui.ColorConvertFloat4ToU32(boxColor);
                uint cornerColorU32 = ImGui.ColorConvertFloat4ToU32(cornerBoxColor);
                uint blackColorU32 = ImGui.ColorConvertFloat4ToU32(new Vector4(0, 0, 0, 1)); // Black color for the stroke

                float cornerLength = entityHeight / 6;

                // Draw black stroke first
                drawList.AddLine(new Vector2(rectTopLeft.X - 1, rectTopLeft.Y - 1), new Vector2(rectTopLeft.X + cornerLength + 1, rectTopLeft.Y - 1), blackColorU32);
                drawList.AddLine(new Vector2(rectTopLeft.X - 1, rectTopLeft.Y - 1), new Vector2(rectTopLeft.X - 1, rectTopLeft.Y + cornerLength + 1), blackColorU32);

                drawList.AddLine(new Vector2(rectTopRight.X + 1, rectTopRight.Y - 1), new Vector2(rectTopRight.X - cornerLength - 1, rectTopRight.Y - 1), blackColorU32);
                drawList.AddLine(new Vector2(rectTopRight.X + 1, rectTopRight.Y - 1), new Vector2(rectTopRight.X + 1, rectTopRight.Y + cornerLength + 1), blackColorU32);

                drawList.AddLine(new Vector2(rectBottomLeft.X - 1, rectBottomLeft.Y + 1), new Vector2(rectBottomLeft.X + cornerLength + 1, rectBottomLeft.Y + 1), blackColorU32);
                drawList.AddLine(new Vector2(rectBottomLeft.X - 1, rectBottomLeft.Y + 1), new Vector2(rectBottomLeft.X - 1, rectBottomLeft.Y - cornerLength - 1), blackColorU32);

                drawList.AddLine(new Vector2(rectBottomRight.X + 1, rectBottomRight.Y + 1), new Vector2(rectBottomRight.X - cornerLength - 1, rectBottomRight.Y + 1), blackColorU32);
                drawList.AddLine(new Vector2(rectBottomRight.X + 1, rectBottomRight.Y + 1), new Vector2(rectBottomRight.X + 1, rectBottomRight.Y - cornerLength - 1), blackColorU32);

                // Draw the colored box on top of the black stroke
                drawList.AddLine(rectTopLeft, new Vector2(rectTopLeft.X + cornerLength, rectTopLeft.Y), cornerColorU32);
                drawList.AddLine(rectTopLeft, new Vector2(rectTopLeft.X, rectTopLeft.Y + cornerLength), cornerColorU32);

                drawList.AddLine(rectTopRight, new Vector2(rectTopRight.X - cornerLength, rectTopRight.Y), cornerColorU32);
                drawList.AddLine(rectTopRight, new Vector2(rectTopRight.X, rectTopRight.Y + cornerLength), cornerColorU32);

                drawList.AddLine(rectBottomLeft, new Vector2(rectBottomLeft.X + cornerLength, rectBottomLeft.Y), cornerColorU32);
                drawList.AddLine(rectBottomLeft, new Vector2(rectBottomLeft.X, rectBottomLeft.Y - cornerLength), cornerColorU32);

                drawList.AddLine(rectBottomRight, new Vector2(rectBottomRight.X - cornerLength, rectBottomRight.Y), cornerColorU32);
                drawList.AddLine(rectBottomRight, new Vector2(rectBottomRight.X, rectBottomRight.Y - cornerLength), cornerColorU32);

                //if (fillBox)
                //{
                //Vector4 fillColor = new Vector4(enemyColor.X, enemyColor.Y, enemyColor.Z, boxTransparency);
                //uint fillColorU32 = ImGui.ColorConvertFloat4ToU32(fillColor);

                //drawList.AddRectFilled(rectTop, rectBottom, fillColorU32);
                //}
            }
        }

        private string GetEntityRank(Entity entity)
        {
            if (entity == null)
                return "Unknown Rank";

            switch (entity.rankID)
            {
                case 0: return "Unranked";
                case 1: return "Silver I";
                case 2: return "Silver II";
                case 3: return "Silver III";
                case 4: return "Silver IV";
                case 5: return "Silver Elite";
                case 6: return "Silver Elite Master";
                case 7: return "Gold Nova I";
                case 8: return "Gold Nova II";
                case 9: return "Gold Nova III";
                case 10: return "Gold Nova Master";
                case 11: return "Master Guardian I";
                case 12: return "Master Guardian II";
                case 13: return "Master Guardian Elite";
                case 14: return "DMG";
                case 15: return "Legendary Eagle";
                case 16: return "LEM";
                case 17: return "Supreme";
                case 18: return "Global Elite";
                default: return "Unknown Rank";
            }
        }

        private void DrawRank(Entity entity)
        {
            if (entity != null)
            {
                // Scale text size based on the height of the entity's view box
                float entityHeight = entity.position2D.Y - entity.viewPosition2D.Y;
                float textScaleFactor = Math.Min(entityHeight / 50.0f, 1.0f); // Cap the scale factor at 1.0f
                ImGui.SetWindowFontScale(textScaleFactor);

                // Calculate the rank text and its size
                string rankText = GetEntityRank(entity);
                Vector2 textSize = ImGui.CalcTextSize(rankText);

                // Adjust the X position based on the width of the text
                float centeredX = entity.viewPosition2D.X - textSize.X / 2;
                Vector2 textLocation = new Vector2(centeredX, entity.viewPosition2D.Y - 15);

                Vector4 blackColor = new Vector4(0, 0, 0, 1); // Black color for the stroke
                Vector4 textColor = new Vector4(1f, 1f, 1f, 1f); // White color for the text

                // Offsets to create the stroke effect
                Vector2[] offsets = new Vector2[]
                {
            new Vector2(-1, 0),
            new Vector2(1, 0),
            new Vector2(0, -1),
            new Vector2(0, 1),
            new Vector2(-1, -1),
            new Vector2(1, -1),
            new Vector2(-1, 1),
            new Vector2(1, 1)
                };

                // Draw the stroke
                foreach (var offset in offsets)
                {
                    drawList.AddText(textLocation + offset, ImGui.ColorConvertFloat4ToU32(blackColor), rankText);
                }

                // Draw the actual rank text
                drawList.AddText(textLocation, ImGui.ColorConvertFloat4ToU32(textColor), rankText);

                // Reset text scale to default
                ImGui.SetWindowFontScale(1.0f);
            }
        }

        private void DrawArmor(Entity entity)
        {
            if (entity != null)
            {
                float entityHeight = entity.position2D.Y - entity.viewPosition2D.Y;
                float boxLeft = (entity.viewPosition2D.X - entityHeight / 3) - 7.5f;
                float boxRight = entity.position2D.X + entityHeight / 3;
                float barPercentWidth = 0.0199f;
                float barPixelWidth = barPercentWidth * (boxRight - boxLeft);
                float barHeight = entityHeight;

                Vector2 barTop = new Vector2(boxLeft - barPixelWidth, entity.position2D.Y - barHeight);
                Vector2 barBottom = new Vector2(boxLeft, entity.position2D.Y);

                // Calculate the armor text
                string armorText = $"{entity.armor} Armor";

                // Scale text size based on the height of the box
                float textScaleFactor = Math.Min(entityHeight / 50.0f, 1.0f); // Cap the scale factor at 1.0f
                ImGui.SetWindowFontScale(textScaleFactor);

                Vector2 textSize = ImGui.CalcTextSize(armorText);

                // Adjust the X position based on the width of the text
                Vector2 textLocation = new Vector2((barTop.X - textSize.X), barTop.Y + 25);

                Vector4 blackColor = new Vector4(0, 0, 0, 1); // Black color for the stroke
                Vector4 barColor = new Vector4(0.67f, 0.84f, 0.90f, 1f); // Light blue color for the armor bar
                Vector4 textColor = new Vector4(1f, 1f, 1f, 1f); // White color for the text

                Vector2[] offsets = new Vector2[]
                {
            new Vector2(-1, 0),
            new Vector2(1, 0),
            new Vector2(0, -1),
            new Vector2(0, 1),
            new Vector2(-1, -1),
            new Vector2(1, -1),
            new Vector2(-1, 1),
            new Vector2(1, 1)
                };

                // Draw the stroke for the text
                foreach (var offset in offsets)
                {
                    drawList.AddText(textLocation + offset, ImGui.ColorConvertFloat4ToU32(blackColor), armorText);
                }

                // Draw the actual text
                drawList.AddText(textLocation, ImGui.ColorConvertFloat4ToU32(textColor), armorText);

                if (VisualBools.drawArmorBar)
                {
                    // Draw the stroke for the armor bar
                    foreach (var offset in offsets)
                    {
                        drawList.AddRectFilled(barTop + offset, barBottom + offset, ImGui.ColorConvertFloat4ToU32(blackColor));
                    }

                    // Draw the actual armor bar
                    drawList.AddRectFilled(barTop, barBottom, ImGui.ColorConvertFloat4ToU32(barColor));
                }

                // Reset text scale to default
                ImGui.SetWindowFontScale(1.0f);
            }
        }

        private void CustomCrosshair(float size, Vector4 color, float thickness, float gap, Vector4 strokeColor, float strokeThickness)
        {
            Swed swed = new Swed("cs2");
            if (CrosshairBools.onlySnipers)
            {
                if (localPlayer.currentWeaponName == "AWP" || localPlayer.currentWeaponName == "SCOUT" || localPlayer.currentWeaponName == "SCAR20" || localPlayer.currentWeaponName == "G3SG1")
                {
                    if (CrosshairBools.showDuringScoped)
                    {
                        if (swed.ReadBool(localPlayer.pawnAddress, Offsets.m_bIsScoped))
                        {
                            Vector2 center = new Vector2(screenSize.X / 2, screenSize.Y / 2);

                            uint colorU32 = ImGui.ColorConvertFloat4ToU32(color);
                            uint strokeColorU32 = ImGui.ColorConvertFloat4ToU32(strokeColor);

                            // Draw stroke lines (larger thickness)
                            drawList.AddLine(new Vector2(center.X - size, center.Y), new Vector2(center.X - gap, center.Y), strokeColorU32, thickness + strokeThickness);
                            drawList.AddLine(new Vector2(center.X + gap, center.Y), new Vector2(center.X + size, center.Y), strokeColorU32, thickness + strokeThickness);
                            drawList.AddLine(new Vector2(center.X, center.Y - size), new Vector2(center.X, center.Y - gap), strokeColorU32, thickness + strokeThickness);
                            drawList.AddLine(new Vector2(center.X, center.Y + gap), new Vector2(center.X, center.Y + size), strokeColorU32, thickness + strokeThickness);

                            // Draw main lines
                            drawList.AddLine(new Vector2(center.X - size, center.Y), new Vector2(center.X - gap, center.Y), colorU32, thickness);
                            drawList.AddLine(new Vector2(center.X + gap, center.Y), new Vector2(center.X + size, center.Y), colorU32, thickness);
                            drawList.AddLine(new Vector2(center.X, center.Y - size), new Vector2(center.X, center.Y - gap), colorU32, thickness);
                            drawList.AddLine(new Vector2(center.X, center.Y + gap), new Vector2(center.X, center.Y + size), colorU32, thickness);

                        }
                    }
                    else if(!swed.ReadBool(localPlayer.pawnAddress, Offsets.m_bIsScoped))
                    {
                        Vector2 center = new Vector2(screenSize.X / 2, screenSize.Y / 2);

                        uint colorU32 = ImGui.ColorConvertFloat4ToU32(color);
                        uint strokeColorU32 = ImGui.ColorConvertFloat4ToU32(strokeColor);

                        // Draw stroke lines (larger thickness)
                        drawList.AddLine(new Vector2(center.X - size, center.Y), new Vector2(center.X - gap, center.Y), strokeColorU32, thickness + strokeThickness);
                        drawList.AddLine(new Vector2(center.X + gap, center.Y), new Vector2(center.X + size, center.Y), strokeColorU32, thickness + strokeThickness);
                        drawList.AddLine(new Vector2(center.X, center.Y - size), new Vector2(center.X, center.Y - gap), strokeColorU32, thickness + strokeThickness);
                        drawList.AddLine(new Vector2(center.X, center.Y + gap), new Vector2(center.X, center.Y + size), strokeColorU32, thickness + strokeThickness);

                        // Draw main lines
                        drawList.AddLine(new Vector2(center.X - size, center.Y), new Vector2(center.X - gap, center.Y), colorU32, thickness);
                        drawList.AddLine(new Vector2(center.X + gap, center.Y), new Vector2(center.X + size, center.Y), colorU32, thickness);
                        drawList.AddLine(new Vector2(center.X, center.Y - size), new Vector2(center.X, center.Y - gap), colorU32, thickness);
                        drawList.AddLine(new Vector2(center.X, center.Y + gap), new Vector2(center.X, center.Y + size), colorU32, thickness);

                    }
                }
            }
            else
            {
                Vector2 center = new Vector2(screenSize.X / 2, screenSize.Y / 2);

                uint colorU32 = ImGui.ColorConvertFloat4ToU32(color);
                uint strokeColorU32 = ImGui.ColorConvertFloat4ToU32(strokeColor);

                // Draw stroke lines (larger thickness)
                drawList.AddLine(new Vector2(center.X - size, center.Y), new Vector2(center.X - gap, center.Y), strokeColorU32, thickness + strokeThickness);
                drawList.AddLine(new Vector2(center.X + gap, center.Y), new Vector2(center.X + size, center.Y), strokeColorU32, thickness + strokeThickness);
                drawList.AddLine(new Vector2(center.X, center.Y - size), new Vector2(center.X, center.Y - gap), strokeColorU32, thickness + strokeThickness);
                drawList.AddLine(new Vector2(center.X, center.Y + gap), new Vector2(center.X, center.Y + size), strokeColorU32, thickness + strokeThickness);

                // Draw main lines
                drawList.AddLine(new Vector2(center.X - size, center.Y), new Vector2(center.X - gap, center.Y), colorU32, thickness);
                drawList.AddLine(new Vector2(center.X + gap, center.Y), new Vector2(center.X + size, center.Y), colorU32, thickness);
                drawList.AddLine(new Vector2(center.X, center.Y - size), new Vector2(center.X, center.Y - gap), colorU32, thickness);
                drawList.AddLine(new Vector2(center.X, center.Y + gap), new Vector2(center.X, center.Y + size), colorU32, thickness);

            }
        }

        private void DrawFlashed(Entity entity)
        {
            if (entity != null && entity.flashed)
            {
                float entityHeight = entity.position2D.Y - entity.viewPosition2D.Y;
                float boxLeft = (entity.viewPosition2D.X - entityHeight / 3) - 7.5f;
                float boxRight = entity.position2D.X + entityHeight / 3;
                float barPercentWidth = 0.0199f;
                float barPixelWidth = barPercentWidth * (boxRight - boxLeft);
                float barHeight = entityHeight;

                Vector2 barTop = new Vector2(boxLeft - barPixelWidth, entity.position2D.Y - barHeight);
                Vector2 textLocation = new Vector2(barTop.X - 50, barTop.Y + 36);

                // Calculate and set the text scale based on the height of the box
                float textScaleFactor = Math.Min(entityHeight / 50.0f, 1.0f); // Cap the scale factor at 1.0f
                ImGui.SetWindowFontScale(textScaleFactor);

                Vector4 blackColor = new Vector4(0, 0, 0, 1); // Black color for the stroke
                Vector4 textColor = new Vector4(1f, 1f, 1f, 1f); // White color for the text

                // Offsets to create the stroke effect
                Vector2[] offsets = new Vector2[]
                {
            new Vector2(-1, 0),
            new Vector2(1, 0),
            new Vector2(0, -1),
            new Vector2(0, 1),
            new Vector2(-1, -1),
            new Vector2(1, -1),
            new Vector2(-1, 1),
            new Vector2(1, 1)
                };

                // Draw the stroke
                foreach (var offset in offsets)
                {
                    drawList.AddText(textLocation + offset, ImGui.ColorConvertFloat4ToU32(blackColor), "Flashed");
                }

                // Draw the text
                drawList.AddText(textLocation, ImGui.ColorConvertFloat4ToU32(textColor), "Flashed");

                // Reset text scale to default
                ImGui.SetWindowFontScale(1.0f);
            }
        }

        private void DrawScoped(Entity entity)
        {
            if (entity != null && entity.scoped)
            {
                float entityHeight = entity.position2D.Y - entity.viewPosition2D.Y;
                float boxLeft = (entity.viewPosition2D.X - entityHeight / 3) - 7.5f;
                float boxRight = entity.position2D.X + entityHeight / 3;
                float barPercentWidth = 0.0199f;
                float barPixelWidth = barPercentWidth * (boxRight - boxLeft);
                float barHeight = entityHeight;

                Vector2 barTop = new Vector2(boxLeft - barPixelWidth, entity.position2D.Y - barHeight);
                Vector2 textLocation = new Vector2(barTop.X - 50, barTop.Y + 48);

                // Calculate and set the text scale based on the height of the box
                float textScaleFactor = Math.Min(entityHeight / 50.0f, 1.0f); // Cap the scale factor at 1.0f
                ImGui.SetWindowFontScale(textScaleFactor);

                Vector4 blackColor = new Vector4(0, 0, 0, 1); // Black color for the stroke
                Vector4 textColor = new Vector4(1f, 0.75f, 0.79f, 1f); // Pink color for the text

                // Offsets to create the stroke effect
                Vector2[] offsets = new Vector2[]
                {
            new Vector2(-1, 0),
            new Vector2(1, 0),
            new Vector2(0, -1),
            new Vector2(0, 1),
            new Vector2(-1, -1),
            new Vector2(1, -1),
            new Vector2(-1, 1),
            new Vector2(1, 1)
                };

                // Draw the stroke
                foreach (var offset in offsets)
                {
                    drawList.AddText(textLocation + offset, ImGui.ColorConvertFloat4ToU32(blackColor), "Scoped");
                }

                // Draw the text
                drawList.AddText(textLocation, ImGui.ColorConvertFloat4ToU32(textColor), "Scoped");

                // Reset text scale to default
                ImGui.SetWindowFontScale(1.0f);
            }
        }

        private void DrawMoney(Entity entity)
        {
            if (entity != null)
            {
                float entityHeight = entity.position2D.Y - entity.viewPosition2D.Y;
                float boxLeft = entity.viewPosition2D.X - entityHeight / 3;
                float boxRight = entity.position2D.X + entityHeight / 3;

                float barPercentWidth = 0.0199f;
                float barPixelWidth = barPercentWidth * (boxRight - boxLeft);

                float barHeight = entityHeight;

                Vector2 barTop = new Vector2(boxLeft - barPixelWidth, entity.position2D.Y - barHeight);

                // Calculate the money text
                string moneyText = $"{entity.money}$";

                // Scale text size based on the height of the box, with a cap on maximum size
                float textScaleFactor = Math.Min(entityHeight / 50.0f, 1.0f); // Cap the scale factor at 1.0f
                ImGui.SetWindowFontScale(textScaleFactor);

                Vector2 textSize = ImGui.CalcTextSize(moneyText);

                // Adjust the X position based on the width of the text, with a stabilization offset
                Vector2 textLocation = new Vector2((barTop.X - textSize.X) - 10, barTop.Y);

                Vector4 blackColor = new Vector4(0, 0, 0, 1); // Black color for the stroke
                Vector4 textColor = new Vector4(1f, 0.75f, 0.79f, 1f); // Pink color for the text

                // Offsets to create the stroke effect
                Vector2[] offsets = new Vector2[]
                {
            new Vector2(-1, 0),
            new Vector2(1, 0),
            new Vector2(0, -1),
            new Vector2(0, 1),
            new Vector2(-1, -1),
            new Vector2(1, -1),
            new Vector2(-1, 1),
            new Vector2(1, 1)
                };

                // Draw the stroke
                foreach (var offset in offsets)
                {
                    drawList.AddText(textLocation + offset, ImGui.ColorConvertFloat4ToU32(blackColor), moneyText);
                }

                // Draw the text
                drawList.AddText(textLocation, ImGui.ColorConvertFloat4ToU32(textColor), moneyText);

                // Reset text scale to default
                ImGui.SetWindowFontScale(1.0f);
            }
        }

        private void DrawHintArrow(Entity entity, Vector2 screenCenter, float screenRadius)
        {
            if (entity != null)
            {
                // Calculate the direction vector from the player to the entity
                Vector2 direction = entity.position2D - screenCenter;
                direction = Vector2.Normalize(direction);  // Corrected normalization

                // Determine the angle of the direction vector
                float angleRad = (float)Math.Atan2(direction.Y, direction.X);


                // Define the size of the arrow
                float arrowSize = 20f; // Adjust the size as needed

                // Define the points of the arrow (triangle) facing outwards
                Vector2[] arrowPoints = new Vector2[3];
                arrowPoints[0] = new Vector2(0, arrowSize);  // Pointing outwards (reversed Y direction)
                arrowPoints[1] = new Vector2(-arrowSize / 2, -arrowSize / 2);
                arrowPoints[2] = new Vector2(arrowSize / 2, -arrowSize / 2);

                // Rotate the arrow points based on the direction
                for (int i = 0; i < arrowPoints.Length; i++)
                {
                    float x = arrowPoints[i].X * (float)Math.Cos(angleRad) - arrowPoints[i].Y * (float)Math.Sin(angleRad);
                    float y = arrowPoints[i].X * (float)Math.Sin(angleRad) + arrowPoints[i].Y * (float)Math.Cos(angleRad);
                    arrowPoints[i] = new Vector2(x, y);
                }

                // Calculate the arrow position at the screen edge
                Vector2 arrowPosition = screenCenter + direction * screenRadius;

                // Clamp the arrow to the screen bounds
                arrowPosition.X = Math.Clamp(arrowPosition.X, arrowSize, screenSize.X - arrowSize);
                arrowPosition.Y = Math.Clamp(arrowPosition.Y, arrowSize, screenSize.Y - arrowSize);

                // Translate the arrow to the clamped arrow position
                for (int i = 0; i < arrowPoints.Length; i++)
                {
                    arrowPoints[i] += arrowPosition;
                }

                // Draw the filled triangle (arrow) facing outwards
                drawList.AddTriangleFilled(arrowPoints[1], arrowPoints[2], arrowPoints[0], ImGui.ColorConvertFloat4ToU32(new Vector4(1, 0, 0, 1)));
            }
        }

        private uint ColorToUint(Vector4 color)
        {
            // Convert the color vector to a 32-bit integer
            return (uint)((int)(color.W * 255) << 24 | (int)(color.X * 255) << 16 | (int)(color.Y * 255) << 8 | (int)(color.Z * 255));
        }

        bool AnimatedSwitch(string label, ref bool v, Vector2 size = new Vector2(), float animationSpeed = 4.5f)
        {
            // Define colors
            Vector4 colorOn = new Vector4(0.26f, 0.59f, 0.98f, 1.00f);
            Vector4 colorOff = new Vector4(0.20f, 0.20f, 0.20f, 1.00f);
            Vector4 colorCircle = new Vector4(1.00f, 1.00f, 1.00f, 1.00f);

            // Calculate switch size and position
            Vector2 p = ImGui.GetCursorScreenPos();
            ImDrawListPtr drawList = ImGui.GetWindowDrawList();
            Vector2 switchSize = size == Vector2.Zero ? new Vector2(40, 20) : size;
            float radius = switchSize.Y * 0.5f;
            float circleSize = radius * 0.8f;
            Vector2 circlePos = new Vector2(p.X + radius, p.Y + radius);

            // Invisible button to capture input
            ImGui.SetCursorScreenPos(p);
            ImGui.InvisibleButton(label, switchSize);

            // Detect interaction
            bool isClicked = ImGui.IsItemClicked();
            if (isClicked)
            {
                v = !v;
            }

            // Animation progress
            float animationProgress = ImGui.GetStateStorage().GetFloat(ImGui.GetID(label), v ? 1.0f : 0.0f);
            animationProgress = Math.Max(0.0f, Math.Min(1.0f, animationProgress + (v ? animationSpeed : -animationSpeed) * ImGui.GetIO().DeltaTime));
            ImGui.GetStateStorage().SetFloat(ImGui.GetID(label), animationProgress);

            // Draw the switch background
            drawList.AddRectFilled(p, new Vector2(p.X + switchSize.X, p.Y + switchSize.Y), ImGui.ColorConvertFloat4ToU32(v ? colorOn : colorOff), radius);

            // Calculate the circle position based on the animation
            circlePos.X = p.X + radius + (switchSize.X - 2 * radius) * animationProgress;

            // Draw the circle
            drawList.AddCircleFilled(circlePos, circleSize, ImGui.ColorConvertFloat4ToU32(colorCircle));

            // Optional: Label for the switch
            if (!string.IsNullOrEmpty(label))
            {
                ImGui.SameLine();
                ImGui.Text(label);
            }

            return v;
        }

        private bool CustomSliderFloat(string label, ref float value, float min, float max, Vector2 size = new Vector2())
        {
            ImDrawListPtr drawList = ImGui.GetWindowDrawList();
            Vector2 p = ImGui.GetCursorScreenPos();
            Vector2 labelSize = ImGui.CalcTextSize(label);
            Vector2 sliderSize = size == Vector2.Zero ? new Vector2(100, 18) : size; // Further reduced slider width and height
            float radius = sliderSize.Y * 0.4f; // Adjusted radius size

            // Draw label
            ImGui.Text(label);
            ImGui.SameLine();
            p = ImGui.GetCursorScreenPos(); // Update cursor position after label

            // Slider logic
            ImGui.InvisibleButton(label, sliderSize);
            bool isHovered = ImGui.IsItemHovered();
            bool isActive = ImGui.IsItemActive();
            bool isClicked = ImGui.IsMouseClicked(0); // Detect left mouse button click

            if (isActive || (isHovered && isClicked))
            {
                Vector2 mousePos = ImGui.GetIO().MousePos;
                float normalizedMousePos = (mousePos.X - p.X) / sliderSize.X;
                value = Math.Clamp(min + normalizedMousePos * (max - min), min, max);
            }

            // Calculate positions
            float normalizedValue = (value - min) / (max - min);
            float circleX = p.X + normalizedValue * sliderSize.X;
            float lineStart = p.X;
            float lineEnd = circleX;

            // Background Line with rounded ends
            drawList.AddLine(new Vector2(lineStart, p.Y + radius), new Vector2(p.X + sliderSize.X, p.Y + radius), ImGui.ColorConvertFloat4ToU32(new Vector4(0.5f, 0.5f, 0.5f, 1.0f)), radius * 0.6f);
            drawList.AddCircleFilled(new Vector2(lineStart, p.Y + radius), radius * 0.3f, ImGui.ColorConvertFloat4ToU32(new Vector4(0.5f, 0.5f, 0.5f, 1.0f)));
            drawList.AddCircleFilled(new Vector2(p.X + sliderSize.X, p.Y + radius), radius * 0.3f, ImGui.ColorConvertFloat4ToU32(new Vector4(0.5f, 0.5f, 0.5f, 1.0f)));

            // Line with rounded ends
            drawList.AddCircleFilled(new Vector2(lineStart, p.Y + radius), radius * 0.3f, ImGui.ColorConvertFloat4ToU32(new Vector4(0.26f, 0.59f, 0.98f, 1.0f)));
            drawList.AddCircleFilled(new Vector2(lineEnd, p.Y + radius), radius * 0.3f, ImGui.ColorConvertFloat4ToU32(new Vector4(0.26f, 0.59f, 0.98f, 1.0f)));
            drawList.AddLine(new Vector2(lineStart, p.Y + radius), new Vector2(lineEnd, p.Y + radius), ImGui.ColorConvertFloat4ToU32(new Vector4(0.26f, 0.59f, 0.98f, 1.0f)), radius * 0.6f);

            // Circle
            drawList.AddCircleFilled(new Vector2(circleX, p.Y + radius), radius * 0.7f, ImGui.ColorConvertFloat4ToU32(new Vector4(0.26f, 0.59f, 0.98f, 1.0f)));

            // Value display box
            string valueDisplay = value.ToString("F2");
            Vector2 valueTextSize = ImGui.CalcTextSize(valueDisplay);
            Vector2 valueBoxSize = new Vector2(valueTextSize.X + 8, sliderSize.Y);
            Vector2 valueBoxPos = new Vector2(p.X + sliderSize.X + 10, p.Y); // Reduced spacing between slider and value box

            drawList.AddRectFilled(valueBoxPos, valueBoxPos + valueBoxSize, ImGui.ColorConvertFloat4ToU32(new Vector4(0.13f, 0.14f, 0.17f, 1.0f)), radius * 0.3f);
            drawList.AddText(valueBoxPos + new Vector2(4, (valueBoxSize.Y - valueTextSize.Y) * 0.5f), ImGui.ColorConvertFloat4ToU32(new Vector4(1.0f, 1.0f, 1.0f, 1.0f)), valueDisplay);

            return isActive;
        }

        private bool CustomSliderInt(string label, ref int value, int min, int max, Vector2 size = new Vector2())
        {
            ImDrawListPtr drawList = ImGui.GetWindowDrawList();
            Vector2 p = ImGui.GetCursorScreenPos();
            Vector2 labelSize = ImGui.CalcTextSize(label);
            Vector2 sliderSize = size == Vector2.Zero ? new Vector2(100, 18) : size; // Further reduced slider width and height
            float radius = sliderSize.Y * 0.4f; // Adjusted radius size

            // Draw label
            ImGui.Text(label);
            ImGui.SameLine();
            p = ImGui.GetCursorScreenPos(); // Update cursor position after label

            // Slider logic
            ImGui.InvisibleButton(label, sliderSize);
            bool isHovered = ImGui.IsItemHovered();
            bool isActive = ImGui.IsItemActive();
            bool isClicked = ImGui.IsMouseClicked(0); // Detect left mouse button click

            if (isActive || (isHovered && isClicked))
            {
                Vector2 mousePos = ImGui.GetIO().MousePos;
                float normalizedMousePos = (mousePos.X - p.X) / sliderSize.X;
                value = Math.Clamp(min + (int)(normalizedMousePos * (max - min)), min, max);
            }

            // Calculate positions
            float normalizedValue = (float)(value - min) / (max - min);
            float circleX = p.X + normalizedValue * sliderSize.X;
            float lineStart = p.X;
            float lineEnd = circleX;

            // Background Line with rounded ends
            drawList.AddLine(new Vector2(lineStart, p.Y + radius), new Vector2(p.X + sliderSize.X, p.Y + radius), ImGui.ColorConvertFloat4ToU32(new Vector4(0.5f, 0.5f, 0.5f, 1.0f)), radius * 0.6f);
            drawList.AddCircleFilled(new Vector2(lineStart, p.Y + radius), radius * 0.3f, ImGui.ColorConvertFloat4ToU32(new Vector4(0.5f, 0.5f, 0.5f, 1.0f)));
            drawList.AddCircleFilled(new Vector2(p.X + sliderSize.X, p.Y + radius), radius * 0.3f, ImGui.ColorConvertFloat4ToU32(new Vector4(0.5f, 0.5f, 0.5f, 1.0f)));

            // Line with rounded ends
            drawList.AddCircleFilled(new Vector2(lineStart, p.Y + radius), radius * 0.3f, ImGui.ColorConvertFloat4ToU32(new Vector4(0.26f, 0.59f, 0.98f, 1.0f)));
            drawList.AddCircleFilled(new Vector2(lineEnd, p.Y + radius), radius * 0.3f, ImGui.ColorConvertFloat4ToU32(new Vector4(0.26f, 0.59f, 0.98f, 1.0f)));
            drawList.AddLine(new Vector2(lineStart, p.Y + radius), new Vector2(lineEnd, p.Y + radius), ImGui.ColorConvertFloat4ToU32(new Vector4(0.26f, 0.59f, 0.98f, 1.0f)), radius * 0.6f);

            // Circle
            drawList.AddCircleFilled(new Vector2(circleX, p.Y + radius), radius * 0.7f, ImGui.ColorConvertFloat4ToU32(new Vector4(0.26f, 0.59f, 0.98f, 1.0f)));

            // Value display box
            string valueDisplay = value.ToString();
            Vector2 valueTextSize = ImGui.CalcTextSize(valueDisplay);
            Vector2 valueBoxSize = new Vector2(valueTextSize.X + 8, sliderSize.Y);
            Vector2 valueBoxPos = new Vector2(p.X + sliderSize.X + 10, p.Y); // Reduced spacing between slider and value box

            drawList.AddRectFilled(valueBoxPos, valueBoxPos + valueBoxSize, ImGui.ColorConvertFloat4ToU32(new Vector4(0.13f, 0.14f, 0.17f, 1.0f)), radius * 0.3f);
            drawList.AddText(valueBoxPos + new Vector2(4, (valueBoxSize.Y - valueTextSize.Y) * 0.5f), ImGui.ColorConvertFloat4ToU32(new Vector4(1.0f, 1.0f, 1.0f, 1.0f)), valueDisplay);

            return isActive;
        }

        private void DrawLineBasedOnPosition(Entity entity)
        {
            Vector4 lineColor = localPlayer.team == entity.team ? teamColor : enemyColor;
            switch (selectedLinePosition)
            {
                case LinePosition.Bottom:
                    drawList.AddLine(new Vector2(screenSize.X / 2, screenSize.Y), entity.position2D, ImGui.ColorConvertFloat4ToU32(lineColor));
                    break;
                case LinePosition.Top:
                    drawList.AddLine(new Vector2(screenSize.X / 2, 0), entity.position2D, ImGui.ColorConvertFloat4ToU32(lineColor));
                    break;
                case LinePosition.Middle:
                    drawList.AddLine(new Vector2(screenSize.X / 2, screenSize.Y / 2), entity.position2D, ImGui.ColorConvertFloat4ToU32(lineColor));
                    break;
                case LinePosition.Left:
                    drawList.AddLine(new Vector2(0, screenSize.Y / 2), entity.position2D, ImGui.ColorConvertFloat4ToU32(lineColor));
                    break;
                case LinePosition.Right:
                    drawList.AddLine(new Vector2(screenSize.X, screenSize.Y / 2), entity.position2D, ImGui.ColorConvertFloat4ToU32(lineColor));
                    break;
            }
        }

        // Helper Methods for Color Serialization

        string ColorToString(Vector4 color) => $"{color.X},{color.Y},{color.Z},{color.W}";

        public static Vector4 StringToColor(string colorString)
        {
            if (string.IsNullOrWhiteSpace(colorString))
            {
                return new Vector4(1, 1, 1, 1); // Default white color
            }

            var parts = colorString.Split(',');

            return new Vector4(
                float.Parse(parts[0]),
                float.Parse(parts[1]),
                float.Parse(parts[2]),
                float.Parse(parts[3])
            );
        }

        // SaveCurrentConfig Method
        void SaveCurrentConfig(string configName)
        {
            // Convert and assign color properties as strings
            currentConfig.CrosshairColor = ColorToString(CrosshairColor);
            currentConfig.enemyColor = ColorToString(enemyColor);
            currentConfig.teamColor = ColorToString(teamColor);
            currentConfig.textColor = ColorToString(textColor);
            currentConfig.hiddenColor = ColorToString(hiddenColor);
            currentConfig.CircleColor = ColorToString(CircleColor);
            currentConfig.CrosshairStrokeColor = ColorToString(CrosshairStrokeColor);
            currentConfig.enemySkeletonColor = ColorToString(enemySkeletonColor);
            currentConfig._color = ColorToString(_color);

            // Assign other properties directly
            currentConfig.drawBox = VisualBools.drawBox;
            currentConfig.drawLine = VisualBools.drawLine;
            currentConfig.drawHealth = VisualBools.drawHealth;
            currentConfig.drawHealthBar = VisualBools.drawHealthBar;
            currentConfig.enableVisibilityCheck = VisualBools.enableVisibilityCheck;
            currentConfig.EnableName = VisualBools.EnableName;
            currentConfig.boneEsp = VisualBools.boneEsp;
            currentConfig.drawHead = VisualBools.drawHead;
            currentConfig.fillBox = VisualBools.fillBox;
            currentConfig.weaponESP = VisualBools.weaponESP;
            currentConfig.cornerBox = VisualBools.cornerBox;
            currentConfig.ShowRank = VisualBools.ShowRank;
            currentConfig.drawArmor = VisualBools.drawArmor;
            currentConfig.drawArmorBar = VisualBools.drawArmorBar;
            currentConfig.meter = VisualBools.meter;
            currentConfig.rainbowEsp = VisualBools.rainbowEsp;
            currentConfig.showScoped = VisualBools.showScoped;
            currentConfig.showFlashed = VisualBools.showFlashed;
            currentConfig.showMoney = VisualBools.showMoney;
            currentConfig.glow = VisualBools.glow;
            currentConfig.directionalhint = MiscBools.directionalhint;
            currentConfig.fovChanger = MiscBools.fovChanger;
            currentConfig.HitMarker = MiscBools.HitMarker;
            currentConfig.antiFlash = MiscBools.antiFlash;
            currentConfig.bhop = MiscBools.bhop;
            currentConfig.bombTimer = MiscBools.bombTimer;
            currentConfig.triggerbot = MiscBools.triggerbot;
            currentConfig.bypassStream = MiscBools.bypassStream;
            currentConfig.show = show;
            currentConfig.aimbot = AimbotBools.aimbot;
            currentConfig.silent = AimbotBools.silent;
            currentConfig.spottedCheck = AimbotBools.spottedCheck;
            currentConfig.aimOnClosestBone = AimbotBools.aimOnClosestBone;
            currentConfig.aimonteammate = AimbotBools.aimonteammate;
            currentConfig.drawFOVCircle = AimbotBools.drawFOVCircle;
            currentConfig.RecoilControlSystem = MiscBools.RecoilControlSystem;
            currentConfig.jumpShot = MiscBools.jumpShot;
            currentConfig.customCrosshair = CrosshairBools.customCrosshair;
            currentConfig.onlySnipers = CrosshairBools.onlySnipers;
            currentConfig.showDuringScoped = CrosshairBools.showDuringScoped;
            currentConfig.skinChanger = skinChanger;
            currentConfig.thirdperson = thirdperson;
            currentConfig.headRadius = headRadius;
            currentConfig.FOV = FOV;
            currentConfig.AimbotFOV = AimbotFOV;
            currentConfig.aimSmoothing = aimSmoothing;
            currentConfig.captureKey = captureKey;
            currentConfig.aimbotInput = aimbotInput;
            currentConfig.delayTime = delayTime;
            currentConfig.firecooldown = firecooldown;
            currentConfig.minholdTime = minholdTime;
            currentConfig.colorValue = colorValue;
            currentConfig.boneThickness = boneThickness;
            currentConfig.boxTransparency = boxTransparency;
            currentConfig.crosshairSize = crosshairSize;
            currentConfig.crosshairStrokeSize = crosshairStrokeSize;
            currentConfig.crosshairThickness = crosshairThickness;
            currentConfig.crosshairGap = crosshairGap;

            // Save the config with the specified name
            configManager.SaveConfig(currentConfig, configName);
        }

        // LoadSelectedConfig Method
        void LoadSelectedConfig(string configName)
        {
            // Load the selected config
            currentConfig = configManager.LoadConfig(configName);

            // Convert and assign color properties from strings to Vector4
            CrosshairColor = StringToColor(currentConfig.CrosshairColor);
            enemyColor = StringToColor(currentConfig.enemyColor);
            teamColor = StringToColor(currentConfig.teamColor);
            textColor = StringToColor(currentConfig.textColor);
            hiddenColor = StringToColor(currentConfig.hiddenColor);
            CircleColor = StringToColor(currentConfig.CircleColor);
            CrosshairStrokeColor = StringToColor(currentConfig.CrosshairStrokeColor);
            enemySkeletonColor = StringToColor(currentConfig.enemySkeletonColor);
            _color = StringToColor(currentConfig._color);

            // Assign other properties directly
            VisualBools.drawBox = currentConfig.drawBox;
            VisualBools.drawLine = currentConfig.drawLine;
            VisualBools.drawHealth = currentConfig.drawHealth;
            VisualBools.drawHealthBar = currentConfig.drawHealthBar;
            VisualBools.enableVisibilityCheck = currentConfig.enableVisibilityCheck;
            VisualBools.EnableName = currentConfig.EnableName;
            VisualBools.boneEsp = currentConfig.boneEsp;
            VisualBools.drawHead = currentConfig.drawHead;
            VisualBools.fillBox = currentConfig.fillBox;
            VisualBools.weaponESP = currentConfig.weaponESP;
            VisualBools.cornerBox = currentConfig.cornerBox;
            VisualBools.ShowRank = currentConfig.ShowRank;
            VisualBools.drawArmor = currentConfig.drawArmor;
            VisualBools.drawArmorBar = currentConfig.drawArmorBar;
            VisualBools.meter = currentConfig.meter;
            VisualBools.rainbowEsp = currentConfig.rainbowEsp;
            VisualBools.showScoped = currentConfig.showScoped;
            VisualBools.showFlashed = currentConfig.showFlashed;
            VisualBools.showMoney = currentConfig.showMoney;
            VisualBools.glow = currentConfig.glow;
            MiscBools.directionalhint = currentConfig.directionalhint;
            MiscBools.fovChanger = currentConfig.fovChanger;
            MiscBools.HitMarker = currentConfig.HitMarker;
            MiscBools.antiFlash = currentConfig.antiFlash;
            MiscBools.bhop = currentConfig.bhop;
            MiscBools.bombTimer = currentConfig.bombTimer;
            MiscBools.triggerbot = currentConfig.triggerbot;
            MiscBools.bypassStream = currentConfig.bypassStream;
            AimbotBools.aimbot = currentConfig.aimbot;
            AimbotBools.silent = currentConfig.silent;
            AimbotBools.spottedCheck = currentConfig.spottedCheck;
            AimbotBools.aimOnClosestBone = currentConfig.aimOnClosestBone;
            AimbotBools.aimonteammate = currentConfig.aimonteammate;
            AimbotBools.drawFOVCircle = currentConfig.drawFOVCircle;
            MiscBools.RecoilControlSystem = currentConfig.RecoilControlSystem;
            MiscBools.jumpShot = currentConfig.jumpShot;
            CrosshairBools.customCrosshair = currentConfig.customCrosshair;
            CrosshairBools.onlySnipers = currentConfig.onlySnipers;
            CrosshairBools.showDuringScoped = currentConfig.showDuringScoped;
            skinChanger = currentConfig.skinChanger;
            thirdperson = currentConfig.thirdperson;
            headRadius = currentConfig.headRadius;
            FOV = currentConfig.FOV;
            AimbotFOV = currentConfig.AimbotFOV;
            aimSmoothing = currentConfig.aimSmoothing;
            captureKey = currentConfig.captureKey;
            aimbotInput = currentConfig.aimbotInput;
            delayTime = currentConfig.delayTime;
            firecooldown = currentConfig.firecooldown;
            minholdTime = currentConfig.minholdTime;
            colorValue = currentConfig.colorValue;
            boneThickness = currentConfig.boneThickness;
            boxTransparency = currentConfig.boxTransparency;
            crosshairSize = currentConfig.crosshairSize;
            crosshairStrokeSize = currentConfig.crosshairStrokeSize;
            crosshairThickness = currentConfig.crosshairThickness;
            crosshairGap = currentConfig.crosshairGap;
        }

        public class Vector4Converter : JsonConverter<Vector4>
        {
            public override Vector4 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (reader.TokenType == JsonTokenType.String)
                {
                    var colorString = reader.GetString();
                    return Renderer.StringToColor(colorString); // Call the static method
                }
                else if (reader.TokenType == JsonTokenType.StartObject)
                {
                    float r = 0, g = 0, b = 0, a = 1;
                    while (reader.Read())
                    {
                        if (reader.TokenType == JsonTokenType.EndObject)
                            break;

                        string propertyName = reader.GetString();
                        reader.Read();

                        switch (propertyName)
                        {
                            case "r": r = reader.GetSingle(); break;
                            case "g": g = reader.GetSingle(); break;
                            case "b": b = reader.GetSingle(); break;
                            case "a": a = reader.GetSingle(); break;
                        }
                    }
                    return new Vector4(r, g, b, a);
                }
                throw new JsonException("Invalid color format");
            }

            public override void Write(Utf8JsonWriter writer, Vector4 value, JsonSerializerOptions options)
            {
                writer.WriteStringValue($"{value.X},{value.Y},{value.Z},{value.W}");
            }
        }

        private void DrawMarker()
        {
            var center = new Vector2(screenSize.X / 2, screenSize.Y / 2);

            float endDistance = 12;

            Vector4 hitColor = new Vector4(1, 1, 1, 1);

            var topLeftStart = new Vector2(center.X - endDistance, center.Y - endDistance);
            var topLeftEnd = new Vector2(center.X - endDistance * 0.5f, center.Y - endDistance * 0.5f);

            // Bottom-right to center
            var bottomRightStart = new Vector2(center.X + endDistance, center.Y + endDistance);
            var bottomRightEnd = new Vector2(center.X + endDistance * 0.5f, center.Y + endDistance * 0.5f);

            // Top-right to center
            var topRightStart = new Vector2(center.X + endDistance, center.Y - endDistance);
            var topRightEnd = new Vector2(center.X + endDistance * 0.5f, center.Y - endDistance * 0.5f);

            // Bottom-left to center
            var bottomLeftStart = new Vector2(center.X - endDistance, center.Y + endDistance);
            var bottomLeftEnd = new Vector2(center.X - endDistance * 0.5f, center.Y + endDistance * 0.5f);

            //draw lines
            drawList.AddLine(topLeftStart, topLeftEnd, ImGui.ColorConvertFloat4ToU32(hitColor), 2);
            drawList.AddLine(bottomRightStart, bottomRightEnd, ImGui.ColorConvertFloat4ToU32(hitColor), 2);
            drawList.AddLine(topRightStart, topRightEnd, ImGui.ColorConvertFloat4ToU32(hitColor), 2);
            drawList.AddLine(bottomLeftStart, bottomLeftEnd, ImGui.ColorConvertFloat4ToU32(hitColor), 2);
        }

        private void DrawThirdpersonScope()
        {
            if (localPlayer.lifeState == 256 && localPlayer.health != 0)
            {
                Vector4 scopeColor = new Vector4(0f, 0f, 0f, 1f);

                // Calculate the center of the screen
                Vector2 screenCenter = new Vector2(screenSize.X / 2, screenSize.Y / 2);

                // Draw a vertical line dividing the screen into left and right halves
                drawList.AddLine(new Vector2(screenCenter.X, 0), new Vector2(screenCenter.X, screenSize.Y), ImGui.ColorConvertFloat4ToU32(scopeColor));

                // Draw a horizontal line dividing the screen into top and bottom halves
                drawList.AddLine(new Vector2(0, screenCenter.Y), new Vector2(screenSize.X, screenCenter.Y), ImGui.ColorConvertFloat4ToU32(scopeColor));
            }
            
        }

        private void NightMode()
        {
            ImGui.SetNextWindowPos(new Vector2(0, 0), ImGuiCond.Always);
            ImGui.SetNextWindowSize(screenSize, ImGuiCond.Always);
            ImGui.SetNextWindowBgAlpha(0.0f);  // Set window background transparency
            ImGui.PushStyleColor(ImGuiCol.Border, new Vector4(0, 0, 0, 0));
            ImGui.Begin("##background", ImGuiWindowFlags.NoInputs | ImGuiWindowFlags.NoDecoration);

            Vector2 windowPos = ImGui.GetWindowPos();
            Vector2 windowSize = ImGui.GetWindowSize();
            ImGui.TextColored(new Vector4(1.0f, 1.0f, 1.0f, 0.78f), "Night Mode Overlay");

            ImGui.GetBackgroundDrawList().AddRectFilled(windowPos, new Vector2(windowPos.X + windowSize.X, windowPos.Y + windowSize.Y), ImGui.ColorConvertFloat4ToU32(new Vector4(0, 0, 0, NightModeVal / 255.0f)));

            ImGui.End();
            ImGui.PopStyleColor();
        }

        private void Draw3DBox(Entity entity, bool isCrouching, Vector2 windowSize, float[] viewMatrix)
        {
            if (entity != null || windowSize != Vector2.Zero || viewMatrix != null || entity != localPlayer)
            {
                // Box height based on whether the player is crouching
                float boxHeight = isCrouching ? 55.0f : 75.0f;
                Vector3 min = new Vector3(entity.position.X - 15.0f, entity.position.Y - 15.0f, entity.position.Z);
                Vector3 max = new Vector3(entity.position.X + 15.0f, entity.position.Y + 15.0f, entity.position.Z + boxHeight);

                // 8 points for the 3D box in world coordinates
                Vector3[] points = {
            new Vector3(min.X, min.Y, min.Z), new Vector3(max.X, min.Y, min.Z),
            new Vector3(max.X, max.Y, min.Z), new Vector3(min.X, max.Y, min.Z),
            new Vector3(min.X, min.Y, max.Z), new Vector3(max.X, min.Y, max.Z),
            new Vector3(max.X, max.Y, max.Z), new Vector3(min.X, max.Y, max.Z)
        };

                Vector2[] screenPoints = new Vector2[8];

                for (int i = 0; i < 8; i++)
                {
                    screenPoints[i] = Calculate.WorldToScreen(viewMatrix, points[i], windowSize);

                    if (screenPoints[i].X == -99 && screenPoints[i].Y == -99)
                    {
                        return;
                    }
                }

                Vector4 boxColor = GetBoxColor(entity);
                Vector4 fillColor = GetBoxColor(entity);
                fillColor.W = boxTransparency;

                for (int i = 0; i < 4; i++)
                {
                    // Draw the bottom rectangle
                    drawList.AddLine(screenPoints[i], screenPoints[(i + 1) % 4], ImGui.ColorConvertFloat4ToU32(boxColor));
                    // Draw the top rectangle
                    drawList.AddLine(screenPoints[i + 4], screenPoints[((i + 1) % 4) + 4], ImGui.ColorConvertFloat4ToU32(boxColor));
                    // Connect top and bottom rectangles
                    drawList.AddLine(screenPoints[i], screenPoints[i + 4], ImGui.ColorConvertFloat4ToU32(boxColor));
                }

                if (VisualBools.fillBox)
                {
                    // Bottom face (points 0, 1, 2, 3)
                    drawList.AddQuadFilled(screenPoints[0], screenPoints[1], screenPoints[2], screenPoints[3], ImGui.ColorConvertFloat4ToU32(fillColor));
                    // Top face (points 4, 5, 6, 7)
                    drawList.AddQuadFilled(screenPoints[4], screenPoints[5], screenPoints[6], screenPoints[7], ImGui.ColorConvertFloat4ToU32(fillColor));
                    // Front face (points 0, 1, 5, 4)
                    drawList.AddQuadFilled(screenPoints[0], screenPoints[1], screenPoints[5], screenPoints[4], ImGui.ColorConvertFloat4ToU32(fillColor));
                    // Back face (points 2, 3, 7, 6)
                    drawList.AddQuadFilled(screenPoints[2], screenPoints[3], screenPoints[7], screenPoints[6], ImGui.ColorConvertFloat4ToU32(fillColor));
                    // Left face (points 0, 3, 7, 4)
                    drawList.AddQuadFilled(screenPoints[0], screenPoints[3], screenPoints[7], screenPoints[4], ImGui.ColorConvertFloat4ToU32(fillColor));
                    // Right face (points 1, 2, 6, 5)
                    drawList.AddQuadFilled(screenPoints[1], screenPoints[2], screenPoints[6], screenPoints[5], ImGui.ColorConvertFloat4ToU32(fillColor));
                }
            }
        }

        public virtual char ToIcon(short WeaponIndex)
        {
            if (WeaponIndex == 1) return '\uE001';
            else if (WeaponIndex == 2) return '\uE002';
            else if (WeaponIndex == 3) return '\uE003';
            else if (WeaponIndex == 4) return '\uE004';
            else if (WeaponIndex == 7) return '\uE007';
            else if (WeaponIndex == 8) return '\uE008';
            else if (WeaponIndex == 9) return '\uE009';
            else if (WeaponIndex == 10) return '\uE00a';
            else if (WeaponIndex == 11) return '\uE00b';
            else if (WeaponIndex == 13) return '\uE00d';
            else if (WeaponIndex == 14) return '\uE03c';
            else if (WeaponIndex == 16) return '\uE00e';
            else if (WeaponIndex == 17) return '\uE011';
            else if (WeaponIndex == 19) return '\uE024';
            else if (WeaponIndex == 23) return '\uE021';
            else if (WeaponIndex == 24) return '\uE018';
            else if (WeaponIndex == 25) return '\uE019';
            else if (WeaponIndex == 26) return '\uE01a';
            else if (WeaponIndex == 27) return '\uE01b';
            else if (WeaponIndex == 28) return '\uE01c';
            else if (WeaponIndex == 29) return '\uE01d';
            else if (WeaponIndex == 30) return '\uE01e';
            else if (WeaponIndex == 31) return '\uE01f';
            else if (WeaponIndex == 32) return '\uE013';
            else if (WeaponIndex == 33) return '\uE021';
            else if (WeaponIndex == 34) return '\uE022';
            else if (WeaponIndex == 35) return '\uE023';
            else if (WeaponIndex == 36) return '\uE020';
            else if (WeaponIndex == 38) return '\uE026';
            else if (WeaponIndex == 39) return '\uE027';
            else if (WeaponIndex == 40) return '\uE028';
            else if (WeaponIndex == 42) return '\uE02a';
            else if (WeaponIndex == 43) return '\uE02b';
            else if (WeaponIndex == 44) return '\uE02c';
            else if (WeaponIndex == 45) return '\uE02d';
            else if (WeaponIndex == 46) return '\uE02e';
            else if (WeaponIndex == 47) return '\uE02f';
            else if (WeaponIndex == 48) return '\uE030';
            else if (WeaponIndex == 49) return '\uE031';
            else if (WeaponIndex == 59) return '\uE03b';
            else if (WeaponIndex == 60) return '\uE010';
            else if (WeaponIndex == 61) return '\uE03d';
            else if (WeaponIndex == 63) return '\uE03f';
            else if (WeaponIndex == 64) return '\uE040';
            else if (WeaponIndex == 500) return '\uE1f4';
            else if (WeaponIndex == 505) return '\uE1f9';
            else if (WeaponIndex == 507) return '\uE1fb';
            else if (WeaponIndex == 508) return '\uE1fc';
            else if (WeaponIndex == 512) return '\uE200';
            else if (WeaponIndex == 514) return '\uE202';
            else if (WeaponIndex == 515) return '\uE203';
            else if (WeaponIndex == 519) return '\uE02a';
            return '\uE02a';
        }
 
        // transfer entity methods

        public void UpdateEntities(IEnumerable<Entity> newEntities)
        {
            entities = new ConcurrentQueue<Entity>(newEntities);
        }

        public void UpdateLocalPlayer(Entity newEntity)
        {
            lock (entityLock)
            {
                localPlayer = newEntity;
            }
        }

        void DrawOverlay(Vector2 screenSize)
        {
            ImGui.SetNextWindowSize(screenSize);
            ImGui.SetNextWindowPos(new Vector2(0, 0));
            ImGui.Begin("overlay", ImGuiWindowFlags.NoDecoration
                | ImGuiWindowFlags.NoBackground
                | ImGuiWindowFlags.NoBringToFrontOnFocus
                | ImGuiWindowFlags.NoMove
                | ImGuiWindowFlags.NoInputs
                | ImGuiWindowFlags.NoCollapse
                | ImGuiWindowFlags.NoScrollbar
                | ImGuiWindowFlags.NoScrollWithMouse
                );
        }

        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(int vKey);

    }

}
