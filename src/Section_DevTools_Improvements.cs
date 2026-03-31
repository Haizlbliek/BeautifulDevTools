using DevInterface;

namespace BetterDevTools;

class Section_Improvements {
	public static void Initialize() {
		On.DevInterface.RoomSettingsPage.Signal += On_RoomSettingsPage_Signal;
		On.DevInterface.EffectPanel.EffectPanelSlider.NubDragged += On_EffectPanelSlider_NubDragged;
	}

	public static void Cleanup() {
		On.DevInterface.RoomSettingsPage.Signal -= On_RoomSettingsPage_Signal;
		On.DevInterface.EffectPanel.EffectPanelSlider.NubDragged -= On_EffectPanelSlider_NubDragged;
	}

	private static void On_EffectPanelSlider_NubDragged(On.DevInterface.EffectPanel.EffectPanelSlider.orig_NubDragged orig, EffectPanel.EffectPanelSlider self, float nubPos) {
		if (self.IDstring != "Amount_Slider") {
			orig(self, nubPos);
			return;
		}

		float origValue = self.effect.amount;
		
		orig(self, nubPos);
		
		if ((origValue <= 0f) != (self.effect.amount > 0f)) {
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