# PowerShell script to run ConfigurationTests in batches
# This avoids timeout issues by running smaller test groups

$projectPath = "src/Service.Tests/Azure.DataApiBuilder.Service.Tests.csproj"
$baseDir = Split-Path -Parent $MyInvocation.MyCommand.Path

# Change to the repository root
Set-Location $baseDir

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Running ConfigurationTests in Batches" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Define test batches with filters
$batches = @(
    @{ Name = "ConfigurationHotReloadTests"; Filter = "FullyQualifiedName~ConfigurationHotReloadTests" },
    @{ Name = "TelemetryTests"; Filter = "FullyQualifiedName~TelemetryTests" },
    @{ Name = "ConfigurationTests_A-E"; Filter = "FullyQualifiedName~ConfigurationTests&Name~^[A-E]" },
    @{ Name = "ConfigurationTests_F-L"; Filter = "FullyQualifiedName~ConfigurationTests&Name~^[F-L]" },
    @{ Name = "ConfigurationTests_M-R"; Filter = "FullyQualifiedName~ConfigurationTests&Name~^[M-R]" },
    @{ Name = "ConfigurationTests_S-Z"; Filter = "FullyQualifiedName~ConfigurationTests&Name~^[S-Z]" }
)

$totalPassed = 0
$totalFailed = 0
$totalSkipped = 0
$results = @()

foreach ($batch in $batches) {
    Write-Host ""
    Write-Host "----------------------------------------" -ForegroundColor Yellow
    Write-Host "Running Batch: $($batch.Name)" -ForegroundColor Yellow
    Write-Host "----------------------------------------" -ForegroundColor Yellow
    
    $startTime = Get-Date
    
    # Run tests and capture output
    $output = dotnet test $projectPath --filter $batch.Filter --no-build --logger "console;verbosity=minimal" 2>&1
    
    $endTime = Get-Date
    $duration = $endTime - $startTime
    
    # Parse results from output
    $resultLine = $output | Select-String -Pattern "(Passed|Failed)!.*Failed:\s+(\d+).*Passed:\s+(\d+).*Skipped:\s+(\d+)"
    
    if ($resultLine) {
        $match = $resultLine.Matches[0]
        $failed = [int]$match.Groups[2].Value
        $passed = [int]$match.Groups[3].Value
        $skipped = [int]$match.Groups[4].Value
        
        $totalPassed += $passed
        $totalFailed += $failed
        $totalSkipped += $skipped
        
        $status = if ($failed -eq 0) { "PASS" } else { "FAIL" }
        $color = if ($failed -eq 0) { "Green" } else { "Red" }
        
        Write-Host "  [$status] Passed: $passed, Failed: $failed, Skipped: $skipped (Duration: $($duration.ToString('mm\:ss')))" -ForegroundColor $color
        
        $results += [PSCustomObject]@{
            Batch = $batch.Name
            Passed = $passed
            Failed = $failed
            Skipped = $skipped
            Duration = $duration.ToString('mm\:ss')
            Status = $status
        }
    } else {
        Write-Host "  [ERROR] Could not parse test results" -ForegroundColor Red
        Write-Host $output
    }
}

# Summary
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "SUMMARY" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Total Passed:  $totalPassed" -ForegroundColor Green
Write-Host "Total Failed:  $totalFailed" -ForegroundColor $(if ($totalFailed -eq 0) { "Green" } else { "Red" })
Write-Host "Total Skipped: $totalSkipped" -ForegroundColor Yellow
Write-Host ""

# Display results table
$results | Format-Table -AutoSize

# Save results to file
$resultsFile = "test_batch_results.txt"
"ConfigurationTests Batch Results - $(Get-Date)" | Out-File $resultsFile
"" | Out-File $resultsFile -Append
"Total: Passed=$totalPassed, Failed=$totalFailed, Skipped=$totalSkipped" | Out-File $resultsFile -Append
"" | Out-File $resultsFile -Append
$results | Format-Table -AutoSize | Out-String | Out-File $resultsFile -Append

Write-Host "Results saved to: $resultsFile" -ForegroundColor Cyan
