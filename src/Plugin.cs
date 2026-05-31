using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using BepInEx;
using MonoMod.RuntimeDetour;
using UnityEngine;

#pragma warning disable CS0618
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618

namespace BetterDevTools {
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

		public static void ReccursiveDevNodeAction(DevInterface.DevUINode node, Action<DevInterface.DevUINode> nodeAction) {
			if (node == null) return;

			nodeAction(node);
			node.subNodes.ForEach(delegate(DevInterface.DevUINode node) 
			{ 
				ReccursiveDevNodeAction(node, nodeAction); 
			});
		}

		public static bool ReccursiveDevNodeAction(DevInterface.DevUINode node, Func<DevInterface.DevUINode, bool> nodeAction) {
			if (node == null)
				return false;

			return nodeAction(node) ||
			node.subNodes.Any(delegate (DevInterface.DevUINode node) {
				return ReccursiveDevNodeAction(node, nodeAction);
			});
		}

		public static T[] ReccursiveDevNodeAction<T>(DevInterface.DevUINode node, Func<DevInterface.DevUINode, T[]> nodeAction) {
			if (node == null)
				return null;

			return
			[
				.. nodeAction(node),
				.. node.subNodes.SelectMany(delegate (DevInterface.DevUINode node) { return ReccursiveDevNodeAction(node, nodeAction); }),
			];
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
			
			try {
				Section_DevTools.Initialize();
				Section_DevTools_Search.Initialize();
				Section_Player.Initialize();
				Section_Improvements.Initialize();
			}
			catch (Exception ex) {
				Log("Error applying hooks: " + ex);
			}
		}
	}
}