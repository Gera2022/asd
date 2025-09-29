using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

using System;
using System.Linq;
using System.Text;

namespace cs2
{
    public static class Offsets
    {
        // Offsets from offsets.json
        public static int dwEntityList;
        public static int dwViewMatrix;
        public static int dwViewAngles;
        public static int dwForceAttack;
        public static int dwGameRules;
        public static int dwGlobalVars;
        public static int dwPlantedC4;
        public static int dwLocalPlayerPawn;
        public static int dwForceJump;
        public static int dwSensitivity;
        public static int dwSensitivity_sensitivity;
        public static int dwNetworkGameClient;

        // Offsets from client_dll.json
        public static int m_vOldOrigin;
        public static int m_iTeamNum;
        public static int m_lifeState;
        public static int m_hPlayerPawn;
        public static int m_vecViewOffset;
        public static int m_iHealth;
        public static int m_entitySpottedState;
        public static int m_bSpotted;
        public static int m_modelState;
        public static int m_pGameSceneNode;
        public static int m_iszPlayerName;
        public static int m_ArmorValue;
        public static int m_pCameraServices;
        public static int m_iFOV;
        public static int m_bIsScoped;
        public static int m_flFlashBangTime;
        public static int m_pClippingWeapon;
        public static int m_iItemDefinitionIndex;
        public static int m_AttributeManager;
        public static int m_Item;
        public static int m_fFlags;
        public static int m_iEntIndex;
        public static int m_iIDEntIndex;
        public static int m_bBombPlanted;
        public static int m_iCompetitiveRankType;
        public static int m_nBombSite;
        public static int m_flDefuseCountDown;
        public static int m_flC4Blow;
        public static int m_bBeingDefused;
        public static int m_hBombDefuser;
        public static int m_bHasDefuser;
        public static int m_iShotsFired;
        public static int m_aimPunchAngle;
        public static int m_aimPunchCache;
        public static int m_pObserverServices;
        public static int m_hObserverTarget;
        public static int m_vecAbsVelocity;
        public static int m_Glow;
        public static int m_glowColorOverride;
        public static int m_bGlowing;
        public static int m_pInGameMoneyServices;
        public static int m_iAccount;
        public static int m_pBulletServices;
        public static int m_bPawnHasDefuser;
        public static int m_vecAbsOrigin;
        public static int m_MeshGroupMask;
        public static int m_pWeaponServices;
        public static int m_hActiveWeapon;
        public static int m_pViewModelServices;
        public static int m_nFallbackPaintKit;
        public static int m_nFallbackSeed;
        public static int m_nFallbackStatTrak;
        public static int m_szCustomName;
        public static int m_iEntityQuality;
        public static int m_iItemIDHigh;
        public static int m_hViewModel;
        public static int m_pMovementServices;
        public static int m_flForwardMove;
        public static int m_flLeftMove;
        public static int m_nCrouchState;
        public static int m_iGlowType;
        public static int m_bSpottedByMask;
        public static int m_bGunGameImmunity;
        public static int m_hMyWeapons;
        public static int v_angle;

