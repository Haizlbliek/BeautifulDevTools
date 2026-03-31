using System;
using System.Reflection;
using System.Security.Permissions;
using BepInEx;
using MonoMod.RuntimeDetour;
using UnityEngine;

#pragma warning disable CS0618
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618

namespace BetterDevTools {
	[BepInDependency("magica.devtoolsuifix", BepInDependency.DependencyFlags.SoftDependency)]
	[BepInDependency("rwmodding.coreorg.rk", BepInDependency.DependencyFlags.SoftDependency)]
	[BepInPlugin(MOD_ID, PLUGIN_NAME, "1.0.0")]
	public class Plugin : BaseUnityPlugin {
		public const string PLUGIN_NAME = "Beautiful Dev Tools";
		public const string MOD_ID = "better_dev_tools";

		private static Plugin instance;
		private static bool initialized = false;

		public static void Log(object data) {
			instance.SelfLog(data);
		}
		
		private void SelfLog(object data) {
			Logger.LogInfo(data);
			Debug.Log("[" + PLUGIN_NAME + "] " + data);
		}

		public void OnEnable() {
			instance = this;

			On.RainWorld.OnModsInit += OnModsInit;
			On.RainWorld.OnModsDisabled += OnModsDisabled;
		}
		
		public static bool IsModActive(string modId) {
			foreach (ModManager.Mod mod in ModManager.ActiveMods) {
				if (mod.id == modId) return true;
			}

			return false;
		}

		private void OnModsDisabled(On.RainWorld.orig_OnModsDisabled orig, RainWorld self, ModManager.Mod[] newlyDisabledMods) {
			orig(self, newlyDisabledMods);
			
			foreach (ModManager.Mod mod in newlyDisabledMods) {
				if (mod.id != MOD_ID) continue;

				Log("Disabling!");

				Section_DevTools.Cleanup();
				Section_DevTools_Search.Cleanup();
				Section_Player.Cleanup();
				Section_Improvements.Cleanup();

				initialized = false;
			}
		}

		private void OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self) {
			if (!initialized) {
				if (IsModActive("regionkit")) {
					try {
						Type iggyModuleType = Type.GetType("RegionKit.Modules.Iggy._Module, RegionKit");
						if (iggyModuleType != null) {
							MethodInfo enableMethod = iggyModuleType.GetMethod("Enable");
							if (enableMethod != null) {
								new Hook(enableMethod, new Action(delegate () { }));
								Log("(Hopefully) Removed Iggy");
							} else {
								Log("Enable method not found on Iggy");
							}
						} else {
							Log("Could not find Iggy module type");
						}
					} catch (Exception ex) {
						Log("Error disabling iggy: " + ex);
					}
				} else {
					Log("No RK Iggy to remove");
				}
			}

			orig(self);

			if (initialized) return;

			Log("Enabling!");

			initialized = true;
			
			Section_DevTools.Initialize();
			Section_DevTools_Search.Initialize();
			Section_Player.Initialize();
			Section_Improvements.Initialize();
		}
	}
}