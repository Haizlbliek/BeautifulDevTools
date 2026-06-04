using DevInterface;
using MonoMod.RuntimeDetour;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace BetterDevTools;

public static class SectionMain {
	private static Color ColorComp = Color.black;
	private static Color ColorMain = Color.black;

	private static string lastRoomName;
	private static int lastRoomScreens;
	private static bool preventCollapseFrame;

	public class DevUINodeExt {
		public List<DevUINode> ancestorNodes = [];
		public int? panelIndex;
		public Color? panelColor;
		public Color? savedPanelColor;
		internal Vector2 moveOffset;
	}
	public static ConditionalWeakTable<DevUINode, DevUINodeExt> DevNodeUICWT { get; } = new();

	public static void Initialize() {
		manualHook = new Hook(typeof(RectangularDevUINode).GetProperty(nameof(RectangularDevUINode.MouseOver), BindingFlags.Public | BindingFlags.Instance).GetGetMethod(), (Func<RectangularDevUINode, bool> orig, RectangularDevUINode self) => {
			if (self is Panel panel) {
				Vector2 size = new(self.size.x, panel.collapsed ? 20f : self.size.y + 20f);
				Vector2 pos = panel.collapsed ? new Vector2(panel.nonCollapsedAbsPos.x, panel.nonCollapsedAbsPos.y + self.size.y) : self.absPos;
				Vector2 mouse = self.owner.mousePos;

				return self.owner != null &&
				mouse.x > pos.x && mouse.x < pos.x + size.x &&
				mouse.y > pos.y && mouse.y < pos.y + size.y;
			}
			return orig(self);
		});
		On.DevInterface.Button.Update += On_Button_Update;
		On.DevInterface.Button.ctor += On_Button_ctor;
		On.DevInterface.DevUILabel.Refresh += On_DevUILabel_Refresh;
		On.DevInterface.DevUINode.ctor += DevUINode_ctor;
		On.DevInterface.DevUINode.Update += On_DevUINode_Update;
		On.DevInterface.DevUINode.ClearSprites += DevUINode_ClearSprites;
		On.DevInterface.DevUILabel.ctor += On_DevUILabel_ctor;
		On.DevInterface.DevUI.Update += On_DevUI_Update;
		On.DevInterface.RoomSettingSlider.Refresh += On_RoomSettingSlider_Refresh;
		On.DevInterface.InheritFromTemplateMenu.Refresh += On_InheritFromTemplateMenu_Refresh;
		On.DevInterface.InheritFromTemplateMenu.Update += On_InheritFromTemplateMenu_Update;
		On.DevInterface.InheritFromTemplateMenu.ctor += On_InheritFromTemplateMenu_ctor;
		On.DevInterface.ArrowButton.ctor += On_ArrowButton_ctor;
		On.DevInterface.ArrowButton.Refresh += On_ArrowButton_Refresh;
		On.DevInterface.ArrowButton.Update += On_ArrowButton_Update;
		On.DevInterface.Slider.SliderNub.ctor += On_SliderNub_ctor;
		On.DevInterface.Slider.SliderNub.Refresh += On_SliderNub_Refresh;
		On.DevInterface.Slider.ctor += On_Slider_ctor;
		On.DevInterface.Slider.Update += On_Slider_Update;
		On.DevInterface.PaletteController.Refresh += On_PaletteController_Refresh;
		On.DevInterface.IntegerControl.ctor += On_IntegerControl_ctor;
		On.DevInterface.TrashBin.ctor += On_TrashBin_ctor;
		On.DevInterface.TrashBin.Refresh += On_TrashBin_Refresh;
		On.DevInterface.PlacedObjectRepresentation.SetColor += On_PlacedObjectRepresentation_SetColor;
		On.DevInterface.RoomSettingsPage.ctor += On_RoomSettingsPage_ctor;
		On.DevInterface.RoomSettingsPage.Signal += On_RoomSettingsPage_Signal;
		On.DevInterface.DialogPage.Update += On_DialogPage_Update;
		On.DevInterface.Panel.Update += On_Panel_Update;
		On.DevInterface.ObjectsPage.RemoveObject += On_ObjectsPage_RemoveObject;
		On.DevInterface.ObjectsPage.Refresh += On_ObjectsPage_Refresh;
		On.DevInterface.DevUI.SwitchPage += On_DevUI_SwitchPage;
		On.DevInterface.AddEffectButton.ctor += On_AddEffectButton_ctor;
		On.DevInterface.Panel.ctor += On_Panel_ctor;
		On.DevInterface.AmbientSoundPanel.Move += On_AmbientSoundPanel_Move;
		On.DevInterface.SoundPage.ctor += On_SoundPage_ctor;
		On.DevInterface.Page.ctor += On_Page_ctor;
		On.DevInterface.Panel.Refresh += On_Panel_Refresh;
	}

