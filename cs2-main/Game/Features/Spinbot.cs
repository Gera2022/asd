using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using cs2.Main;
using Swed64;
using cs2.Game.Features;
using OpenTK.Compute.OpenCL;

namespace cs2.Game.Objects
{
    public class Spinbot
    {
        private readonly object threadLock = new object();
        private Task? spinbotTask;
        private CancellationTokenSource? cancellationTokenSource;

        public void StartSpinTask(Vector3 originalAngle, Swed swed)
        {
            lock (threadLock)
            {
                // Cancel any existing task
                cancellationTokenSource?.Cancel();

                // Create a new cancellation token source
                cancellationTokenSource = new CancellationTokenSource();
                CancellationToken token = cancellationTokenSource.Token;

                // Start the new task
                spinbotTask = Task.Run(() => SpinAsync(originalAngle, swed, token), token);
            }
        }

        public void StopSpinTask()
        {
            lock (threadLock)
            {
                cancellationTokenSource?.Cancel();
            }
        }

        private async Task SpinAsync(Vector3 originalAngle, Swed swed, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                SpinBot(originalAngle, swed);
                await Task.Delay(1, token); // Adjust the delay as needed
            }
        }

        public static void SpinBot(Vector3 originalAngle, Swed swed)
        {
            Random random = new Random();
            Vector3 randomVec = new Vector3(120, 0, 0);
            swed.WriteVec(swed.GetModuleBase("client.dll"), Offsets.dwViewAngles, originalAngle);
            swed.WriteVec(swed.GetModuleBase("client.dll"), Offsets.dwViewAngles, randomVec);
            swed.WriteVec(swed.GetModuleBase("client.dll"), Offsets.dwViewAngles, originalAngle);
        }
    }
}
