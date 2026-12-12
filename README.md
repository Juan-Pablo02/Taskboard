# Taskboard

Quadro kanban simples feito em C# com Windows Forms para a matéria de Clean Code.

Com ele dá para criar, editar, excluir e mover tarefas entre as colunas Pendentes, Em andamento e Concluídas, além de buscar e filtrar tarefas. Quando uma tarefa está atrasada ou vence até amanhã, aparece uma notificação do Windows.

## Como rodar

Abrir o `Taskboard.sln` no Visual Studio 2022 e apertar F5 (precisa de Windows 10 ou mais novo).

## Organização

O código está dividido em quatro pastas:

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
