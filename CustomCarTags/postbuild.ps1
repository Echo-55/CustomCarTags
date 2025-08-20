$debugMode = $true
$modName = "CustomCarTags"

if ($debugMode)
{
    $sourceDLLPath = "./bin/Debug/" + $modName + ".dll"
}
else
{
    $sourceDLLPath = "./bin/Release/" + $modName + ".dll"
}

$modInfoJsonPath = "Info.json"
$fullModInfoJsonPath = Get-ItemProperty -Path $modInfoJsonPath

$destinationPath = "G:\Games\Railroader\Mods\" + $modName

if (-Not (Test-Path $destinationPath))
{
    New-Item -ItemType Directory -Path $destinationPath
}

Copy-Item -Path $sourceDLLPath -Destination $destinationPath

Copy-Item -Path $modInfoJsonPath -Destination $destinationPath

Write-Output "Post build script complete"