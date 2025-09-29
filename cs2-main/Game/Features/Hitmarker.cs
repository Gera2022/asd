using cs2.Game.Objects;
using cs2.Main;
using Swed64;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Media;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace cs2.Game.Features
{
    public class Hitmarker
    {
        private object threadLock = new object();
        private Task? HitmarkerTask;
        private CancellationTokenSource? cancellationTokenSource;
        int previousTotalHits = 0;

        public void StartHitTask(Swed swed, Entity localPlayer, Renderer renderer)
        {
            lock (threadLock)
            {
                // Cancel any existing task
                cancellationTokenSource?.Cancel();

                // Create a new cancellation token source
                cancellationTokenSource = new CancellationTokenSource();
                CancellationToken token = cancellationTokenSource.Token;

                // Start the new task
                HitmarkerTask = Task.Run(() => HitmarkerAsync(swed, localPlayer, renderer, token), token);
            }
        }

        public void StopHitTask()
        {
            lock (threadLock)
            {
                cancellationTokenSource?.Cancel();
            }
        }

        private async Task HitmarkerAsync(Swed swed, Entity localPlayer, Renderer renderer, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                // Get the selected hit sound file

                string selectedSoundFile = renderer.hitSoundOptions[renderer.selectedHitSoundIndex];
                string soundFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Hitsounds", selectedSoundFile);
                SoundPlayer hitsound = new SoundPlayer(soundFilePath);

                // Read bullet services and total hits
                IntPtr pBulletServices = swed.ReadPointer(localPlayer.pawnAddress + Offsets.m_pBulletServices);
                int totalHits = swed.ReadInt(pBulletServices + 0x40);

                if (totalHits == 0)
                    previousTotalHits = 0;

                // Check if total hits have changed since the last check
                if (totalHits != previousTotalHits)
                {
                    if (totalHits > previousTotalHits)
                    {
                        // Play sound if HitSound is enabled
                        if (Renderer.MiscBools.HitSound)
                        {
                            hitsound.Play();
                        }

                        // Activate hit marker if HitMarker is enabled
                        if (Renderer.MiscBools.HitMarker)
                        {
                            renderer.markerActive = true;
                        }

                        // Update previousTotalHits to the current totalHits
                        previousTotalHits = totalHits;

                        // Delay and deactivate the marker after a short time
                        Thread.Sleep(renderer.HitmarkerTime);
                        renderer.markerActive = false;
                    }
                }
                // Adjust the delay as needed
                await Task.Delay(50, token);
            }
        }
    }
}
