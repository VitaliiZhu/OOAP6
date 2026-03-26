using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOAP6
{
    public partial class Form1 : Form
    {
        private BankAccount _myAccount;
        private IPayment _checkProxy;
        public Form1()
        {
            InitializeComponent();
            _myAccount = new BankAccount(5000);
            _checkProxy = new BankCheck(_myAccount);

            UpdateBalanceUI();
        }
        private void btnPay_Click(object sender, EventArgs e)
        {
            decimal amount;
            if (decimal.TryParse(txtAmount.Text, out amount))
            {
                _checkProxy.Withdraw(amount);

                UpdateBalanceUI();
            }
            else
            {
                MessageBox.Show($"Помилка: введіть число", "Критична помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

           
        }

        private void UpdateBalanceUI()
        {
            lblBalance.Text = $"Залишок на рахунку: {_checkProxy.GetBalance():C}";
        }

        private void lblBalance_Click(object sender, EventArgs e)
        {

        }
    }
}
