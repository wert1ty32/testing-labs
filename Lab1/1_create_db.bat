@echo off
chcp 65001 >nul
echo Запуск LocalDB...
sqllocaldb start MSSQLLocalDB
echo Створення бази CalcTestDB...
sqlcmd -S "(localdb)\MSSQLLocalDB" -f 65001 -i "%~dp0CalcClassBrTests\Database\CreateCalcTestDB.sql"
echo.
echo Готово. Якщо вище є таблиця з кількістю рядків 20 і 14 - база створена.
pause
