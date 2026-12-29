using System.Reflection;
using HarmonyLib;
using Verse;

namespace taranchuk_flightcombat
{
    public class FlightCombatMod : Mod
    {
        public FlightCombatMod(ModContentPack content) : base(content)
        {
            Log.Message("[FlightCombat] Mod constructor reached.");

            Harmony harmony = new Harmony(
                "taranchuk.flightcombat"
            );

            harmony.PatchAll(
                Assembly.GetExecutingAssembly()
            );

            Log.Message("[FlightCombat] Harmony patches initialized.");
        }
    }
}