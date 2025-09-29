using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using cs2.Main;
using Swed64;

namespace cs2.Game.Objects
{
    public class Triggerbot
    {
        private readonly object threadLock = new object();
        private Task? triggerTask;
        private CancellationTokenSource? cancellationTokenSource;

        // Importing the mouse_event function from the user32.dll
        [DllImport("user32.dll", SetLastError = true)]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, uint dwExtraInfo);

        // Constants for mouse events
        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;

        // Method to start the Trigger task
        public void StartTriggerTask(Swed swed, Entity localPlayer, Renderer renderer)
        {
            lock (threadLock)
            {
                // Cancel any existing task
                cancellationTokenSource?.Cancel();

                // Create a new cancellation token source
                cancellationTokenSource = new CancellationTokenSource();
                CancellationToken token = cancellationTokenSource.Token;

                // Start the new task
                triggerTask = Task.Run(() => TriggerAsync(swed, localPlayer, renderer, token), token);
            }
        }

        // Method to stop the Trigger task
        public void StopTriggerTask()
        {
            lock (threadLock)
            {
                cancellationTokenSource?.Cancel();
            }
        }

        // Asynchronous method for triggerbot logic
        private async Task TriggerAsync(Swed swed, Entity localPlayer, Renderer renderer, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                var entityId = swed.ReadInt(swed.ReadPointer(swed.GetModuleBase("client.dll") + Offsets.dwLocalPlayerPawn) + Offsets.m_iIDEntIndex);

                if (entityId < 0) return;

                var entityEntry = swed.ReadPointer(swed.ReadPointer(swed.GetModuleBase("client.dll") + Offsets.dwEntityList) + 0x8 * (entityId >> 9) + 0x10);
                var entity = swed.ReadPointer(entityEntry + 120 * (entityId & 0x1FF));
                var entityTeam = swed.ReadInt(entity + Offsets.m_iTeamNum);

                if (entityTeam != localPlayer.team)
                {
                    swed.WriteInt(swed.GetModuleBase("client.dll") + Offsets.dwForceAttack, 65537);
                    Thread.Sleep(renderer.firecooldown);
                    swed.WriteInt(swed.GetModuleBase("client.dll") + Offsets.dwForceAttack, 256);
                }

                // Adjust the delay as needed
                await Task.Delay(renderer.delayTime, token);
            }
        }
    }
}