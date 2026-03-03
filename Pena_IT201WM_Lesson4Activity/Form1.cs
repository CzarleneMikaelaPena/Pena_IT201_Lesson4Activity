using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pena_IT201WM_Lesson4Activity
{
    public partial class Form1 : Form
    {
        private string picpath;
        private Double basic_netincome = 0.00,
            basic_numhrs = 0.00,
            basic_rate = 0.00,
            hono_netincome = 0.00,
            hono_numhrs = 0.00,
            hono_rate = 0.00,
            other_netincome = 0.00,
            other_numhrs = 0.00,
            other_rate = 0.00;

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image File|*.gif; *.jpg; *.png; *.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    picpath = openFileDialog.FileName;
                    txtPicture.Text = picpath;
                    pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading image" + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtBpHourss_TextChanged(object sender, EventArgs e)
        {
            try
            {
                basic_numhrs = Double.Parse(txtBpHourss.Text);
                basic_rate = Double.Parse(txtBpRate.Text);
                basic_netincome = basic_numhrs * basic_rate;
                txtIncomePerCutOff.Text = basic_netincome.ToString("n");
            }
            catch (Exception)
            {
                MessageBox.Show("Please enter numbers only in the fields");
                txtBpHourss.Clear();
                txtBpRate.Clear();
            }
        }

        private void txtHHour_TextChanged(object sender, EventArgs e)
        {
            try
            {
                hono_numhrs = Double.Parse(txtHHour.Text);
                hono_rate = Double.Parse(txtHRate.Text);
                hono_netincome = hono_numhrs * hono_rate;
                txtHPay.Text = hono_netincome.ToString("n");
            }
            catch (Exception)
            {
                MessageBox.Show("Please enter numbers only in the fields");
                txtHHour.Clear();
                txtHRate.Clear();
            }
        }

        private void txtOHour_TextChanged(object sender, EventArgs e)
        {
            try
            {
                other_numhrs = Convert.ToDouble(txtOHour.Text);
                other_rate = Convert.ToDouble(txtORate.Text);
                other_netincome = other_numhrs * other_rate;
                txtOtherIncomePay.Text = other_netincome.ToString("n");

                grossincome = basic_netincome + hono_netincome + other_netincome;
                txtGross.Text = grossincome.ToString("n");
            }
            catch (Exception)
            {
                MessageBox.Show("Please enter numbers only in the fields");
                txtORate.Clear();
                txtOHour.Clear();
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtEmployeeNum.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtSurname.Clear();
            txtCivilStatus.Clear();
            txtDesignation.Clear();
            txtDependent.Clear();
            txtEmployeeStatus.Clear();
            txtDepartment.Clear();
            txtBpRate.Clear();
            txtBpHourss.Clear();
            txtIncomePerCutOff.Clear();
            txtHRate.Clear();
            txtHHour.Clear();
            txtHPay.Clear();
            txtORate.Clear();
            txtOHour.Clear();
            txtOtherIncomePay.Clear();
            txtNet.Clear();
            txtGross.Clear();
            txtSSSContri.Clear();
            txtPagibigContri.Clear();
            txtPhilHealthContri.Clear();
            txtTax.Clear();
            txtSSSLoan.Clear();
            txtPagibigLoan.Clear();
            txtFSavingsDeposit.Clear();
            txtFSavingsLoan.Clear();
            txtSalaryLoan.Clear();
            txtOthers.Clear();
            txtTotalDeductions.Clear();
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            payslip_viewListBox.Items.Add("Employee Number: " + " " + txtEmployeeNum.Text);
            payslip_viewListBox.Items.Add("First Name: " + " " + txtFirstName.Text);
            payslip_viewListBox.Items.Add("Middle Name: " + " " + txtMiddleName.Text);
            payslip_viewListBox.Items.Add("Surname: " + " " + txtSurname.Text);
            payslip_viewListBox.Items.Add("Designation: " + " " + txtDesignation.Text);
            payslip_viewListBox.Items.Add("Employee Status: " + " " + txtEmployeeStatus.Text);
            payslip_viewListBox.Items.Add("Department: " + " " + txtDepartment.Text);
            payslip_viewListBox.Items.Add("Pay Date: " + " " + dteDate.Text);
            payslip_viewListBox.Items.Add("--------------------------------------------------------------------");
            payslip_viewListBox.Items.Add("BP Num. of Hours: " + " P" + txtBpHourss.Text);
            payslip_viewListBox.Items.Add("BP Rate / Hr.: " + " P" + txtBpRate.Text);
            payslip_viewListBox.Items.Add("Basic Pay Income: " + " P" + txtIncomePerCutOff.Text);
            payslip_viewListBox.Items.Add("HI Num. of Hours: " + " P" + txtHHour.Text);
            payslip_viewListBox.Items.Add("HI Rate / Hr.: " + " P" + txtHRate.Text);
            payslip_viewListBox.Items.Add("Honorarium Pay Income: " + " P" + txtHPay.Text);
            payslip_viewListBox.Items.Add("OTI Num. of Hours: " + " P" + txtOHour.Text);
            payslip_viewListBox.Items.Add("OTI Rate / Hr.: " + " P" + txtORate.Text);
            payslip_viewListBox.Items.Add("OTI Pay Income: " + " P" + txtOtherIncomePay.Text);
            payslip_viewListBox.Items.Add("--------------------------------------------------------------------");
            payslip_viewListBox.Items.Add("SSS Contribution: " + " P" + txtSSSContri.Text);
            payslip_viewListBox.Items.Add("PhilHealth Contribution: " + " P" + txtPhilHealthContri.Text);
            payslip_viewListBox.Items.Add("Pagibig Contribution: " + " P" + txtPagibigContri.Text);
            payslip_viewListBox.Items.Add("Tax Contribution: " + " P" + txtTax.Text);
            payslip_viewListBox.Items.Add("SSS Loan: " + " P" + txtSSSLoan.Text);
            payslip_viewListBox.Items.Add("Pagibig Loan: " + " P" + txtPagibigLoan.Text);
            payslip_viewListBox.Items.Add("Faculty Savings Deposit: " + " P" + txtFSavingsDeposit.Text);
            payslip_viewListBox.Items.Add("Faculty Savings Loan: " + " P" + txtFSavingsLoan.Text);
            payslip_viewListBox.Items.Add("Salary Loan: " + " P" + txtSalaryLoan.Text);
            payslip_viewListBox.Items.Add("Other Loan: " + " P" + txtOthers.Text);
            payslip_viewListBox.Items.Add("--------------------------------------------------------------------");
            payslip_viewListBox.Items.Add("Total Deduction: " + " P" + txtTotalDeductions.Text);
            payslip_viewListBox.Items.Add("Gross Income: " + " P" + txtGross.Text);
            payslip_viewListBox.Items.Add("Net Income: " + " P" + txtNet.Text);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            Form1_PrintFrm print1 = new Form1_PrintFrm();
            print1.priDisplayListbox.Items.AddRange(this.payslip_viewListBox.Items);
            print1.Show();
        }

        private void btnCalcu_Click(object sender, EventArgs e)
        {
            try
            {
                sss_contrib = Convert.ToDouble(txtSSSContri.Text);
                pagibig_conrib = Convert.ToDouble(txtPagibigContri.Text);
                philhealth_contrib = Convert.ToDouble(txtPagibigContri.Text);
                tax_contrib = Convert.ToDouble(txtTax.Text);
                sss_loan = Convert.ToDouble(txtSSSLoan.Text);
                pagibig_loan = Convert.ToDouble(txtPagibigLoan.Text);
                salary_loan = Convert.ToDouble(txtSalaryLoan.Text);
                faculty_sav_loan = Convert.ToDouble(txtFSavingsLoan.Text);
                salary_savings = Convert.ToDouble(txtFSavingsDeposit.Text);
                other_deduction = Convert.ToDouble(txtOthers.Text);

                total_contrib = sss_contrib + pagibig_conrib + philhealth_contrib + tax_contrib;
                total_loan = sss_loan + pagibig_loan + salary_loan + faculty_sav_loan + salary_savings + other_deduction;
                total_deduction = total_contrib + total_loan;

                txtTotalDeductions.Text = total_deduction.ToString("n");

                netincome = grossincome - total_deduction;
                txtNet.Text = netincome.ToString("n");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter numbers only in the fields");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private Double netincome = 0.00,
            grossincome = 0.00,
            sss_contrib = 0.00,
            pagibig_conrib = 0.00,
            philhealth_contrib = 0.00,
            tax_contrib = 0.00;

        private Double sss_loan = 0.00,
            pagibig_loan = 0.00,
            salary_loan = 0.00,
            salary_savings = 0.00,
            faculty_sav_loan = 0.00,
            other_deduction = 0.00,
            total_deduction = 0.00,
            total_contrib = 0.00,
            total_loan = 0.00;
        public Form1()
        {
            InitializeComponent();
            txtIncomePerCutOff.Enabled = false;
            txtHPay.Enabled = false;
            txtOtherIncomePay.Enabled = false;
            txtNet.Enabled = false;
            txtGross.Enabled = false;
            txtTotalDeductions.Enabled = false;
            txtSSSContri.Text = "0.00";
            txtPagibigContri.Text = "0.00";
            txtPhilHealthContri.Text = "0.00";
            txtTax.Text = "0.00";
            txtSSSLoan.Text = "0.00";
            txtPagibigLoan.Text = "0.00";
            txtFSavingsDeposit.Text = "0.00";
            txtFSavingsLoan.Text = "0.00";
            txtSalaryLoan.Text = "0.00";
            txtOthers.Text = "0.00";
            cboOthers.Text = "Select other deduction";
            cboOthers.Items.Add("Other 1");
            cboOthers.Items.Add("Other 2");
            cboOthers.Items.Add("Other 3");
            cboOthers.Items.Add("Other 4");
            txtPicture.Hide();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
