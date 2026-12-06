$ErrorActionPreference = 'Stop'

function Write-OutputLine {
    param(
        [string]$Line,
        [ref]$RecentOutput,
        [ref]$EmfileFound
    )

    [Console]::WriteLine($Line)
    $combined = $RecentOutput.Value + $Line + [Environment]::NewLine
    if ($combined -match 'EMFILE:\s*too many open files') {
        $EmfileFound.Value = $true
    }

    $RecentOutput.Value = $combined.Substring([Math]::Max(0, $combined.Length - 2048))
}

while ($true) {
    $process = $null
    $processStarted = $false

    try {
        $startInfo = [System.Diagnostics.ProcessStartInfo]::new()
        $startInfo.FileName = $env:ComSpec
        $startInfo.Arguments = '/d /s /c "npm run start"'
        $startInfo.WorkingDirectory = $PSScriptRoot
        $startInfo.UseShellExecute = $false
        $startInfo.CreateNoWindow = $true
        $startInfo.RedirectStandardOutput = $true
        $startInfo.RedirectStandardError = $true

        $process = [System.Diagnostics.Process]::new()
        $process.StartInfo = $startInfo
        [void]$process.Start()
        $processStarted = $true

        $stdoutTask = $process.StandardOutput.ReadLineAsync()
        $stderrTask = $process.StandardError.ReadLineAsync()
        $stdoutDone = $false
        $stderrDone = $false
        $recentOutput = ''
        $emfileFound = $false

        while (-not ($process.HasExited -and $stdoutDone -and $stderrDone)) {
            $pendingTasks = [System.Collections.Generic.List[System.Threading.Tasks.Task]]::new()
            if (-not $stdoutDone) {
                [void]$pendingTasks.Add($stdoutTask)
            }
            if (-not $stderrDone) {
                [void]$pendingTasks.Add($stderrTask)
            }
            if ($pendingTasks.Count -gt 0) {
                [void][System.Threading.Tasks.Task]::WaitAny($pendingTasks.ToArray(), 500)
            }

            if (-not $stdoutDone -and $stdoutTask.IsCompleted) {
                $line = $stdoutTask.GetAwaiter().GetResult()
                if ($null -eq $line) {
                    $stdoutDone = $true
                }
                else {
                    Write-OutputLine $line ([ref]$recentOutput) ([ref]$emfileFound)
                    $stdoutTask = $process.StandardOutput.ReadLineAsync()
                }
            }

            if (-not $stderrDone -and $stderrTask.IsCompleted) {
                $line = $stderrTask.GetAwaiter().GetResult()
                if ($null -eq $line) {
                    $stderrDone = $true
                }
                else {
                    Write-OutputLine $line ([ref]$recentOutput) ([ref]$emfileFound)
                    $stderrTask = $process.StandardError.ReadLineAsync()
                }
            }

            if ($emfileFound -and -not $process.HasExited) {
                try {
                    $process.Kill($true)
                }
                catch {
                    if (-not $process.HasExited) {
                        throw
                    }
                }
            }
        }

        $process.WaitForExit()
        if ($emfileFound) {
            Write-Host "`nDetected EMFILE. Retrying in 60 seconds..."
            Start-Sleep -Seconds 10
            continue
        }

        exit $process.ExitCode
    }
    finally {
        if ($processStarted -and -not $process.HasExited) {
            $process.Kill($true)
            $process.WaitForExit()
        }
        if ($null -ne $process) {
            $process.Dispose()
        }
    }
}
