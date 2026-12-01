using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;

namespace BillingSystem
{
    public partial class frmBillingHistory : Form
    {
        private int customerID;

        public frmBillingHistory(int customerID)
        {
            InitializeComponent();

            this.customerID = customerID;
            dgvBillingHistory.AutoGenerateColumns = false;

            LoadBillingHistory();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmBillingHistory_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadBillingHistory()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    // Get the customer's name from the database
                    string nameSql = @"SELECT FullName
                               FROM Customers
                               WHERE CustomerID = @CustomerID";

                    string customerName;

                    using (var cmd = new MySqlCommand(nameSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", customerID);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show("Customer not found.");
                            this.Close();
                            return;
                        }

                        customerName = result.ToString();
                    }

                    lblCustomerName.Text = "Billing History — " + customerName;

                    // Get only this customer's billing records
                    string billingSql = @"SELECT
                                  BillingMonth,
                                  PreviousReading,
                                  PresentReading,
                                  Consumption,
                                  RatePerCubic,
                                  TotalAmount,
                                  Status
                                  FROM Billing
                                  WHERE CustomerID = @CustomerID
                                  ORDER BY BillingMonth ASC";

                    DataTable dt = new DataTable();

                    using (var cmd = new MySqlCommand(billingSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", customerID);

                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }

                    // Connect database records to the grid
                    dgvBillingHistory.Columns["BillingMonth"].DataPropertyName = "BillingMonth";
                    dgvBillingHistory.Columns["PreviousReading"].DataPropertyName = "PreviousReading";
                    dgvBillingHistory.Columns["PresentReading"].DataPropertyName = "PresentReading";
                    dgvBillingHistory.Columns["Consumption"].DataPropertyName = "Consumption";
                    dgvBillingHistory.Columns["RatePerCubic"].DataPropertyName = "RatePerCubic";
                    dgvBillingHistory.Columns["TotalAmount"].DataPropertyName = "TotalAmount";
                    dgvBillingHistory.Columns["Status"].DataPropertyName = "Status";

                    dgvBillingHistory.DataSource = dt;

                    // Check if the customer has billing records
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No billing records found for this customer.",
                            "Billing History",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading billing history: " + ex.Message);
            }
        }
    }
}
