using DevInterface;
using MonoMod.RuntimeDetour;

namespace BetterDevTools;

public static class SectionSearch {
	private enum SearchType {
		NONE,
		EFFECTS,
		OBJECTS
	}

	private static SearchType searchActive = SearchType.NONE;
	private static bool objectsPanelOpen = true;
	private static bool effectsPanelOpen = true;
	private static string searchQuery = "";
	private static DevUILabel searchLabel = null;
	private static List<Hook> hooks = [ ];

	public static void Initialize() {
		On.RainWorldGame.RawUpdate += On_RainWorldGame_RawUpdate;

		On.DevInterface.RoomSettingsPage.RefreshEffectsPage += On_RoomSettingsPage_RefreshEffectsPage;
		On.DevInterface.RoomSettingsPage.Signal += On_RoomSettingsPage_Signal;
		
		On.DevInterface.ObjectsPage.RefreshObjectsPage += On_ObjectsPage_RefreshObjectsPage;
		On.DevInterface.ObjectsPage.Signal += On_ObjectsPage_Signal;

		On.DevInterface.EffectPanel.ctor += On_EffectPanel_ctor;
		On.DevInterface.EffectPanel.Refresh += On_EffectPanel_Refresh;
		On.DevInterface.Panel.Update += On_Panel_Update;

		On.DevInterface.AmbientSoundPanel.ctor += On_AmbientSoundPanel_ctor;
		On.DevInterface.AmbientSoundPanel.Refresh += On_AmbientSoundPanel_Refresh;

		On.DevInterface.DevUI.SwitchPage += On_DevUI_SwitchPage;

		Type inputType = typeof(Input);
		Type[] stringArg = [ typeof(string) ];
		Type[] keyCodeArg = [ typeof(KeyCode) ];
		hooks = [
			new Hook(inputType.GetMethod("GetKey", stringArg), InputGetKey_string),
			new Hook(inputType.GetMethod("GetKey", keyCodeArg), InputGetKey_keyCode),
			new Hook(inputType.GetMethod("GetKeyUp", stringArg), InputGetKey_string),
			new Hook(inputType.GetMethod("GetKeyUp", keyCodeArg), InputGetKey_keyCode),
			new Hook(inputType.GetMethod("GetKeyDown", stringArg), InputGetKey_string),
			new Hook(inputType.GetMethod("GetKeyDown", keyCodeArg), InputGetKey_keyCode),
		];
	}

	public static void Cleanup() {
		On.RainWorldGame.RawUpdate -= On_RainWorldGame_RawUpdate;

		On.DevInterface.RoomSettingsPage.RefreshEffectsPage -= On_RoomSettingsPage_RefreshEffectsPage;
		On.DevInterface.RoomSettingsPage.Signal -= On_RoomSettingsPage_Signal;
		
		On.DevInterface.ObjectsPage.RefreshObjectsPage -= On_ObjectsPage_RefreshObjectsPage;
		On.DevInterface.ObjectsPage.Signal -= On_ObjectsPage_Signal;

		On.DevInterface.EffectPanel.ctor -= On_EffectPanel_ctor;
		On.DevInterface.EffectPanel.Refresh -= On_EffectPanel_Refresh;
		On.DevInterface.Panel.Update -= On_Panel_Update;

		On.DevInterface.AmbientSoundPanel.ctor -= On_AmbientSoundPanel_ctor;
		On.DevInterface.AmbientSoundPanel.Refresh -= On_AmbientSoundPanel_Refresh;

		foreach (Hook hook in hooks) {
			hook.Free();
		}

		hooks.Clear();
	}

	private static void On_AmbientSoundPanel_Refresh(On.DevInterface.AmbientSoundPanel.orig_Refresh orig, AmbientSoundPanel self) {
		orig(self);

		self.MoveSprite(self.fSprites.Count - 1, self.CollapseButtonPos - new Vector2(15f, 0f));
	}

