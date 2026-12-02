@echo off
setlocal
set "ROOT=%~dp0"
set "GAME=C:\Program Files (x86)\Steam\steamapps\common\RimWorld"
set "MODS=%GAME%\Mods"
set "MANAGED=%GAME%\RimWorldWin64_Data\Managed"
set "MO=%MODS%\ManaOdyssey"
set "VPE=%MODS%\VanillaPsycastsExpanded"
set "VEF=%MODS%\VanillaExpandedFramework"
set "PROJECT=%ROOT%Source\ManaOdysseyShadowMonarchCompat\ManaOdysseyShadowMonarchCompat.csproj"

echo Checking RimWorld and mod assemblies...
if not exist "%MANAGED%\Assembly-CSharp.dll" goto missing
if not exist "%MODS%\Harmony\Current\Assemblies\0Harmony.dll" goto missing
if not exist "%MO%\Assemblies\AManaOdyssey.dll" goto missing
if not exist "%VPE%\1.7\Assemblies\VanillaPsycastsExpanded.dll" goto missing
if not exist "%VEF%\1.7\Assemblies\VEF.dll" goto missing

echo Building compatibility mod...
dotnet build "%PROJECT%" -c Release /p:RimWorldManagedPath="%MANAGED%" /p:ModsPath="%MODS%" /p:ManaOdysseyPath="%MO%" /p:VPEPath="%VPE%" /p:VEFPath="%VEF%"
if errorlevel 1 goto failed

echo.
echo Build finished. Check 1.7\Assemblies for ManaOdysseyShadowMonarchCompat.dll
pause
exit /b 0

:missing
echo.
echo One or more required DLL files were not found.
echo Check that Mana Odyssey, Harmony, VPE, and Vanilla Expanded Framework are installed.
echo If your mod folders have different names, tell me what they are.
pause
exit /b 1

:failed
echo.
echo Build failed. Copy the full error text and send it to ChatGPT.
pause
exit /b 1
