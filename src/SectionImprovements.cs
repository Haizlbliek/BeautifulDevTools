using DevInterface;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace BetterDevTools;

public static class SectionImprovements {
	public static void Initialize() {
		IL.DevInterface.ObjectsPage.CreateObjRep += On_ObjectsPage_CreateObjRep;
		On.DevInterface.RoomSettingsPage.Signal += On_RoomSettingsPage_Signal;
		On.DevInterface.EffectPanel.EffectPanelSlider.NubDragged += On_EffectPanelSlider_NubDragged;
	}

	public static void Cleanup() {
		IL.DevInterface.ObjectsPage.CreateObjRep -= On_ObjectsPage_CreateObjRep;
		On.DevInterface.RoomSettingsPage.Signal -= On_RoomSettingsPage_Signal;
		On.DevInterface.EffectPanel.EffectPanelSlider.NubDragged -= On_EffectPanelSlider_NubDragged;
	}

	private static void On_ObjectsPage_CreateObjRep(ILContext il) {
		ILCursor c = new(il);

		static Vector2 ClampPlacedObjectPos(Vector2 pos, PlacedObject _) {
			return new(Mathf.Clamp(pos.x, 10f, Custom.rainWorld.screenSize.x - 10f), Mathf.Clamp(pos.y, 10f, Custom.rainWorld.screenSize.y - 10f));
		}

		if (!c.TryGotoNext(x => x.MatchStfld(typeof(PlacedObject).GetField(nameof(PlacedObject.pos))))) {
			Plugin.Log("Failed to patch object placement");
			return;
		}

		c.Emit(OpCodes.Ldarg_2);
		c.EmitDelegate(ClampPlacedObjectPos);
	}

	private static void On_EffectPanelSlider_NubDragged(On.DevInterface.EffectPanel.EffectPanelSlider.orig_NubDragged orig, EffectPanel.EffectPanelSlider self, float nubPos) {
		if (self.IDstring != "Amount_Slider") {
			orig(self, nubPos);
			return;
		}

		bool wasEnabled = self.effect.amount > 0f;

		orig(self, nubPos);

		bool isEnabled = self.effect.amount > 0f;

		if (wasEnabled != isEnabled) {
			self.RoomSettings.game.cameras[0].ApplyPalette();
		}
	}

	private static void On_RoomSettingsPage_Signal(On.DevInterface.RoomSettingsPage.orig_Signal orig, DevInterface.RoomSettingsPage self, DevInterface.DevUISignalType type, DevInterface.DevUINode sender, string message) {
		orig(self, type, sender, message);

		if (type != DevUISignalType.Create)
			return;

		self.RoomSettings.game.cameras[0].ApplyPalette();
	}
}