# Arquitetura do Projeto

## Visão Geral

O GUiWinevdm é uma aplicação desktop **WPF (.NET 10, C#)** que funciona como launcher visual para programas antigos (Win16, DOS, Windows 9x/ME). Ele organiza e executa esses programas via [winevdm](https://github.com/otya128/winevdm), sem exigir linha de comando do usuário.

---

## Estrutura de Pastas

```
GUiWinevdm/
├── Models/
│   ├── AppEntry.cs          # Representa um programa cadastrado
│   └── AppSettings.cs       # Configurações globais da aplicação
│
├── Services/
│   ├── AppDataService.cs    # Leitura/escrita de JSON em %APPDATA%
│   ├── IconExtractorService.cs  # Extrai e redimensiona ícones dos .exe
│   └── LauncherService.cs   # Inicia o processo via winevdm
│
├── ViewModels/
│   └── MainViewModel.cs     # Estado da tela principal (MVVM manual)
│
├── Views/
│   ├── AddAppDialog.xaml/.cs    # Diálogo para adicionar programa
│   └── SettingsWindow.xaml/.cs  # Janela de configurações
│
├── Converters/
│   └── IconSourceConverter.cs   # Converte caminho PNG → ImageSource (XAML)
│
├── App.xaml/.cs             # Ponto de entrada da aplicação
└── MainWindow.xaml/.cs      # Janela principal
```

---

## Camadas e Responsabilidades

### Models
Objetos de dados simples (POCOs), sem lógica.

| Classe | Responsabilidade |
|---|---|
| `AppEntry` | Dados de um programa: nome, caminho do `.exe`, argumentos, caminho do ícone, datas de adição e último uso. Identificado por um `Guid`. |
| `AppSettings` | Configurações persistidas: caminho do `winevdm.exe` e modo de visualização (`Grid` ou `List`). |

### Services
Lógica de negócio e I/O, sem dependência de UI.

| Classe | Responsabilidade |
|---|---|
| `AppDataService` | Serializa/desserializa `apps.json` e `settings.json` em `%APPDATA%\GUiWinevdm\` usando `System.Text.Json`. Cria os diretórios na inicialização. |
| `IconExtractorService` | Usa `Icon.ExtractAssociatedIcon()` para obter o ícone do `.exe`, redimensiona para 64×64 px com bicúbico e salva como PNG em `%APPDATA%\GUiWinevdm\icons\`. |
| `LauncherService` | Monta o `ProcessStartInfo` e inicia o programa. Se `winevdm.exe` estiver configurado e existir, invoca-o diretamente; caso contrário, delega ao SO via `UseShellExecute = true`. Registra `LastRun` após o lançamento. |

### ViewModel
MVVM implementado manualmente (sem framework).

| Classe | Responsabilidade |
|---|---|
| `MainViewModel` | Mantém a `ObservableCollection<AppEntry>` exibida na tela, aplica filtro de busca em tempo real, expõe `IsGridMode` para alternar layout, e delega persistência ao `AppDataService`. |

### Views
Código-behind mínimo — apenas manipulação de diálogos e eventos de UI que não pertencem ao ViewModel.

| Arquivo | Responsabilidade |
|---|---|
| `MainWindow` | Janela principal; vincula-se ao `MainViewModel` via `DataContext`. |
| `AddAppDialog` | Coleta nome, caminho e argumentos; extrai ícone via `IconExtractorService`. |
| `SettingsWindow` | Permite selecionar o caminho do winevdm e o modo de visualização. |

---

## Fluxo Principal

```
Usuário clica "Executar"
        │
        ▼
MainWindow (evento DoubleClick)
        │
        ▼
LauncherService.Launch(AppEntry)
        │
        ├─ winevdm configurado? ──Sim──► Process.Start(winevdm.exe, "programa.exe")
        │
        └─ Não ──────────────────────► Process.Start(programa.exe) via ShellExecute
                                               (SO delega ao winevdm se registrado)
        │
        ▼
AppDataService.SaveApps()  ← atualiza LastRun
```

---

## Persistência

Todos os dados ficam em `%APPDATA%\GUiWinevdm\` (nunca junto ao executável):

| Arquivo / Pasta | Conteúdo |
|---|---|
| `apps.json` | Array JSON de `AppEntry` |
| `settings.json` | Objeto JSON de `AppSettings` |
| `icons\<guid>.png` | Ícone 64×64 px de cada programa |

---

## Como Compilar

### Pré-requisito
[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Build de desenvolvimento
```powershell
dotnet build GUiWinevdm
```

### Build de publicação (executável único)
```powershell
dotnet publish GUiWinevdm -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

O artefato gerado fica em `GUiWinevdm\bin\Release\net10.0-windows\win-x64\publish\`.

---

## Como Executar / Depurar

### Via linha de comando
```powershell
dotnet run --project GUiWinevdm
```

### Via Visual Studio / Rider
1. Abra `GUiWinevdm.slnx`.
2. Defina `GUiWinevdm` como projeto de inicialização.
3. Pressione **F5** para depurar ou **Ctrl+F5** para executar sem depuração.

### Pontos úteis para depuração

| O que depurar | Onde colocar breakpoint |
|---|---|
| Lançamento de processo | `LauncherService.cs` → método `Launch` |
| Carregamento/salvamento de dados | `AppDataService.cs` → `LoadApps` / `SaveApps` |
| Filtro de busca | `MainViewModel.cs` → `ApplyFilter` |
| Extração de ícone | `IconExtractorService.cs` → `Extract` |

Os arquivos JSON de dados podem ser inspecionados diretamente em:
```
%APPDATA%\GUiWinevdm\
```

---

## Testes

O projeto não possui suite de testes automatizados no momento. Para validar manualmente:

| Cenário | Como testar |
|---|---|
| Adicionar programa | Clicar em "Adicionar", preencher os campos e verificar se aparece na lista |
| Ícone extraído | Verificar se `%APPDATA%\GUiWinevdm\icons\` contém o PNG após adicionar |
| Filtro de busca | Digitar parte do nome na caixa de busca e confirmar filtragem |
| Executar programa | Duplo clique no card; verificar se o processo é iniciado |
| Persistência | Fechar e reabrir o app; verificar se os programas foram mantidos |
| Sem winevdm | Deixar o caminho em branco nas configurações e executar; o SO deve delegar |

### Para adicionar testes unitários no futuro

```powershell
dotnet new xunit -n GUiWinevdm.Tests
dotnet sln GUiWinevdm.slnx add GUiWinevdm.Tests
dotnet add GUiWinevdm.Tests reference GUiWinevdm
```

`AppDataService`, `IconExtractorService` e `LauncherService` não têm dependência de UI e podem ser testados diretamente.
