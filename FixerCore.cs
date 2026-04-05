using MelonLoader;
using SmartFixer;
using System;
using System.IO;
using UnityEngine;
using UniverseLib.Input;

[assembly: MelonInfo(typeof(FixerCore), FixerCore.NAME, FixerCore.VERSION, FixerCore.AUTHORS)]
[assembly: MelonGame("Usurpator", "Wolfpack")]
[assembly: MelonColor(ConsoleColor.DarkCyan)]
[assembly: MelonAuthorColor(ConsoleColor.Magenta)]

namespace SmartFixer
{
    public class FixerCore : MelonMod
    {
        public const string NAME = "SmartFixer";
        public const string VERSION = "1.0.1.0";
        public const string AUTHORS = "k1kimosha, WPC Campaign";
        public static string PATH = Path.Combine(MelonUtils.GameDirectory, "Mods");
        public static Il2CppAssetBundle? bundle;

        public override void OnApplicationStart()
        {
            base.OnApplicationStart();
            MelonLogger.Msg($"{NAME} was loaded!");
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            base.OnSceneWasLoaded(buildIndex, sceneName);
            if (sceneName == "Skirmish1")
                SwapEmblems();

            if (sceneName == "SteamTestMain")
            {
                var steam = GameObject.FindObjectOfType<SteamLobbyManager>();
                SpawnBoats.myID = steam.myID;

                string bundlePath = Path.Combine(PATH, "smartfixer.bundle");
                if (!File.Exists(bundlePath))
                {
                    MelonLogger.Warning("Assets bundle not found!");
                    return;
                }

                bundle = Il2CppAssetBundleManager.LoadFromFile(bundlePath);
            }
        }

        public override void OnSceneWasUnloaded(int buildIndex, string sceneName)
        {
            base.OnSceneWasUnloaded(buildIndex, sceneName);
            SpawnBoats.myController = null;
            SpawnBoats.movementSystem = null;
            SpawnBoats.u564 = null;
            SpawnBoats.u307 = null;
            SpawnBoats.u96 = null;
            SpawnBoats.u552 = null;
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            if (InputManager.GetKey(KeyCode.UpArrow) && SpawnBoats.myController && SpawnBoats.myController.state == AvatarState.diveControl)
            {
                if (SpawnBoats.movementSystem.aftDiveplane.value > 0)
                {
                    if (SpawnBoats.movementSystem.aftDiveplane.value > 0.2)
                        SpawnBoats.movementSystem.AftDiveplaneSpeed = -1;
                    else if (SpawnBoats.movementSystem.aftDiveplane.value > 0.05)
                        SpawnBoats.movementSystem.AftDiveplaneWheelSpeed = -1;
                    else SpawnBoats.movementSystem.aftDiveplane.value = 0;
                }
                else
                {
                    if (SpawnBoats.movementSystem.aftDiveplane.value < -0.2)
                        SpawnBoats.movementSystem.AftDiveplaneSpeed = 1;
                    else if (SpawnBoats.movementSystem.aftDiveplane.value < -0.05)
                        SpawnBoats.movementSystem.AftDiveplaneWheelSpeed = 1;
                    else SpawnBoats.movementSystem.aftDiveplane.value = 0;
                }
            }

            if (InputManager.GetKey(KeyCode.W) && SpawnBoats.myController && SpawnBoats.myController.state == AvatarState.diveControl)
            {
                if (SpawnBoats.movementSystem.fwdDiveplane.value > 0)
                {
                    if (SpawnBoats.movementSystem.fwdDiveplane.value > 0.2)
                        SpawnBoats.movementSystem.FwdDiveplaneSpeed = -.75f;
                    else if (SpawnBoats.movementSystem.fwdDiveplane.value > 0.01)
                        SpawnBoats.movementSystem.FwdDiveplaneWheelSpeed = -1f;
                    else SpawnBoats.movementSystem.fwdDiveplane.value = 0;
                }
                else
                {
                    if (SpawnBoats.movementSystem.fwdDiveplane.value < -0.2)
                        SpawnBoats.movementSystem.FwdDiveplaneSpeed = .75f;
                    else if (SpawnBoats.movementSystem.fwdDiveplane.value < -0.01)
                        SpawnBoats.movementSystem.FwdDiveplaneWheelSpeed = 1f;
                    else SpawnBoats.movementSystem.fwdDiveplane.value = 0;
                }
            }
        }

        public static void SwapEmblems()
        {
            if (bundle == null)
            {
                MelonLogger.Error("Failed to load bundle!");
                return;
            }

            Texture2D fishTexture = bundle.LoadAsset<Texture2D>("Assets/fish.png");
            Texture2D devilTexture = bundle.LoadAsset<Texture2D>("Assets/devil.png");
            Texture2D catTexture = bundle.LoadAsset<Texture2D>("Assets/cat.png");
            Texture2D shipTexture = bundle.LoadAsset<Texture2D>("Assets/ship.png");

            var renderers = GameObject.FindObjectsOfType<MeshRenderer>();

            foreach (var r in renderers)
            {
                if (r.gameObject.name.Contains("Uboat_LOD"))
                {
                    foreach (var mat in r.materials)
                    {
                        if (mat.name.Contains("UboatHullWithFish"))
                            mat.SetTexture("_Emblem", fishTexture);
                        if (mat.name.Contains("UboatHullWithDevil"))
                            mat.SetTexture("_Emblem", devilTexture);
                        if (mat.name.Contains("UboatHullWithCat"))
                            mat.SetTexture("_Emblem", catTexture);
                        if (mat.name.Contains("UboatHullWithShip"))
                            mat.SetTexture("_Emblem", shipTexture);
                    }
                }
            }
        }
    }
}
