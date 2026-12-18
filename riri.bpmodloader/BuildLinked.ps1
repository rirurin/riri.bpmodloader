# Set Working Directory
Split-Path $MyInvocation.MyCommand.Path | Push-Location
[Environment]::CurrentDirectory = $PWD

Remove-Item "$env:RELOADEDIIMODS/riri.bpmodloader/*" -Force -Recurse
dotnet publish "./riri.bpmodloader.csproj" -c Release -o "$env:RELOADEDIIMODS/riri.bpmodloader" /p:OutputPath="./bin/Release" /p:ReloadedILLink="true"

# Restore Working Directory
Pop-Location