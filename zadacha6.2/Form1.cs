namespace zadacha6._2
{
    public partial class Form1 : Form
    {
        private BankAccount account;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            account = new BankAccount();
            account.accountNumber = "1234567890";
            labelAccountNumber.Text = $"Номер счета: {account.accountNumber}";
            UpdateBalanceDisplay();
        }

        private void buttonDeposit_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBoxAmount.Text, out double amount) && amount > 0)
            {
                string result = account.Deposit(amount);
                listBoxOperations.Items.Insert(0, result);
                UpdateBalanceDisplay();
                textBoxAmount.Clear();
            }
            else
            {
                MessageBox.Show("Введите корректную сумму для внесения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonWithdraw_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBoxAmount.Text, out double amount) && amount > 0)
            {
                string result = account.Withdraw(amount);
                listBoxOperations.Items.Insert(0, result);
                UpdateBalanceDisplay();
                textBoxAmount.Clear();
            }
            else
            {
                MessageBox.Show("Введите корректную сумму для снятия", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonTestSequence_Click(object sender, EventArgs e)
        {
            account = new BankAccount();
            account.accountNumber = "1234567890";
            labelAccountNumber.Text = $"Номер счета: {account.accountNumber}";
            listBoxOperations.Items.Clear();

            string result1 = account.Deposit(500);
            listBoxOperations.Items.Add(result1);

            string result2 = account.Withdraw(200);
            listBoxOperations.Items.Add(result2);

            string result3 = account.Withdraw(400);
            listBoxOperations.Items.Add(result3);

            UpdateBalanceDisplay();
        }

        private void UpdateBalanceDisplay()
        {
            labelBalance.Text = $"Баланс: {account.balance} руб.";
        }
    }
}
