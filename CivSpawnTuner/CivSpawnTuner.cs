using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Linq;

namespace Rosa.CivSpawnTuner
{
    [BepInPlugin("rosa.ou2.civspawntuner", "OU2 Civ Spawn Tuner", "1.0.0")]
    public class CivSpawnTuner : BaseUnityPlugin
    {
        internal static ConfigEntry<float> Divisor;
        internal static ConfigEntry<float> ChanceMult;

        void Awake()
        {
            Divisor = Config.Bind("Emergence", "YearsDivisor", 5000f,
                "Replaces the 80000f divisor in the formula timeSince/YearsDivisor/num2. Smaller = more spawns.");
            ChanceMult = Config.Bind("Emergence", "ChanceMultiplier", 3f,
                "Multiply the final result of GetChanceOfEmergingCivilization(). Set 1.0 to disable.");

            new Harmony(Info.Metadata.GUID).PatchAll();
            Logger.LogInfo($"Civ Spawn Tuner loaded. YearsDivisor={Divisor.Value}, ChanceMult={ChanceMult.Value}");
        }

        public static float GetDivisorF() => Mathf.Max(0.001f, Divisor.Value);
        public static double GetDivisorD() => Math.Max(0.001, (double)Divisor.Value);

        [HarmonyPatch]
        static class Patch_GetChance
        {
            static IEnumerable<MethodBase> TargetMethods()
            {
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type[] types;
                    try { types = asm.GetTypes(); } catch { continue; }

                    foreach (var t in types)
                    {
                        MethodInfo[] ms;
                        try { ms = t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic); }
                        catch { continue; }

                        foreach (var m in ms)
                        {
                            if (m.Name != "GetChanceOfEmergingCivilization") continue;
                            if (m.ReturnType != typeof(float)) continue;

                            var ps = m.GetParameters();
                            if (ps.Length == 0) continue;
                            if (ps.Last().ParameterType != typeof(float)) continue;
                            yield return m;
                        }
                    }
                }
            }

            static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                var list = new List<CodeInstruction>(instructions);
                var getF = AccessTools.Method(typeof(CivSpawnTuner), nameof(CivSpawnTuner.GetDivisorF));
                var getD = AccessTools.Method(typeof(CivSpawnTuner), nameof(CivSpawnTuner.GetDivisorD));

                bool replaced = false;

                for (int i = 0; i < list.Count; i++)
                {
                    var ins = list[i];

                    if (ins.opcode == OpCodes.Ldc_R4 && ins.operand is float f && Math.Abs(f - 80000f) < 0.001f)
                    {
                        list[i] = new CodeInstruction(OpCodes.Call, getF);
                        replaced = true;
                    }
                    else if (ins.opcode == OpCodes.Ldc_R8 && ins.operand is double d && Math.Abs(d - 80000d) < 0.001)
                    {
                        list[i] = new CodeInstruction(OpCodes.Call, getD);
                        replaced = true;
                    }
                }

                if (!replaced)
                {
                    Logger.LogWarning("SpawnTuner: 80000 constant not found in a target; divisor not replaced.");
                }

                return list;
            }

            static void Postfix(ref float __result)
            {
                float cm = Mathf.Max(0f, ChanceMult.Value);
                if (Mathf.Abs(cm - 1f) > 0.0001f)
                    __result = Mathf.Clamp01(__result * cm);
            }
        }
    }
}