using DevInterface;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using RWCustom;
using UnityEngine;

namespace BetterDevTools;

class Section_Improvements {
	private static Vector2 ScreenSize = Custom.rainWorld.screenSize;

	public static void Initialize() {
		IL.DevInterface.ObjectsPage.CreateObjRep += ObjectsPage_CreateObjRep;
		On.DevInterface.RoomSettingsPage.Signal += On_RoomSettingsPage_Signal;
		On.DevInterface.EffectPanel.EffectPanelSlider.NubDragged += On_EffectPanelSlider_NubDragged;
	}

	public static void Cleanup() {
		IL.DevInterface.ObjectsPage.CreateObjRep -= ObjectsPage_CreateObjRep;
		On.DevInterface.RoomSettingsPage.Signal -= On_RoomSettingsPage_Signal;
		On.DevInterface.EffectPanel.EffectPanelSlider.NubDragged -= On_EffectPanelSlider_NubDragged;
	}

	private static void ObjectsPage_CreateObjRep(ILContext il) {
		ILCursor c = new(il);

		static Vector2 ClampPlacedObjectPos(Vector2 pos, PlacedObject pObj) {
			return new(Mathf.Clamp(pos.x, 10f, ScreenSize.x - 10f), Mathf.Clamp(pos.y, 10f, ScreenSize.y - 10f));
		}

		c.GotoNext(x => x.MatchStfld(typeof(PlacedObject).GetField(nameof(PlacedObject.pos))));
		c.Emit(OpCodes.Ldarg_2);
		c.EmitDelegate(ClampPlacedObjectPos);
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