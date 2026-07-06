using HarmonyLib;
using RimWorld;
using Verse;

namespace VehicleMechanitorControl
{
    [HarmonyPatch(typeof(Designator_MechControlGroup), "CanDesignateThing")]
    public static class Designator_MechControlGroup_CanDesignateThing_Patch
    {
        public static void Prefix(Thing t)
        {
            if (!(t is Pawn { IsColonyMech: not false } pawn) || pawn.GetOverseer() == null)
            {
                return;
            }
            Pawn pawn2 = null;
            foreach (Pawn selectedPawn in Find.Selector.SelectedPawns)
            {
                Pawn overseer = selectedPawn.GetOverseer();
                if (pawn2 != null && pawn2 != overseer)
                {
                    return;
                }
                pawn2 = overseer;
            }
            if (pawn2 != null && pawn2.mechanitor is null)
            {
                pawn2.mechanitor = new Pawn_MechanitorTracker(pawn2);
            }
        }
    }
}
