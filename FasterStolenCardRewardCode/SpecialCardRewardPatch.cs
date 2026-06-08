using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using MegaCrit.Sts2.Core.Rewards;

namespace FasterStolenCardReward.FasterStolenCardRewardCode;

public class SpecialCardRewardPatch
{
    public static void Apply(Harmony harmony)
    {
        // OnSelect is async, so the real logic lives in the compiler-generated state machine's MoveNext().
        var stateMachineType = typeof(SpecialCardReward)
            .GetNestedTypes(BindingFlags.NonPublic)
            .FirstOrDefault(t => t.Name.Contains("OnSelect"));

        if (stateMachineType == null)
        {
            MainFile.Logger.Warn("SpecialCardRewardPatch: could not find OnSelect state machine type");
            return;
        }

        var moveNext = stateMachineType.GetMethod("MoveNext", BindingFlags.NonPublic | BindingFlags.Instance);
        if (moveNext == null)
        {
            MainFile.Logger.Warn("SpecialCardRewardPatch: could not find MoveNext method");
            return;
        }

        harmony.Patch(moveNext, transpiler: new HarmonyMethod(typeof(SpecialCardRewardPatch), nameof(Transpiler)));
    }

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (var instruction in instructions)
        {
            // PreviewCardPileAdd is called with time = 2f; replace that constant with 0f
            if (instruction.opcode == OpCodes.Ldc_R4 && instruction.operand is float f && f == 2f)
                yield return new CodeInstruction(OpCodes.Ldc_R4, 0f);
            else
                yield return instruction;
        }
    }
}
