
# UserRegistrationMVC

## Жоба туралы
Бұл жоба ASP.NET Core Identity көмегімен пайдаланушыларды тіркеу және жүйеге кіру үшін жасалған.

## Қолданылған технологиялар
- C#
- ASP.NET Core MVC
- ASP.NET Core Identity
- Entity Framework Core
- Microsoft SQL Server
- Bootstrap

## Жобаның мүмкіндіктері
- Жаңа пайдаланушыны тіркеу
- Жүйеге кіру және шығу
- Құпиясөзді тексеру
- Student және Admin рөлдері
- Рөлдер бойынша қолжетімділікті басқару
- Студенттер тізімін көрсету
- Пайдаланушыларды өшіру

## Рөлдер

### Admin
- Студенттер тізімін көреді
- Пайдаланушыларды өшіре алады

### Student
- Студенттер тізімін көреді
- Пайдаланушыларды өшіре алмайды

## Дерекқор
Microsoft SQL Server (LocalDB)

## Жобаны іске қосу

```bash
dotnet restore
dotnet build
dotnet run
```

## Дерекқорды жаңарту

```bash
dotnet ef database update
```

## Автор
Сапар Ержігіт
