using HarmonyLib;
using System;
using Vehicles;
using Verse;

namespace taranchuk_flightcombat
{
    [HotSwappable]
    [HarmonyPatch(typeof(GenSpawn), nameof(GenSpawn.Spawn),
        new Type[]
        {typeof(Thing), typeof(IntVec3),typeof(Map),typeof(Rot4),typeof(WipeMode), typeof(bool),typeof(bool)})]
    public static class GenSpawn_Spawn_Patch
    {
        public static void Prefix( ref Thing newThing, ref IntVec3 loc,Map map)
        {
            if (!(newThing is VehicleSkyfaller_Arriving skyfaller))
                return;

            if (skyfaller.vehicle == null || map == null)
                return;
            CompFlightMode comp =
                skyfaller.vehicle.GetComp<CompFlightMode>();
            if (comp == null)
                return;
            IntVec3 landingPos = loc;
            Log.Message(
                "[FlightCombatDebug] Landing at " +
                landingPos.ToString()
            );
            newThing = skyfaller.vehicle;
            comp.SetTarget(landingPos);
        }
    }
}