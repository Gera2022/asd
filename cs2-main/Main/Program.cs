using cs2;
using cs2.Game.Features;
using cs2.Game.Objects;
using cs2.Game.Structs;
using cs2.Main;

using Swed64;

using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Media;
using System.Diagnostics;
using System;
using ClickableTransparentOverlay.Win32;
using System.Drawing.Drawing2D;
using System.Threading.Channels;
using System.Security.Cryptography.X509Certificates;

class Program
{
    // Import mouse_event function from user32.dll
    [DllImport("user32.dll", SetLastError = true)]
    private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, int dwExtraInfo);

    [DllImport("user32.dll")]
    static extern IntPtr FindWindow(string? lpClassName, string lpWindowName);

    [DllImport("user32.dll")]
    static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);

    enum WDA
    {
        WDA_NONE = 0x00000000,
        WDA_MONITOR = 0x00000001,
        WDA_EXCLUDEFROMCAPTURE = 0x00000011,
    }

    // Define constants for mouse events
    private const uint MOUSEEVENTF_MOVE = 0x0001;

    // Define aimbot constants
    const int HOTKEY = 0x06; // mouse 5 or 4

    // Initialize swed
    static Swed swed = new Swed("cs2");
    
    // Get client base address
    static IntPtr client = swed.GetModuleBase("client.dll");

    // Initialize Imgui and overlay
    static Renderer renderer = new Renderer();
    static Reader reader = new Reader(swed);
    static BombTimer BombTimer = new BombTimer();
    static Viewmodel Viewmodel = new Viewmodel();
    static Aimlock Aimlock = new Aimlock();
    static Bunnyhop Bunnyhop = new Bunnyhop();
    static Triggerbot TriggerBot = new Triggerbot();
    static Glow glow = new Glow();
    static Hitmarker hitmarker = new Hitmarker();
    static Spinbot spinbot = new Spinbot();
    static Skinchanger skinChanger = new Skinchanger();

    // Entity handling
    static List<Entity> entities = new List<Entity>(); // all entities
    static Entity localPlayer = new Entity(); // only our character

    static Task Main(string[] args)
    {

        // init renders
        Thread renderThread = new Thread(new ThreadStart(renderer.Start().Wait));
        renderThread.Start();

        Offsets.UpdateOffsetsAsync();

        Vector2 screenSize = renderer.screenSize;
        Vector2 oldPunch = new Vector2();

        //ESP loop

        while (true)
        {
            entities.Clear();

            IntPtr entityList = swed.ReadPointer(client, Offsets.dwEntityList);
            IntPtr listEntry = swed.ReadPointer(entityList, 0x10);
            IntPtr localPlayerPawn = swed.ReadPointer(client, Offsets.dwLocalPlayerPawn);
            IntPtr cameraServices = swed.ReadPointer(localPlayerPawn, Offsets.m_pCameraServices);
            IntPtr gameRules = swed.ReadPointer(client, Offsets.dwGameRules);
            IntPtr moveMentServices = swed.ReadPointer(localPlayerPawn, Offsets.m_pMovementServices);
            IntPtr playerController = swed.ReadPointer(listEntry, 0x78);

            Vector3 viewAngles = swed.ReadVec(client, Offsets.dwViewAngles);

            int entIndex = swed.ReadInt(localPlayerPawn, Offsets.m_iEntIndex);
      
            uint fFlag = swed.ReadUInt(localPlayerPawn, Offsets.m_fFlags);

            bool isScoped = swed.ReadBool(localPlayerPawn, Offsets.m_bIsScoped);

            float flashDuration = swed.ReadFloat(localPlayerPawn, Offsets.m_flFlashBangTime);

            localPlayer.pawnAddress = swed.ReadPointer(client, Offsets.dwLocalPlayerPawn);
            localPlayer.team = swed.ReadInt(localPlayer.pawnAddress, Offsets.m_iTeamNum);
            localPlayer.position = swed.ReadVec(localPlayer.pawnAddress, Offsets.m_vOldOrigin);
            localPlayer.viewOffset = swed.ReadVec(localPlayer.pawnAddress, Offsets.m_vecViewOffset);
            localPlayer.m_pCameraServices = cameraServices;
            localPlayer.m_pMovementServices = moveMentServices;
            localPlayer.lifeState = swed.ReadUInt(localPlayerPawn, Offsets.m_lifeState);
            localPlayer.health = swed.ReadInt(localPlayerPawn, Offsets.m_iTeamNum);
            localPlayer.scoped = isScoped;
            renderer.localPlayerPawn = localPlayerPawn;

            if (Renderer.MiscBools.fovChanger)
            {
                Viewmodel.StartFovChangeTask(renderer, localPlayerPawn, swed);
            }
            else
            {
                Viewmodel.StopFovChangeTask();
            }

            if (Renderer.MiscBools.antiFlash)
            {  
                Vector3 newAngles = new Vector3
                {
                    X = viewAngles.X - Renderer.MiscNumbers.pitch,
                    Y = viewAngles.Y - Renderer.MiscNumbers.yaw,
                    Z = viewAngles.Z,
                };

                if (viewAngles != newAngles)
                {
                    swed.WriteVec(localPlayerPawn + Offsets.v_angle, newAngles);
                }

                //if (flashDuration > 0)
                //{
                //swed.WriteFloat(localPlayerPawn, Offsets.m_flFlashBangTime, 0);
                //}
            }

            if (Renderer.MiscBools.bhop)
            {
                int ONGROUNDINT = (1 << 0);
                bool ONGROUND;

                if (ONGROUNDINT == 1)
                    ONGROUND = true;
                else
                    ONGROUND = false;


                if (GetAsyncKeyState(0x20) < 0 && ONGROUND)
                {
                    if (fFlag == 65667 || fFlag == 65665)
                    {
                        swed.WriteUInt(client + Offsets.dwForceJump, 65537); // 65537 for jump, 256 for minus jump
                    }
                    else
                    {
                        swed.WriteUInt(client + Offsets.dwForceJump, 256);
                    }

                    Thread.Sleep(15);
                } 
            }
            else
            {
                Bunnyhop.StopBunnyHopTask();
            }

            if (Renderer.MiscBools.triggerbot)
            {
                if (GetAsyncKeyState(HOTKEY) < 0)
                {
                    TriggerBot.StartTriggerTask(swed, localPlayer, renderer);
                }
                else
                {
                    TriggerBot.StopTriggerTask();
                }
            }

            Vector3 localVelocity;
            if (Renderer.MiscBools.jumpShot)
            {
                if (fFlag == 65664 && GetAsyncKeyState(0x06) < 0)
                {
                    localVelocity = swed.ReadVec(localPlayerPawn, Offsets.m_vecAbsVelocity);

                    while (localVelocity.Z > 18f || localVelocity.Z < -18f)
                        localVelocity = swed.ReadVec(localPlayerPawn, Offsets.m_vecAbsVelocity);
                    TriggerBot.StartTriggerTask(swed, localPlayer, renderer);
                }
                else
                {
                    TriggerBot.StopTriggerTask();
                }
            }

            if (Renderer.MiscBools.bombTimer)
            {
                BombTimer.BombTimerFunc(renderer, gameRules, swed);
            }

            string overlay = "Overlay";
            IntPtr OverlayHwnd = FindWindow(lpClassName: null, overlay);
            if (Renderer.MiscBools.bypassStream)
            {
                SetWindowDisplayAffinity(OverlayHwnd, (uint)WDA.WDA_EXCLUDEFROMCAPTURE);
            }
            else
            {
                SetWindowDisplayAffinity(OverlayHwnd, (uint)WDA.WDA_NONE);
            }

            if (Renderer.MiscBools.RecoilControlSystem || !Renderer.AimbotBools.aimbot)
            {
     
                IntPtr sensitivityPtr = swed.ReadPointer(client, Offsets.dwSensitivity);
                float sensitivity = swed.ReadFloat(sensitivityPtr, Offsets.dwSensitivity_sensitivity);

                // Read the number of shots fired
                uint shotsFired = swed.ReadUInt(localPlayerPawn, Offsets.m_iShotsFired);

                ulong punchCacheCount = swed.ReadULong(localPlayerPawn, Offsets.m_aimPunchCache);
                ulong punchCacheData = swed.ReadULong(localPlayerPawn, Offsets.m_aimPunchCache + 8);

                //IntPtr punchCacheCount = swed.ReadPointer(localPlayerPawn, Offsets.m_aimPunchCache);
                //IntPtr punchCacheData = swed.ReadPointer(localPlayerPawn, Offsets.m_aimPunchCache + 8);

                // Check if the punch cache is valid
                if (punchCacheCount > 0 && punchCacheCount <= 0xFFFF)
                {
                    // Read the punch angle (recoil)
                    Vector2 punchAngle = new Vector2
                    {
                        X = swed.ReadFloat((nint)(punchCacheData + (punchCacheCount - 1) * 12)),
                        Y = swed.ReadFloat((nint)(punchCacheData + (punchCacheCount - 1) * 12 + 4))
                    };

                    if (punchAngle.X != 0 || punchAngle.Y != 0 && shotsFired > renderer.rcsBullet)
                    {
                        // Calculate delta (difference) between old and new punch angles
                        float deltaX = (punchAngle.X - oldPunch.X) * -1.0f; //-0f; // 0 ~ 1
                                                                            //change - 1.0f to zero
                        float deltaY = (punchAngle.Y - oldPunch.Y) * -1.0f;

                        // Adjust mouse movement based on sensitivity and deltas
                        int mouseMoveX = (int)(deltaY * 2.0f / sensitivity / -renderer.yaw); //-0.022f);
                        int mouseMoveY = (int)(deltaX * 2.0f / sensitivity / renderer.pitch);//0.022f);

                        // Move the mouse to compensate for recoil
                        mouse_event(MOUSEEVENTF_MOVE, (uint)mouseMoveX, (uint)mouseMoveY, 0, 0);

                        // Update the old punch angle for the next iteration
                        oldPunch = punchAngle;
                    }
                }
            }

            if (Renderer.RageBools.movementCorrection)
            {
                // Read original movement values
                float forwardMove = swed.ReadFloat(moveMentServices, Offsets.m_flForwardMove);
                float sideMove = swed.ReadFloat(moveMentServices, Offsets.m_flLeftMove);

                // Normalize movement vector
                float magnitude = (float)Math.Sqrt(forwardMove * forwardMove + sideMove * sideMove);
                if (magnitude > 0)
                {
                    forwardMove /= magnitude;
                    sideMove /= magnitude;
                }

                // Apply a 360-degree rotation correction
                float angleCorrection = 90f;  // Set this to the desired correction angle
                float correctedForwardMove, correctedSideMove;
                ApplyMovementCorrection(forwardMove, sideMove, angleCorrection, out correctedForwardMove, out correctedSideMove);

                // Write the corrected values back to memory if they are valid
                if (!float.IsNaN(correctedForwardMove) && !float.IsNaN(correctedSideMove))
                {
                    swed.WriteFloat(moveMentServices, Offsets.m_flForwardMove, correctedForwardMove);
                    swed.WriteFloat(moveMentServices, Offsets.m_flLeftMove, correctedSideMove);
                }
                else
                {
                    Console.WriteLine("Invalid corrected values, skipping memory write.");
                }
            }

            if (Renderer.MiscBools.HitMarker || Renderer.MiscBools.HitSound)
            {
                hitmarker.StartHitTask(swed, localPlayer, renderer);
            }
            else
            {
                hitmarker.StopHitTask();
            }    

            for (int i = 0; i < 64; i++)
            {
                IntPtr currentController = swed.ReadPointer(listEntry, i * 0x78);
                if (currentController == IntPtr.Zero) continue; // check

                int pawnHandle = swed.ReadInt(currentController, Offsets.m_hPlayerPawn);
                if (pawnHandle == 0) continue; //check 2

                IntPtr listEntry2 = swed.ReadPointer(entityList, 0x8 * ((pawnHandle & 0x7FFF) >> 9) + 0x10);
                if (listEntry == IntPtr.Zero) continue; // check 3

                IntPtr currentPawn = swed.ReadPointer(listEntry2, 0x78 * (pawnHandle & 0x1FF));
                if (currentPawn == localPlayer.pawnAddress) continue; // check 4

                bool spotted = swed.ReadBool(currentPawn, Offsets.m_entitySpottedState + Offsets.m_bSpotted);

                IntPtr currentWeapon = swed.ReadPointer(currentPawn,  Offsets.m_pClippingWeapon);

                short weaponDefinitionIndex = swed.ReadShort(currentWeapon, Offsets.m_AttributeManager + Offsets.m_Item + Offsets.m_iItemDefinitionIndex);

                IntPtr currentWeaponLocal = swed.ReadPointer(localPlayerPawn, Offsets.m_pClippingWeapon);

                short weaponDefinitionIndexLocal = swed.ReadShort(currentWeaponLocal, Offsets.m_AttributeManager + Offsets.m_Item + Offsets.m_iItemDefinitionIndex);

                IntPtr moneyServices = swed.ReadPointer(currentController, Offsets.m_pInGameMoneyServices);
                IntPtr CurrentMoveMentServices = swed.ReadPointer(currentPawn, Offsets.m_pMovementServices);

                if (weaponDefinitionIndex == -1) continue;
                if (weaponDefinitionIndexLocal == -1) continue;

                localPlayer.currentWeaponIndex = weaponDefinitionIndexLocal;

                //get scene node and bone matrix
                IntPtr sceneNode = swed.ReadPointer(currentPawn, Offsets.m_pGameSceneNode);
                IntPtr boneMatrix = swed.ReadPointer(sceneNode, Offsets.m_modelState + 0x80); //0x80 is bone matrix

                ViewMatrix viewMatrixBone = reader.readMatrix(client + Offsets.dwViewMatrix);

                uint lifeState = swed.ReadUInt(currentPawn, Offsets.m_lifeState);
                int team = swed.ReadInt(currentPawn, Offsets.m_iTeamNum);
                uint currentfFlag = swed.ReadUInt(currentPawn, Offsets.m_fFlags);

                if (lifeState != 256) continue; // check 5      

                // get matrix
                float[] viewMatrix = swed.ReadMatrix(client + Offsets.dwViewMatrix);
                renderer.viewMatrix = viewMatrix;

                float flashDurationEntity = swed.ReadFloat(currentPawn, Offsets.m_flFlashBangTime);
                ViewMatrix viewMatrixWeapons = reader.readMatrix(client + Offsets.dwViewMatrix);

                Vector3 velocity = swed.ReadVec(currentPawn, Offsets.m_vecAbsVelocity);

                if (team == localPlayer.team)
                    continue;

                if (Renderer.VisualBools.glow && lifeState == 256 && swed.ReadInt(currentPawn, Offsets.m_iHealth) != 0)
                {
                    glow.StartGlowTask(currentPawn, swed, renderer._color);
                }
                else
                {
                    glow.StopGlowTask();
                }

                // populate entity
                Entity entity = new Entity();

                //  NINT
                entity.pawnAddress = currentPawn;
                entity.controllerAddress = currentController;
                entity.listEntry = listEntry;

                //  STRING
                entity.currentWeaponName = Enum.GetName(typeof(Weapon), weaponDefinitionIndex);
                localPlayer.currentWeaponName = Enum.GetName(typeof(Weapon), weaponDefinitionIndexLocal);
                entity.name = swed.ReadString(currentController, Offsets.m_iszPlayerName, 32).Split("\0")[0];

                //  FLOAT
                entity.ThreeDDistance = Vector3.Distance(localPlayer.position, entity.position);
                entity.distance = Vector3.Distance(entity.position, localPlayer.position);

                //  INT
                entity.currentWeaponIndex = weaponDefinitionIndex;
                entity.team = swed.ReadInt(currentPawn, Offsets.m_iTeamNum);
                entity.health = swed.ReadInt(currentPawn, Offsets.m_iHealth);
                entity.rankID = swed.ReadInt(currentPawn, Offsets.m_iCompetitiveRankType);
                entity.armor = swed.ReadInt(currentPawn, Offsets.m_ArmorValue);
                entity.money = swed.ReadInt(moneyServices, Offsets.m_iAccount);

                //  UINT
                entity.lifeState = lifeState;

                //  BOOL
                entity.spotted = swed.ReadBool(currentPawn, Offsets.m_entitySpottedState + Offsets.m_bSpotted);
                entity.scoped = swed.ReadBool(currentPawn, Offsets.m_bIsScoped);
                entity.spottedByMask = swed.ReadBool(currentPawn, Offsets.m_entitySpottedState + Offsets.m_bSpottedByMask);
                entity.GunGameImmunity = swed.ReadBool(currentController, Offsets.m_bGunGameImmunity);

                if (currentfFlag == 65667)
                    entity.isCrouched = true;
                else
                {
                    entity.isCrouched = false;
                }
                
                if (flashDurationEntity > 0)
                entity.flashed = true;

                //  VECTOR3
                entity.position = swed.ReadVec(currentPawn, Offsets.m_vOldOrigin);
                entity.viewOffset = swed.ReadVec(currentPawn, Offsets.m_vecViewOffset);
                entity.head = swed.ReadVec(boneMatrix, 6 * 32); //6 = bone id, 32 = bone step
                //entity.speed = Math.Sqrt(velocity.X * velocity.X + velocity.Y * velocity.Y + velocity.Z * velocity.Z);

                //  STRING
                entity.nameMeter = $"{entity.name}({Math.Round(entity.distance / 155.5)}m)";

                //  WTS
                entity.position2D = Calculate.WorldToScreen(viewMatrix, entity.position, screenSize);
                entity.Pos2D = Calculate.WorldToScreenBones(viewMatrixWeapons, entity.position, (int)screenSize.X, (int)screenSize.Y);
                entity.viewPosition2D = Calculate.WorldToScreen(viewMatrix, Vector3.Add(entity.position, entity.viewOffset), screenSize);

                //  READER
                entity.bones = reader.ReadBones(boneMatrix);
                entity.bones2d = reader.ReadBones2D(entity.bones, viewMatrixBone, screenSize);

                //  VECTOR2                   
                entity.pixelDistance = Vector2.Distance(entity.head2d, new Vector2(screenSize.X / 2, screenSize.Y / 2));

                //  VOID
                UpdateEntityBones(entity, boneMatrix, viewMatrixBone, screenSize);

                Console.WriteLine(swed.ReadPointer(client, Offsets.dwViewAngles));

                entities.Add(entity);
            }

            if (Renderer.AimbotBools.aimbot)
            {
                Aimlock.StartAimLockTask(entities, localPlayer, renderer, screenSize, swed, client);
            }
            else
            {
                Aimlock.StopAimLockTask();
            }

            if (Renderer.RageBools.rageAim)
            {
                Aimlock.StartRageAimLockTask(entities, localPlayer, renderer, screenSize);
            }
            else
            {
                Aimlock.StopRageAimLockTask();
            }

            if (Renderer.MiscBools.skinChanger)
            {
                skinChanger.StartSkinTask(swed, localPlayer);
            }
            else
            {
                skinChanger.StopSkinTask();
            }

            // update renderer
            renderer.updateColor();
            GlobalVars.Update(swed, client);

            renderer.UpdateLocalPlayer(localPlayer);
            renderer.UpdateEntities(entities);
        }

        void ApplyMovementCorrection(float forwardMove, float sideMove, float angleCorrection, out float newForwardMove, out float newSideMove)
        {
            // Convert the correction angle to radians
            float angleDelta = (float)(angleCorrection * Math.PI / 180.0);

            // Calculate the sine and cosine of the angle
            float cosDelta = (float)Math.Cos(angleDelta);
            float sinDelta = (float)Math.Sin(angleDelta);

            // Rotate the movement vector
            newForwardMove = forwardMove * cosDelta - sideMove * sinDelta;
            newSideMove = forwardMove * sinDelta + sideMove * cosDelta;

            // Clamp the movement values within the range -1.0f to 1.0f
            newForwardMove = Math.Clamp(newForwardMove, -250.0f, 250.0f);
            newSideMove = Math.Clamp(newSideMove, -250.0f, 250.0f);
        }

        static bool isKeyPressed(int key, ref bool handled)
        {
            if ((GetAsyncKeyState(key) < 0) && handled == false)
            {
                handled = true;
                return true;
            }
            else if (GetAsyncKeyState(key) == 0)
            {
                handled = false;
            }
            return false;
        }

        void UpdateEntityBones(Entity entity, IntPtr boneMatrix, ViewMatrix viewMatrixBone, Vector2 screenSize)
        {
            // List of bones and their corresponding indices in the bone matrix
            var boneInfo = new (Action<Vector3>, Action<Vector2>, int)[]
            {
            ((val) => entity.head = val, (val) => entity.head2d = val, 6),   // Head
            ((val) => entity.waist = val, (val) => entity.waist2d = val, 0), // Waist (change bone ID if different)
            ((val) => entity.neck = val, (val) => entity.neck2d = val, 5),   // Neck (change bone ID if different)
            ((val) => entity.shoulderLeft = val, (val) => entity.shoulderLeft2d = val, 8), // Left shoulder (change bone ID)
            ((val) => entity.foreLeft = val, (val) => entity.foreLeft2d = val, 9), // Left forearm (change bone ID)
            ((val) => entity.handLeft = val, (val) => entity.handLeft2d = val, 11), // Left hand (change bone ID)
            ((val) => entity.shoulderRight = val, (val) => entity.shoulderRight2d = val, 13), // Right shoulder (change bone ID)
            ((val) => entity.foreRight = val, (val) => entity.foreRight2d = val, 14), // Right forearm (change bone ID)
            ((val) => entity.handRight = val, (val) => entity.handRight2d = val, 16), // Right hand (change bone ID)
            ((val) => entity.kneeLeft = val, (val) => entity.kneeLeft2d = val, 23), // Left knee (change bone ID)
            ((val) => entity.feetLeft = val, (val) => entity.feetLeft2d = val, 24), // Left feet (change bone ID)
            ((val) => entity.kneeRight = val, (val) => entity.kneeRight2d = val, 26), // Right knee (change bone ID)
            ((val) => entity.feetRight = val, (val) => entity.feetRight2d = val, 27) // Right feet (change bone ID)
            };

            // Loop through all bones in the boneInfo array
            foreach (var (set3D, set2D, boneID) in boneInfo)
            {
                // Read the 3D vector from the bone matrix
                Vector3 bonePosition = swed.ReadVec(boneMatrix, boneID * 32);

                // Set the bone's 3D world position using the corresponding setter
                set3D(bonePosition);

                // Calculate the 2D screen position from the 3D world position
                Vector2 bone2dPosition = Calculate.WorldToScreenBones(viewMatrixBone, bonePosition, (int)screenSize.X, (int)screenSize.Y);

                // Set the bone's 2D screen position using the corresponding setter
                set2D(bone2dPosition);
            }
        }
    }

    // Hotkey import
    [DllImport("user32.dll")]
     static extern short GetAsyncKeyState(int vKey);     
}