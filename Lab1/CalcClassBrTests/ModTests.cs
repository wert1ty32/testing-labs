using System;
using CalcClassBr;
using ErrorLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CalcClassBrTests
{
    /// <summary>
    /// Лабораторна робота №1, варіант 15.
    /// Модульні тести методу CalcClass.Mod (бібліотека CalcClassBr).
    ///
    /// Гілки методу Mod і тести, що їх покривають:
    ///   1) a, b в межах int, b != 0          -> повертає a % b          (Mod_ValidData_...)
    ///   2) a, b в межах int, b == 0          -> DivideByZero, Error 09  (Mod_InvalidData_..., Mod_DivisorZero_...)
    ///   3) a або b поза межами int           -> ArgumentOutOfRange, Error 06
    ///   4) результат поза межами int         -> недосяжна гілка: |a % b| < |b| <= 2^31,
    ///      тому залишок завжди вміщується в int (покрити її неможливо).
    /// </summary>
    [TestClass]
    public class ModTests
    {
        // Якщо у вас SQL Server Express замість LocalDB - замініть Data Source на .\SQLEXPRESS
        private const string Provider = "System.Data.SqlClient";
        private const string ConnStr =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CalcTestDB;Integrated Security=True";

        /// <summary>Контекст тесту; через нього MSTest передає поточний рядок з БД.</summary>
        public TestContext TestContext { get; set; }

        // ---------------------------------------------------------------
        // Тести, керовані даними з БД (Data-Driven Tests)
        // ---------------------------------------------------------------

        /// <summary>
        /// Специфікація 4.2.5.1: для чисел у межах [MININT; MAXINT] і дільника != 0
        /// метод повертає правильний залишок, lastError порожній.
        /// Дані: таблиця dbo.ModValidData.
        /// </summary>
        [TestMethod]
        [DataSource(Provider, ConnStr, "ModValidData", DataAccessMethod.Sequential)]
        public void Mod_ValidData_ReturnsCorrectRemainder()
        {
            long a = Convert.ToInt64(TestContext.DataRow["A"]);
            long b = Convert.ToInt64(TestContext.DataRow["B"]);
            int expected = Convert.ToInt32(TestContext.DataRow["Expected"]);
            string description = Convert.ToString(TestContext.DataRow["Description"]);

            int actual = CalcClass.Mod(a, b);

            Assert.AreEqual(expected, actual, $"Mod({a}, {b}) - {description}");
            Assert.AreEqual(string.Empty, CalcClass.lastError,
                $"lastError має бути порожнім після Mod({a}, {b})");
        }

        /// <summary>
        /// Специфікація 4.2.5.2 і 4.2.5.3: при виході за межі int - Error 06,
        /// при діленні на 0 - Error 09; повідомлення записується в lastError.
        /// Дані: таблиця dbo.ModErrorData.
        /// </summary>
        [TestMethod]
        [DataSource(Provider, ConnStr, "ModErrorData", DataAccessMethod.Sequential)]
        public void Mod_InvalidData_ThrowsAndSetsLastError()
        {
            long a = Convert.ToInt64(TestContext.DataRow["A"]);
            long b = Convert.ToInt64(TestContext.DataRow["B"]);
            string expectedException = Convert.ToString(TestContext.DataRow["ExpectedException"]);
            string expectedError = GetErrorText(Convert.ToString(TestContext.DataRow["ErrorCode"]));
            string description = Convert.ToString(TestContext.DataRow["Description"]);

            Exception caught = null;
            try
            {
                CalcClass.Mod(a, b);
            }
            catch (Exception ex)
            {
                caught = ex;
            }

            Assert.IsNotNull(caught, $"Mod({a}, {b}) мав кинути виняток - {description}");
            Assert.AreEqual(expectedException, caught.GetType().Name,
                $"Невірний тип винятку для Mod({a}, {b}) - {description}");
            Assert.AreEqual(expectedError, CalcClass.lastError,
                $"Невірне повідомлення в lastError для Mod({a}, {b}) - {description}");
        }

        // ---------------------------------------------------------------
        // Додаткові тести без БД
        // ---------------------------------------------------------------

        /// <summary>Ділення на 0 кидає саме DivideByZeroException.</summary>
        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void Mod_DivisorZero_ThrowsDivideByZeroException()
        {
            CalcClass.Mod(10, 0);
        }

        /// <summary>Аргумент поза межами int кидає саме ArgumentOutOfRangeException.</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Mod_ArgumentOutOfRange_ThrowsArgumentOutOfRangeException()
        {
            CalcClass.Mod((long)int.MaxValue + 1, 2);
        }

        /// <summary>
        /// Після помилки успішний виклик Mod має очищати lastError
        /// (перевірка рядка _lastError = "" на початку методу).
        /// </summary>
        [TestMethod]
        public void Mod_SuccessAfterError_ClearsLastError()
        {
            try { CalcClass.Mod(1, 0); } catch (DivideByZeroException) { }
            Assert.AreEqual(ErrorsExpression.ERROR_09, CalcClass.lastError);

            int result = CalcClass.Mod(8, 5);

            Assert.AreEqual(3, result);
            Assert.AreEqual(string.Empty, CalcClass.lastError);
        }

        /// <summary>
        /// Повідомлення Error 06 перезаписує попереднє Error 09 (lastError зберігає останню помилку).
        /// </summary>
        [TestMethod]
        public void Mod_ErrorAfterError_KeepsLastErrorOnly()
        {
            try { CalcClass.Mod(1, 0); } catch (DivideByZeroException) { }
            try { CalcClass.Mod(1, (long)int.MinValue - 1); } catch (ArgumentOutOfRangeException) { }

            Assert.AreEqual(ErrorsExpression.ERROR_06, CalcClass.lastError);
        }

        /// <summary>Перетворює код помилки з БД на текст з ErrorLibrary.</summary>
        private static string GetErrorText(string code)
        {
            switch (code.Trim())
            {
                case "ERROR_06": return ErrorsExpression.ERROR_06;
                case "ERROR_09": return ErrorsExpression.ERROR_09;
                default:
                    Assert.Fail($"Невідомий код помилки в БД: {code}");
                    return null;
            }
        }
    }
}