	public static void Cleanup() {
		manualHook.Undo();
		On.DevInterface.Button.Update -= On_Button_Update;
		On.DevInterface.Button.ctor -= On_Button_ctor;
		On.DevInterface.DevUILabel.Refresh -= On_DevUILabel_Refresh;
		On.DevInterface.DevUINode.ctor -= DevUINode_ctor;
		On.DevInterface.DevUINode.Update -= On_DevUINode_Update;
		On.DevInterface.DevUINode.ClearSprites -= DevUINode_ClearSprites;
		On.DevInterface.DevUILabel.ctor -= On_DevUILabel_ctor;
		On.DevInterface.DevUI.Update -= On_DevUI_Update;
		On.DevInterface.RoomSettingSlider.Refresh -= On_RoomSettingSlider_Refresh;
		On.DevInterface.InheritFromTemplateMenu.Refresh -= On_InheritFromTemplateMenu_Refresh;
		On.DevInterface.InheritFromTemplateMenu.Update -= On_InheritFromTemplateMenu_Update;
		On.DevInterface.InheritFromTemplateMenu.ctor -= On_InheritFromTemplateMenu_ctor;
		On.DevInterface.ArrowButton.ctor -= On_ArrowButton_ctor;
		On.DevInterface.ArrowButton.Refresh -= On_ArrowButton_Refresh;
		On.DevInterface.ArrowButton.Update -= On_ArrowButton_Update;
		On.DevInterface.Slider.SliderNub.ctor -= On_SliderNub_ctor;
		On.DevInterface.Slider.SliderNub.Refresh -= On_SliderNub_Refresh;
		On.DevInterface.Slider.ctor -= On_Slider_ctor;
		On.DevInterface.Slider.Update -= On_Slider_Update;
		On.DevInterface.PaletteController.Refresh -= On_PaletteController_Refresh;
		On.DevInterface.IntegerControl.ctor -= On_IntegerControl_ctor;
		On.DevInterface.TrashBin.ctor -= On_TrashBin_ctor;
		On.DevInterface.TrashBin.Refresh -= On_TrashBin_Refresh;
		On.DevInterface.PlacedObjectRepresentation.SetColor -= On_PlacedObjectRepresentation_SetColor;
		On.DevInterface.RoomSettingsPage.ctor -= On_RoomSettingsPage_ctor;
		On.DevInterface.RoomSettingsPage.Signal -= On_RoomSettingsPage_Signal;
		On.DevInterface.DialogPage.Update -= On_DialogPage_Update;
		On.DevInterface.Panel.Update -= On_Panel_Update;
		On.DevInterface.ObjectsPage.RemoveObject -= On_ObjectsPage_RemoveObject;
		On.DevInterface.ObjectsPage.Refresh -= On_ObjectsPage_Refresh;
		On.DevInterface.DevUI.SwitchPage -= On_DevUI_SwitchPage;
		On.DevInterface.AddEffectButton.ctor -= On_AddEffectButton_ctor;
		On.DevInterface.Panel.ctor -= On_Panel_ctor;
		On.DevInterface.AmbientSoundPanel.Move -= On_AmbientSoundPanel_Move;
		On.DevInterface.SoundPage.ctor -= On_SoundPage_ctor;
		On.DevInterface.Page.ctor -= On_Page_ctor;
		On.DevInterface.Panel.Refresh -= On_Panel_Refresh;
	}

	private static void On_Page_ctor(On.DevInterface.Page.orig_ctor orig, Page self, DevUI owner, string IDstring, DevUINode parentNode, string name) {
		orig(self, owner, IDstring, parentNode, name);

		(self.subNodes[0] as DevUILabel).pos.y = 100000.0f;
		(self.subNodes[0] as DevUILabel).Refresh();
	}

	private static void On_SoundPage_ctor(On.DevInterface.SoundPage.orig_ctor orig, SoundPage self, DevUI owner, string IDstring, DevUINode parentNode, string name) {
		Panel panel = new Panel(owner, "Sound_Main_Panel", self, new Vector2(105f, 615f), new Vector2(310f, 45f), "SOUND SETTINGS");

		orig(self, owner, IDstring, parentNode, name);
		List<DevUINode> removed = [];

		for (int i = self.subNodes.Count - 1; i >= 0; i--) {
			if (self.subNodes[i] is RoomSettingSlider slider) {
				removed.Add(slider);
				self.subNodes.RemoveAt(i);
				continue;
			}
		}

		foreach (DevUINode node in removed) {
			node.parentNode = panel;
			if (node is PositionedDevUINode positionedNode) {
				positionedNode.pos -= panel.pos;
				positionedNode.pos.x -= 10f;
			}
			panel.subNodes.Add(node);
		}

		panel.pos.y += 5f;
		self.subNodes.Add(panel);
	}

	private static void On_AmbientSoundPanel_Move(On.DevInterface.AmbientSoundPanel.orig_Move orig, AmbientSoundPanel self, Vector2 newPos) {
		orig(self, newPos);

		if (self.subNodes.Count == 0)
			return;

		if (self.sound is SpotSound) {
			(self.subNodes[self.subNodes.Count - 1] as SpotSoundHandle).Update();
		}
		else if (self.sound is DirectionalSound) {
			(self.subNodes[self.subNodes.Count - 1] as DirectionalSoundHandle).Update();
		}
	}

