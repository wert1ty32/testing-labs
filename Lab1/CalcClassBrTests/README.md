# Лабораторна робота №1, варіант 15: модульні тести для CalcClassBr.Mod

## Що в папці
- `ModTests.cs`: 6 тестів MSTest, два з них беруть дані з бази (data-driven).
- `Database/CreateCalcTestDB.sql`: створює базу `CalcTestDB` із двома таблицями:
  - `ModValidData`: 20 коректних наборів (a, b, очікуваний залишок);
  - `ModErrorData`: 14 некоректних наборів (a, b, очікуваний виняток, код помилки).
- `CalcClassBrTests.csproj`: тестовий проєкт (.NET Framework 4.7.2), уже доданий у `Calculator_Exam_CommandProject.sln`.

## Як запустити
1. **Створити базу.** У SSMS підключіться до `(localdb)\MSSQLLocalDB` і виконайте `Database/CreateCalcTestDB.sql`.
   Або з командного рядка:
   `sqlcmd -S "(localdb)\MSSQLLocalDB" -i Database\CreateCalcTestDB.sql`
   Якщо у вас SQL Server Express, а не LocalDB, змініть `Data Source` у константі `ConnStr` в `ModTests.cs` на `.\SQLEXPRESS`.
2. Відкрийте `Calculator_Exam_CommandProject.sln` у Visual Studio. NuGet-пакети MSTest відновляться під час збірки.
3. Відкрийте **Test → Test Explorer → Run All**.
4. Покриття коду: **Test → Analyze Code Coverage for All Tests** (працює у VS Enterprise; у Community можна поставити розширення Fine Code Coverage).

## Покриття методу Mod
| Гілка в коді | Чим покрито |
|---|---|
| a, b в межах int, b ≠ 0 → `a % b` | `ModValidData` (20 рядків) |
| b = 0 → `DivideByZeroException`, Error 09 | `ModErrorData` (5 рядків) + окремий тест з `[ExpectedException]` |
| a або b поза межами int → `ArgumentOutOfRangeException`, Error 06 | `ModErrorData` (9 рядків) + окремий тест з `[ExpectedException]` |
| `_lastError = ""` на початку методу | `Mod_SuccessAfterError_ClearsLastError` |
| результат поза межами int → Error 06 | **недосяжна гілка**: \|a mod b\| < \|b\| ≤ 2³¹, тому залишок завжди вміщується в int |

Тож досяжне покриття становить 100 %. Блок для «результату поза межами» (останній `else`) — мертвий код, і його варто згадати у висновках звіту.

## Зауваження до коду, які можна включити у звіт
- `new ArgumentOutOfRangeException(_lastError)`: конструктор з одним рядком приймає **ім'я параметра**, а не повідомлення. Тому текст Error 06 потрапляє в `ParamName`, а `ex.Message` містить стандартний англійський текст. Тести перевіряють `lastError`, як того вимагає специфікація (п. 4.2.5.2).
- Перевірка меж виконується раніше за перевірку на нуль: `Mod(2147483648, 0)` дає Error 06, а не Error 09. Це зафіксовано окремим рядком у `ModErrorData`.
