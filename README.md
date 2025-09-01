# OU2-Civ-Spawn-Tuner
Let's you change how quickly civs spawn.

## Requirements
- BepInEx 5 x64 (Mono). Download from the official BepInEx releases. https://github.com/bepinex/bepinex/releases

## Install
1. Extract the BepInEx zip into the game folder (next to the exe). Run the game once.
2. Extract **this mod’s zip** into the plugins location so that:
   - BepInEx/plugins/CivSpawnTuner/SpawnTuner.dll exists
3. Run the game. Check `BepInEx/LogOutput.log` for “Loading [OU2 Civ Spawn Tuner 1.0.0]”. After the first launch with the plugin installed you can find the created config in BepInEx/config/ou2.civspawntuner.cfg if you want to change the speed value. Vanilla values are 80,000 at 1x multiplier. Default for mod is 5000 at 3x multiplier.
## Configure
Edit `BepInEx/config/ou2.civspawntuner.cfg`:
