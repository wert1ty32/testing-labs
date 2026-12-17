@echo off
chcp 65001 >nul
echo Вміст тестових таблиць:
sqlcmd -S "(localdb)\MSSQLLocalDB" -d CalcTestDB -f 65001 -W -Q "SELECT * FROM dbo.ModValidData; SELECT * FROM dbo.ModErrorData;"
pause
