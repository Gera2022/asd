using cs2.Main;
using cs2;
using Swed64;
using System.Diagnostics;
using System.Numerics;
using cs2.Game.Structs;
using OpenTK.Compute.OpenCL;

public class BombTimer
{
    private object threadLock = new object();
    private Task? bombTimerTask;
    private CancellationTokenSource? cancellationTokenSource;

    public void BombTimerFunc(Renderer renderer, nint gameRules, Swed swed)
    {
        if (Renderer.MiscBools.bombTimer)
        {
            if (gameRules != nint.Zero)
            {
                    renderer.bombPlanted = swed.ReadBool(gameRules, Offsets.m_bBombPlanted);
                    if (bombTimerTask == null || bombTimerTask.IsCompleted)
                    {
                        cancellationTokenSource = new CancellationTokenSource();
                        var cancellationToken = cancellationTokenSource.Token;

                    if (renderer.bombPlanted)
                    {
                        bombTimerTask = Task.Run(() =>
                        {
                            lock (threadLock)
                            {
                                float totalTime = 40.00f;
                                Stopwatch bombStopwatch = new Stopwatch();
                                bombStopwatch.Start();

                                Stopwatch? defuseStopwatch = null;

                                while (renderer.bombPlanted)
                                {
                                    if (cancellationToken.IsCancellationRequested)
                                    {
                                        renderer.bombPlanted = false;
                                        renderer.timeLeft = 0;
                                        renderer.defuseTime = 0;
                                        break;
                                    }

                                    float timeLeft = totalTime - (float)bombStopwatch.Elapsed.TotalSeconds;

                                    if (!swed.ReadBool(gameRules, Offsets.m_bBombPlanted) || timeLeft <= 0)
                                    {
                                        renderer.bombPlanted = false;
                                        renderer.timeLeft = 0;
                                        renderer.defuseTime = 0;
                                        break;
                                    }

                                    // Update the renderer's time left with two decimal places
                                    renderer.timeLeft = (float)Math.Round(timeLeft, 2);

                                    var tempC4 = swed.ReadPointer(swed.GetModuleBase("client.dll") + Offsets.dwPlantedC4);
                                    var plantedC4 = swed.ReadPointer(tempC4);

                                    BombSite site = swed.ReadInt(plantedC4 + Offsets.m_nBombSite) == 1 ? BombSite.B : BombSite.A;

                                    float[] viewMatrix = swed.ReadMatrix(swed.GetModuleBase("client.dll") + Offsets.dwViewMatrix);

                                    IntPtr c4Node = swed.ReadPointer(plantedC4 + Offsets.m_pGameSceneNode);

                                    if (c4Node == IntPtr.Zero) return;

                                    Vector3 c4Pos = swed.ReadVec(c4Node + 0xD0);

                                    Vector2 c4TextPos = Calculate.WorldToScreen(viewMatrix, c4Pos, renderer.screenSize);

                                    renderer.c4Pos = c4TextPos;
                                    renderer.Site = site.ToString();

                                    // Check for defuse status
                                    bool isBeingDefused = swed.ReadBool(plantedC4, Offsets.m_bBeingDefused);
                                    if (isBeingDefused)
                                    {
                                        if (defuseStopwatch == null)
                                        {
                                            defuseStopwatch = new Stopwatch();
                                            defuseStopwatch.Start();
                                        }

                                        IntPtr defuserHandle = swed.ReadPointer(plantedC4 + Offsets.m_hBombDefuser);
                                        if (defuserHandle != IntPtr.Zero)
                                        {
                                            bool hasDefuser = swed.ReadBool(defuserHandle, Offsets.m_bPawnHasDefuser);
                                            float defuseTime = hasDefuser ? 5.0f : 10.0f; // 5 seconds with kit, 10 seconds without

                                            float defuseLeft = defuseTime - (float)defuseStopwatch.Elapsed.TotalSeconds;

                                            renderer.defuseTime = (float)Math.Round(Math.Max(defuseLeft, 0), 2);
                                        }
                                        else
                                        {
                                            renderer.defuseTime = 0;
                                        }
                                    }
                                    else
                                    {
                                        defuseStopwatch?.Stop();
                                        defuseStopwatch = null;
                                        renderer.defuseTime = 0;
                                    }

                                    Thread.Sleep(10); // 10ms interval for high precision
                                }

                                // Ensure bombPlanted and defuseTime are set to false once the countdown is done
                                renderer.timeLeft = 0;
                                renderer.bombPlanted = false;
                                renderer.defuseTime = 0;
                            }
                        }, cancellationToken);
                    }
                    else
                    {
                        renderer.timeLeft = 0;
                        renderer.bombPlanted = false;
                        renderer.defuseTime = 0;
                    }
                } 
            }
        }
        else
        {
            // If bomb timer is not active, cancel the ongoing task if any
            cancellationTokenSource?.Cancel();
        }
    }
}