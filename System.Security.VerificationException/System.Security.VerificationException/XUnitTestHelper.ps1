function RunTest($t, $skipBuild = $false) {
    $hasTestFailure = $false
	pushd .

    $hasFailure = $false
	try
	{
		cd $t
		LogMessage ">>>>> TESTING $t"
		
		if ($skipBuild)
		{
			dotnet test --blame --logger:xunit --collect "Code Coverage" --no-build
		}
		else
		{
			dotnet test --blame --logger:xunit --collect "Code Coverage"
		}
        $hasTestFailure = $?

		LogMessage "<<<<< TESTS COMPLETE for $t"
        write-host $hasTestFailure
    }
	finally
	{
		popd
		if ($hasTestFailure -eq $false)
		{
            $hasFailure = $true
            Write-Host "##vso[task.logissue type=error]Test failure has occurred."
		}
	}

    return $hasFailure
}