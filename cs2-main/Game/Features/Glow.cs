using cs2.Main;
using ImGuiNET;
using Swed64;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace cs2.Game.Features
{
    public class Glow
    {
        private object threadLock = new object();
        private Task? glowTask;
        private CancellationTokenSource? cancellationTokenSource;

        public void StartGlowTask(IntPtr currentPawn, Swed swed, Vector4 color)
        {
            lock (threadLock)
            {
                // Cancel any existing task
                cancellationTokenSource?.Cancel();

                // Create a new cancellation token source
                cancellationTokenSource = new CancellationTokenSource();
                CancellationToken token = cancellationTokenSource.Token;

                // Start the new task
                glowTask = Task.Run(() => GlowAsync(currentPawn, swed, color, token), token);
            }
        }

        public void StopGlowTask()
        {
            lock (threadLock)
            {
                cancellationTokenSource?.Cancel();
            }
        }

        private async Task GlowAsync(IntPtr currentPawn, Swed swed, Vector4 color, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {


                ColorGlow(color, swed, currentPawn);
                    
                // Adjust the delay as needed
                await Task.Delay(1000, token);
            }
        }

        public static void ColorGlow(Vector4 col, Swed swed, IntPtr currentPawn)
        {
            string r, g, b, a;
            List<string> RGB_SUB = new List<string>();
            string Col_UINT32 = ImGui.ColorConvertFloat4ToU32(col).ToString("X8");
            UInt32 COL_AFTER = 0;

            IntPtr GlowColorOverride = currentPawn + Offsets.m_Glow + Offsets.m_glowColorOverride;
            IntPtr GlowFunction = currentPawn + Offsets.m_Glow + Offsets.m_bGlowing;
            IntPtr GlowType = currentPawn + Offsets.m_Glow + Offsets.m_iGlowType;

            for (int i = 0; i < Col_UINT32.Length; i+= 2)
            {
                RGB_SUB.Add(Col_UINT32.Substring(i, 2));
            }
            if (RGB_SUB.Count == 4)
            {
                a = RGB_SUB[0];
                r = RGB_SUB[1];
                g = RGB_SUB[2];
                b = RGB_SUB[3];
                COL_AFTER = Convert.ToUInt32($"{a}{r}{g}{b}", 16);
            }
            swed.WriteBool(GlowFunction, true);
            swed.WriteUInt(GlowColorOverride, COL_AFTER); // -2147483393 red
            swed.WriteInt(GlowType, 3);
        }
    }
}
