# Taskboard

Quadro kanban feito em C# com Windows Forms para a matéria de Clean Code, no instituto INFNET.

Com ele dá para criar, editar, excluir e mover tarefas entre as colunas Pendentes, Em andamento e Concluídas, além de buscar e filtrar tarefas. Quando uma tarefa está atrasada ou vence até amanhã, aparece uma notificação do Windows. O intuito é ser um quadro simples, com uma interface leve e que não demore para abrir, nem que encha a tela de pop-ups ou links externos, ou distrações.

## Como executar

Pelo executável (mais fácil):

1. Abrir a pasta `Executavel`.
2. Dar dois cliques em `Taskboard.exe`. Não precisa instalar nada.

Precisa de Windows 10 ou mais novo, 64 bits. Se o Windows mostrar o aviso do SmartScreen, clicar em "Mais informações" e depois em "Executar assim mesmo".

Pelo código:

1. Abrir o `Taskboard.sln` no Visual Studio 2022 (com a carga de trabalho "Desenvolvimento para desktop com .NET").
2. Apertar F5.

## Onde está o código

O código-fonte fica em `src/Taskboard`, dividido em quatro pastas:

- `Domain`: as tarefas, colunas e o quadro.
- `Services`: as regras do sistema, como mover tarefas, filtrar e lembrar prazos.
- `Infrastructure`: salvar o quadro em arquivo e mostrar as notificações do Windows.
- `UI`: as telas.

## Princípios e padrões usados

- Clean Code: nomes claros, funções pequenas, no máximo 2 parâmetros, sem if aninhado e sem comentários.
- SOLID: cada classe tem uma responsabilidade, e as partes que podem mudar (salvar, filtrar e notificar) ficam atrás de interfaces.
- Builder: para montar as tarefas.
- Adapter: para salvar em JSON e para usar a biblioteca de notificações (`Microsoft.Toolkit.Uwp.Notifications`).
- Strategy: cada filtro é uma classe separada.
