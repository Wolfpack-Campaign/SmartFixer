#nullable enable
using HarmonyLib;
using UnityEngine;
using Steamworks;

namespace SmartFixer
{
    public static class SpawnBoats
    {
        public static GameObject? u96;
        public static GameObject? u552;
        public static GameObject? u564;
        public static GameObject? u307;
        public static CSteamID? myID;
        public static WolfpackPawn? myController;
        public static W_UboatMovement? movementSystem;

        [HarmonyPatch(typeof(W_GameManager), "spawnUboat")]
        private static class W_GameManagerPatchSpawnUboat
        {
            [HarmonyPostfix]
            private static void Postfix(W_GameManager __instance, int __0)
            {
                switch (__0)
                {
                    case 0:
                        u96 = __instance.uboats[__0].gameObject;
                        break;
                    case 1:
                        u552 = __instance.uboats[__0].gameObject;
                        break;
                    case 2:
                        u564 = __instance.uboats[__0].gameObject;
                        break;
                    case 3:
                        u307 = __instance.uboats[__0].gameObject;
                        break;
                }

                FixerCore.SwapEmblems();
            }
        }

        [HarmonyPatch(typeof(W_Uboat), "setMySub")]
        private static class W_UboatPatchSetMySub
        {
            [HarmonyPostfix]
            private static void Postfix(W_Uboat __instance, WolfpackCharacterController __0)
            {
                myController = __0.pawn;
                movementSystem = __instance.movementSystem;
            }
        }

        [HarmonyPatch(typeof(EnigmaForm), "Init")]
        private static class EnigmaFormPatch
        {
            [HarmonyPostfix]
            private static void Postfix(EnigmaForm __instance, int __0, int __1, bool __2)
            {
                GameObject.Destroy(__instance.gameObject);
            }
        }

        [HarmonyPatch(typeof(RadioLogPage), "Init")]
        private static class RadioLogPagePatch
        {
            [HarmonyPostfix]
            private static void Postfix(RadioLogPage __instance, int __0, int __1)
            {
                GameObject.Destroy(__instance.gameObject);
            }
        }
    }
}