	private static void On_AmbientSoundPanel_ctor(On.DevInterface.AmbientSoundPanel.orig_ctor orig, AmbientSoundPanel self, DevUI owner, DevUINode parentNode, Vector2 pos, AmbientSound sound) {
		orig(self, owner, parentNode, pos, sound);

		self.fSprites.Add(new FSprite("Circle20", true) {
			scale = 0.5f,
			color = Color.red
		});
		if (owner != null) {
			Futile.stage.AddChild(self.fSprites[self.fSprites.Count - 1]);
		}
	}

	private static void On_Panel_Update(On.DevInterface.Panel.orig_Update orig, Panel self) {
		orig(self);
		
		if (self is EffectPanel effect) {
			if (Custom.DistLess(self.owner.mousePos, self.CollapseButtonPos - new Vector2(15f, 0f), 5f)) {
				self.fSprites[self.fSprites.Count - 1].color = Color.red * 0.75f;
				
				if (self.owner.mouseClick && self.owner.activePage is RoomSettingsPage page) {
					page.Signal(DevUISignalType.Create, self, effect.effect.type.value);
				}
			} else {
				self.fSprites[self.fSprites.Count - 1].color = Color.red;
			}
		}
		
		if (self is AmbientSoundPanel ambientSound) {
			if (Custom.DistLess(self.owner.mousePos, self.CollapseButtonPos - new Vector2(15f, 0f), 5f)) {
				self.fSprites[self.fSprites.Count - 1].color = Color.red * 0.75f;
				
				if (self.owner.mouseClick && self.owner.activePage is SoundPage page) {
					page.RemoveObject(ambientSound);
				}
			} else {
				self.fSprites[self.fSprites.Count - 1].color = Color.red;
			}
		}
	}

	private static void On_EffectPanel_Refresh(On.DevInterface.EffectPanel.orig_Refresh orig, EffectPanel self) {
		orig(self);

		self.MoveSprite(self.fSprites.Count - 1, self.CollapseButtonPos - new Vector2(15f, 0f));
	}

	private static void On_EffectPanel_ctor(On.DevInterface.EffectPanel.orig_ctor orig, EffectPanel self, DevUI owner, DevUINode parentNode, Vector2 pos, RoomSettings.RoomEffect effect) {
		orig(self, owner, parentNode, pos, effect);

		self.fSprites.Add(new FSprite("Circle20", true) {
			scale = 0.5f,
			color = Color.red
		});
		if (owner != null) {
			Futile.stage.AddChild(self.fSprites[self.fSprites.Count - 1]);
		}
	}

	private static void On_ObjectsPage_Signal(On.DevInterface.ObjectsPage.orig_Signal orig, ObjectsPage self, DevUISignalType type, DevUINode sender, string message) {
		if (type == DevUISignalType.ButtonClick && sender.IDstring == "Search") {
			searchActive = (searchActive == SearchType.NONE) ? SearchType.OBJECTS : SearchType.NONE;
			if (searchActive == SearchType.OBJECTS) {
				self.currObjectsPage = self.totalObjectsPages - 1;
			} else {
				self.currObjectsPage = 0;
				searchQuery = "";
			}
			self.RefreshObjectsPage();

			return;
		}
		
		orig(self, type, sender, message);
	}

	private static void ObjectsSearchPanel(ObjectsPage self) {
		for (int i = self.objectsPanel.subNodes.Count - 1; i >= 2; i--) {
			self.objectsPanel.subNodes[i].ClearSprites();
			self.objectsPanel.subNodes.RemoveAt(i);
		}

		self.objectsPanel.Title = "OBJECTS SEARCH";

		List<PlacedObject.Type> searchResults = [];

		foreach (PlacedObject.Type type in self.placedObjectTypes) {
			if (type == PlacedObject.Type.None) continue;

			if (QueryMatches(type.value.ToLower())) searchResults.Add(type);
		}

		foreach (PlacedObject.Type type in self.placedObjectTypes) {
			if (type == PlacedObject.Type.None) continue;
			if (searchResults.Contains(type)) continue;

			if (QueryMatches(self.DevObjectGetCategoryFromPlacedType(type).value.ToString())) searchResults.Add(type);
		}

		int half = self.maxObjectsPerPage / 2;
		for (int i = 0; i < self.maxObjectsPerPage; i++) {
			if (i >= searchResults.Count) break;
			self.objectsPanel.subNodes.Add(new AddObjectButton(self.owner, self.objectsPanel, new Vector2(i < half ? 5f : 200f, self.objectsPanel.size.y - 16f - 35f - 20f * (i % half)), 190f, searchResults[i]));
		}
	}

