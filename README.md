# Дневник изучения слов

Десктопное приложение для ведения словаря иностранных слов: слово, перевод, пример фразы и отметка «выучено». Поддерживает просмотр карточек, добавление, редактирование и удаление записей с подтверждением.

**Вариант:** словарь иностранных слов с переводом и отметкой о заучивании.

## Стек технологий

| Компонент | Версия / назначение |
|---|---|
| C# / Windows Forms | UI приложения |
| .NET | 10 (`net10.0-windows`) |
| Entity Framework Core | 10.0.16, Code First + LINQ |
| Microsoft.EntityFrameworkCore.Sqlite | 10.0.16 |
| Microsoft.EntityFrameworkCore.Design | 10.0.16 |
| dotnet-ef | 10.0.16 (локальный инструмент) |
| SQLite | локальный файл `words.db` |

Версии EF Core-пакетов и `dotnet-ef` согласованы по мажорной версии.

## Структура проекта

```
.
├── WordDiary.slnx                 # решение
├── dotnet-tools.json              # локальный dotnet-ef 10.0.16
├── PLAN.md                        # план разработки
├── README.md
└── WordDiary/
    ├── Program.cs                 # точка входа, применение миграций
    ├── Models/WordCard.cs         # сущность: Id, ForeignWord, Translation, Example, IsLearned
    ├── Data/AppDbContext.cs       # DbContext, подключение к SQLite, конфигурация полей
    ├── Controls/WordCardControl.cs# карточка слова (UserControl), события Edit/Delete/Learned
    ├── Forms/
    │   ├── MainForm.cs            # главная форма, FlowLayoutPanel, CRUD
    │   └── WordEditForm.cs        # диалог добавления/редактирования
    └── Migrations/                # миграция InitialCreate
```

## Восстановление пакетов

Из корня репозитория:

```bash
dotnet tool restore
dotnet restore
```

## Применение миграций

```bash
dotnet ef database update --project WordDiary
```

Либо просто запустить приложение — миграции применяются автоматически при старте (`Database.Migrate()`). Файл базы `words.db` создаётся локально и исключён из Git.

## Запуск

```bash
dotnet run --project WordDiary
```

## Примечания

- Список слов отображается карточками в `FlowLayoutPanel`; `DataGridView` не используется.
- Работа с данными — только через EF Core и LINQ, без прямых SQL-запросов и `Microsoft.Data.Sqlite`.
- Взаимодействие карточки и главной формы построено на событиях C# (`event`).
