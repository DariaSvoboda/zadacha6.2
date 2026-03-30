using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadacha6._2
{
    public class BankAccount
    {
        public string accountNumber;
        public double balance = 0;

        public string Deposit(double amount)
        {
            balance += amount;
            return $"Внесено {amount}. Текущий баланс: {balance}";
        }

        public string Withdraw(double amount)
        {
            if (amount > balance)
            {
                return "Недостаточно средств";
            }
            balance -= amount;
            return $"Снято {amount}. Текущий баланс: {balance}";
        }
    }
}