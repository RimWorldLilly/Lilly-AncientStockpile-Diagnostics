using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Lilly.AncientStockpileDiagnostics.Patches
{
    /// <summary>
    /// CanPlace 내부에서 예외가 발생한 경우에만 인수와 ThingDef 정보를 기록합니다.
    /// 원래 예외를 삼키거나 게임 동작을 변경하지 않습니다.
    /// </summary>
    [HarmonyPatch(typeof(RoomGenUtility), nameof(RoomGenUtility.CanPlace),
        new Type[] { typeof(ThingDef), typeof(IntVec3), typeof(Map), typeof(Rot4) })]
    internal static class RoomGenUtility_CanPlace_Patch
    {
        [HarmonyFinalizer]
        private static Exception Finalizer(
            Exception __exception,
            ThingDef thingDef,
            IntVec3 cell,
            Map map,
            Rot4 rot)
        {
            if (__exception == null)
                return null;

            string mapInfo = map == null
                ? "<NULL>"
                : "uniqueID=" + map.uniqueID + ", tile=" + map.Tile + ", size=" + map.Size;

            Log.Error(
                "[Lilly Ancient Stockpile Diagnostics] RoomGenUtility.CanPlace에서 예외 발생\n" +
                "ThingDef: " + DescribeThingDef(thingDef) + "\n" +
                "Cell: " + cell + "\n" +
                "Rotation: " + rot + "\n" +
                "Map: " + mapInfo + "\n" +
                "Exception:\n" + __exception);

            // 원래 예외를 그대로 반환하여 기존 게임 오류 흐름을 유지합니다.
            return __exception;
        }

        internal static string DescribeThingDef(ThingDef def)
        {
            if (def == null)
                return "<NULL ThingDef>";

            try
            {
                string placeWorkers;
                if (def.PlaceWorkers == null)
                {
                    placeWorkers = "<NULL>";
                }
                else
                {
                    var workerTypes = new System.Collections.Generic.List<string>();
                    foreach (var worker in def.PlaceWorkers)
                        workerTypes.Add(worker == null ? "<NULL worker>" : worker.GetType().FullName);

                    placeWorkers = "Count=" + def.PlaceWorkers.Count +
                                   ", Types=[" + string.Join(", ", workerTypes) + "]";
                }

                string sourceMod = def.modContentPack == null
                    ? "<NULL modContentPack>"
                    : def.modContentPack.Name + " (PackageId=" + def.modContentPack.PackageId + ")";

                return
                    "defName=" + def.defName +
                    ", label=" + def.label +
                    ", sourceMod=" + sourceMod +
                    ", thingClass=" + (def.thingClass == null ? "<NULL>" : def.thingClass.FullName) +
                    ", category=" + def.category +
                    ", passability=" + def.passability +
                    ", PlaceWorkers=" + placeWorkers;
            }
            catch (Exception describeException)
            {
                return "<ThingDef 정보 읽기 중 예외: " + describeException + ">";
            }
        }
    }
}
