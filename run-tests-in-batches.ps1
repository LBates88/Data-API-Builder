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

# Define test batches - using specific test class names that exist
$batches = @(
    @{ Name = "ConfigurationHotReloadTests"; Filter = "FullyQualifiedName~ConfigurationHotReloadTests" },
    @{ Name = "TelemetryTests"; Filter = "FullyQualifiedName~TelemetryTests" },
    @{ Name = "AuthorizationResolverHotReloadTests"; Filter = "FullyQualifiedName~AuthorizationResolverHotReloadTests" },
    @{ Name = "ConfigurationTests-Conflict"; Filter = "FullyQualifiedName~ConfigurationTests&Name~Conflict" },
    @{ Name = "ConfigurationTests-Valid"; Filter = "FullyQualifiedName~ConfigurationTests&Name~Valid" },
    @{ Name = "ConfigurationTests-Invalid"; Filter = "FullyQualifiedName~ConfigurationTests&Name~Invalid" },
    @{ Name = "ConfigurationTests-Test"; Filter = "FullyQualifiedName~ConfigurationTests&Name~Test" },
    @{ Name = "ConfigurationTests-Startup"; Filter = "FullyQualifiedName~ConfigurationTests&Name~Startup" },
    @{ Name = "ConfigurationTests-Config"; Filter = "FullyQualifiedName~ConfigurationTests&Name~Config" },
    @{ Name = "ConfigurationTests-Runtime"; Filter = "FullyQualifiedName~ConfigurationTests&Name~Runtime" },
    @{ Name = "ConfigurationTests-Update"; Filter = "FullyQualifiedName~ConfigurationTests&Name~Update" },
    @{ Name = "ConfigurationTests-Cors"; Filter = "FullyQualifiedName~ConfigurationTests&Name~Cors" },
    @{ Name = "ConfigurationTests-Remaining"; Filter = "FullyQualifiedName~ConfigurationTests&Name!~Conflict&Name!~Valid&Name!~Invalid&Name!~Startup&Name!~Config&Name!~Runtime&Name!~Update&Name!~Cors" }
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
    $output = dotnet test $projectPath --filter $batch.Filter --no-build --logger "console;verbosity=minimal" 2>&1 | Out-String
    
    $endTime = Get-Date
    $duration = $endTime - $startTime
    
    # Check if no tests matched
    if ($output -match "No test matches") {
        Write-Host "  [SKIP] No tests matched this filter" -ForegroundColor Gray
        continue
    }
    
    # Parse results from output
    if ($output -match "(Passed|Failed)!.*Failed:\s+(\d+).*Passed:\s+(\d+).*Skipped:\s+(\d+)") {
        $failed = [int]$Matches[2]
        $passed = [int]$Matches[3]
        $skipped = [int]$Matches[4]
        
        $totalPassed += $passed
        $totalFailed += $failed
        $totalSkipped += $skipped
        
        $status = if ($failed -eq 0) { "PASS" } else { "FAIL" }
        $color = if ($failed -eq 0) { "Green" } else { "Red" }
        
        Write-Host "  [$status] Passed: $passed, Failed: $failed, Skipped: $skipped (Duration: $($duration.ToString('mm\:ss')))" -ForegroundColor $color
        
        $results += [PSCustomObject]@{
            Batch    = $batch.Name
            Passed   = $passed
            Failed   = $failed
            Skipped  = $skipped
            Duration = $duration.ToString('mm\:ss')
            Status   = $status
        }
    }
    else {
        Write-Host "  [WARN] Could not parse test results" -ForegroundColor DarkYellow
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
