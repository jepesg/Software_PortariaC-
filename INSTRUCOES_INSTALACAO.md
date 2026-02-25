# Instalação do Software Portaria - LunaTech

Este guia descreve como instalar o software corretamente para evitar erros de atalho.

## Método 1: Instalação Automática (Recomendado)

O script `Instalar.ps1` agora instala o programa em uma pasta fixa (`C:\SoftwarePortaria`) para garantir que o atalho nunca pare de funcionar.

1.  Abra a pasta do projeto.
2.  Clique com o botão direito no arquivo **Instalar.ps1**.
3.  Selecione **"Executar com o PowerShell"**.
4.  Se o Windows solicitar permissão de Administrador, clique em **Sim**.
5.  O script irá copiar os arquivos e criar o atalho **Software Portaria** na sua Área de Trabalho.

## Método 2: Instalação Manual

Se preferir não usar o script:

1.  Crie uma pasta chamada `SoftwarePortaria` diretamente no seu `C:\`.
2.  Copie todo o conteúdo da pasta `PublishPortable` (ou da pasta de build `bin\Release\net6.0-windows`) para dentro de `C:\SoftwarePortaria`.
3.  Clique com o botão direito no arquivo `SoftwarePortaria.exe` dentro de `C:\SoftwarePortaria`.
4.  Selecione **Enviar para** -> **Área de trabalho (criar atalho)**.

## Solução de Problemas

### Erro "Atalho Não Encontrado"
Este erro acontece se você mover a pasta do programa *depois* de ter criado o atalho. 
*   **Solução:** Sempre mantenha os arquivos em `C:\SoftwarePortaria`. Se precisar mover, apague o atalho antigo e crie um novo.

### .NET 6.0 Necessário
Se o programa não abrir, você pode precisar instalar o .NET 6.0 Desktop Runtime:
[Baixar .NET 6.0](https://dotnet.microsoft.com/download/dotnet/6.0)
