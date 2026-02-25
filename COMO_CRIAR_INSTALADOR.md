# Guia de Criação do Instalador

Como o ambiente não possui ferramentas de criação de instalador (.msi) instaladas, você tem duas opções principais:

## Opção 1: Script de Instalação Automática (Rápido)
Eu criei um arquivo chamado `Instalar.ps1` na pasta do projeto.

1.  Compile o projeto em **Release** no Visual Studio.
2.  Clique com o botão direito no arquivo `Instalar.ps1` e selecione **"Executar com o PowerShell"**.
3.  Ele irá copiar os arquivos para uma pasta local segura e criar um atalho na sua Área de Trabalho.

## Opção 2: Criar um Setup Real (Publish / ClickOnce)
O Visual Studio possui uma ferramenta nativa para isso.

1.  Abra o **SoftwarePortaria.sln** no Visual Studio.
2.  No **Solution Explorer** (menu à direita), clique com o botão direito no projeto **SoftwarePortaria**.
3.  Selecione **Publish** (Publicar).
4.  Uma janela se abrirá:
    *   **Target**: Selecione "Folder" (Pasta).
    *   **Specific Target**: Escolha "Folder" novamente (ou ClickOnce se disponível).
    *   **Location**: Escolha onde quer gerar o instalador (ex: área de trabalho).
    *   Clique em **Finish** (Concluir).
5.  Clique em **Publish** (botão grande).
6.  Vá até a pasta escolhida. Lá haverá um arquivo `setup.exe`.
    *   Você pode levar esse `setup.exe` para qualquer computador e ele instalará o programa e os pré-requisitos (.NET, etc).
