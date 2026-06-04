using System.Reflection;
using BepInEx;
using MonoMod.RuntimeDetour;

namespace BetterDevTools;

[BepInDependency("rwmodding.coreorg.rk", BepInDependency.DependencyFlags.SoftDependency)]
[BepInPlugin(MOD_ID, PLUGIN_NAME, "1.0.0")]
public class Plugin : BaseUnityPlugin {
	public const string PLUGIN_NAME = "Beautiful Dev Tools";
	public const string MOD_ID = "better_dev_tools";

	private static Plugin instance;
	private static bool initialized;

	public static void Log(object data) {
		instance?.SelfLog(data);
	}
	
	private void SelfLog(object data) {
		Logger.LogInfo(data);
		Debug.Log($"[{PLUGIN_NAME}] {data}");
	}

	public void OnEnable() {
		instance = this;

		On.RainWorld.OnModsInit += OnModsInit;
		On.RainWorld.OnModsDisabled += OnModsDisabled;
	}

	public void OnDisable() {
		instance = null;

		On.RainWorld.OnModsInit -= OnModsInit;
		On.RainWorld.OnModsDisabled -= OnModsDisabled;
	}

	private void OnModsDisabled(On.RainWorld.orig_OnModsDisabled orig, RainWorld self, ModManager.Mod[] newlyDisabledMods) {
		orig(self, newlyDisabledMods);

		if (!newlyDisabledMods.Any(mod => mod.id == MOD_ID))
			return;

		Log("Disabling!");

		SectionMain.Cleanup();
		SectionSearch.Cleanup();
		SectionPlayer.Cleanup();
		SectionImprovements.Cleanup();

		initialized = false;
	}

	private static void TryDisableIggy() {
		if (!Utils.IsModActive("regionkit"))
			return;

		try {
			Type iggyModuleType = Type.GetType("RegionKit.Modules.Iggy._Module, RegionKit");
			if (iggyModuleType == null) {
				Log("Could not find Iggy module type");
				return;
			}

			MethodInfo enableMethod = iggyModuleType.GetMethod("Enable");
			if (enableMethod == null) {
				Log("Enable method not found on Iggy");
				return;
			}

			new Hook(enableMethod, () => {});
			Log("Disabled RegionKit Iggy module");
		}
		catch (Exception ex) {
			Log($"Error disabling Iggy: {ex}");
		}
	}

	private void OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self) {
		if (!initialized)
			TryDisableIggy();

		orig(self);

		if (initialized)
			return;

		Log("Enabling!");
		
		try {
			SectionMain.Initialize();
			SectionSearch.Initialize();
			SectionPlayer.Initialize();
			SectionImprovements.Initialize();

			initialized = true;
		}
		catch (Exception ex) {
			Log($"Error applying hooks: {ex}");
		}
	}
}