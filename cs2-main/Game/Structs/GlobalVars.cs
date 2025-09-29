using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Swed64;

namespace cs2.Game.Structs
{
    internal static class GlobalVars
    {
        public static void Update(Swed swed, nint client)
        {
            nint globalVarsPtr = swed.ReadPointer(client + Offsets.dwGlobalVars);
            CurrentTime = swed.ReadFloat(globalVarsPtr + 0x2C);
            CurrentTime2 = swed.ReadFloat(globalVarsPtr + 0x30);
        }

        public static float CurrentTime { get; private set; }
        public static float CurrentTime2 { get; private set; }
    }
}
