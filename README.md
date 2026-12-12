# Taskboard

Quadro kanban simples em **Windows Forms (C# / .NET 8)** para cadastrar, consultar, editar, excluir e mover tarefas entre colunas.

## Como executar

1. Abra `Taskboard.sln` no Visual Studio 2022 (com a carga de trabalho "Desenvolvimento para desktop com .NET").
2. Pressione **F5**.
3. Os dados ficam salvos em `%AppData%\Taskboard\board.json`.

Requer Windows 10 (versão 1809) ou superior. O pacote NuGet `Microsoft.Toolkit.Uwp.Notifications` é baixado automaticamente no primeiro build.

## Funcionalidades

- Quadro aberto logo ao iniciar, com as colunas **Pendentes**, **Em andamento** e **Concluídas**.
- Tarefa com título, descrição, data de criação, prazo e prioridade (Baixa, Média, Alta).
- Criar, editar e excluir tarefas; mover entre colunas com os botões ◀ e ▶.
- Adicionar colunas e renomear colunas (botão ✎), sem mudar o princípio kanban.
- Dentro de cada coluna, os cards ficam ordenados por urgência (prioridade e depois prazo).
- Busca por texto e filtros: todas, prioridade alta, atrasadas, vencem em 7 dias.
- Notificações push do Windows (toast) avisando tarefas **atrasadas** ou que **vencem até amanhã**. O aviso aparece ao abrir o programa e sempre que o quadro muda, uma vez por tarefa. Tarefas na última coluna (Concluídas) não geram aviso.

## Arquitetura em camadas

```
src/Taskboard
├── Domain/          Regras e entidades do negócio (TaskCard, Board, BoardColumn, Priority)
├── Services/        Casos de uso (BoardService, TaskReminderService), Builder, filtros (Strategy) e as interfaces IBoardRepository e ITaskNotifier
├── Infrastructure/  Detalhes técnicos: JsonBoardRepository (Adapter para arquivo JSON) e WindowsToastNotifier (Adapter para a API de notificações do Windows)
├── UI/              Telas Windows Forms (MainForm, TaskForm, NameDialog, ColumnControl, TaskCardControl)
└── Program.cs       Ponto de composição: monta as dependências e abre o quadro
```

As dependências apontam sempre para dentro: **UI → Services → Domain**. A camada **Infrastructure** implementa interfaces definidas em **Services**, então o domínio e os casos de uso não conhecem arquivo, JSON, notificações do Windows nem Windows Forms.

---

## Parte 1 — Clean Code

| Critério | Como foi aplicado |
|---|---|
| Nomes significativos | Nomes do domínio: `TaskCard`, `BoardColumn`, `DueDate`, `MoveTaskForward`, `OverdueFilter`, `IsOverdue`. |
| Funções pequenas | Quase todos os métodos têm de 1 a 6 linhas e fazem uma única coisa (`Commit`, `RenderBoard`, `CreateCardControl`). |
| No máximo 2 parâmetros | Nenhum método tem mais de 2 parâmetros. A criação de tarefas, que tem muitos campos, usa o **Builder** justamente para respeitar essa regra. |
| Sem aninhamento | Não há `if` dentro de `if` nem laço dentro de laço. Escolhas foram trocadas por polimorfismo (filtros), dicionários (`PriorityDisplay`) e `Math.Clamp` (mover entre colunas). |
| Sem duplicação | `Commit()` concentra "salvar + avisar a tela"; `MoveTask` atende os dois sentidos. |
| Comentários | O código não tem comentários: os nomes explicam a intenção. |
| Formatação | Indentação de 4 espaços, uma linha em branco entre métodos, campos no topo da classe. |

---

## Parte 2 — Princípios SOLID

### S — Princípio da Responsabilidade Única (SRP)
**Objetivo:** cada classe deve ter um único motivo para mudar.

| Classe | Única responsabilidade |
|---|---|
| `TaskCard` | Representar uma tarefa |
| `Board` | Organizar colunas e tarefas |
| `BoardService` | Executar os casos de uso do quadro |
| `JsonBoardRepository` | Ler e gravar o quadro em arquivo |
| `TaskReminderService` | Decidir quais tarefas precisam de aviso |
| `WindowsToastNotifier` | Mostrar uma notificação no Windows |
| `TaskCardBuilder` | Montar tarefas |
| `PriorityDisplay` | Traduzir prioridade em texto e cor para a tela |
| `TaskCardControl` | Desenhar um card |

Se o formato de gravação mudar, só `JsonBoardRepository` muda; se a cor da prioridade mudar, só `PriorityDisplay` muda; se o visual da notificação mudar, só `WindowsToastNotifier` muda.

### O — Princípio Aberto/Fechado (OCP)
**Objetivo:** o código deve ficar aberto para extensão e fechado para modificação.

Trecho (`Services/Filters/ITaskFilter.cs` e `Services/BoardService.cs`):

```csharp
public interface ITaskFilter
{
    string Name { get; }
    bool Matches(TaskCard task);
}

public IReadOnlyList<TaskCard> GetTasks(Guid columnId, ITaskFilter filter)
{
    return board.TasksIn(columnId)
        .Where(filter.Matches)
        ...
}
```

Para criar um filtro novo (por exemplo, "Prioridade baixa") basta criar uma classe que implementa `ITaskFilter` e registrá-la em `TaskFilterCatalog`. `BoardService`, `MainForm` e os filtros existentes não mudam.

O mesmo vale para os avisos: uma nova regra de lembrete é um novo `ITaskFilter` na lista `ReminderRules` do `TaskReminderService`, e um novo canal de aviso (e-mail, Telegram, som) é uma nova classe que implementa `ITaskNotifier`.

### L — Princípio da Substituição de Liskov (LSP)
**Objetivo:** qualquer implementação deve poder substituir sua abstração sem quebrar o programa.

Todos os filtros (`AllTasksFilter`, `HighPriorityFilter`, `OverdueFilter`, `DueThisWeekFilter`, `TextSearchFilter`, `CombinedFilter`) podem ser passados para `GetTasks` no lugar de `ITaskFilter`, e qualquer `IBoardRepository` pode ser passado para `BoardService`, sem que o código que os usa precise saber qual é.

### D — Princípio da Inversão de Dependência (DIP)
**Objetivo:** módulos de alto nível não devem depender de detalhes; ambos dependem de abstrações.

Trecho (`Services/BoardService.cs` e `Program.cs`):

```csharp
public class BoardService
{
    private readonly IBoardRepository repository;

    public BoardService(IBoardRepository repository)
    {
        this.repository = repository;
        board = repository.Load();
    }
}

var boardService = new BoardService(new JsonBoardRepository(DataFilePath()));
```

`BoardService` (regra de negócio) não sabe que os dados vão para um arquivo JSON. A interface `IBoardRepository` pertence à camada Services e a Infrastructure a implementa.

O mesmo acontece com os avisos: `TaskReminderService` recebe um `ITaskNotifier` pelo construtor e não sabe que a notificação é um toast do Windows.

```csharp
var reminderService = new TaskReminderService(boardService, new WindowsToastNotifier());
reminderService.RemindDueTasks();
```

### I — Princípio da Segregação de Interfaces (ISP)
**Objetivo:** interfaces pequenas e específicas.

`IBoardRepository` tem só `Load` e `Save`; `ITaskFilter` tem só `Name` e `Matches`; `ITaskNotifier` tem só `Notify`. Nenhuma classe é obrigada a implementar métodos que não usa.

---

## Parte 3 — Padrões de Projeto GoF

### Criacional — Builder (`Services/TaskCardBuilder.cs`)
**Objetivo:** separar a construção de um objeto complexo da sua representação, montando-o passo a passo.

**Por que aqui:** uma tarefa tem 7 campos, mas a regra do projeto permite no máximo 2 parâmetros por função. O Builder monta a tarefa passo a passo, com um parâmetro por método, e cuida dos valores padrão (Id, data de criação, prazo de 7 dias, prioridade média). `From(task)` copia uma tarefa existente para edição sem perder Id, data de criação e coluna.

```csharp
EditedTask = TaskCardBuilder.From(originalTask)
    .WithTitle(titleTextBox.Text)
    .WithDescription(descriptionTextBox.Text)
    .WithDueDate(dueDatePicker.Value)
    .WithPriority((Priority)priorityComboBox.SelectedIndex)
    .Build();
```

### Estrutural — Adapter (`Infrastructure/JsonBoardRepository.cs`)
**Objetivo:** converter a interface de uma classe em outra interface que o cliente espera.

**Por que aqui:** o sistema espera um `IBoardRepository` (`Load`/`Save`). As APIs externas usadas para guardar dados (`System.Text.Json` e `System.IO.File`) têm outra interface. `JsonBoardRepository` adapta essas APIs para a interface que o sistema conhece.

```csharp
public class JsonBoardRepository : IBoardRepository
{
    public Board Load() => File.Exists(filePath) ? ReadBoardFromFile() : Board.CreateDefault();

    public void Save(Board board)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        File.WriteAllText(filePath, JsonSerializer.Serialize(board, SerializerOptions));
    }
}
```

### Integração com API de terceiros — Adapter (`Infrastructure/WindowsToastNotifier.cs`)

**Por que aqui:** as notificações push usam a biblioteca de terceiros **Microsoft.Toolkit.Uwp.Notifications** (NuGet), que conversa com a central de notificações do Windows. Essa API tem sua própria interface (`ToastContentBuilder`, `AddText`, `Show`). O sistema só conhece `ITaskNotifier.Notify(title, message)`, e `WindowsToastNotifier` faz a tradução entre as duas.

```csharp
public interface ITaskNotifier
{
    void Notify(string title, string message);
}

public class WindowsToastNotifier : ITaskNotifier
{
    public void Notify(string title, string message)
    {
        new ToastContentBuilder()
            .AddText(title)
            .AddText(message)
            .Show();
    }
}
```

Assim, `TaskReminderService` não depende do pacote externo. Trocar de biblioteca (por exemplo, Windows App SDK) ou mandar o aviso por outro canal significa criar outro adaptador e trocar uma linha no `Program.cs`. Nada em Domain, Services ou UI muda. O mesmo vale para guardar o quadro em um serviço externo (`TrelloBoardRepository : IBoardRepository`).

> Complemento: `CombinedFilter` também é estrutural (**Composite**): junta dois filtros e se comporta como um filtro só. A tela usa isso para aplicar a busca por texto e o filtro escolhido ao mesmo tempo.

### Comportamental — Strategy (`Services/Filters/`)
**Objetivo:** definir uma família de algoritmos, encapsular cada um e torná-los intercambiáveis.

**Por que aqui:** cada filtro de busca é uma regra de negócio diferente ("atrasadas", "prioridade alta", "vencem em 7 dias"). Em vez de um `switch` ou vários `if` na tela, cada regra é uma classe que implementa `ITaskFilter`. A tela só escolhe a estratégia no ComboBox e o `BoardService` a executa por polimorfismo.

As regras de lembrete reaproveitam as mesmas estratégias: `TaskReminderService` percorre `[new OverdueFilter(), new DueSoonFilter()]` e usa o `Name` de cada uma como título da notificação, sem saber qual regra está aplicando.

```csharp
public class OverdueFilter : ITaskFilter
{
    public string Name => "Atrasadas";
    public bool Matches(TaskCard task) => task.IsOverdue(DateTime.Today);
}

var selectedFilter = filterComboBox.SelectedItem as ITaskFilter ?? new AllTasksFilter();
return new CombinedFilter(new TextSearchFilter(searchTextBox.Text), selectedFilter);
```

> Complemento: `BoardService.BoardChanged` usa o padrão **Observer** (evento do C#). A tela se inscreve no evento e redesenha o quadro sempre que algo muda, sem que o serviço conheça a tela. O `TaskReminderService` também se inscreve: quando uma tarefa é criada ou editada com prazo próximo, o aviso sai na hora.

---

## Parte 4 — Código adaptável

| Critério | Onde |
|---|---|
| Novas funcionalidades sem alterar as existentes | Novo filtro ou regra de lembrete = nova classe `ITaskFilter` (Strategy). Novo armazenamento = nova classe `IBoardRepository` (Adapter). Novo canal de aviso = nova classe `ITaskNotifier` (Adapter). As notificações foram adicionadas sem mudar telas nem filtros existentes. |
| Arquitetura em camadas | Domain / Services / Infrastructure / UI; o Adapter mantém a infraestrutura fora das regras de negócio, e o Observer mantém a tela fora do serviço. |
| Integração com APIs de terceiros | `WindowsToastNotifier` adapta a API de notificações do Windows (`Microsoft.Toolkit.Uwp.Notifications`) para `ITaskNotifier`. |
| Estratégias do negócio | Filtros de busca e regras de lembrete como Strategy, escolhidos em tempo de execução por polimorfismo. |
