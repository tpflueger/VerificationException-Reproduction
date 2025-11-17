param (
)

$tests = `
# All tests except for Uwp and WinAppSdk
"System.Security.VerificationException"

. "$PSScriptRoot/Logger.ps1"

pushd .
try
{
	cd $PSScriptRoot

	cd ..

    $progress = @{ "hasFailure" = $false }
    do
    {
        # prefer building sln but ran into tons of edge cases
        # that would require more work. Building all sequential and
        # then allowing tests to run in parallel
        $currentTest = "unknown"
        $tests | ForEach-Object {
            $currentTest = $_
            Write-Host ">>> Building: $currentTest"
            dotnet build $currentTest
        }

        Write-Host ">>> Building complete"

        . "./System.Security.VerificationException/XUnitTestHelper.ps1";
        . "./System.Security.VerificationException/Logger.ps1";
        $currentTest = "System.Security.VerificationException"
        Write-Host ">>> Running $currentTest"
        $content = (RunTest $currentTest $true)
        write-host $content
        $progress.hasFailure = ($content -eq $true)

        if ($progress.hasFailure)
        {
            Write-Host ">>> An error occurred during test runs, exiting."
            exit(1)
        }

        Write-Host ">>> No errors detected, exiting."
    } while ($true)
}
catch
{
	Write-Host ">>> An error occurred:"
	Write-Host $_
}
finally
{
	popd
}
