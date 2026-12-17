NIKOLOZ: THE LAST ROAD HOME — Unity Android starter

This is a small playable starter project, NOT a finished GTA-sized game.
Unity version: 2022.3.20f1.
The scene is generated at runtime. Current prototype includes a village, basic third-person movement, a blue car prop and NPC placeholders.

GITHUB BUILD
1. Create a new GitHub repository.
2. Upload the CONTENTS of this folder (including the hidden .github folder).
3. In repository Settings > Secrets and variables > Actions, add:
   UNITY_LICENSE = your Unity Personal license .ulf contents (required by GameCI).
4. Open Actions and run "Build Android APK" (or push to main).
5. Download the artifact named Nikoloz-Android-APK from the completed workflow.
6. Transfer the APK to your GPD XD Plus by USB, Bluetooth, or cloud storage and install it.

If your Unity license is not activated/exported, the cloud build will fail.
This starter is not yet a polished 1 GB open-world game; it is a foundation to test on device.
Controls: WASD / arrow keys with a keyboard. A proper handheld touch/controller UI still needs to be added.
