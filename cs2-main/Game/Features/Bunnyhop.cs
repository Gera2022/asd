using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Swed64;
using cs2.Main;
using System.Runtime.InteropServices;

namespace cs2.Game.Objects
{
    public class Bunnyhop
    {
        private readonly object threadLock = new object();
        private Task? bunnyHopTask;
        private CancellationTokenSource? cancellationTokenSource;

        private const uint STANDING = 65565;
        private const uint CROUCHING = 65567;

        public void StartBunnyHopTask(uint fFlag, Swed swed, IntPtr client)
        {
            lock (threadLock)
            {
                // Cancel any existing task
                cancellationTokenSource?.Cancel();

                // Create a new cancellation token source
                cancellationTokenSource = new CancellationTokenSource();
                CancellationToken token = cancellationTokenSource.Token;

                // Start the new task
                bunnyHopTask = Task.Run(() => BunnyHopAsync(fFlag, swed, client, token), token);
            }
        }

        public void StopBunnyHopTask()
        {
            lock (threadLock)
            {
                cancellationTokenSource?.Cancel();
            }
        }

        private async Task BunnyHopAsync(uint fFlag, Swed swed, IntPtr client, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                BunnyHop(fFlag, swed, client);
                await Task.Delay(1, token);
            }
        }

        public void BunnyHop(uint fFlag, Swed swed, IntPtr client)
        {
            
        }

        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(int vKey);
    }
}
