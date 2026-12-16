param(
    [string]$ProjectRoot = (Split-Path -Parent $PSScriptRoot)
)

$ErrorActionPreference = 'Stop'
$failures = [System.Collections.Generic.List[string]]::new()
$windowPath = Join-Path $ProjectRoot 'AnalysisSystem.Winform/Views/MainWindow.axaml'
$viewModelPath = Join-Path $ProjectRoot 'AnalysisSystem.Winform/ViewModels/MainWindowViewModel.cs'
[xml]$window = Get-Content -LiteralPath $windowPath -Raw
$viewModel = Get-Content -LiteralPath $viewModelPath -Raw

# Parse the actual view, not comments or generated build outputs.
foreach ($element in $window.SelectNodes('//*')) {
    foreach ($attribute in $element.Attributes) {
        if ($attribute.Value -match '\b(Is2D|Is3D|ViewAngle|Viewpoint)\b' -or
            $attribute.Value -match '^(2D|3D|视角|三维展示|GIS)$') {
            $failures.Add("Removed geographic-display UI remains: $($element.LocalName).$($attribute.Name)=$($attribute.Value)")
        }
    }
}

if ($viewModel -match '\b(_is2D|_is3D|_viewAngle|_viewpoint|Is2D|Is3D|ViewAngle|Viewpoint)\b') {
    $failures.Add('Removed geographic-display state remains in MainWindowViewModel.')
}

foreach ($projectName in @('AnalysisSystem.Winform', 'AnalysisSystem.ColorGraph', 'AnalysisSystem.Application.Contracts')) {
    [xml]$project = Get-Content -LiteralPath (Join-Path $ProjectRoot "$projectName/$projectName.csproj") -Raw
    foreach ($reference in $project.SelectNodes('//*[local-name()="Reference" or local-name()="PackageReference" or local-name()="ProjectReference"]')) {
        if ($reference.OuterXml -match 'Earth3D|GISControl|GISOperator') {
            $failures.Add("Geographic-display dependency remains in $projectName.")
        }
    }
}

# Removing GIS must not remove the existing scientific 2D plots.
foreach ($controlName in @('TimeHeightHeatMapControl', 'PpiScanControl', 'WindScanGridControl')) {
    if (-not $window.SelectSingleNode("//*[local-name()='$controlName']")) {
        $failures.Add("Required scientific plot is missing: $controlName")
    }
}

if ($failures.Count -gt 0) {
    $failures | ForEach-Object { Write-Output "FAIL: $_" }
    throw "$($failures.Count) frontend scope checks failed."
}

Write-Output 'PASS: GIS UI/state/dependencies absent; time-height, PPI and wind-grid plots retained.'