	private static void On_Panel_ctor(On.DevInterface.Panel.orig_ctor orig, Panel self, DevUI owner, string IDstring, DevUINode parentNode, Vector2 pos, Vector2 size, string title) {
		if (self is AmbientSoundPanel) {
			orig(self, owner, IDstring, parentNode, pos, new Vector2(220f, 50f), title);
		}
		else {
			orig(self, owner, IDstring, parentNode, pos, size, title);
		}
	}

	private static void DevUINode_ctor(On.DevInterface.DevUINode.orig_ctor orig, DevUINode self, DevUI owner, string IDstring, DevUINode parentNode) {
		orig(self, owner, IDstring, parentNode);

		DevUINodeExt cwt = DevNodeUICWT.GetOrCreateValue(self);
		if (self.parentNode != null) {
			DevUINode parent = self.parentNode;
			cwt.ancestorNodes.Add(parent);
			while (parent.parentNode != null && parent.parentNode is not Page) {
				parent = parent.parentNode;
				cwt.ancestorNodes.Add(parent);
			}

			if (self is Panel) {
				cwt.panelIndex = lastPanelIndex++;
				cwt.panelColor = Color.black;
			}
		}
	}

	private static bool MouseOverDevUINode(DevUINode self) {
		return self.GetType()?.GetProperty(nameof(RectangularDevUINode.MouseOver), BindingFlags.Instance | BindingFlags.Public)?.GetGetMethod()?.Invoke(self, null) is bool b && b;
	}

	private static bool AnyPanelsAbove(Panel self) {
		return self.owner != null &&
			DevNodeUICWT.TryGetValue(self, out DevUINodeExt panelCWT) &&
			Utils.AnyNode(self.owner.activePage, node => {
				if (node == null || node == self) {
					return false;
				}

				return DevNodeUICWT.TryGetValue(node, out DevUINodeExt nodeCWT) &&
				panelCWT.panelIndex != null && nodeCWT.panelIndex != null &&
				panelCWT.panelIndex < nodeCWT.panelIndex &&
				MouseOverDevUINode(node);
			});
	}

	private static void On_DevUINode_Update(On.DevInterface.DevUINode.orig_Update orig, DevUINode self) {
		DevNodeUICWT.TryGetValue(self, out DevUINodeExt cwt);

		if (self is Panel panel && AnyPanelsAbove(panel)) {
			Utils.OptionalVisitNodes(panel, (n) => {
				if (n is Panel && n != self) {
					n.Update();
					return false;
				}

				return true;
			});
			return;
		}

		orig(self);

		if (self.GetType() == typeof(DevUILabel)) {
			if (self.fSprites.Count == 0 || self.fLabels.Count == 0)
				return;

			self.fSprites[0].alpha = 0.0f;

			if (self.parentNode is EffectPanel.EffectPanelSlider effectSlider) {
				self.fLabels[0].color = Color.Lerp(effectSlider.parentNode.fSprites[0].color, Color.white, 0.5f);
			}
			else if (self.parentNode is AmbientSoundPanel.SoundPanelSlider soundSlider) {
				self.fLabels[0].color = Color.Lerp(soundSlider.parentNode.fSprites[0].color, Color.white, 0.5f);
			}
			else {
				self.fLabels[0].color = Color.Lerp(ColorMain, Color.white, 0.5f);
			}
		}

		if (self is AddEffectButton button) {
			bool has = false;
			if (button.owner.activePage is RoomSettingsPage page) {
				has = page.RoomSettings.GetEffect(button.type) != null;
			}
			button.fSprites[button.fSprites.Count - 1].color = has ? Color.Lerp(ColorMain, Color.white, 0.5f) : Color.Lerp(ColorComp, Color.black, 0.5f);
		}
	}

	private static void DevUINode_ClearSprites(On.DevInterface.DevUINode.orig_ClearSprites orig, DevUINode self) {
		orig(self);

		if (DevNodeUICWT.TryGetValue(self, out _))
			DevNodeUICWT.Remove(self);
	}

	private static void On_DevUILabel_ctor(On.DevInterface.DevUILabel.orig_ctor orig, DevUILabel self, DevUI owner, string IDstring, DevUINode parentNode, Vector2 pos, float width, string text) {
		orig(self, owner, IDstring, parentNode, pos, width, text);

		if (self.fSprites.Count == 0 || self.fLabels.Count == 0)
			return;

		self.fSprites[0].alpha = 0.0f;

		self.fLabels[0].color = Color.Lerp(ColorMain, Color.white, 0.5f);
	}

	private static void On_DevUILabel_Refresh(On.DevInterface.DevUILabel.orig_Refresh orig, DevUILabel self) {
		orig(self);

		if (self is Button) {
			self.MoveSprite(1, self.absPos - Vector2.one);
			self.MoveLabel(0, self.absPos + new Vector2(1, 0));
		}

		if (self is AddEffectButton button) {
			button.MoveSprite(button.fSprites.Count - 1, self.absPos + new Vector2(self.size.x - 6f, self.size.y / 2f));
		}
	}

