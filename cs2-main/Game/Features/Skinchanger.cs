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
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Reflection.Metadata;

namespace cs2.Game.Objects
{
    public class Skinchanger
    {
        private readonly object threadLock = new object();
        private Task? skinTask;
        private CancellationTokenSource? cancellationTokenSource;

        public void StartSkinTask(Swed swed, Entity localPlayer)
        {
            lock (threadLock)
            {
                // Cancel any existing task
                cancellationTokenSource?.Cancel();

                // Create a new cancellation token source
                cancellationTokenSource = new CancellationTokenSource();
                CancellationToken token = cancellationTokenSource.Token;

                // Start the new task
                skinTask = Task.Run(() => SkinAsync(swed, localPlayer, token), token);
            }
        }

        public void StopSkinTask()
        {
            lock (threadLock)
            {
                cancellationTokenSource?.Cancel();
            }
        }

        private async Task SkinAsync(Swed swed, Entity localPlayer, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {

                IntPtr client = swed.GetModuleBase("client.dll");
                IntPtr engine = swed.GetModuleBase("engine2.dll");

                if (client == IntPtr.Zero || engine == IntPtr.Zero)
                {
                    Console.WriteLine("No client or engine");
                    return;
                }

                IntPtr m_pWeaponServices = swed.ReadPointer(localPlayer.pawnAddress + Offsets.m_pWeaponServices);

                if (m_pWeaponServices == IntPtr.Zero)
                {
                    Console.WriteLine("No weapon services");
                    return;
                }

                int weaponCount = swed.ReadInt(m_pWeaponServices + Offsets.m_WeaponCount);

                if (weaponCount <= 0)
                    return;

                ulong[] weapons = new ulong[8]; // Initialize an array with 8 elements
                Console.WriteLine(weaponCount);
                if (weapons[0] == 0)
                    return;

                for (int i = 0; i < weaponCount; i++)
                {             
                    weapons[i] = swed.ReadULong(m_pWeaponServices + Offsets.m_hMyWeapons + (i * 0x4));
                }

                bool update = false;
                foreach (ulong handle in weapons)
                {
                    if (handle == 0)
                        continue;

                    ulong clientBase = (ulong)swed.GetModuleBase("client.dll"); // Convert IntPtr to ulong
                    ulong weaponListEntry = swed.ReadULong((IntPtr)(clientBase + (ulong)Offsets.dwEntityList + (0x8 * ((handle & 0x7FFF) >> 9)) + 16));

                    if (weaponListEntry == 0)
                    {
                        Console.WriteLine("[WARNING] Invalid weapon list entry.");
                        continue;
                    }

                    ulong weapon = swed.ReadULong((IntPtr)(weaponListEntry + (ulong)(120 * (handle & 0x1FF))));
                    if (weapon == 0)
                    {
                        Console.WriteLine("[WARNING] Invalid weapon entity.");
                        continue;
                    }

                    Console.WriteLine($"[DEBUG] Weapon Entity: 0x{weapon:X}");

                    short itemDefIndex = swed.ReadShort((IntPtr)(weapon + (ulong)Offsets.m_iItemDefinitionIndex));
                    Console.WriteLine($"[DEBUG] Weapon Item Definition Index: {itemDefIndex}");

                    int paint = GetWeaponPaint(itemDefIndex);
                    if (paint == 0)
                    {
                        Console.WriteLine($"[DEBUG] Applying skin: {paint}");

                        int currentPaint = swed.ReadInt((IntPtr)(weapon + (ulong)Offsets.m_nFallbackPaintKit));
                        if (currentPaint != paint)
                        {
                            update = true;
                        }

                        swed.WriteInt((IntPtr)(weapon + (ulong)Offsets.m_iItemIDHigh), -1);
                        swed.WriteInt((IntPtr)(weapon + (ulong)Offsets.m_nFallbackPaintKit), paint);
                        swed.WriteFloat((IntPtr)(weapon + (ulong)Offsets.m_flFallbackWear), 0.1f);
                        swed.WriteInt((IntPtr)(weapon + (ulong)Offsets.m_nFallbackStatTrak), 6969);
                        swed.WriteInt((IntPtr)(weapon + (ulong)Offsets.m_iAccountID), swed.ReadInt((IntPtr)(weapon + (ulong)Offsets.m_OriginalOwnerXuidLow)));

                        Console.WriteLine("[DEBUG] Skin applied successfully!");
                    }

                    IntPtr m_pViewModelServices = swed.ReadPointer(localPlayer.pawnAddress + Offsets.m_pViewModelServices);
                    if (m_pViewModelServices != IntPtr.Zero)
                    {
                        IntPtr ViewHandle = swed.ReadPointer(m_pViewModelServices + Offsets.m_hViewModel);
                        if (ViewHandle != IntPtr.Zero)
                        {
                            IntPtr ViewListEntry = swed.ReadPointer(client + Offsets.dwEntityList + (0x8 * ((ViewHandle & 0x7FFF) >> 9)) + 16);
                            if (ViewListEntry != IntPtr.Zero)
                            {
                                
                                IntPtr ViewController = swed.ReadPointer(ViewListEntry + 120 * (ViewHandle & 0x1FF));
                                if (ViewController != IntPtr.Zero)
                                {
                                    IntPtr ViewNode = swed.ReadPointer(ViewController + Offsets.m_pGameSceneNode);
                                    int ViewMask = swed.ReadInt(ViewNode + 0x160);
                                    if (ViewMask != 2)
                                    {
                                        swed.WriteInt(ViewNode + 0x160, 2);
                                        Console.WriteLine("[DEBUG] Forced ViewModel update.");
                                    }
                                }
                            }
                        }
                    }

                    Console.WriteLine(update);

                    if (update)
                    {
                        Console.WriteLine(update);
                        swed.WriteInt(swed.ReadPointer(engine + Offsets.dwNetworkGameClient) + 0x23C, -1);
                        Console.WriteLine("[DEBUG] Forced update by setting delta tick to -1.");
                        update = false;
                    }

                }

                await Task.Delay(1, token); // Adjust the delay as needed
            }
        }

        static int GetWeaponPaint(short itemDefinition)
        {
            switch (itemDefinition)
            {
                case 7: return 433;
                case 9: return 344;
                case 4: return 437;
                case 61: return 504;
                default: return 0;
            }
        }
    }
}