using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace cs2.Game.Objects
{
    public class Entity
    {
        public nint pawnAddress { get; set; }
        public nint controllerAddress { get; set; }
        public nint listEntry { get; set; }
        public nint m_pCameraServices { get; set; }
        public nint m_pMovementServices { get; set; }
        public short currentWeaponIndex { get; set; }
        public string? name { get; set; }
        public string? rankName { get; set; }
        public string? nameMeter { get; set; }
        public string? currentWeaponName { get; set; }
        public Vector3 position { get; set; }
        public Vector3 viewOffset { get; set; }
        public Vector3 v_angle { get; set; }
        public Vector2 position2D { get; set; }
        public Vector2 Pos2D { get; set; }
        public Vector2 viewPosition2D { get; set; }
        public int team { get; set; }
        public int money {  get; set; }
        public int health { get; set; }
        public int armor { get; set; }
        public int rankID { get; set; }
        public int speed { get; set; }
        public bool spotted { get; set; }
        public bool spottedByMask { get; set; }
        public bool scoped { get; set; }
        public bool flashed { get; set; }
        public bool GunGameImmunity {  get; set; }
        public bool isCrouched { get; set; }
        public uint lifeState { get; set; }
        public float distance { get; set; }
        public float pixelDistance { get; set; }
        public float ThreeDDistance { get; set; }
        public Vector3 head { get; set; }   
        public Vector2 head2d { get; set; }
        public Vector3 waist { get; set; }
        public Vector2 waist2d { get; set; }
        public Vector3 neck { get; set; }
        public Vector2 neck2d { get; set; }
        public Vector3 shoulderLeft { get; set; }
        public Vector2 shoulderLeft2d { get; set; }
        public Vector3 foreLeft { get; set; }
        public Vector2 foreLeft2d { get; set; }
        public Vector3 handLeft { get; set; }
        public Vector2 handLeft2d { get; set; }
        public Vector3 shoulderRight { get; set; }
        public Vector2 shoulderRight2d { get; set; }
        public Vector3 foreRight { get; set; }
        public Vector2 foreRight2d { get; set; }
        public Vector3 handRight { get; set; }
        public Vector2 handRight2d { get; set; }
        public Vector3 kneeLeft { get; set; }
        public Vector2 kneeLeft2d { get; set; }
        public Vector3 feetLeft { get; set; }
        public Vector2 feetLeft2d { get; set; }
        public Vector3 kneeRight { get; set; }
        public Vector2 kneeRight2d { get; set; }
        public Vector3 feetRight { get; set; }
        public Vector2 feetRight2d { get; set; }
        public List<Vector3>? bones { get; set; }
        public List<Vector2>? bones2d { get; set; }
    }

    public enum Weapon
    {
        DEAGLE = 1,
        ELITE = 2,
        FIVESEVEN = 3,
        GLOCK = 4,
        AK47 = 7,
        AUG = 8,
        AWP = 9,
        FAMAS = 10,
        G3SG1= 11,
        GALIL = 13,
        M249 = 14,
        MAC10 = 17,
        P90 = 19,
        MP5_SD = 23,
        UMP45 = 24,
        XM1014 = 25,
        BIZON = 26,
        MAG7 = 27,
        NEGEV = 28,
        SAWEDOFF = 29,
        TEC9 = 30,
        ZEUS = 31,
        HKP2000 = 32,
        MP7 = 33,
        MP9 = 34,
        NOVA = 35,
        P250 = 36,
        SCAR20 = 38,
        SG556 = 39,
        SCOUT = 40,
        CTKNIFE = 42,
        FLASHBANG = 43,
        HEGRENADE = 44,
        SMOKEGRENADE = 45,
        MOLOTOV = 46,
        DECOY = 47,
        INCGRENADE = 48,
        C4 = 49,
        M4A4 = 16,
        USP = 61,
        M4A1S = 60,
        CZ75A = 63,
        REVOLVER = 64,
        TKNIFE = 59,
    }

    public enum boneIds
    {
        Waist = 0, // 0
        Neck = 5,// 1
        Head = 6,// 2
        ShoulderLeft = 8,// 3
        ForeLeft = 9,// 4
        HandLeft = 11,// 5
        ShoulderRight = 13,// 6
        ForeRight = 14,// 7
        HandRight = 16,// 8
        KneeLeft = 23,// 9
        FeetLeft = 24,// 10
        KneeRight = 26,// 11
        FeetRight = 27,// 12
    }
}
