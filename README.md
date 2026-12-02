# Мини-игры на C# — «Викторина» и «Виселица»

В решении `MiniGamesCSharp.sln` находятся два независимых консольных проекта:

- **Quiz** — викторина из пяти вопросов с вариантами ответа, проверкой ввода, подсчётом баллов, процентом и итоговым титулом.
- **Hangman** — игра «Виселица»: случайное слово, ввод букв, отображение открытых букв и рисунка, ограничение в шесть ошибок, проверка победы/поражения и возможность сыграть ещё раз.

## Требования

- .NET 8 SDK или Visual Studio 2022 с поддержкой .NET 8.

## Запуск в Visual Studio

1. Откройте `MiniGamesCSharp.sln`.
2. В обозревателе решений выберите проект **Quiz** или **Hangman**.
3. Нажмите правой кнопкой на выбранном проекте и выберите **Назначить запускаемым проектом**.
4. Запустите клавишей `F5` или `Ctrl + F5`.

## Запуск через терминал

Из корневой папки решения:

```bash
dotnet run --project Quiz/Quiz.csproj
dotnet run --project Hangman/Hangman.csproj
```

Сборка всего решения:

```bash
dotnet build MiniGamesCSharp.sln
```

## Структура

```text
MiniGamesCSharp/
├── MiniGamesCSharp.sln
├── README.md
├── .gitignore
├── Quiz/
│   ├── Quiz.csproj
│   └── Program.cs
└── Hangman/
    ├── Hangman.csproj
    └── Program.cs
```
