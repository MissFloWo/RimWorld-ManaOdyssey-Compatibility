$ErrorActionPreference = "Stop"
$game = "C:\Program Files (x86)\Steam\steamapps\common\RimWorld"
$localMods = Join-Path $game "Mods"
$workshop = "C:\Program Files (x86)\Steam\steamapps\workshop\content\294100"
$project = Join-Path $PSScriptRoot "..\Source\ManaOdysseyShadowMonarchCompat\ManaOdysseyShadowMonarchCompat.csproj"

if (!(Test-Path (Join-Path $game "Assembly-CSharp.dll"))) { throw "Could not find Assembly-CSharp.dll in the RimWorld game folder." }
$unityStubs = Join-Path $game "UnityStubs.dll"
$waylith = Join-Path $game "Waylith.dll"
if (!(Test-Path $unityStubs)) { throw "Could not find UnityStubs.dll in the RimWorld game folder." }
if (!(Test-Path $waylith)) { throw "Could not find Waylith.dll in the RimWorld game folder." }

function Find-ModDll([string]$name) {
    $roots = @($localMods, $workshop) | Where-Object { Test-Path $_ }
    foreach ($root in $roots) {
        $found = Get-ChildItem -Path $root -Filter $name -File -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($found) { return $found.FullName }
    }
    throw "Could not find $name. Check that the required mod is installed and has its 1.7 files."
}

Write-Host "Found RimWorld 1.7 assemblies:"
Write-Host "  $(Join-Path $game 'Assembly-CSharp.dll')"
Write-Host "  $unityStubs"
Write-Host "  $waylith"

$harmonyDll = Find-ModDll "0Harmony.dll"
$manaDll = Find-ModDll "AManaOdyssey.dll"
$vpeDll = Find-ModDll "VanillaPsycastsExpanded.dll"
$vefDll = Find-ModDll "VEF.dll"
$manaRoot = Split-Path (Split-Path $manaDll -Parent) -Parent
$vpeRoot = Split-Path (Split-Path (Split-Path $vpeDll -Parent) -Parent) -Parent
$vefRoot = Split-Path (Split-Path (Split-Path $vefDll -Parent) -Parent) -Parent

Write-Host "Found mod assemblies:"
Write-Host "  Harmony: $harmonyDll"
Write-Host "  Mana Odyssey: $manaDll"
Write-Host "  Vanilla Psycasts Expanded: $vpeDll"
Write-Host "  Vanilla Expanded Framework: $vefDll"
Write-Host "Building compatibility DLL with .NET 10..."
dotnet --list-sdks
dotnet build $project -c Release "/p:RimWorldPath=$game" "/p:ManaOdysseyPath=$manaRoot" "/p:VPEPath=$vpeRoot" "/p:VEFPath=$vefRoot" "/p:HarmonyDll=$harmonyDll"
if ($LASTEXITCODE -ne 0) { throw "Build failed. Copy the complete error text and send it to ChatGPT." }

Write-Host ""
Write-Host "BUILD COMPLETE."
Write-Host "Your DLL is in the mod's 1.7\Assemblies folder."
