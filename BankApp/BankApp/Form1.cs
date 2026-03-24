using System;
using System.Windows.Forms;

namespace BankApp
{
    public partial class Form1 : Form
    {
        private TextBox txtAccountNumber;
        private TextBox txtAmount;
        private Button btnCreateAccount;
        private Button btnDeposit;
        private Button btnWithdraw;
        private Label lblAccountNumber;
        private Label lblAmount;
        private Label lblBalance;
        private Label lblBalanceValue;
        private BankAccount account;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Задача 2: Банковский счет";
            this.Size = new System.Drawing.Size(450, 300);

            lblAccountNumber = new Label() { Text = "Номер счета:", Location = new System.Drawing.Point(30, 30), Size = new System.Drawing.Size(100, 25) };
            txtAccountNumber = new TextBox() { Location = new System.Drawing.Point(140, 30), Size = new System.Drawing.Size(250, 20), Width = 250 };

            btnCreateAccount = new Button() { Text = "Создать счет", Location = new System.Drawing.Point(30, 70), Size = new System.Drawing.Size(100, 30) };
            btnCreateAccount.Click += BtnCreateAccount_Click;

            lblBalance = new Label() { Text = "Баланс:", Location = new System.Drawing.Point(30, 110), Size = new System.Drawing.Size(100, 25), Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold) };
            lblBalanceValue = new Label() { Text = "0", Location = new System.Drawing.Point(140, 110), Size = new System.Drawing.Size(250, 25), Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.Green };

            lblAmount = new Label() { Text = "Сумма:", Location = new System.Drawing.Point(30, 150), Size = new System.Drawing.Size(100, 25) };
            txtAmount = new TextBox() { Location = new System.Drawing.Point(140, 150), Size = new System.Drawing.Size(250, 20), Width = 250 };

            btnDeposit = new Button() { Text = "Внести", Location = new System.Drawing.Point(30, 190), Size = new System.Drawing.Size(100, 30) };
            btnDeposit.Click += BtnDeposit_Click;

            btnWithdraw = new Button() { Text = "Снять", Location = new System.Drawing.Point(140, 190), Size = new System.Drawing.Size(100, 30) };
            btnWithdraw.Click += BtnWithdraw_Click;

            this.Controls.AddRange(new Control[] { lblAccountNumber, txtAccountNumber, btnCreateAccount,
lblBalance, lblBalanceValue, lblAmount, txtAmount,
btnDeposit, btnWithdraw });

            btnDeposit.Enabled = false;
            btnWithdraw.Enabled = false;
        }

        private void BtnCreateAccount_Click(object sender, EventArgs e)
        {
            if (txtAccountNumber.Text != "")
            {
                account = new BankAccount();
                account.accountNumber = txtAccountNumber.Text;
                UpdateBalanceDisplay();
                btnDeposit.Enabled = true;
                btnWithdraw.Enabled = true;
                MessageBox.Show($"Счет {account.accountNumber} создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Введите номер счета!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDeposit_Click(object sender, EventArgs e)
        {
            if (account != null && double.TryParse(txtAmount.Text, out double amount) && amount > 0)
            {
                account.Deposit(amount);
                UpdateBalanceDisplay();
            }
            else
            {
                MessageBox.Show("Введите корректную сумму для внесения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnWithdraw_Click(object sender, EventArgs e)
        {
            if (account != null && double.TryParse(txtAmount.Text, out double amount) && amount > 0)
            {
                account.Withdraw(amount);
                UpdateBalanceDisplay();
            }
            else
            {
                MessageBox.Show("Введите корректную сумму для снятия!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateBalanceDisplay()
        {
            if (account != null)
            {
                lblBalanceValue.Text = account.balance.ToString();
            }
        }
    }
}