	private static void On_AddEffectButton_ctor(On.DevInterface.AddEffectButton.orig_ctor orig, AddEffectButton self, DevUI owner, DevUINode parentNode, Vector2 pos, float width, RoomSettings.RoomEffect.Type type) {
		orig(self, owner, parentNode, pos, width, type);

		self.fSprites.Add(new FSprite("Circle20", true) {
			scale = 0.5f,
			color = Color.Lerp(ColorComp, Color.black, 0.5f)
		});

		if (owner != null)
			Futile.stage.AddChild(self.fSprites[self.fSprites.Count - 1]);
	}

	private static void On_DevUI_SwitchPage(On.DevInterface.DevUI.orig_SwitchPage orig, DevUI self, int newPage) {
		lastPanelIndex = 0;
		orig(self, newPage);
		self.activePage.Refresh();
	}

	private static bool cancelObjectsPageRefresh = false;
	private static int lastPanelIndex;
	private static Hook manualHook;

	private static void On_ObjectsPage_Refresh(On.DevInterface.ObjectsPage.orig_Refresh orig, ObjectsPage self) {
		if (cancelObjectsPageRefresh)
			return;

		orig(self);
	}

	private static void On_ObjectsPage_RemoveObject(On.DevInterface.ObjectsPage.orig_RemoveObject orig, ObjectsPage self, PlacedObjectRepresentation objRep) {
		cancelObjectsPageRefresh = true;

		Utils.VisitNodes(objRep, node => {
			node.fSprites.ForEach(x => {
				x?.RemoveFromContainer();
			});

			node.fLabels.ForEach(x => {
				x?.RemoveFromContainer();
			});
		});

		IEnumerator<FieldInfo> enumerator = Utils.SelectNodes(objRep, node => {
			return node.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
		}).OfType<FieldInfo>().GetEnumerator();

		while (enumerator.MoveNext()) {
			FieldInfo field = enumerator.Current;
			try {
				if (field.FieldType?.BaseType != null) {
					if (objRep.owner != null && objRep.owner.room != null) {
						if (field.FieldType.GetInterfaces().Contains(typeof(IDrawable))) {
							RoomCamera.SpriteLeaser currentLeaser = (
								from x in objRep.owner.room.game.cameras[0].spriteLeasers
								where x.drawableObject == field.GetValue(objRep)
								select x
							).FirstOrDefault();

							currentLeaser?.CleanSpritesAndRemove();
						}
					}
				}
			}
			catch (Exception ex) {
				Plugin.Log("Failed to remove object rep:" + ex.ToString());
			}
		}

		orig(self, objRep);

		cancelObjectsPageRefresh = false;
	}

	private static void On_Panel_Update(On.DevInterface.Panel.orig_Update orig, Panel self) {
		orig(self);

		bool panelAbove = AnyPanelsAbove(self);
		if (self.MouseOver && self.owner.mouseClick && !panelAbove) {
			FSprite previous = null;
			FSprite previousprevious = null;
			Utils.VisitNodes(self, node => {
				previous = null;
				previousprevious = null;
				node.fSprites.ForEach(x => {
					x.MoveToFront();
					if (x.sortZ == -1 && previous != null) {
						x.MoveBehindOtherNode(previous);
					}
					if (x.sortZ == -2 && previousprevious != null) {
						x.MoveBehindOtherNode(previousprevious);
					}

					previousprevious = previous;
					previous = x;
				});
				node.fLabels.ForEach(x => {
					x.MoveToFront();
				});

				if (DevNodeUICWT.TryGetValue(node, out DevUINodeExt cwt)) {
					if (cwt.panelIndex != null) {
						cwt.panelIndex = lastPanelIndex++;
					}
				}
			});
		}

		DevNodeUICWT.TryGetValue(self, out DevUINodeExt c);

		if (self.MouseOver && !panelAbove && Input.GetKey(KeyCode.LeftControl)) {
			self.fSprites[0].color = Color.Lerp(ColorComp, c.panelColor.Value, 0.5f);
			if (self.owner.mouseClick) {
				self.dragged = true;
				self.moveOffset = self.nonCollapsedAbsPos - self.owner.mousePos;

				if (Input.GetKey(KeyCode.LeftAlt) &&
					self.parentNode is PlacedObjectRepresentation pObj &&
					DevNodeUICWT.TryGetValue(pObj, out DevUINodeExt cwt)) {
					cwt.moveOffset = pObj.pObj.pos - self.owner.mousePos;
				}
			}

			if (self.dragged) {
				if (Input.GetKey(KeyCode.LeftAlt) &&
					self.parentNode is PlacedObjectRepresentation pObj &&
					DevNodeUICWT.TryGetValue(pObj, out DevUINodeExt cwt)) {
					pObj.pObj.pos = self.owner.mousePos + cwt.moveOffset;
				}
			}
		}
		else if (self.MouseOver && !panelAbove && Input.GetKey(KeyCode.LeftAlt)) {
			self.fSprites[0].color = Color.Lerp(ColorMain, Color.white, 0.5f);
			if (self.owner.mouseClick) {
				self.ToggleCollapse();
				preventCollapseFrame = true;
			}
		}
		else {
			self.fSprites[0].color = c.panelColor.Value;
		}
		c.savedPanelColor = self.fSprites[0].color;
	}

