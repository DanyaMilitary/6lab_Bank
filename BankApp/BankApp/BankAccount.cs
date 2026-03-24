using System;
using System.Windows.Forms;

namespace BankApp
{
    public class BankAccount
    {
        public string accountNumber;
        public double balance = 0;

        public void Deposit(double amount)
        {
            balance += amount;
            MessageBox.Show($"Внесено {amount}. Текущий баланс: {balance}",
            "Операция внесения",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        }

        public void Withdraw(double amount)
        {
            if (amount > balance)
            {
                MessageBox.Show("Недостаточно средств",
                "Ошибка снятия",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
            else
            {
                balance -= amount;
                MessageBox.Show($"Снято {amount}. Текущий баланс: {balance}",
                "Операция снятия",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            }
        }
    }
}
