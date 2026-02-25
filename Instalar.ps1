# Installer para o Software Portaria - LunaTech
# Este script automatiza a cópia dos arquivos e criação do atalho.

$ErrorActionPreference = "Stop"

# Garantir que o script rode na pasta onde ele está localizado
Set-Location $PSScriptRoot

# 1. Verificar/Solicitar Elevação para Administrador
if (-not ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Write-Host "Este script precisa de privilégios de administrador para instalar em C:\SoftwarePortaria." -ForegroundColor Yellow
    Write-Host "Reiniciando com permissões elevadas..." -ForegroundColor Cyan
    Start-Process powershell.exe -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`"" -Verb RunAs
    exit
}

$TargetDir = "C:\SoftwarePortaria"

Write-Host "====================================================" -ForegroundColor Cyan
Write-Host "   INSTALADOR SOFTWARE PORTARIA - LunaTech" -ForegroundColor Cyan
Write-Host "====================================================" -ForegroundColor Cyan

# 2. Localizar arquivos de origem
$PathsToCheck = @(
    ".\PublishPortable",
    ".\SoftwarePortaria\bin\Release\net6.0-windows",
    ".\SoftwarePortaria\bin\Debug\net6.0-windows"
)

$SourceDir = $null
foreach ($path in $PathsToCheck) {
    if (Test-Path "$path\SoftwarePortaria.exe") {
        $SourceDir = $path
        break
    }
}

if (-not $SourceDir) {
    Write-Host "ERRO: Arquivos do programa não encontrados!" -ForegroundColor Red
    Write-Host "Certifique-se de que compilou o projeto ou de que a pasta 'PublishPortable' existe."
    Pause
    exit
}

Write-Host "Origem encontrada: $SourceDir" -ForegroundColor Green

# 3. Criar pasta de destino
if (-not (Test-Path $TargetDir)) {
    New-Item -ItemType Directory -Path $TargetDir -Force | Out-Null
    Write-Host "Pasta de destino criada: $TargetDir" -ForegroundColor Green
}

# 4. Copiar arquivos
Write-Host "Copiando arquivos..."
Copy-Item -Path "$SourceDir\*" -Destination $TargetDir -Recurse -Force
Write-Host "Arquivos copiados com sucesso!" -ForegroundColor Green

# 5. Criar Atalho na Área de Trabalho
try {
    Write-Host "Criando atalho na Área de Trabalho..."
    $WshShell = New-Object -ComObject WScript.Shell
    $DesktopPath = [System.Environment]::GetFolderPath('Desktop')
    $Shortcut = $WshShell.CreateShortcut("$DesktopPath\Software Portaria.lnk")
    $Shortcut.TargetPath = "$TargetDir\SoftwarePortaria.exe"
    $Shortcut.WorkingDirectory = $TargetDir
    $Shortcut.IconLocation = "$TargetDir\SoftwarePortaria.exe"
    $Shortcut.Description = "Sistema de Controle de Portaria - LunaTech"
    $Shortcut.Save()
    Write-Host "Atalho criado com sucesso!" -ForegroundColor Green
}
catch {
    Write-Host "AVISO: Não foi possível criar o atalho automaticamente." -ForegroundColor Yellow
}

Write-Host "----------------------------------------------------" -ForegroundColor Cyan
Write-Host "INSTALAÇÃO CONCLUÍDA!" -ForegroundColor Cyan
Write-Host "O programa já pode ser aberto pelo atalho na sua área de trabalho."
Write-Host "----------------------------------------------------" -ForegroundColor Cyan
Pause
