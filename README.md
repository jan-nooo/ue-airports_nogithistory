# Custom Vertiport Environment with ProjectAirSim
Visit the [Project AirSim Documentation](https://github.com/iamaisim/ProjectAirSim/blob/main/docs/use_plugin.md) on how to use the ProjecAirSim(PAS) Plugin in Custom Environments. For rebuilding the Plugin from Source, visit [Build From Source as a Developer](https://github.com/iamaisim/ProjectAirSim/blob/main/docs/development/use_source.md).

## Scene Structure
- `Original_DemoMap` worked with UE4 in a previous Project, not tested
- Windows only scenes:
  - `Research_Vertiport_old` is a twin of the real setup of Cochstedt-Modelstadt 
    - One marker at the center (but offset) of the Vertiports
    - Four markers outside of the TLOF area (yellow painted area)
  - `Research_Vertiport_Advanced`which follows the guidelines of EASA based on a internally discussed Marker Setup (documented in OneNote "Marker Setup  - EASA Regulation").
  - `Research_Vertiport_ErrorModel` used for generating datasets for analysis and ErrorModel development
  - `UrbanArea_Cesium_LRZ` which displays an Urban area around LRZ at Campus Garching. (same as the `CAVE_Cesium_LRZ` scene just without the CAVE_Setup folder)
- CAVE only scenes:
  - `CAVE_Vertiport` which has a basic vertiport setup and can be build for Linux / run on the CAVE
  - `CAVE_Cesium_Cochstedt` which has the basic vertiport setup placed on the Cochstedt airport; on a different location
  - `CAVE_Cesium_Variable` which has two vertiports and a Cesium map at DLR Oberpfaffenhofen which can be changed in the Editor to visit different locations without altering the setup of other scenes.
  - `CAVE_Cesium_LRZ` which is the primary visualization of 3D tiles in the area around LRZ at Campus Garching.

# UE5 Windows Setup
- Install UE 5.6.1 through EpicGames
- Download [Build Tools](https://visualstudio.microsoft.com/downloads/?q=build+tools) with the `vs_BuildTools.exe` installer in this repo and do the first install
<!-- Alternatively: scroll down to `All Downloads -> Tools for Visual Studio -> Build Tools for Visual Studio 2022`, press download (needs to be 2022, 2026 does not support the Old `VC.14.37.17.7` Compiler and `14.37.32822` CompilerVersion (BuildConfiguration.xml) for UE5.2) -->
- Modify the installation with the `VSConfig BuildTools2022.vsconfig` file for a propper setup for UE5.2; pay attention to the UE version and the MSVC compiler/build tools version are compatible (`MSVC 14.38(.33145)` Compiler for UE5.6)
- install Marketplace Plugins [EditorCamera, CesiumforUnreal]
- open `AirportUE52.uproject`, it will work, just takes a some time ~5-10 min (possibly without notification; monitor "Microsoft&reg; C-C++ Compiler Driver" process to see if it is starting)


The `Plugins` folder is copied into git from the ProjectAirSim build `packages\projectairsim_ue_plugin` or prebuild (Linux + Windows) from the DLR-Network drive.

# UE5 Linux Setup - Packaged for CAVE
- When installing UE 5.6 select Linux support (when starting build ignore "sdk not properly installed")
- install cross compile clang 18.1.0 from (https://dev.epicgames.com/documentation/en-us/unreal-engine/linux-development-requirements-for-unreal-engine?application_version=5.6)
- from folder `Engine/Source/Runtime/Renderer` copy/cut `/Internal` to `/Private`
- with multiple Cross compile versions installed: set enironment variable with `$env:LINUX_MULTIARCH_ROOT=C:\UnrealToolchains\v25_clang-18.1.0-rockylinux8` (check with `echo $env:LINUX_MULTIARCH_ROOT`)
- add Linux support for Cesium (2.22.1) from (https://github.com/CesiumGS/cesium-unreal/releases); copy `/Binaries/Linux` and `/Intermediates/Build/Linux` folders to `C:\Program Files\Epic Games\UE_5.6\Engine\Plugins\Marketplace\Cesiumfo[...]\...`
- select Platforms/Linux and Package Project for Development

## Problems during CAVE Setup
- Needed to change ndisplay config/launch command to force a specific DisplayClusterEngine ([UE Forum Information](https://forums.unrealengine.com/t/ndisplay-not-working-in-shipping-build-but-works-in-development/2396104/14))
- This error, can be fixed by duplicating `Plugins\ProjectAirSim\SimLibs\shared_libs\libonnxruntime.so.1.12.1` and replacing `libonnxruntime.so` with it:
```
UATHelper: Packaging (Linux): [1/2] Link (lld) AirportUE52
UATHelper: Packaging (Linux): ld.lld: error: cannot open C:/Users/Jan_PC/Documents/MasterThesisCAVE/ue-airports/Plugins/ProjectAirSim/SimLibs/shared_libs\libonnxruntime.so: unknown error
UATHelper: Packaging (Linux): clang++: error: linker command failed with exit code 1 (use -v to see invocation)
```
- if an error occurs because of duplicate headers in `Engine/Source/Runtime/Renderer` the copied files need to be deleted from the `/Internal` folder

# Rebuild ProjectAirSim Plugin
- clone the modified ProjectAirsim repository [DLR-Custom-ProjectAirsim](https://gitlab.dlr.de/kn-nav-aug/students/projectairsim-dlr) and use the branch `dlr-custom-project`
    <!-- - or the [Original ProjectAirsim](https://github.com/iamaisim/ProjectAirSim) and follow their setup procedure [Documentation](https://iamaisim.github.io/ProjectAirSim/development/use_source.html#initial-developer-setup) -->

## Windows Build
- Download `Build Tools` and the correct Compiler Version as mentioned above
- search for `x64 Native Tools Command Prompt for VS 2022` in the Windows search bar and open it
- set UE_ROOT env variable with  `setx UE_ROOT 'C:\Program Files\Epic Games\UE_5.6'` (the standard installation path) and check with `echo %UE_ROOT%`
- navigate into Plugin repository on your drive: e.g. `cd C:\Users\Jan_PC\Documents\MasterThesisCAVE\projectairsim-dlr`
- `build clean` and `build package_plugin` builds the entire UE plugins and python client
- just copy from `\ProjectAirSim\packages\projectairsim_ue_plugin\` into Plugins folder of this project
- open UEProject (.uproject)


## Linux Build
- install WSL Ubuntu 22.04 (not 24.04 very important for correct dependency builds) `wsl --update` and `wsl --install -d Ubuntu-22.04`, then restart pc before opening Ubuntu
- navigate to repo location e.g. `cd ../../mnt/c/Users/Jan_PC/Documents/MasterThesisCAVE/projectairsim-dlr`
- run setup command `./setup_linux_dev_tools.sh`
- IMPORTANT: set UE_ROOT e.g. `export UE_ROOT='/mnt/c/UnrealToolchains/Linux_Unreal_Engine_5.2.0'` and check with `printenv UE_ROOT`. Have Linux_Unreal_Engine_5.2.0.zip installed (https://www.unrealengine.com/en-US/linux), since the UE toolchain should always be build against, also when just building simlibs
- `./build.sh clean` and build simlibs with `./build.sh package_simlibs`
- just copy into build windows plugin and skip overwriting files, still able to do Windows builds
- the simlibs do not change during plugin changes, so it only needs to be done once, and the plugin can we changed and rebuild on windows only

## Problems when building ProjectAirSim
- Resetup ProjectAirsim Python client library if python plugin api was changed (How to resetup in [airsim-data-generation Repository](https://gitlab.dlr.de/kn-nav-aug/students/airsim-data-generation/README.md))
- correct version of the VSBuildTools needs to be installed for the UE version used; For UE5.2 use information from [Github Issue](https://github.com/iamaisim/ProjectAirSim/issues/20).
- check all possible paths for modified Build Configuration file for UE (https://dev.epicgames.com/documentation/en-us/unreal-engine/build-configuration-for-unreal-engine)
- try this in `x64 Native Tools Command Prompt for VS 2022`, if multiple versions are installed: `"C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\VC\Auxiliary\Build\vcvars64.bat" -vcvars_ver=14.38.33145`
- with cmake versions occur, identify the error file and change change to 3.10 or higher `cmake_minimum_required(VERSION 3.10)`
- building against `Linux_Unreal_Engine_5.6.0` results in errors use 5.2.0 instead

# Other Documentation

Make sure the correct controller "Wireless Gamepad F710" is recognized (in Linux with the command `lsusb`) and try different USB ports e.g. 2.0.

## On CAVE
Currently Lumen is enabled (as Global Illumination and Reflection technique) and this leads to ~23 fps in the small `CAVE_Vertiport` scene. When disabled it rises to ~30 fps. No strong visual difference noticed.
For Debugging the CAVE mode different setups in PilotView Actor Construction, Event Listener and WDGPilotView Tick needs to be made. Distinguishable by `WithEditor` (`isPackagedFor Distribution` does not work)

## Broken or Noisy Shadows
The noisy shadows are caused by a poor Anti-Aliasing Method, use TAA in ProjectSettings to fix this.
The broken shadows and square artefacts in the images are caused by a PagePool Overflow of the Virtual Shadow Maps. Disable them in the Project Settings or set `r.Shadow.Virtual.Enable=0`.
If the noisy still occurs change the Scalability Settings in the Editor to `Cinematic`, that may resolve the issue as well.
The Lumen Global Illumination Feature will still work.

## Cesium
For Google Photorealistic 3D Tiles set `Ignore KHR_materials_unlit` that UE shadows work on the environment.
Wait for Cesium to load most of the scene with high details, the drone collision at the spawn with the low resolution environments leads to it getting stuck.
It might happen that a Cesium tile request fails due to a timeout with tile.googleapis.com. Because of that a rendernode in the CAVE crashes, then just restart the UE project.
There is a free quota of 1000 root tiles/month for Google Photorealistic 3D Tiles ([Pricing Plans Cesium](https://cesium.com/platform/cesium-ion/pricing/)). This means that for every standalone application launch it will exhaust 1 root tile (for a CAVE launch it will be 1 for each node = 6 per launch). In the UE editor you can switch scenes and enter play mode as often as you like, only a Editor restart exhausts a new root tile.

## PAS
Using vr-mode and PlayerStart can lead to some odd movement behaviour, including position offset and missing rotation.
