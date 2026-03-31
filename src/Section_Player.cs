using RWCustom;
using UnityEngine;

namespace BetterDevTools {
	class Section_Player {
		static bool origDevTools = false;

		public static void Initialize() {
			On.Player.checkInput += On_Player_checkInput;
			On.Player.UpdateMSC += On_Player_UpdateMSC;
			On.Player.ProcessDebugInputs += On_Player_ProcessDebugInputs;
			On.RainWorldGame.RestartGame += On_RainWorldGame_RestartGame;
		}

		public static void Cleanup() {
			On.Player.checkInput -= On_Player_checkInput;
			On.Player.UpdateMSC -= On_Player_UpdateMSC;
			On.Player.ProcessDebugInputs -= On_Player_ProcessDebugInputs;
			On.RainWorldGame.RestartGame -= On_RainWorldGame_RestartGame;
		}

		private static void On_RainWorldGame_RestartGame(On.RainWorldGame.orig_RestartGame orig, RainWorldGame self) {
			if (self.manager.upcomingProcess != null) return;

			orig(self);

			self.devToolsActive = false;
			self.cameras[0].virtualMicrophone.visualize = false;
		}

		private static void On_Player_ProcessDebugInputs(On.Player.orig_ProcessDebugInputs orig, Player self) {
			if (self.room == null || !self.room.game.devToolsActive) return;
			
			bool canTeleport = self.room.game.cameras[0].room == self.room || !ModManager.CoopAvailable;
			if (Input.GetKey("v") && canTeleport) {
				if (self.tongue != null) {
					self.tongue.resetRopeLength();
					self.tongue.mode = Player.Tongue.Mode.Retracted;
					self.tongue.rope.Reset();
				}
				Vector2 mousePos = (new Vector2(Futile.mousePosition.x, Futile.mousePosition.y) + self.room.game.cameras[0].pos) * (RoomCamera.doubleZoomMode ? 0.5f : 1f);
				for (int i = 0; i < 2; i++) {
					self.bodyChunks[i].vel = Vector2.zero;
					self.bodyChunks[i].lastLastPos = mousePos;
					self.bodyChunks[i].lastPos = mousePos;
					self.bodyChunks[i].pos = mousePos;
				}
				self.bodyChunks[1].pos.y -= 8.0f;
			} else if (Input.GetKey("w") && canTeleport) {
				Vector2 mousePos = new Vector2(Futile.mousePosition.x, Futile.mousePosition.y) + self.room.game.cameras[0].pos;

				self.bodyChunks[1].vel += Custom.DirVec(self.bodyChunks[1].pos, mousePos) * 7f;
			}

			orig(self);
		}

		private static void On_Player_UpdateMSC(On.Player.orig_UpdateMSC orig, Player self) {
			self.room.game.devToolsActive = origDevTools;

			orig(self);
		}

		private static void On_Player_checkInput(On.Player.orig_checkInput orig, Player self) {
			orig(self);

			origDevTools = self.room.game.devToolsActive;
			self.room.game.devToolsActive = false;
		}
	}
}