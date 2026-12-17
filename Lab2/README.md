# BankingWithdraw.Tests — ЛР №2, варіант 15

Web-тести операції **Withdraw** для [XYZ Bank](https://www.globalsqa.com/angularJs-protractor/BankingProject)
(Customer Login → Harry Potter → рахунок 1004) на C# з Selenium WebDriver, SpecFlow (BDD, Gherkin) і Page Object Pattern.

## Структура

```
BankingWithdraw.Tests/
├── Features/Withdraw.feature        # сценарії мовою Gherkin
├── Pages/                           # Page Objects
│   ├── BasePage.cs
│   ├── HomePage.cs
│   ├── CustomerLoginPage.cs
│   └── AccountPage.cs
├── StepDefinitions/WithdrawSteps.cs # зв'язок кроків Gherkin з кодом
└── Hooks/WebDriverHooks.cs          # запуск/закриття Chrome, скріншот при падінні
```

## Запуск

Потрібні .NET 8 SDK і Google Chrome. ChromeDriver завантажить Selenium Manager.

```bash
dotnet test
# без вікна браузера
HEADLESS=1 dotnet test        # Windows PowerShell: $env:HEADLESS=1; dotnet test
# лише негативний сценарій
dotnet test --filter "Category=negative"
```

У Visual Studio 2022: встановити розширення SpecFlow (або Reqnroll) для підсвітки `.feature`,
відкрити Test Explorer → Run All.

## Сценарії

| Сценарій | Зняти | Очікувано |
| --- | --- | --- |
| Сума менша за баланс | 300 з 1000 | "Transaction successful", баланс 700 |
| Увесь баланс | 1000 з 1000 | "Transaction successful", баланс 0 |
| Більше за баланс | 1500 з 1000 | повідомлення про помилку, баланс 1000 |
| Scenario Outline | 1 / 250 / 999 | баланс 999 / 750 / 1 |
