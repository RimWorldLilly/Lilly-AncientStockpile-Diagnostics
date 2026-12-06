using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Lilly.AncientStockpileDiagnostics.Patches
{
    /// <summary>
    /// LayoutRoom을 받는 SpawnWallAttatchments 오버로드가 실패하면
    /// CanPlace에 전달된 ThingDef의 상위 생성 문맥(방/맵)을 기록합니다.
    /// </summary>
    [HarmonyPatch]
    internal static class RoomGenUtility_SpawnWallAttachments_Patch
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            return AccessTools.GetDeclaredMethods(typeof(RoomGenUtility))
                .Where(method =>
                    method.Name == "SpawnWallAttatchments" &&
                    method.GetParameters().Any(parameter => parameter.ParameterType == typeof(LayoutRoom)))
                .Cast<MethodBase>();
        }

        [HarmonyPrefix]
        private static void Prefix(ThingDef thingDef, Map map, LayoutRoom room, out string __state)
        {
            string mapInfo = map == null
                ? "<NULL>"
                : "uniqueID=" + map.uniqueID + ", tile=" + map.Tile + ", size=" + map.Size;

            string roomInfo;
            try
            {
                roomInfo = room == null
                    ? "<NULL LayoutRoom>"
                    : "rects=[" + string.Join(", ", room.rects.Select(rect => rect.ToString())) + "]";
            }
            catch (Exception exception)
            {
                roomInfo = "<LayoutRoom 정보 읽기 중 예외: " + exception + ">";
            }

            __state =
                "SpawnWallAttatchments ThingDef: " +
                RoomGenUtility_CanPlace_Patch.DescribeThingDef(thingDef) +
                "\nMap: " + mapInfo +
                "\nRoom: " + roomInfo;
        }

        [HarmonyFinalizer]
        private static Exception Finalizer(Exception __exception, string __state)
        {
            if (__exception == null)
                return null;

            Log.Error(
                "[Lilly Ancient Stockpile Diagnostics] RoomGenUtility.SpawnWallAttatchments에서 예외 전파\n" +
                (__state ?? "<상위 생성 문맥 없음>") +
                "\nException:\n" + __exception);

            return __exception;
        }
    }
}
