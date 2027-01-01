# HotdRemake_ArcadePlugin
<p align="center">
  <img align="left" width="400" height="313" src="https://user-images.githubusercontent.com/22789681/214518475-abdb73e4-1777-47fa-9b73-dc1bb0a9058c.png">
  <img  width="400" height="313" src="https://user-images.githubusercontent.com/22789681/214518483-9a0864ca-9ff9-4733-880d-0a231f972661.png">
</p>  
Arcade Plugin for "House Of The Dead : Remake" game on Windows  
This UNITY plugin will modify the game in order to make it as close as possible from the original game arcade version.
<br>
<br>

## Compatibility
So far the plugin has been tested with both initial (April 2022) and updated v1.1.3 (Jully 2022) versions of STEAM and GOG releases.  
<br>  

## Installation
Unzip the plugin content to the base directory of the game, where the file `The House of the Dead Remake.exe` is located.  
Please remove any other installed plugin (ex: old Mystery Wizard plugin for multiplayer with first versions of the game).  
<br>
## Configuration
Run the `ArcadeMod_Config.exe` tool to setup the game options as you want.  
This config tool has all the inner options of the game, plus some custom ones related to the arcade way of playing it.  
<br>
Choosing `SINGLE PLAYER` in the `Input Type` option, will make the game playable with either a mouse or a lightgun but there will be no P2 gun controls.  
Choosing `MULTIPLAYER` in the `Input Type` option, will enable P2 controls but DemulShooter will have to be used. Single mouse won't work.  
<br>
## Sinden recoil TCP server
The July 2022 plugin build disables a player's trigger recoil when their weapon reaches zero ammo and re-enables it when ammo is available. Start the Sinden recoil TCP server before launching the game; the plugin connects to `127.0.0.1:13000` and sends `1K0`/`2K0` to disable or `1K1`/`2K1` to enable trigger recoil. The integration can be turned on or off, and the port changed, on the `Sinden Lightgun` tab of the config tool (`SindenEnabled` and `SindenTcpPort` in `ArcadeMod_Config.ini`; defaults `0` (disabled) and `13000`). The port must match the Sinden software's TCP server port. Port `8000` is a different connection, used by Sinden to receive MAME/DemulShooter recoil outputs. The server handles one client at a time, so do not use the Sinden test message box while playing: it stays connected and blocks the plugin until Sinden is restarted. The log reports `command confirmed` when Sinden has processed a command.
<br>
## Play
Use the following keyboard keys to play the game :  
`1`	-	P1 Start  
`2`	-	P2 Start  
`5` - 	Coins   
<br>
Then either use the mouse/lightgun only or DemulShooter, according to your controls settings in the config tool.  
<br>
## Uninstall
Simply remove dll file located in the `BepInex\plugin\` folder of your game to play the original game as before.  
<br>  
## Known issues  
- The game may crash the first time it is run after a change in the resolution/screemode setting. Usually, after this first and only crash, the game is running fine with updated graphics.
