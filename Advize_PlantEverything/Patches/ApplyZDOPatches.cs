namespace Advize_PlantEverything;

using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;
using static StaticMembers;

[HarmonyPatch]
static class ApplyZDOPatches
{
    static readonly MethodInfo ModifyPlantGrowMethod = AccessTools.Method(typeof(ApplyZDOPatches), nameof(ModifyPlantGrow));

    static void ModifyPlantGrow(Plant plant, GameObject grownTree)
    {
        if (!plant.m_nview.GetZDO().GetBool(PlaceAnywhereHash) || !grownTree.TryGetComponent(out TreeBase tb) || !tb.TryGetComponent(out StaticPhysics sp))
            return;

        sp.m_fall = false;
        tb.m_nview.GetZDO().Set(PlaceAnywhereHash, true);
    }

    static CodeInstruction LoadInsteadOfStore(CodeInstruction store)
    {
        if (store.opcode == OpCodes.Stloc_0) return new(OpCodes.Ldloc_0);
        if (store.opcode == OpCodes.Stloc_1) return new(OpCodes.Ldloc_1);
        if (store.opcode == OpCodes.Stloc_2) return new(OpCodes.Ldloc_2);
        if (store.opcode == OpCodes.Stloc_3) return new(OpCodes.Ldloc_3);
        return new(store.opcode == OpCodes.Stloc_S ? OpCodes.Ldloc_S : OpCodes.Ldloc, store.operand);
    }

    [HarmonyPatch(typeof(Plant), nameof(Plant.Grow))]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> PlantTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        // Take the grown object from wherever the game stores the result of Instantiate,
        // instead of assuming a local variable index that changes between game versions.
        CodeMatcher matcher = new CodeMatcher(instructions)
        .MatchForward(true,
            new CodeMatch(ci => ci.opcode == OpCodes.Call && ci.operand is MethodInfo { Name: nameof(Object.Instantiate) }),
            new CodeMatch(ci => ci.IsStloc()))
        .ThrowIfInvalid("Could not find the grown object in Plant.Grow() ([Difficulty]PlaceAnywhere)");

        CodeInstruction loadGrownObject = LoadInsteadOfStore(matcher.Instruction);

        return matcher
        .MatchForward(false, new CodeMatch(OpCodes.Callvirt, AccessTools.Method(typeof(TreeBase), nameof(TreeBase.Grow))))
        .ThrowIfInvalid("Could not patch Plant.Grow() ([Difficulty]PlaceAnywhere)")
        .Advance(1)
        .InsertAndAdvance(instructions: [new(OpCodes.Ldarg_0), loadGrownObject, new(OpCodes.Call, ModifyPlantGrowMethod)])
        .InstructionEnumeration();
    }
}
