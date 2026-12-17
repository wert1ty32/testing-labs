# Лабораторна робота № 3. Тестування Web API

Норенко Дмитро, ПМ-33. Варіант: загальний.

## Завдання
- Restful Booker: створення, читання, оновлення і видалення бронювання, а також
  відхилення неавторизованого оновлення.
- PokéAPI (категорія Games & Comics у Public API Lists): два відомі покемони,
  пагінація та невідомий ресурс.

## Запуск
1. У Visual Studio відкрити WebApi.Tests/WebApi.Tests.csproj.
2. Встановити .NET 8 SDK або новіший SDK з пакетом націлювання .NET 8.
3. Відновити NuGet-пакети; потрібен доступ до api.nuget.org.
4. Test → Test Explorer → Run All Tests.

Або в терміналі з кореня проєкту:
```powershell
dotnet test WebApi.Tests/WebApi.Tests.csproj --logger "trx;LogFileName=lab3.trx"
dotnet test WebApi.Tests/WebApi.Tests.csproj --filter "Category=booker"
dotnet test WebApi.Tests/WebApi.Tests.csproj --filter "Category=pokemon"
```

Дев'ять тестових випадків (5 Booker + 4 PokéAPI). Під час роботи потрібен доступ
до публічних API. Тестові записи мають унікальні імена та прибираються після
сценарію. Не запускати паралельно: демонстраційний сервер спільний і періодично
скидає дані. Значення admin/password123 є публічними демо-даними з документації.

## Документація
- https://restful-booker.herokuapp.com/apidoc/index.html
- https://github.com/public-api-lists/public-api-lists#games--comics
- https://pokeapi.co/docs/v2
- https://restsharp.dev/
- https://www.nuget.org/packages/RestSharp/112.1.0

Щоб розмістити код на GitHub, створіть власний репозиторій та завантажте ці файли
(без bin, obj, .vs), після чого внесіть його URL у розділ 9 звіту.

