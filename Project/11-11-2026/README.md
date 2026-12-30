# Училищна библиотека

Стоян Томов, Мартин Димаров и Росица Парапанова, 11В.

Уеб приложението управлява книги, жанрове, читатели и заемания. Началното табло показва статистика за каталога, просрочените заемания и предстоящите срокове. Данните се пазят в SQL Server.

## Стартиране

Нужни са .NET 9 SDK, EF Core CLI 9.x и SQL Server Express LocalDB. Отворете терминал в папката `Project/11-11-2026` и изпълнете:

```powershell
dotnet tool install --global dotnet-ef --version '9.*'
dotnet ef database update --project SchoolLibrary.Data --startup-project SchoolLibrary.ConsoleApp
dotnet run --project SchoolLibrary.ConsoleApp --no-launch-profile --urls http://localhost:5182
```

Ако `dotnet-ef` вече е инсталиран, пропуснете първата команда. Отворете [домашната страница](http://localhost:5182/).

Връзката се задава в `SchoolLibrary.ConsoleApp/appsettings.json` или чрез променливата `ConnectionStrings__Library`. По подразбиране се използват `(localdb)\MSSQLLocalDB`, база `SchoolLibrary` и Windows Authentication. Миграцията създава таблиците и зарежда 10 книги, 4 жанра, 5 читатели и 3 заемания.

## Проекти

- `SchoolLibrary.ConsoleApp` е ASP.NET Core MVC стартовият проект с контролери и Razor изгледи.
- `SchoolLibrary.Services` проверява правилата за библиотеката и обслужва контролерите.
- `SchoolLibrary.Data` съдържа EF Core моделите, хранилищата и миграцията за SQL Server.
- `SchoolLibrary.Tests` проверява услугите с тестови данни. Стартира се с `dotnet test SchoolLibrary.sln`.
