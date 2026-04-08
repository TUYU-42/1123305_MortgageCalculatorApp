using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace MortgageCalculatorApp
{
    public class MortgageForm : Form
    {
        private Label lblTitle;

        private Label lblHousePrice;
        private TextBox txtHousePrice;

        private GroupBox grpDownPaymentMode;
        private RadioButton rdoPercent;
        private RadioButton rdoAmount;

        private Label lblDownPayment;
        private TextBox txtDownPayment;

        private Label lblInterestRate;
        private TextBox txtInterestRate;

        private Label lblLoanYears;
        private TextBox txtLoanYears;

        private Label lblGraceYears;
        private TextBox txtGraceYears;

        private Button btnCalculate;
        private Button btnClear;

        private GroupBox grpResult;
        private Label lblLoanAmountValue;
        private Label lblMonthlyPaymentValue;
        private Label lblGracePaymentValue;
        private Label lblFirstInterestValue;
        private Label lblFirstPrincipalValue;
        private Label lblTotalInterestValue;
        private Label lblTotalRepaymentValue;

        public MortgageForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            Text = "個人房貸試算器";
            Size = new Size(760, 620);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Microsoft JhengHei", 10);

            lblTitle = new Label
            {
                Text = "個人房貸試算器",
                Font = new Font("Microsoft JhengHei", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(270, 20)
            };
            Controls.Add(lblTitle);

            int leftLabel = 60;
            int leftInput = 240;
            int top = 80;
            int rowGap = 50;

            lblHousePrice = new Label
            {
                Text = "房屋總價 (元)：",
                AutoSize = true,
                Location = new Point(leftLabel, top)
            };
            txtHousePrice = new TextBox
            {
                Location = new Point(leftInput, top - 3),
                Width = 180,
                Text = "12000000"
            };

            Controls.Add(lblHousePrice);
            Controls.Add(txtHousePrice);

            grpDownPaymentMode = new GroupBox
            {
                Text = "自備款輸入方式",
                Location = new Point(450, 70),
                Size = new Size(220, 70)
            };

            rdoPercent = new RadioButton
            {
                Text = "百分比 (%)",
                Location = new Point(20, 28),
                AutoSize = true,
                Checked = true
            };

            rdoAmount = new RadioButton
            {
                Text = "金額 (元)",
                Location = new Point(120, 28),
                AutoSize = true
            };

            grpDownPaymentMode.Controls.Add(rdoPercent);
            grpDownPaymentMode.Controls.Add(rdoAmount);
            Controls.Add(grpDownPaymentMode);

            top += rowGap;

            lblDownPayment = new Label
            {
                Text = "自備款 (%)：",
                AutoSize = true,
                Location = new Point(leftLabel, top)
            };
            txtDownPayment = new TextBox
            {
                Location = new Point(leftInput, top - 3),
                Width = 180,
                Text = "20"
            };
            Controls.Add(lblDownPayment);
            Controls.Add(txtDownPayment);

            rdoPercent.CheckedChanged += DownPaymentModeChanged;
            rdoAmount.CheckedChanged += DownPaymentModeChanged;

            top += rowGap;

            lblInterestRate = new Label
            {
                Text = "年利率 (%)：",
                AutoSize = true,
                Location = new Point(leftLabel, top)
            };
            txtInterestRate = new TextBox
            {
                Location = new Point(leftInput, top - 3),
                Width = 180,
                Text = "2.15"
            };
            Controls.Add(lblInterestRate);
            Controls.Add(txtInterestRate);

            top += rowGap;

            lblLoanYears = new Label
            {
                Text = "貸款年限 (年)：",
                AutoSize = true,
                Location = new Point(leftLabel, top)
            };
            txtLoanYears = new TextBox
            {
                Location = new Point(leftInput, top - 3),
                Width = 180,
                Text = "30"
            };
            Controls.Add(lblLoanYears);
            Controls.Add(txtLoanYears);

            top += rowGap;

            lblGraceYears = new Label
            {
                Text = "寬限期 (年，可填0)：",
                AutoSize = true,
                Location = new Point(leftLabel, top)
            };
            txtGraceYears = new TextBox
            {
                Location = new Point(leftInput, top - 3),
                Width = 180,
                Text = "0"
            };
            Controls.Add(lblGraceYears);
            Controls.Add(txtGraceYears);

            btnCalculate = new Button
            {
                Text = "開始計算",
                Size = new Size(120, 40),
                Location = new Point(180, 330),
                BackColor = Color.LightSkyBlue
            };
            btnCalculate.Click += BtnCalculate_Click;

            btnClear = new Button
            {
                Text = "清除",
                Size = new Size(120, 40),
                Location = new Point(340, 330),
                BackColor = Color.Gainsboro
            };
            btnClear.Click += BtnClear_Click;

            Controls.Add(btnCalculate);
            Controls.Add(btnClear);

            grpResult = new GroupBox
            {
                Text = "試算結果",
                Location = new Point(60, 390),
                Size = new Size(620, 170)
            };

            AddResultRow(grpResult, "貸款總金額：", out lblLoanAmountValue, 25);
            AddResultRow(grpResult, "每月應繳金額：", out lblMonthlyPaymentValue, 50);
            AddResultRow(grpResult, "寬限期每月利息：", out lblGracePaymentValue, 75);
            AddResultRow(grpResult, "首期利息：", out lblFirstInterestValue, 100);
            AddResultRow(grpResult, "首期本金：", out lblFirstPrincipalValue, 125);
            AddResultRow(grpResult, "總利息支出：", out lblTotalInterestValue, 25, 320);
            AddResultRow(grpResult, "總還款金額：", out lblTotalRepaymentValue, 50, 320);

            Controls.Add(grpResult);
        }

        private void AddResultRow(Control parent, string title, out Label valueLabel, int top, int left = 20)
        {
            Label lblTitle = new Label
            {
                Text = title,
                AutoSize = true,
                Location = new Point(left, top)
            };

            valueLabel = new Label
            {
                Text = "0.00",
                AutoSize = true,
                ForeColor = Color.DarkBlue,
                Font = new Font("Microsoft JhengHei", 10, FontStyle.Bold),
                Location = new Point(left + 130, top)
            };

            parent.Controls.Add(lblTitle);
            parent.Controls.Add(valueLabel);
        }

        private void DownPaymentModeChanged(object sender, EventArgs e)
        {
            if (rdoPercent.Checked)
            {
                lblDownPayment.Text = "自備款 (%)：";
                txtDownPayment.Text = "20";
            }
            else
            {
                lblDownPayment.Text = "自備款金額 (元)：";
                txtDownPayment.Text = "2400000";
            }
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(txtHousePrice.Text, out double housePrice) || housePrice <= 0)
                {
                    ShowError("房屋總價必須是大於 0 的數字。");
                    return;
                }

                if (!double.TryParse(txtDownPayment.Text, out double downInput) || downInput < 0)
                {
                    ShowError("自備款必須是有效數字。");
                    return;
                }

                if (!double.TryParse(txtInterestRate.Text, out double annualRate) || annualRate < 0)
                {
                    ShowError("年利率必須是 0 以上的數字。");
                    return;
                }

                if (!int.TryParse(txtLoanYears.Text, out int loanYears) || loanYears <= 0)
                {
                    ShowError("貸款年限必須是大於 0 的整數。");
                    return;
                }

                if (!int.TryParse(txtGraceYears.Text, out int graceYears) || graceYears < 0)
                {
                    ShowError("寬限期必須是 0 以上的整數。");
                    return;
                }

                if (graceYears >= loanYears)
                {
                    ShowError("寬限期不能大於或等於貸款年限。");
                    return;
                }

                double downPaymentAmount;

                if (rdoPercent.Checked)
                {
                    if (downInput < 0 || downInput >= 100)
                    {
                        ShowError("若使用百分比，自備款必須介於 0 到 100 之間。");
                        return;
                    }
                    downPaymentAmount = housePrice * (downInput / 100.0);
                }
                else
                {
                    if (downInput >= housePrice)
                    {
                        ShowError("自備款金額不能大於或等於房屋總價。");
                        return;
                    }
                    downPaymentAmount = downInput;
                }

                double loanAmount = housePrice - downPaymentAmount;
                double monthlyRate = annualRate / 100.0 / 12.0;
                int totalMonths = loanYears * 12;
                int graceMonths = graceYears * 12;
                int repaymentMonths = totalMonths - graceMonths;

                double monthlyPaymentAfterGrace;
                if (monthlyRate == 0)
                {
                    monthlyPaymentAfterGrace = loanAmount / repaymentMonths;
                }
                else
                {
                    double factor = Math.Pow(1 + monthlyRate, repaymentMonths);
                    monthlyPaymentAfterGrace = loanAmount * monthlyRate * factor / (factor - 1);
                }

                double graceMonthlyInterest = loanAmount * monthlyRate;

                double firstInterest;
                double firstPrincipal;

                if (graceMonths > 0)
                {
                    firstInterest = graceMonthlyInterest;
                    firstPrincipal = 0;
                }
                else
                {
                    firstInterest = loanAmount * monthlyRate;
                    firstPrincipal = monthlyPaymentAfterGrace - firstInterest;
                }

                double totalInterest;
                if (graceMonths > 0)
                {
                    totalInterest = graceMonthlyInterest * graceMonths +
                                    (monthlyPaymentAfterGrace * repaymentMonths - loanAmount);
                }
                else
                {
                    totalInterest = monthlyPaymentAfterGrace * totalMonths - loanAmount;
                }

                double totalRepayment = loanAmount + totalInterest;

                lblLoanAmountValue.Text = FormatMoney(loanAmount);
                lblMonthlyPaymentValue.Text = FormatMoney(monthlyPaymentAfterGrace);
                lblGracePaymentValue.Text = graceMonths > 0 ? FormatMoney(graceMonthlyInterest) : "無";
                lblFirstInterestValue.Text = FormatMoney(firstInterest);
                lblFirstPrincipalValue.Text = FormatMoney(firstPrincipal);
                lblTotalInterestValue.Text = FormatMoney(totalInterest);
                lblTotalRepaymentValue.Text = FormatMoney(totalRepayment);
            }
            catch (Exception ex)
            {
                MessageBox.Show("發生未預期錯誤：\n" + ex.Message, "錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtHousePrice.Text = "12000000";
            rdoPercent.Checked = true;
            txtDownPayment.Text = "20";
            txtInterestRate.Text = "2.15";
            txtLoanYears.Text = "30";
            txtGraceYears.Text = "0";

            lblLoanAmountValue.Text = "0.00";
            lblMonthlyPaymentValue.Text = "0.00";
            lblGracePaymentValue.Text = "0.00";
            lblFirstInterestValue.Text = "0.00";
            lblFirstPrincipalValue.Text = "0.00";
            lblTotalInterestValue.Text = "0.00";
            lblTotalRepaymentValue.Text = "0.00";
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private string FormatMoney(double value)
        {
            return value.ToString("N2", CultureInfo.InvariantCulture);
        }
    }
}