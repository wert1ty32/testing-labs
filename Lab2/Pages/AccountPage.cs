using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BankingWithdraw.Tests.Pages
{
    /// <summary>Кабінет клієнта: вибір рахунку, баланс, операції Deposit / Withdrawl.</summary>
    public class AccountPage : BasePage
    {
        private static readonly By CustomerName   = By.CssSelector("span.fontBig");
        private static readonly By AccountSelect  = By.Id("accountSelect");
        private static readonly By AccountInfo    = By.XPath("//div[@ng-hide='noAccount']");
        private static readonly By BalanceValue   = By.XPath("//div[@ng-hide='noAccount']/strong[2]");

        private static readonly By DepositTab     = By.XPath("//button[@ng-click='deposit()']");
        private static readonly By WithdrawTab    = By.XPath("//button[@ng-click='withdrawl()']");

        private static readonly By FormLabel      = By.XPath("//form[@name='myForm']//label");
        private static readonly By AmountInput    = By.XPath("//form[@name='myForm']//input[@ng-model='amount']");
        private static readonly By SubmitButton   = By.XPath("//form[@name='myForm']//button[@type='submit']");
        private static readonly By Message        = By.XPath("//span[@ng-show='message']");

        private const string DepositSuccess = "Deposit Successful";

        public AccountPage(IWebDriver driver) : base(driver) { }

        public void WaitLoaded(string customerName) =>
            Wait.Until(d => d.FindElement(CustomerName).Text.Trim() == customerName);

        public AccountPage SelectAccount(string accountNumber)
        {
            new SelectElement(WaitVisible(AccountSelect)).SelectByText(accountNumber);
            Wait.Until(d => d.FindElement(AccountInfo).Text.Contains(accountNumber));
            return this;
        }

        public int Balance => int.Parse(WaitVisible(BalanceValue).Text.Trim());

        public string MessageText => WaitVisible(Message).Text.Trim();

        public AccountPage Deposit(int amount)
        {
            OpenForm(DepositTab, "Deposited");
            SubmitAmount(amount);
            Wait.Until(d => d.FindElement(Message).Text.Trim() == DepositSuccess);
            return this;
        }

        public AccountPage Withdraw(int amount)
        {
            OpenForm(WithdrawTab, "Withdrawn");
            SubmitAmount(amount);
            // чекаємо на нове повідомлення саме від операції зняття
            Wait.Until(d =>
            {
                var text = d.FindElement(Message).Text.Trim();
                return text.Length > 0 && text != DepositSuccess;
            });
            return this;
        }

        /// <summary>
        /// AngularJS перемальовує форму після кліку по вкладці, тому чекаємо,
        /// доки підпис форми зміниться ("Amount to be Withdrawn" / "Deposited").
        /// </summary>
        private void OpenForm(By tab, string labelPart)
        {
            WaitClickable(tab).Click();
            Wait.Until(d => d.FindElement(FormLabel).Text.Contains(labelPart));
        }

        private void SubmitAmount(int amount)
        {
            var input = WaitVisible(AmountInput);
            input.Clear();
            input.SendKeys(amount.ToString());
            WaitClickable(SubmitButton).Click();
        }
    }
}