        public static int m_flFallbackWear;
        public static int m_iAccountID;
        public static int m_OriginalOwnerXuidLow;
        public static int m_WeaponCount;
        public static async Task UpdateOffsetsAsync()
        {
            // URLs to the JSON files
            string offsetsUrl = "https://raw.githubusercontent.com/a2x/cs2-dumper/main/output/offsets.json";
            string buttonsUrl = "https://raw.githubusercontent.com/a2x/cs2-dumper/main/output/buttons.json";
            string clientDllUrl = "https://raw.githubusercontent.com/a2x/cs2-dumper/main/output/client_dll.json";

            // Fetch and parse the JSON files
            string offsetsJson = await OffsetUpdater.FetchOffsetsAsync(offsetsUrl);
            string buttonsJson = await OffsetUpdater.FetchOffsetsAsync(buttonsUrl);
            string clientDllJson = await OffsetUpdater.FetchOffsetsAsync(clientDllUrl);

            if (offsetsJson != null)
            {
                Dictionary<string, int> offsetsData = OffsetParser.ParseJsonOffsets(offsetsJson);
                if (offsetsData != null)
                {
                    // Update dw* offsets from offsets.json
                    dwEntityList = offsetsData.GetValueOrDefault("dwEntityList");
                    dwViewMatrix = offsetsData.GetValueOrDefault("dwViewMatrix");
                    dwViewAngles = offsetsData.GetValueOrDefault("dwViewAngles");
                    dwGameRules = offsetsData.GetValueOrDefault("dwGameRules");
                    dwGlobalVars = offsetsData.GetValueOrDefault("dwGlobalVars");
                    dwPlantedC4 = offsetsData.GetValueOrDefault("dwPlantedC4");
                    dwLocalPlayerPawn = offsetsData.GetValueOrDefault("dwLocalPlayerPawn");
                    dwSensitivity = offsetsData.GetValueOrDefault("dwSensitivity");
                    dwSensitivity_sensitivity = offsetsData.GetValueOrDefault("dwSensitivity_sensitivity");
                    dwNetworkGameClient = offsetsData.GetValueOrDefault("dwNetworkGameClient ");
                }
            }

            if (buttonsJson != null)
            {
                Dictionary<string, int> buttonsData = OffsetParser.ParseJsonOffsets(buttonsJson);
                if (buttonsData != null)
                {
                    // Update dwForceAttack and dwForceJump from buttons.json
                    dwForceAttack = buttonsData.GetValueOrDefault("attack");
                    dwForceJump = buttonsData.GetValueOrDefault("jump");
                }
            }

            if (clientDllJson != null)
            {
                Dictionary<string, int> clientDllData = OffsetParser.ParseJsonOffsets(clientDllJson);
                if (clientDllData != null)
                {
                    // Update offsets from client_dll.json
                    m_vOldOrigin = clientDllData.GetValueOrDefault("m_vOldOrigin");
                    m_iTeamNum = clientDllData.GetValueOrDefault("m_iTeamNum");
                    m_lifeState = clientDllData.GetValueOrDefault("m_lifeState");
                    m_hPlayerPawn = clientDllData.GetValueOrDefault("m_hPlayerPawn");
                    m_vecViewOffset = clientDllData.GetValueOrDefault("m_vecViewOffset");
                    m_iHealth = clientDllData.GetValueOrDefault("m_iHealth");
                    m_entitySpottedState = clientDllData.GetValueOrDefault("m_entitySpottedState");
                    m_bSpotted = clientDllData.GetValueOrDefault("m_bSpotted");
                    m_modelState = clientDllData.GetValueOrDefault("m_modelState");
                    m_pGameSceneNode = clientDllData.GetValueOrDefault("m_pGameSceneNode");
                    m_iszPlayerName = clientDllData.GetValueOrDefault("m_iszPlayerName");
                    m_ArmorValue = clientDllData.GetValueOrDefault("m_ArmorValue");
                    m_pCameraServices = clientDllData.GetValueOrDefault("m_pCameraServices");
                    m_iFOV = clientDllData.GetValueOrDefault("m_iFOV");
                    m_bIsScoped = clientDllData.GetValueOrDefault("m_bIsScoped");
                    m_flFlashBangTime = clientDllData.GetValueOrDefault("m_flFlashBangTime");
                    m_pClippingWeapon = clientDllData.GetValueOrDefault("m_pClippingWeapon");
                    m_iItemDefinitionIndex = clientDllData.GetValueOrDefault("m_iItemDefinitionIndex");
                    m_AttributeManager = clientDllData.GetValueOrDefault("m_AttributeManager");
                    m_Item = clientDllData.GetValueOrDefault("m_Item");
                    m_fFlags = clientDllData.GetValueOrDefault("m_fFlags");
                    m_iEntIndex = clientDllData.GetValueOrDefault("m_iEntIndex");
                    m_iIDEntIndex = clientDllData.GetValueOrDefault("m_iIDEntIndex");
                    m_bBombPlanted = clientDllData.GetValueOrDefault("m_bBombPlanted");
                    m_iCompetitiveRankType = clientDllData.GetValueOrDefault("m_iCompetitiveRankType");
                    m_nBombSite = clientDllData.GetValueOrDefault("m_nBombSite");
                    m_flDefuseCountDown = clientDllData.GetValueOrDefault("m_flDefuseCountDown");
                    m_flC4Blow = clientDllData.GetValueOrDefault("m_flC4Blow");
                    m_bBeingDefused = clientDllData.GetValueOrDefault("m_bBeingDefused");
                    m_hBombDefuser = clientDllData.GetValueOrDefault("m_hBombDefuser");
                    m_bHasDefuser = clientDllData.GetValueOrDefault("m_bHasDefuser");
                    m_iShotsFired = clientDllData.GetValueOrDefault("m_iShotsFired");
                    m_aimPunchAngle = clientDllData.GetValueOrDefault("m_aimPunchAngle");
                    m_aimPunchCache = clientDllData.GetValueOrDefault("m_aimPunchCache");
                    m_pObserverServices = clientDllData.GetValueOrDefault("m_pObserverServices");
                    m_hObserverTarget = clientDllData.GetValueOrDefault("m_hObserverTarget");
                    m_vecAbsVelocity = clientDllData.GetValueOrDefault("m_vecAbsVelocity");
                    m_Glow = clientDllData.GetValueOrDefault("m_Glow");
                    m_glowColorOverride = clientDllData.GetValueOrDefault("m_glowColorOverride");
                    m_bGlowing = clientDllData.GetValueOrDefault("m_bGlowing");
                    m_pInGameMoneyServices = clientDllData.GetValueOrDefault("m_pInGameMoneyServices");
                    m_iAccount = clientDllData.GetValueOrDefault("m_iAccount");
                    m_pBulletServices = clientDllData.GetValueOrDefault("m_pBulletServices");
                    m_bPawnHasDefuser = clientDllData.GetValueOrDefault("m_bPawnHasDefuser");
                    m_vecAbsOrigin = clientDllData.GetValueOrDefault("m_vecAbsOrigin");
                    m_MeshGroupMask = clientDllData.GetValueOrDefault("m_MeshGroupMask");
                    m_pWeaponServices = clientDllData.GetValueOrDefault("m_pWeaponServices");
                    m_hActiveWeapon = clientDllData.GetValueOrDefault("m_hActiveWeapon");
                    m_pViewModelServices = clientDllData.GetValueOrDefault("m_pViewModelServices");
                    m_nFallbackPaintKit = clientDllData.GetValueOrDefault("m_nFallbackPaintKit");
                    m_nFallbackSeed = clientDllData.GetValueOrDefault("m_nFallbackSeed ");
                    m_nFallbackStatTrak = clientDllData.GetValueOrDefault("m_nFallbackStatTrak");
                    m_szCustomName = clientDllData.GetValueOrDefault("m_szCustomName");
                    m_iEntityQuality = clientDllData.GetValueOrDefault("m_iEntityQuality");
                    m_iItemIDHigh = clientDllData.GetValueOrDefault("m_iItemIDHigh");
                    m_hViewModel = clientDllData.GetValueOrDefault("m_hViewModel");
                    m_pMovementServices = clientDllData.GetValueOrDefault("m_pMovementServices");
                    m_flForwardMove = clientDllData.GetValueOrDefault("m_flForwardMove");
                    m_flLeftMove = clientDllData.GetValueOrDefault("m_flLeftMove");
                    m_nCrouchState = clientDllData.GetValueOrDefault("m_nCrouchState");
                    m_iGlowType = clientDllData.GetValueOrDefault("m_iGlowType");
                    m_bSpottedByMask = clientDllData.GetValueOrDefault("m_bSpottedByMask");
                    m_bGunGameImmunity = clientDllData.GetValueOrDefault("m_bGunGameImmunity");
                    v_angle = clientDllData.GetValueOrDefault("v_angle");
                    m_hMyWeapons = clientDllData.GetValueOrDefault("m_hMyWeapons");
                    m_flFallbackWear = clientDllData.GetValueOrDefault("m_flFallbackWear");
                    m_iAccountID = clientDllData.GetValueOrDefault("m_iAccountID");
                    m_OriginalOwnerXuidLow = clientDllData.GetValueOrDefault("m_OriginalOwnerXuidLow");
                    m_WeaponCount = clientDllData.GetValueOrDefault("m_WeaponCount");
                }
            }
        }
    }
}