	private static void On_ObjectsPage_RefreshObjectsPage(On.DevInterface.ObjectsPage.orig_RefreshObjectsPage orig, ObjectsPage self) {
		orig(self);

		objectsPanelOpen = !self.objectsPanel.collapsed;

		if (searchActive == SearchType.OBJECTS) {
			ObjectsSearchPanel(self);
			(self.objectsPanel.subNodes[0] as Button).pos.x = -10000.0f;
			(self.objectsPanel.subNodes[1] as Button).pos.x = -10000.0f;
		} else {
			(self.objectsPanel.subNodes[0] as Button).pos.x = 5.0f;
			(self.objectsPanel.subNodes[1] as Button).pos.x = 105.0f;
		}

		self.objectsPanel.subNodes.Insert(2, new Button(self.owner, "Search", self.objectsPanel, new Vector2(self.objectsPanel.size.x - 100f, self.objectsPanel.size.y - 16f - 5f), 95f, (searchActive == SearchType.OBJECTS) ? "Cancel Search" : "Search"));
		searchLabel = new DevUILabel(self.owner, "Search_Query", self.objectsPanel, new Vector2(5f, self.objectsPanel.size.y - 16f - 5f), 95f, "Query: " + searchQuery);
		self.objectsPanel.subNodes.Insert(3, searchLabel);

		if (searchActive == SearchType.OBJECTS) {
			(self.objectsPanel.subNodes[3] as DevUILabel).pos.x = 5.0f;
		} else {
			(self.objectsPanel.subNodes[3] as DevUILabel).pos.x = -1000.0f;
		}
		
		foreach (DevUINode node in self.objectsPanel.subNodes) {
			node.Refresh();
		}
	}

	private static void On_RainWorldGame_RawUpdate(On.RainWorldGame.orig_RawUpdate orig, RainWorldGame self, float dt) {
		if (self.devUI == null || (self.devUI.activePage is not RoomSettingsPage && searchActive == SearchType.EFFECTS) || (self.devUI.activePage is not ObjectsPage && searchActive == SearchType.OBJECTS)) {
			searchActive = SearchType.NONE;
			searchQuery = "";
		} else if (searchActive != SearchType.NONE) {
			string input = Input.inputString;

			foreach (char c in input) {
				if (c == '\b') {
					searchQuery = searchQuery.Substring(0, Math.Max(searchQuery.Length - 1, 0));
				} else if (c == '\n' || c == '\r') {
				} else if (c != ' ') {
					searchQuery += c;
				}
			}
			
			if (input.Length > 0) {
				searchLabel.Text = "Query: " + searchQuery;
				if (searchActive == SearchType.EFFECTS) (self.devUI.activePage as RoomSettingsPage).RefreshEffectsPage();
				if (searchActive == SearchType.OBJECTS) (self.devUI.activePage as ObjectsPage).RefreshObjectsPage();
			}
		}
		
		orig(self, dt);
	}

	private static bool ShouldBlockInput() {
		if (searchActive == SearchType.NONE)
			return false;

		if (searchActive == SearchType.EFFECTS)
			return effectsPanelOpen;

		if (searchActive == SearchType.OBJECTS)
			return objectsPanelOpen;

		return false;
	}

	private static bool InputGetKey_string(Func<string, bool> orig, string name) {
		bool res = orig(name);

		if (ShouldBlockInput() && name.ToLower() != "escape") {
			res = false;
		}
		return res;
	}

	private static bool InputGetKey_keyCode(Func<KeyCode, bool> orig, KeyCode key) {
		bool res = orig(key);
		if (ShouldBlockInput() && key != KeyCode.Escape) {
			res = false;
		}
		return res;
	}