	private static void On_Panel_Refresh(On.DevInterface.Panel.orig_Refresh orig, Panel self) {
		orig(self);

		if (DevNodeUICWT.TryGetValue(self, out DevUINodeExt cwt) && self.fSprites[0].color != cwt.savedPanelColor) {
			cwt.panelColor = self.fSprites[0].color;
		}
	}

	private static void On_DialogPage_Update(On.DevInterface.DialogPage.orig_Update orig, DialogPage self) {
		orig(self);

		self.leftBoundary.color = Color.Lerp(ColorMain, Color.white, 0.5f);
		self.rightBoundary.color = Color.Lerp(ColorMain, Color.white, 0.5f);
	}

	private static void On_RoomSettingsPage_Signal(On.DevInterface.RoomSettingsPage.orig_Signal orig, RoomSettingsPage self, DevUISignalType type, DevUINode sender, string message) {
		orig(self, type, sender, message);

		if (sender.IDstring == "Room_Specific_Script") {
			(sender as Button).Text = self.RoomSettings.roomSpecificScript ? "Room specific script ON" : "Room specific script OFF";
		}
	}

	private static void On_RoomSettingsPage_ctor(On.DevInterface.RoomSettingsPage.orig_ctor orig, RoomSettingsPage self, DevUI owner, string IDstring, DevUINode parentNode, string name) {
		Panel panel = new Panel(owner, "Room_Settings_Panel", self, new Vector2(105f, 355f), new Vector2(310f, 325f), "ROOM SETTINGS");

		orig(self, owner, IDstring, parentNode, name);
		List<DevUINode> removed = [];

		for (int i = self.subNodes.Count - 1; i >= 0; i--) {
			if (self.subNodes[i] is RoomSettingSlider slider) {
				removed.Add(slider);
				self.subNodes.RemoveAt(i);
				continue;
			}
			if (self.subNodes[i] is DangerTypeCycler danger) {
				removed.Add(danger);
				self.subNodes.RemoveAt(i);
				continue;
			}
			if (self.subNodes[i] is Button button && (button.IDstring == "Room_Specific_Script" || button.IDstring == "Wet_Terrain")) {
				if (button.IDstring == "Room_Specific_Script") {
					button.Text = self.RoomSettings.roomSpecificScript ? "Room specific script ON" : "Room specific script OFF";
				}
				removed.Add(button);
				self.subNodes.RemoveAt(i);
				continue;
			}
		}

		foreach (DevUINode node in removed) {
			node.parentNode = panel;
			if (node is PositionedDevUINode positionedNode) {
				positionedNode.pos -= panel.pos;
				positionedNode.pos.x -= 10f;
			}
			panel.subNodes.Add(node);
		}
		panel.pos.y -= 15f;
		self.subNodes.Add(panel);
	}

	private static Color GetColorA(Color col) {
		if (col.r == 0.0f && col.g == 0.0f && col.b == 1.0f) {
			return Color.Lerp(ColorComp, Color.black, 0.5f);
		}
		else if (col.r == 1.0f && col.g == 0.0f && col.b == 0.0f) {
			return Color.Lerp(ColorMain, Color.white, 0.5f);
		}
		else {
			return Color.Lerp(ColorMain, Color.white, 0.5f);
		}
	}

	private static Color GetColorB(Color col) {
		if (col.r == 0.0f && col.g == 0.0f && col.b == 1.0f) {
			return Color.Lerp(ColorComp, Color.black, 0.5f);
		}
		else if (col.r == 1.0f && col.g == 0.0f && col.b == 0.0f) {
			return Color.Lerp(ColorMain, Color.white, 0.5f);
		}
		else {
			return Color.Lerp(ColorComp, Color.black, 0.5f);
		}
	}

	private static void On_PlacedObjectRepresentation_SetColor(On.DevInterface.PlacedObjectRepresentation.orig_SetColor orig, PlacedObjectRepresentation self, Color col) {
		self.fSprites[0].color = GetColorA(col);
		self.fLabels[0].color = GetColorA(col);
	}


	private static void On_TrashBin_Refresh(On.DevInterface.TrashBin.orig_Refresh orig, TrashBin self) {
		orig(self);

		self.MoveLabel(0, self.absPos + new Vector2(20f, self.size.y + 10f));
	}

	private static void On_TrashBin_ctor(On.DevInterface.TrashBin.orig_ctor orig, TrashBin self, DevUI owner, string IDstring, DevUINode parentNode, Vector2 pos) {
		orig(self, owner, IDstring, parentNode, pos);

		self.fLabels[0].alignment = FLabelAlignment.Center;
		self.fLabels[0].color = Color.white;
	}

