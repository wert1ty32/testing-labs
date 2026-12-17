# Модульне тестування калькулятора

У [ModTests.cs](CalcClassBrTests/ModTests.cs) реалізовано тести для методу `CalcClass.Mod`. Для перевірки коректних і помилкових вхідних даних тести використовують таблиці SQL Server LocalDB.

1. Запустіть SQL Server LocalDB та виконайте [CreateCalcTestDB.sql](CalcClassBrTests/Database/CreateCalcTestDB.sql) у навчальному середовищі. Скрипт створює базу `CalcTestDB` та перестворює таблиці з тестовими даними.
2. Відкрийте [Calculator_Exam_CommandProject.sln](Calculator_Exam_CommandProject.sln) у Visual Studio з підтримкою .NET Framework 4.7.2.
3. Відновіть пакети NuGet та запустіть тести в Test Explorer.

[Опис наборів даних і покриття](CalcClassBrTests/README.md)
