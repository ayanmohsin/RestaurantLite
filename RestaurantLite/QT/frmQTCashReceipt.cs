using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantLite
{
    public partial class frmQTCashReceipt : Form
    {
        public frmQTCashReceipt()
        {
            InitializeComponent();
        }
        DataSet _DataSource;
        bool _isSuccess = false;
        public bool isSuccess { get { return _isSuccess; } set { _isSuccess = value; } }
        public DataSet DataSource { get { return _DataSource; } set { _DataSource = value; } }

        private void frmQTCashReceipt_Load(object sender, EventArgs e)
        {

            numBillAmount.DataBindings.Add("Value", _DataSource.Tables[0], "BillAmount", true);
            numTaxPercentage.DataBindings.Add("Value", _DataSource.Tables[0], "TaxPer", true);
            numTaxAmount.DataBindings.Add("Value", _DataSource.Tables[0], "TaxAmount", true, DataSourceUpdateMode.OnPropertyChanged);
            numDiscount.DataBindings.Add("Value", _DataSource.Tables[0], "Discount", true, DataSourceUpdateMode.OnPropertyChanged);
            numCashReceipt.DataBindings.Add("Value", _DataSource.Tables[0], "CashReceipt", true, DataSourceUpdateMode.OnPropertyChanged);
            numBalance.DataBindings.Add("Value", _DataSource.Tables[0], "Balance", true, DataSourceUpdateMode.OnPropertyChanged);
            numTotalAmount.DataBindings.Add("Value", _DataSource.Tables[0], "TotalAmount", true, DataSourceUpdateMode.OnPropertyChanged);
            numCashReceipt.Focus();
            Calculate();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            // ── Form base ─────────────────────────────────────────────
            this.BackColor = UITheme.BgDark;
            this.ForeColor = UITheme.TextPrimary;
            this.Text      = "Cash Receipt";

            tableLayoutPanel1.BackColor = UITheme.BgDark;

            // ── Labels ────────────────────────────────────────────────
            Font lblFont = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            foreach (System.Windows.Forms.Label lbl in new[] { label1, label2, label3, label4, label5, label6 })
            {
                lbl.ForeColor = UITheme.TextGold;
                lbl.BackColor = System.Drawing.Color.Transparent;
                lbl.Font      = lblFont;
            }

            // Custom label text to be cleaner
            label1.Text = "Bill Amount";
            label2.Text = "Tax Amount";
            label6.Text = "Discount";
            label3.Text = "Total Amount";
            label4.Text = "Cash Receipt";
            label5.Text = "Balance";

            // ── Numeric inputs ────────────────────────────────────────
            UITheme.StyleNumeric(numBillAmount,   UITheme.BgInput);
            UITheme.StyleNumeric(numTaxPercentage,UITheme.BgInput);
            UITheme.StyleNumeric(numTaxAmount,    UITheme.BgInput);
            UITheme.StyleNumeric(numTotalAmount,  UITheme.BgInput, UITheme.AccentGold);
            UITheme.StyleNumeric(numCashReceipt,  UITheme.BgCard,  System.Drawing.Color.White);
            UITheme.StyleNumeric(numBalance,      UITheme.StatusRed, System.Drawing.Color.White);
            numDiscount.BackColor = UITheme.BgCard;
            numDiscount.ForeColor = UITheme.AccentOrange;

            // ── Action buttons ────────────────────────────────────────
            UITheme.StyleButton(btnSave,     UITheme.BtnSave,    new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold));
            UITheme.StyleButton(btnFullPaid, UITheme.BtnPayment, new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold));
            btnSave.Text     = "  ✔  Save";
            btnFullPaid.Text = "  ₪  Full Paid";
        }

        private void Calculate()
        {
            decimal dBillAmount = numBillAmount.Value;
            decimal dTaxAmount = numTaxAmount.Value;
            decimal dDiscount = numDiscount.Value;
            decimal dCashReceipt = numCashReceipt.Value;
            decimal dTotalAmount = numTotalAmount.Value;

            decimal dTotalAmount2 = ((dBillAmount + dTaxAmount) - dDiscount);
            if (dTotalAmount2 >=0)
            {
                numTotalAmount.Value = dTotalAmount2;
        
            }
            else
            {
                numTotalAmount.Value = 0;
            }
       
            decimal dBalance=dCashReceipt-((dBillAmount + dTaxAmount) - dDiscount);
            if (dBalance <0)
	        {
	        	   numBalance.Value = 0;
	        }
            else
            {
                numBalance.Value = dBalance;
            }

          
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            numCashReceipt.Value = numTotalAmount.Value;
            Calculate();

            decimal dCashReceipt = numCashReceipt.Value;
            decimal dTotalAmount = numTotalAmount.Value;
            if (dCashReceipt < dTotalAmount)
            {
                numCashReceipt.Focus();
            }
            else
            {
                _isSuccess = true;
                this.Close();
            }
            
        }

        private void numDiscount_ValueChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void numCashReceipt_ValueChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void numTaxAmount_ValueChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void frmQTCashReceipt_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void numCashReceipt_KeyPress(object sender, KeyPressEventArgs e)
        {
      
        }

        private void numCashReceipt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                decimal dCashReceipt = numCashReceipt.Value;
                decimal dTotalAmount = numTotalAmount.Value;
                if (dCashReceipt< dTotalAmount)
                {
                    numCashReceipt.Focus();
                }
                else
                {
                    btnSave.Focus();
                }
            }
            
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}
