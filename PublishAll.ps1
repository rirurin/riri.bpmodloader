# Set Working Directory
Split-Path $MyInvocation.MyCommand.Path | Push-Location
[Environment]::CurrentDirectory = $PWD

./Publish.ps1 -ProjectPath "riri.bpmodloader/riri.bpmodloader.csproj" -PackageName "riri.bpmodloader" -PublishOutputDir "Publish/ToUpload"