	private static void On_IntegerControl_ctor(On.DevInterface.IntegerControl.orig_ctor orig, IntegerControl self, DevUI owner, string IDstring, DevUINode parentNode, Vector2 pos, string title) {
		orig(self, owner, IDstring, parentNode, pos, title);

		(self.subNodes[1] as DevUILabel).pos.x = 160f;
		(self.subNodes[1] as DevUILabel).size.x = 16f;
		(self.subNodes[1] as DevUILabel).fLabels[0].alignment = FLabelAlignment.Center;
	}

	private static void On_PaletteController_Refresh(On.DevInterface.PaletteController.orig_Refresh orig, PaletteController self) {
		orig(self);

		self.NumberLabelText = self.NumberLabelText.Replace("<A>", "A").Replace("<T>", "T");
	}

	private static void On_SliderNub_Refresh(On.DevInterface.Slider.SliderNub.orig_Refresh orig, Slider.SliderNub self) {
		orig(self);

		self.MoveSprite(1, self.absPos - Vector2.one);
	}

	private static void On_SliderNub_ctor(On.DevInterface.Slider.SliderNub.orig_ctor orig, Slider.SliderNub self, DevUI owner, string IDstring, DevUINode parentNode) {
		orig(self, owner, IDstring, parentNode);

		self.fSprites.Add(new FSprite("pixel", true) {
			scaleX = self.size.x + 2f,
			scaleY = self.size.y + 2f,
			anchorX = 0f,
			anchorY = 0f,
			sortZ = -1
		});

		if (owner != null) {
			Futile.stage.RemoveChild(self.fSprites[0]);
			Futile.stage.AddChild(self.fSprites[1]);
			Futile.stage.AddChild(self.fSprites[0]);
		}
	}

	private static void Set_Slider_Color(Slider self) {
		self.fSprites[0].alpha = 0.0f;
		Slider.SliderNub nub = self.subNodes.Last() as Slider.SliderNub;

		if (self.parentNode is EffectPanel effectPanel) {
			self.fSprites[1].alpha = 1.0f;
			self.fSprites[1].color = Color.Lerp(effectPanel.fSprites[0].color, Color.white, 0.5f);

			if (nub.MouseOver) {
				nub.fSprites[0].alpha = 1.0f;
				nub.fSprites[0].color = Color.Lerp(effectPanel.fSprites[0].color, Color.white, 0.5f);
				nub.fSprites[1].alpha = 1.0f;
				nub.fSprites[1].color = Color.Lerp(effectPanel.fSprites[0].color, Color.white, 0.5f);
			}
			else {
				nub.fSprites[0].alpha = 1.0f;
				nub.fSprites[0].color = effectPanel.fSprites[0].color;
				nub.fSprites[1].alpha = 1.0f;
				nub.fSprites[1].color = Color.Lerp(effectPanel.fSprites[0].color, Color.white, 0.5f);
			}
		}
		else if (self.parentNode is AmbientSoundPanel soundPanel) {
			self.fSprites[1].alpha = 1.0f;
			self.fSprites[1].color = Color.Lerp(soundPanel.fSprites[0].color, Color.white, 0.5f);

			if (nub.MouseOver) {
				nub.fSprites[0].alpha = 1.0f;
				nub.fSprites[0].color = Color.Lerp(soundPanel.fSprites[0].color, Color.white, 0.5f);
				nub.fSprites[1].alpha = 1.0f;
				nub.fSprites[1].color = Color.Lerp(soundPanel.fSprites[0].color, Color.white, 0.5f);
			}
			else {
				nub.fSprites[0].alpha = 1.0f;
				nub.fSprites[0].color = soundPanel.fSprites[0].color;
				nub.fSprites[1].alpha = 1.0f;
				nub.fSprites[1].color = Color.Lerp(soundPanel.fSprites[0].color, Color.white, 0.5f);
			}
		}
		else {
			self.fSprites[1].alpha = 1.0f;
			self.fSprites[1].color = Color.Lerp(ColorMain, Color.white, 0.5f);

			if (nub.MouseOver) {
				nub.fSprites[0].alpha = 1.0f;
				nub.fSprites[0].color = Color.Lerp(ColorMain, Color.white, 0.5f);
				nub.fSprites[1].alpha = 1.0f;
				nub.fSprites[1].color = Color.Lerp(ColorMain, Color.white, 0.5f);
			}
			else {
				nub.fSprites[0].alpha = 1.0f;
				nub.fSprites[0].color = Color.Lerp(ColorComp, Color.black, 0.5f);
				nub.fSprites[1].alpha = 1.0f;
				nub.fSprites[1].color = Color.Lerp(ColorMain, Color.white, 0.5f);
			}
		}
	}

	private static void On_Slider_ctor(On.DevInterface.Slider.orig_ctor orig, Slider self, DevUI owner, string IDstring, DevUINode parentNode, Vector2 pos, string title, bool inheritButton, float titleWidth) {
		if (self is AmbientSoundPanel.SoundPanelSlider) {
			titleWidth += 50f;
		}
		orig(self, owner, IDstring, parentNode, pos, title, inheritButton, titleWidth);

		(self.subNodes[1] as DevUILabel).pos.x = self.titleWidth + (inheritButton ? 9f + 42f : 9f + 16f);
		(self.subNodes[1] as DevUILabel).fLabels[0].alignment = FLabelAlignment.Right;

		Set_Slider_Color(self);
	}

