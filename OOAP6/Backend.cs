using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOAP6
{
    public interface IPayment
    {
        bool Withdraw(decimal amount);
        decimal GetBalance();
    }

    public class BankAccount : IPayment
    {
        private decimal _balance;

        public BankAccount(decimal initialBalance)
        {
            _balance = initialBalance;
        }

        public bool Withdraw(decimal amount)
        {
            if (_balance >= amount)
            {
                _balance -= amount;
                return true;
            }
            return false;
        }

        public decimal GetBalance() => _balance;
    }

    public class BankCheck : IPayment
    {
        private BankAccount _realAccount;

        public BankCheck(BankAccount account)
        {
            _realAccount = account;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                MessageBox.Show("Сума чека має бути більшою за нуль!");
                return false;
            }

            bool success = _realAccount.Withdraw(amount);

            if (success)
                MessageBox.Show($"Чек на суму {amount:C} успішно переведено в готівку.");
            else
                MessageBox.Show("Помилка: Недостатньо коштів на рахунку для цього чека!");

            return success;
        }

        public decimal GetBalance() => _realAccount.GetBalance();
    }
}
