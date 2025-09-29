using System;
using System.Threading;
using System.Threading.Tasks;
using cs2.Main;
using Swed64;

namespace cs2.Game.Features
{
    public class Viewmodel
    {
        private object threadLock = new object();
        private Task? fovChangeTask;
        private CancellationTokenSource? cancellationTokenSource;

        public void StartFovChangeTask(Renderer renderer, IntPtr localPlayerPawn, Swed swed)
        {
            lock (threadLock)
            {
                // Cancel any existing task
                cancellationTokenSource?.Cancel();

                // Create a new cancellation token source
                cancellationTokenSource = new CancellationTokenSource();
                CancellationToken token = cancellationTokenSource.Token;

                // Start the new task
                fovChangeTask = Task.Run(() => FovChangeAsync(renderer,localPlayerPawn,swed, token), token);
            }
        }

        public void StopFovChangeTask()
        {
            lock (threadLock)
            {
                cancellationTokenSource?.Cancel();
            }
        }

        private async Task FovChangeAsync(Renderer renderer, IntPtr localPlayerPawn, Swed swed, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                IntPtr cameraServices = swed.ReadPointer(localPlayerPawn, Offsets.m_pCameraServices);
                uint desiredFov = (uint)renderer.FOV;
                uint currentFOV = swed.ReadUInt(cameraServices + Offsets.m_iFOV);
                bool isScoped = swed.ReadBool(localPlayerPawn, Offsets.m_bIsScoped);

                if (!isScoped && currentFOV != desiredFov)
                {
                    swed.WriteUInt(cameraServices + Offsets.m_iFOV, desiredFov);
                }
                // Adjust the delay as needed
                await Task.Delay(1, token);
            }
        }

    }
}