	private static void On_Slider_Update(On.DevInterface.Slider.orig_Update orig, Slider self) {
		Slider.SliderNub nub = self.subNodes[self.inheritButton ? 3 : 2] as Slider.SliderNub;
		orig(self);

		if ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && self.owner != null && nub.held) {
			self.NubDragged(Custom.InverseLerpUnclamped(self.absPos.x + self.SliderStartCoord, self.absPos.x + self.SliderStartCoord + 92f, self.owner.mousePos.x + nub.mousePosOffset));
		}

		Set_Slider_Color(self);
	}

	private static void Set_ArrowButton_Color(ArrowButton self) {
		Color colorA = Color.Lerp(ColorMain, Color.white, 0.5f);
		Color colorB = Color.Lerp(ColorComp, Color.black, 0.5f);

		if (self.MouseOver) {
			colorA = Color.Lerp(ColorComp, Color.black, 0.5f);
			colorB = Color.Lerp(ColorMain, Color.white, 0.5f);
		}

		self.fSprites[0].color = colorB;
		self.fSprites[1].color = colorA;
		self.fSprites[2].color = colorA;
	}

	private static void On_ArrowButton_Update(On.DevInterface.ArrowButton.orig_Update orig, ArrowButton self) {
		orig(self);

		Set_ArrowButton_Color(self);
	}

	private static void On_ArrowButton_Refresh(On.DevInterface.ArrowButton.orig_Refresh orig, ArrowButton self) {
		orig(self);

		self.MoveSprite(2, self.absPos - Vector2.one);
	}

	private static void On_ArrowButton_ctor(On.DevInterface.ArrowButton.orig_ctor orig, ArrowButton self, DevUI owner, string IDstring, DevUINode parentNode, Vector2 pos, float rotation) {
		orig(self, owner, IDstring, parentNode, pos, rotation);

		self.fSprites[0].alpha = 1.0f;
		self.fSprites.Add(new FSprite("pixel", true) {
			scaleX = 18f,
			scaleY = 18f,
			anchorX = 0f,
			anchorY = 0f,
			color = Color.green,
			alpha = 1.0f,
			sortZ = -2
		});

		Futile.stage.RemoveChild(self.fSprites[0]);
		Futile.stage.RemoveChild(self.fSprites[1]);
		Futile.stage.AddChild(self.fSprites[2]);
		Futile.stage.AddChild(self.fSprites[0]);
		Futile.stage.AddChild(self.fSprites[1]);

		Set_ArrowButton_Color(self);
	}

	private static void Set_InheritFromTemplateMenu_Colors(InheritFromTemplateMenu self) {
		for (int i = 2; i < self.subNodes.Count; i++) {
			if (self.subNodes[i] is not MouseOverSwitchColorLabel label)
				continue;
			if (label.fSprites.Count == 1)
				return;

			label.colorA = Color.Lerp(ColorComp, Color.black, 0.5f);
			label.colorB = ColorMain;
			label.fSprites[1].color = Color.Lerp(ColorMain, Color.white, 0.5f);
		}

		(self.subNodes[1] as Arrow).fSprites[0].color = Color.Lerp(ColorMain, Color.white, 0.5f);

		int num = 1;
		if (self.RoomSettings.parent != null && !self.RoomSettings.parent.isAncestor) {
			string b = Regex.Split(self.RoomSettings.parent.name, "_")[2];

			for (int j = 3; j < self.subNodes.Count; j++) {
				if (Regex.Split((self.subNodes[j] as MouseOverSwitchColorLabel).Text, " - ")[1] == b) {
					num = j - 1;
					break;
				}
			}
		}

		(self.subNodes[1] as Arrow).Move(new Vector2(5f, (num * -20f) + 3f));
		(self.subNodes[num + 1] as MouseOverSwitchColorLabel).colorB = Color.Lerp(ColorMain, Color.white, 0.5f);
	}

	private static void On_InheritFromTemplateMenu_Refresh(On.DevInterface.InheritFromTemplateMenu.orig_Refresh orig, InheritFromTemplateMenu self) {
		orig(self);

		Set_InheritFromTemplateMenu_Colors(self);
	}

	private static void On_InheritFromTemplateMenu_Update(On.DevInterface.InheritFromTemplateMenu.orig_Update orig, InheritFromTemplateMenu self) {
		orig(self);

		Set_InheritFromTemplateMenu_Colors(self);
	}

	private static void On_InheritFromTemplateMenu_ctor(On.DevInterface.InheritFromTemplateMenu.orig_ctor orig, InheritFromTemplateMenu self, DevUI owner, string IDstring, DevUINode parentNode, Vector2 pos, Vector2 size) {
		orig(self, owner, IDstring, parentNode, pos, size);

		float y = 1f;
		foreach (DevUINode node in self.subNodes) {
			if (node is not MouseOverSwitchColorLabel label)
				continue;

			label.fSprites.Add(new FSprite("pixel", true) {
				scaleX = 103f,
				scaleY = 19f,
				anchorX = 0f,
				anchorY = 0f,
				color = Color.green,
				alpha = 1.0f,
				x = self.pos.x + 20f - 1f,
				y = self.pos.y - 20f * y - 1f,
				sortZ = -1
			});

			label.fSprites[0].alpha = 1.0f;

			Futile.stage.RemoveChild(label.fSprites[0]);
			Futile.stage.RemoveChild(label.fLabels[0]);
			Futile.stage.AddChild(label.fSprites[1]);
			Futile.stage.AddChild(label.fSprites[0]);
			Futile.stage.AddChild(label.fLabels[0]);

			y += 1f;
		}

		self.Refresh();
	}

	private static void On_RoomSettingSlider_Refresh(On.DevInterface.RoomSettingSlider.orig_Refresh orig, RoomSettingSlider self) {
		orig(self);

		self.NumberText = self.NumberText.Replace("<A>", "A").Replace("<T>", "T");
	}

	private static void On_DevUI_Update(On.DevInterface.DevUI.orig_Update orig, DevUI self) {
		ColorMain = self.game.cameras[0].paletteTexture.GetPixel(29, 5);
		ColorComp = self.game.cameras[0].paletteTexture.GetPixel(11, 5);

		if (lastRoomName == "")
			lastRoomName = self.room.abstractRoom.name;

		orig(self);

		if (self.room.abstractRoom.name != lastRoomName) {
			if (self.activePage is RoomSettingsPage && lastRoomScreens != self.room.cameraPositions.Count()) {
				self.SwitchPage(0);
			}
			else {
				self.activePage.Refresh();
			}
			lastRoomName = self.room.abstractRoom.name;
		}

		lastRoomScreens = self.room.cameraPositions.Count();

		if (preventCollapseFrame) {
			preventCollapseFrame = false;
			return;
		}

		bool panelAbove = Utils.AnyNode(self.activePage, node => {
			return node is RectangularDevUINode n && n.MouseOver;
		});
		if (self.mouseClick && !panelAbove && Input.GetKey(KeyCode.LeftAlt)) {
			bool collapseAll = Utils.AnyNode(self.activePage, node => {
				return node is Panel panel && !panel.collapsed;
			});

			Utils.VisitNodes(self.activePage, node => {
				if (node is Panel panel) {
					if (panel.collapsed != collapseAll) {
						panel.ToggleCollapse();
					}
				}
			});

			if (self.activePage is ObjectsPage objectsPage) {
				objectsPage.collapseAll = collapseAll;
			}
		}
	}

	private static void Update_Button_Colors(Button self, bool forceNoHover) {
		Color lastA = self.colorA;
		Color lastB = self.colorB;

		if (self.colorA == Color.white) {
			self.colorA = Color.Lerp(ColorComp, Color.black, 0.5f);
		}

		if (self.colorB == Color.red || self.colorB == Color.blue) {
			self.colorB = Color.Lerp(ColorMain, Color.white, 0.5f);
		}

		self.colorA.a = 1.0f;
		self.colorB.a = 1.0f;

		self.spriteColor = self.MouseOver && !forceNoHover ? self.colorB : self.colorA;
		self.textColor = self.MouseOver && !forceNoHover ? self.colorA : self.colorB;

		if (self.fSprites.Count == 0 || self.fLabels.Count == 0)
			return;

		self.fSprites[0].color = self.spriteColor;
		self.fLabels[0].color = self.textColor;
		self.fLabels[0].alpha = 1.0f;
		self.fSprites[1].color = self.textColor;

		self.colorA = lastA;
		self.colorB = lastB;
	}

	private static void On_Button_ctor(On.DevInterface.Button.orig_ctor orig, Button self, DevUI owner, string IDstring, DevUINode parentNode, Vector2 pos, float width, string text) {
		orig(self, owner, IDstring, parentNode, pos, width, text);

		self.fSprites[0].alpha = 1.0f;

		self.fSprites.Add(new FSprite("pixel", true) {
			scaleX = width + 2f,
			scaleY = 18f,
			anchorX = 0f,
			anchorY = 0f,
			color = Color.green,
			alpha = 1.0f,
			sortZ = -1
		});

		Futile.stage.RemoveChild(self.fSprites[0]);
		Futile.stage.RemoveChild(self.fLabels[0]);
		Futile.stage.AddChild(self.fSprites[1]);
		Futile.stage.AddChild(self.fSprites[0]);
		Futile.stage.AddChild(self.fLabels[0]);

		Update_Button_Colors(self, false);
	}

	private static void On_Button_Update(On.DevInterface.Button.orig_Update orig, Button self) {
		if (self is SwitchPageButton && self.parentNode != null && Utils.AnyNode(self.parentNode, node => node is not SwitchPageButton && MouseOverDevUINode(node))) {
			Update_Button_Colors(self, true);
			return;
		}
		orig(self);

		Update_Button_Colors(self, false);
	}
}