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
    public class Aimlock
    {
        // Define constants for mouse events
        private const uint MOUSEEVENTF_MOVE = 0x0001;
        private const uint MOUSEEVENTF_ABSOLUTE = 0x8000; // Absolute Coordinates 

        private readonly object threadLock = new object();
        private Task? aimLockTask;
        private Task? RageAimLockTask;
        private CancellationTokenSource? cancellationTokenSource;
        private CancellationTokenSource? RagecancellationTokenSource;
        private static Vector2 oldPunch = new Vector2();

        public void StartAimLockTask(List<Entity> entities, Entity localPlayer, Renderer renderer, Vector2 screenSize, Swed swed, IntPtr client)
        {
            lock (threadLock)
            {
                // Cancel any existing task
                cancellationTokenSource?.Cancel();

                // Create a new cancellation token source
                cancellationTokenSource = new CancellationTokenSource();
                CancellationToken token = cancellationTokenSource.Token;

                // Start the new task
                aimLockTask = Task.Run(() => AimLockAsync(entities, localPlayer, renderer, screenSize, swed, client, token), token);
            }
        }

        public void StartRageAimLockTask(List<Entity> entities, Entity localPlayer, Renderer renderer, Vector2 screenSize)
        {
            lock (threadLock)
            {
                // Cancel any existing task
                RagecancellationTokenSource?.Cancel();

                // Create a new cancellation token source
                RagecancellationTokenSource = new CancellationTokenSource();
                CancellationToken token = RagecancellationTokenSource.Token;

                // Start the new task
                RageAimLockTask = Task.Run(() => RageAimLockAsync(entities, localPlayer, renderer, screenSize, token), token);
            }
        }

        public void StopAimLockTask()
        {
            lock (threadLock)
            {
                cancellationTokenSource?.Cancel();
            }
        }

        public void StopRageAimLockTask()
        {
            lock (threadLock)
            {
                RagecancellationTokenSource?.Cancel();
            }
        }

        private async Task AimLockAsync(List<Entity> entities, Entity localPlayer, Renderer renderer, Vector2 screenSize,Swed swed ,IntPtr client,CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                AimLock(entities, localPlayer, renderer, screenSize, swed, client);
                await Task.Delay(10, token); // Adjust the delay as needed
            }
        }

        private async Task RageAimLockAsync(List<Entity> entities, Entity localPlayer, Renderer renderer, Vector2 screenSize, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                RageAim(entities, localPlayer, renderer, screenSize);
                await Task.Delay(10, token); // Adjust the delay as needed
            }
        }

        public static void AimLock(List<Entity> entities, Entity localPlayer, Renderer renderer, Vector2 screenSize, Swed swed, IntPtr client)
        {
            // Crosshair position (center of the screen)
            Vector2 crosshairPosition = new Vector2(screenSize.X / 2, screenSize.Y / 2);

            // Filter valid entities and sort by distance
            Entity targetEntity = entities
                .Where(e => e.team != localPlayer.team && e.lifeState == 256) // Alive enemies
                .OrderBy(e => Get2DDistance(e.head2d, crosshairPosition)) // Closest to crosshair
                .FirstOrDefault();

            if (targetEntity == null || GetAsyncKeyState(renderer.aimbotInput) >= 0 || renderer.captureInput)
                return;

            // Get bone to aim at
            Vector2 boneToAimAt = GetBoneToAimAt(targetEntity, crosshairPosition, renderer);

            // Ensure the bone is valid and within the FOV
            if (boneToAimAt != Vector2.Zero && Get2DDistance(boneToAimAt, crosshairPosition) < renderer.AimbotFOV)
            {
                int deltaX = (int)(boneToAimAt.X - crosshairPosition.X);
                int deltaY = (int)(boneToAimAt.Y - crosshairPosition.Y);

                // Apply recoil compensation if enabled
                if (Renderer.MiscBools.RecoilControlSystem)
                {
                    (deltaX, deltaY) = ApplyRecoilCompensation(swed, client, deltaX, deltaY, localPlayer, renderer);
                }

                // Perform aiming with smoothing or direct movement
                if (renderer.aimSmoothing > 0)
                {
                    SmoothMoveMouse(deltaX, deltaY, (int)renderer.aimSmoothing);
                }
                else
                {
                    mouse_event(MOUSEEVENTF_MOVE, (uint)deltaX, (uint)deltaY, 0, 0);
                }
            }
        }

        public static void RageAim(List<Entity> entities, Entity localPlayer, Renderer renderer, Vector2 screenSize)
        {
            // Crosshair position (center of the screen)
            Vector2 crosshairPosition = new Vector2(screenSize.X / 2, screenSize.Y / 2);

            // Filter valid entities
            entities = entities
                .Where(e => e.team != localPlayer.team && e.lifeState == 256) // Alive enemies
                .OrderBy(e => GetTargetScore(e, localPlayer, crosshairPosition)) // Sort by combined score
                .ToList();

            // If no valid entities or input is not held, return early
            if (entities.Count == 0 || GetAsyncKeyState(renderer.aimbotInput) >= 0 || !Renderer.RageBools.rageAim)
                return;

            // Select the best target based on score
            Entity targetEntity = entities[0];

            // Calculate 2D screen space target positions
            int targetX = (int)(targetEntity.head2d.X - screenSize.X / 2);
            int targetY = (int)(targetEntity.head2d.Y - screenSize.Y / 2);

            // Perform aiming with or without smoothing
            if (renderer.aimSmoothing > 0)
            {
                SmoothMoveMouse(targetX, targetY, (int)renderer.aimSmoothing);
            }
            else
            {
                mouse_event(MOUSEEVENTF_MOVE, (uint)targetX, (uint)targetY, 0, 0);
            }
        }

        private static void SmoothMoveMouse(int deltaX, int deltaY, int steps)
        {
            int stepX = deltaX / steps;
            int stepY = deltaY / steps;

            for (int i = 0; i < steps; i++)
            {
                //Console.WriteLine($"Step {i + 1}/{steps}: Moving by ({stepX}, {stepY})");
                mouse_event(MOUSEEVENTF_MOVE, (uint)stepX, (uint)stepY, 0, 0);
                Thread.Sleep(1); // Adjust this value to control the speed of the movement
            }

            // Correct any residual movement due to integer division
            int residualX = deltaX % steps;
            int residualY = deltaY % steps;
            //Console.WriteLine($"Residual movement: ({residualX}, {residualY})");
            if (residualX != 0 || residualY != 0)
            {
                mouse_event(MOUSEEVENTF_MOVE, (uint)residualX, (uint)residualY, 0, 0);
            }
        }

        // Utility function to calculate 2D distance
        private static float Get2DDistance(Vector2 point1, Vector2 point2)
        {
            return Vector2.Distance(point1, point2);
        }

        private static Vector2 GetBoneToAimAt(Entity targetEntity, Vector2 crosshairPosition, Renderer renderer)
        {
            // Dictionary to map boneIds to the actual 2D positions
            Dictionary<boneIds, Vector2> bonePositions = new Dictionary<boneIds, Vector2>
    {
        { boneIds.Head, targetEntity.head2d },
        { boneIds.Waist, targetEntity.waist2d },
        { boneIds.Neck, targetEntity.neck2d },
        { boneIds.ShoulderLeft, targetEntity.shoulderLeft2d },
        { boneIds.ForeLeft, targetEntity.foreLeft2d },
        { boneIds.HandLeft, targetEntity.handLeft2d },
        { boneIds.ShoulderRight, targetEntity.shoulderRight2d },
        { boneIds.ForeRight, targetEntity.foreRight2d },
        { boneIds.HandRight, targetEntity.handRight2d },
        { boneIds.KneeLeft, targetEntity.kneeLeft2d },
        { boneIds.FeetLeft, targetEntity.feetLeft2d },
        { boneIds.KneeRight, targetEntity.kneeRight2d },
        { boneIds.FeetRight, targetEntity.feetRight2d }
    };

            // Check if aimOnClosestBone is enabled
            if (Renderer.AimbotBools.aimOnClosestBone)
            {
                // Aim on the closest valid bone, regardless of selection
                return bonePositions
                    .Where(bp => bp.Value.X > 0 && bp.Value.Y > 0)  // Only valid bone positions
                    .OrderBy(bp => Get2DDistance(bp.Value, crosshairPosition))
                    .FirstOrDefault().Value;
            }
            else
            {
                // Aim on the closest bone from the selected bones list, defaulting to head if no valid selected bone
                var validBones = renderer.selectedBones
                    .Where(bone => bonePositions.ContainsKey(bone) && bonePositions[bone].X > 0 && bonePositions[bone].Y > 0)
                    .ToList();

                // If there are valid selected bones, aim at the closest one
                if (validBones.Count > 0)
                {
                    return validBones
                        .Select(bone => bonePositions[bone])  // Get bone positions
                        .OrderBy(position => Get2DDistance(position, crosshairPosition))  // Find closest
                        .FirstOrDefault();
                }
                else
                {
                    // If no valid selected bones, default to head
                    return targetEntity.head2d;
                }
            }
        }
        private static float GetTargetScore(Entity entity, Entity localPlayer, Vector2 crosshairPosition)
        {
            // Calculate 2D screen distance
            float screenDistance = Get2DDistance(entity.head2d, crosshairPosition);

            // Calculate 3D world distance
            float worldDistance = Vector3.Distance(localPlayer.position, entity.position);

            // Weighted combination of both distances
            return screenDistance + worldDistance; // Adjust weights if needed
        }

        private static (int adjustedX, int adjustedY) ApplyRecoilCompensation(Swed swed, IntPtr client, int deltaX, int deltaY, Entity localPlayer, Renderer renderer)
        {
            // Read sensitivity once
            IntPtr sensitivityPtr = swed.ReadPointer(client, Offsets.dwSensitivity);
            float sensitivity = swed.ReadFloat(sensitivityPtr, Offsets.dwSensitivity_sensitivity);

            // Get the base address of the local player
            IntPtr localPlayerAddress = localPlayer.pawnAddress;

            // Read the number of shots fired
            uint shotsFired = swed.ReadUInt(localPlayerAddress, Offsets.m_iShotsFired);

            // Read punch cache details
            ulong punchCacheCount = swed.ReadULong(localPlayerAddress, Offsets.m_aimPunchCache);
            ulong punchCacheData = swed.ReadULong(localPlayerAddress, Offsets.m_aimPunchCache + 8);

            if (punchCacheCount > 0 && punchCacheCount <= 0xFFFF && shotsFired > renderer.rcsBullet)
            {
                // Read the punch angle (recoil)
                Vector2 punchAngle = new Vector2
                {
                    X = swed.ReadFloat((nint)(punchCacheData + (punchCacheCount - 1) * 12)),
                    Y = swed.ReadFloat((nint)(punchCacheData + (punchCacheCount - 1) * 12 + 4))
                };

                if (punchAngle.X != 0 || punchAngle.Y != 0)
                {
                    // Recoil adjustment
                    float recoilX = (punchAngle.X - oldPunch.X) * -1.0f;
                    float recoilY = (punchAngle.Y - oldPunch.Y) * -1.0f;

                    int recoilDeltaX = (int)(recoilY * 2.0f / sensitivity / -renderer.yaw);
                    int recoilDeltaY = (int)(recoilX * 2.0f / sensitivity / renderer.pitch);

                    // Update old punch for the next iteration
                    oldPunch = punchAngle;

                    // Apply recoil adjustment to aiming deltas
                    deltaX += recoilDeltaX;
                    deltaY += recoilDeltaY;
                }
            }

            return (deltaX, deltaY);
        }

        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, int dwExtraInfo);
    }
}
