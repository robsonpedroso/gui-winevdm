# GUiWinevdm

Launcher visual para executar programas antigos (Windows 3.x, 9x/ME e DOS) no Windows 11, usando o [winevdm](https://github.com/otya128/winevdm) como backend.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4) ![Platform](https://img.shields.io/badge/platform-Windows-0078D4) ![License](https://img.shields.io/badge/license-MIT-green)

---

## Funcionalidades

- Biblioteca visual de programas com ícones extraídos automaticamente do executável
- Modos de visualização: **grade** ou **lista**
- Argumentos de linha de comando por programa
- Registro da última execução de cada programa
- Configuração do caminho do winevdm pela interface
- Dados persistidos em `%APPDATA%\GUiWinevdm\`

---

## Pré-requisitos

- Windows 10/11 (x64)
- [.NET 10 Runtime](https://dotnet.microsoft.com/download/dotnet/10.0)
- [winevdm](https://github.com/otya128/winevdm/releases) — necessário para rodar executáveis Win16/DOS

---

## Instalação

1. Baixe a versão mais recente na página de [Releases](../../releases).
2. Extraia os arquivos em uma pasta de sua escolha.
3. Execute `GUiWinevdm.exe`.

---

## Como usar

### 1. Configurar o winevdm

Abra **Configurações** (ícone de engrenagem) e informe o caminho para `winevdm.exe` ou `otvdmw.exe`.

> Se o winevdm estiver registrado no sistema (via instalador), esta etapa pode ser ignorada.

### 2. Adicionar um programa

Clique em **Adicionar** e preencha:

| Campo | Descrição |
|---|---|
| Nome | Nome exibido na biblioteca |
| Executável | Caminho para o `.exe` do programa |
| Argumentos | Parâmetros opcionais de linha de comando |

O ícone é extraído automaticamente do executável. Se não houver ícone, um ícone padrão é utilizado.

### 3. Executar um programa

Dê **duplo clique** no card do programa para iniciá-lo.

### 4. Remover um programa

Clique com o botão direito sobre o card e selecione **Remover**.

---

## Estrutura de dados

Os dados ficam em `%APPDATA%\GUiWinevdm\`:

```
%APPDATA%\GUiWinevdm\
├── apps.json        # lista de programas cadastrados
├── settings.json    # configurações (caminho do winevdm, modo de visualização)
└── icons\           # ícones PNG extraídos dos executáveis
```

---

## Compilando o projeto

```powershell
git clone https://github.com/SEU_USUARIO/emulador.git
cd emulador
dotnet build
dotnet run --project GUiWinevdm
```

Requisito: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

---

## Licença

Distribuído sob a licença MIT. Veja [LICENSE](LICENSE) para mais detalhes.
