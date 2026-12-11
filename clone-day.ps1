param(
    [Parameter(Mandatory = $true)]
    [string]$SourceName = "day02",

    [Parameter(Mandatory = $true)]
    [string]$TargetName
)

# --- Configuration ---
$SourcePath = $PSScriptRoot + "\" + $SourceName
$DestinationPath = $PSScriptRoot + "\" + $TargetName

# Define search and replace patterns for file content
# The content replacement is case-insensitive by default in PowerShell's -replace operator.
$SearchPattern = $SourceName
$ReplacePattern = $TargetName
# ---------------------

## 1. Copy the Source Folder Recursively

Write-Host "Starting copy from $SourcePath to $DestinationPath..."

# Use -Exclude to prevent copying files that are typically excluded in .NET solutions
Copy-Item -Path "$SourcePath" -Destination "$DestinationPath" -Recurse -Force -Exclude @("bin", "obj", ".vs", "packages")

if (-not (Test-Path $DestinationPath)) {
    Write-Error "Failed to copy the solution folder."
    exit 1
}

Write-Host "Copy complete."
Write-Host "---"

# Remove build output folders from the copied solution.
Get-ChildItem -Path $DestinationPath -Directory -Recurse |
    Where-Object { $_.Name -in @("bin", "obj") } |
    Remove-Item -Recurse -Force
Write-Host "Deleted build output folders."

## 2. Replace Content in Files (Class Names)
Write-Host "Starting content replacement: '$SourceName' -> '$TargetName' in files..."

# Get all files in the destination path (excluding .git files and common binaries)
$FilesToProcess = Get-ChildItem -Path $DestinationPath -Recurse | Where-Object { 
    -not $_.PSIsContainer -and 
    $_.Extension -notin @(".dll", ".pdb", ".exe", ".git", ".zip", ".png", ".jpg", ".bin", ".obj")
}

# Process each file for content replacement
foreach ($File in $FilesToProcess) {
    (Get-Content $File.FullName) | 
    ForEach-Object { $_ -replace $SearchPattern, $ReplacePattern } | 
    Set-Content $File.FullName
}

Write-Host "Content replacement complete."
Write-Host "---"

## 3. Rename Files and Folders

Write-Host "Starting file and folder renaming..."

# RENAME FOLDERS FIRST (Processing folders top-down ensures paths remain valid)
# Rename the root folder if it contains the pattern
Get-ChildItem -Path $DestinationPath -Directory -Recurse | 
Where-Object { $_.Name -like "*$SourceName*" } | 
Rename-Item -NewName { $_.Name -replace $SourceName, $TargetName } -Force

# RENAME FILES
Get-ChildItem -Path $DestinationPath -File -Recurse | 
Where-Object { $_.Name -like "*$SourceName*" } | 
Rename-Item -NewName { $_.Name -replace $SourceName, $TargetName } -Force

Write-Host "File and folder renaming complete."
Write-Host "---"
Write-Host "✅ Solution cloning and renaming finished successfully."