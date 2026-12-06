using HarmonyLib;
using Verse;

namespace Lilly.AncientStockpileDiagnostics
{
    public sealed class DiagnosticMod : Mod
    {
        public DiagnosticMod(ModContentPack content) : base(content)
        {
            var harmony = new Harmony("lilly.ancientstockpilediagnostics");
            harmony.PatchAll();

            Log.Message("[Lilly Ancient Stockpile Diagnostics] 진단 패치가 활성화되었습니다. 오류가 발생하면 ThingDef 및 생성 위치 정보를 Player.log에 기록합니다.");
        }
    }
}
