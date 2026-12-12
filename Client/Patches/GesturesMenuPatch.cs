using SPT.Reflection.Patching;
using Comfort.Common;
using EFT;
using EFT.Airdrop;
using EFT.UI.Gestures;
using System.Linq;
using System.Reflection;
using System;

using SamSWAT.FireSupport.Unity;
using SamSWAT.FireSupport.Utils;
using UnityEngine;

namespace SamSWAT.FireSupport.Patches
{
    public class GesturesMenuPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(GesturesMenu).GetMethod(nameof(GesturesMenu.Init));
        }

        private static bool loading;

        [PatchPostfix]
        public static async void PatchPostfix(GesturesMenu __instance)
        {
            if (loading || !IsFireSupportAvailable()) return;
            loading = true;
            try
            {
                var world = Singleton<GameWorld>.Instance;
                WeaponClass.Init();
                await FireSupportAudio.Load();
                await FireSupportSpotter.Load();
                await A10Behaviour.Load();
                await UH60Behaviour.Load();
                if (!__instance || world != Singleton<GameWorld>.Instance) return;
                await FireSupportUI.Load(__instance);
                var panel = __instance.GetComponentInChildren<GesturesBindPanel>(true);
                if (panel) panel.transform.localPosition = new Vector3(0, -530, 0);
                FireSupportAudio.Instance.PlayVoiceover(EVoiceoverType.StationReminder);
            }
            catch (Exception error)
            {
                Debug.LogException(error);
            }
            finally
            {
                loading = false;
            }
        }

        private static bool IsFireSupportAvailable()
        {
            var gameWorld = Singleton<GameWorld>.Instance;

            if (!Plugin.PluginEnabled.Value || gameWorld == null || FireSupportUI.Instance != null ||
                !LocationScene.GetAll<AirdropPoint>().Any())
            {
                return false;
            }

            var player = gameWorld.MainPlayer;
            if (player == null || !player.IsYourPlayer) return false;

            const string rangefinderTpl = "61605e13ffa6e502ac5e7eef";
            var inventory = player.Profile.Inventory;
            var hasRangefinder = inventory.AllRealPlayerItems.Any(x => x.TemplateId == rangefinderTpl);

            return hasRangefinder;
        }
    }
}