	private static bool QueryMatches(string type) {
		return type.Contains(searchQuery.ToLower());
	}

	private static void EffectsSearchPanel(RoomSettingsPage self) {
		for (int i = self.effectsPanel.subNodes.Count - 1; i >= 2; i--) {
			self.effectsPanel.subNodes[i].ClearSprites();
			self.effectsPanel.subNodes.RemoveAt(i);
		}

		self.effectsPanel.Title = "EFFECTS SEARCH";

		List<RoomSettings.RoomEffect.Type> searchResults = [];

		foreach (RoomSettings.RoomEffect.Type type in self.effectTypes) {
			if (type == RoomSettings.RoomEffect.Type.None) continue;

			if (QueryMatches(type.value.ToLower())) searchResults.Add(type);
		}

		int half = self.maxObjectsPerPage / 2;
		for (int i = 0; i < self.maxObjectsPerPage; i++) {
			if (i >= searchResults.Count) break;
			self.effectsPanel.subNodes.Add(new AddEffectButton(self.owner, self.effectsPanel, new Vector2(i < half ? 5f : 200f, self.effectsPanel.size.y - 16f - 35f - 20f * (i % half)), 190f, searchResults[i]));
		}
	}

	private static void On_RoomSettingsPage_Signal(On.DevInterface.RoomSettingsPage.orig_Signal orig, RoomSettingsPage self, DevUISignalType type, DevUINode sender, string message) {
		if (type == DevUISignalType.ButtonClick && sender.IDstring == "Search") {
			searchActive = (searchActive == SearchType.NONE) ? SearchType.EFFECTS : SearchType.NONE;
			if (searchActive == SearchType.EFFECTS) {
				self.currObjectsPage = self.totalObjectsPages - 1;
			} else {
				self.currObjectsPage = 0;
				searchQuery = "";
			}
			self.RefreshEffectsPage();

			return;
		}

		orig(self, type, sender, message);
	}

	private static void On_RoomSettingsPage_RefreshEffectsPage(On.DevInterface.RoomSettingsPage.orig_RefreshEffectsPage orig, RoomSettingsPage self) {
		orig(self);

		effectsPanelOpen = !self.effectsPanel.collapsed;

		if (searchActive == SearchType.EFFECTS) {
			EffectsSearchPanel(self);
			(self.effectsPanel.subNodes[0] as Button).pos.x = -10000.0f;
			(self.effectsPanel.subNodes[1] as Button).pos.x = -10000.0f;
		} else {
			(self.effectsPanel.subNodes[0] as Button).pos.x = 5.0f;
			(self.effectsPanel.subNodes[1] as Button).pos.x = 105.0f;
		}

		self.effectsPanel.subNodes.Insert(2, new Button(self.owner, "Search", self.effectsPanel, new Vector2(self.effectsPanel.size.x - 100f, self.effectsPanel.size.y - 16f - 5f), 95f, (searchActive == SearchType.EFFECTS) ? "Cancel Search" : "Search"));
		searchLabel = new DevUILabel(self.owner, "Search_Query", self.effectsPanel, new Vector2(5f, self.effectsPanel.size.y - 16f - 5f), 95f, "Query: " + searchQuery);
		self.effectsPanel.subNodes.Insert(3, searchLabel);

		if (searchActive == SearchType.EFFECTS) {
			(self.effectsPanel.subNodes[3] as DevUILabel).pos.x = 5.0f;
		} else {
			(self.effectsPanel.subNodes[3] as DevUILabel).pos.x = -1000.0f;
		}
		
		foreach (DevUINode node in self.effectsPanel.subNodes) {
			node.Refresh();
		}
	}

	private static void On_DevUI_SwitchPage(On.DevInterface.DevUI.orig_SwitchPage orig, DevUI self, int newPage) {
		orig(self, newPage);

		objectsPanelOpen = false;
		effectsPanelOpen = false;
		searchActive = SearchType.NONE;
	}
}