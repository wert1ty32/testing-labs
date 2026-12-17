/* =====================================================================
   Лабораторна робота №1, варіант 15
   База тестових даних для модульних тестів методу CalcClass.Mod
   (бібліотека CalcClassBr).

   Запуск: SSMS -> підключитися до (localdb)\MSSQLLocalDB -> виконати скрипт
   або з командного рядка:
       sqlcmd -S "(localdb)\MSSQLLocalDB" -i CreateCalcTestDB.sql
   ===================================================================== */

IF DB_ID(N'CalcTestDB') IS NULL
    CREATE DATABASE CalcTestDB;
GO

USE CalcTestDB;
GO

IF OBJECT_ID(N'dbo.ModValidData', N'U') IS NOT NULL DROP TABLE dbo.ModValidData;
IF OBJECT_ID(N'dbo.ModErrorData', N'U') IS NOT NULL DROP TABLE dbo.ModErrorData;
GO

/* ---------------------------------------------------------------------
   Таблиця 1. Коректні вхідні дані (специфікація п. 4.2.5.1):
   a, b в межах [MININT; MAXINT], b <> 0  ->  метод повертає залишок,
   lastError = "".
   Знак залишку в C# збігається зі знаком діленого.
   --------------------------------------------------------------------- */
CREATE TABLE dbo.ModValidData
(
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    A           BIGINT        NOT NULL,   -- ділене
    B           BIGINT        NOT NULL,   -- дільник
    Expected    INT           NOT NULL,   -- очікуваний залишок
    Description NVARCHAR(200) NOT NULL
);
GO

INSERT INTO dbo.ModValidData (A, B, Expected, Description) VALUES
( 10,           3,           1,           N'Додатні числа, є залишок'),
( 9,            3,           0,           N'Ділення без залишку'),
( 100,          7,           2,           N'Звичайний випадок'),
( -10,          3,          -1,           N'Від''ємне ділене'),
( 10,          -3,           1,           N'Від''ємний дільник'),
( -10,         -3,          -1,           N'Обидва від''ємні'),
( -7,           10,         -7,           N'Від''ємне ділене за модулем менше за дільник'),
( 0,            5,           0,           N'Нульове ділене'),
( 3,            10,          3,           N'Ділене менше за дільник'),
( 7,            1,           0,           N'Дільник 1'),
( 7,           -1,           0,           N'Дільник -1'),
( 2147483647,   2,           1,           N'Ділене = MAXINT'),
( -2147483648,  2,           0,           N'Ділене = MININT'),
( -2147483648, -1,           0,           N'MININT mod -1 (у типі int це переповнення)'),
( 2147483647,   2147483647,  0,           N'MAXINT mod MAXINT'),
( -2147483648,  2147483647, -1,           N'MININT mod MAXINT'),
( 2147483647,  -2147483648,  2147483647,  N'MAXINT mod MININT'),
( 2147483646,   2147483647,  2147483646,  N'MAXINT-1 mod MAXINT'),
( -2147483647, -2147483648, -2147483647,  N'MININT+1 mod MININT'),
( -1,          -2147483648, -1,           N'-1 mod MININT');
GO

/* ---------------------------------------------------------------------
   Таблиця 2. Некоректні вхідні дані:
   - b = 0 (a в межах)              -> DivideByZeroException, Error 09 (п. 4.2.5.3)
   - a або b поза [MININT; MAXINT]   -> ArgumentOutOfRangeException, Error 06 (п. 4.2.5.2)
   ErrorCode - ім'я константи з ErrorLibrary.ErrorsExpression.
   --------------------------------------------------------------------- */
CREATE TABLE dbo.ModErrorData
(
    Id                INT IDENTITY(1,1) PRIMARY KEY,
    A                 BIGINT        NOT NULL,
    B                 BIGINT        NOT NULL,
    ExpectedException NVARCHAR(100) NOT NULL,  -- ім'я типу винятку
    ErrorCode         NVARCHAR(10)  NOT NULL,  -- ERROR_06 / ERROR_09
    Description       NVARCHAR(200) NOT NULL
);
GO

INSERT INTO dbo.ModErrorData (A, B, ExpectedException, ErrorCode, Description) VALUES
( 5,                     0,           N'DivideByZeroException',       N'ERROR_09', N'Ділення на 0'),
( 0,                     0,           N'DivideByZeroException',       N'ERROR_09', N'0 mod 0'),
( -5,                    0,           N'DivideByZeroException',       N'ERROR_09', N'Від''ємне ділене, дільник 0'),
( 2147483647,            0,           N'DivideByZeroException',       N'ERROR_09', N'MAXINT mod 0'),
( -2147483648,           0,           N'DivideByZeroException',       N'ERROR_09', N'MININT mod 0'),
( 2147483648,            3,           N'ArgumentOutOfRangeException', N'ERROR_06', N'Ділене = MAXINT+1'),
( -2147483649,           3,           N'ArgumentOutOfRangeException', N'ERROR_06', N'Ділене = MININT-1'),
( 3,                     2147483648,  N'ArgumentOutOfRangeException', N'ERROR_06', N'Дільник = MAXINT+1'),
( 3,                    -2147483649,  N'ArgumentOutOfRangeException', N'ERROR_06', N'Дільник = MININT-1'),
( 2147483648,            2147483648,  N'ArgumentOutOfRangeException', N'ERROR_06', N'Обидва аргументи поза межами'),
( 2147483648,            0,           N'ArgumentOutOfRangeException', N'ERROR_06', N'Ділене поза межами і дільник 0: перевірка меж іде першою'),
( 9223372036854775807,   1,           N'ArgumentOutOfRangeException', N'ERROR_06', N'Ділене = long.MaxValue'),
( -9223372036854775808,  1,           N'ArgumentOutOfRangeException', N'ERROR_06', N'Ділене = long.MinValue'),
( 1,                     9223372036854775807, N'ArgumentOutOfRangeException', N'ERROR_06', N'Дільник = long.MaxValue');
GO

SELECT 'ModValidData' AS TableName, COUNT(*) AS Rows FROM dbo.ModValidData
UNION ALL
SELECT 'ModErrorData', COUNT(*) FROM dbo.ModErrorData;
GO
