$ErrorActionPreference = "Stop"
$game = "C:\Program Files (x86)\Steam\steamapps\common\RimWorld"
$localMods = Join-Path $game "Mods"
$workshop = "C:\Program Files (x86)\Steam\steamapps\workshop\content\294100"
$project = Join-Path $PSScriptRoot "Source\ManaOdysseyShadowMonarchCompat\ManaOdysseyShadowMonarchCompat.csproj"

$managedCandidates = @($game, (Join-Path $game "RimWorldWin64_Data\Managed"))
$managed = $managedCandidates | Where-Object {
    Test-Path (Join-Path $_ "Assembly-CSharp.dll")
} | Select-Object -First 1

function Find-ModDll([string]$name) {
    $roots = @($localMods, $workshop) | Where-Object { Test-Path $_ }
    foreach ($root in $roots) {
        $found = Get-ChildItem -Path $root -Filter $name -File -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($found) { return $found.FullName }
    }
    throw "Could not find $name. Check that the required mod is installed."
}

Write-Host "Finding your installed mod files..."
if (!$managed) { throw "Could not find Assembly-CSharp.dll in the RimWorld game folder or its Managed folder." }

$unityDll = Get-ChildItem -Path $managed -Filter "UnityEngine.CoreModule.dll" -File -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1
if (!$unityDll) { throw "Could not find UnityEngine.CoreModule.dll. Send this message to ChatGPT." }

Write-Host "Found RimWorld assemblies in: $managed"
Write-Host "Found Unity assembly: $($unityDll.FullName)"

$harmonyDll = Find-ModDll "0Harmony.dll"
$manaDll = Find-ModDll "AManaOdyssey.dll"
$vpeDll = Find-ModDll "VanillaPsycastsExpanded.dll"
$vefDll = Find-ModDll "VEF.dll"

$manaRoot = Split-Path (Split-Path $manaDll -Parent) -Parent
$vpeRoot = Split-Path (Split-Path (Split-Path $vpeDll -Parent) -Parent) -Parent
$vefRoot = Split-Path (Split-Path (Split-Path $vefDll -Parent) -Parent) -Parent

Write-Host "Found all required mod assemblies."
Write-Host "Building compatibility DLL..."

dotnet build $project -c Release "/p:RimWorldManagedPath=$managed" "/p:ModsPath=$localMods" "/p:ManaOdysseyPath=$manaRoot" "/p:VPEPath=$vpeRoot" "/p:VEFPath=$vefRoot" "/p:HarmonyDll=$harmonyDll" "/p:UnityEngineCoreModuleDll=$($unityDll.FullName)"
if ($LASTEXITCODE -ne 0) { throw "Build failed. Copy the error text and send it to ChatGPT." }

Write-Host ""
Write-Host "BUILD COMPLETE."
Write-Host "Your DLL is in the mod's 1.7\Assemblies folder."
