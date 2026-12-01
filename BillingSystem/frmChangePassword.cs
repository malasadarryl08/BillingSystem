
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BillingSystem.Utils;

namespace BillingSystem
{
    public partial class frmChangePassword : Form
    {
        public frmChangePassword()
        {
            InitializeComponent();
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {

        }

        private bool IsPasswordValid(string password)
        {
            if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters long.");
                return false;
            }

            if (!password.Any(char.IsUpper))
            {
                MessageBox.Show("Password must contain at least one uppercase letter.");
                return false;
            }

            if (!password.Any(char.IsLower))
            {
                MessageBox.Show("Password must contain at least one lowercase letter.");
                return false;
            }

            if (!password.Any(char.IsDigit))
            {
                MessageBox.Show("Password must contain at least one numeric digit.");
                return false;
            }

            if (!password.Any(c => !char.IsLetterOrDigit(c)))
            {
                MessageBox.Show("Password must contain at least one special character.");
                return false;
            }

            return true;
        }

        private void btnSavePassword_Click(object sender, EventArgs e)
        {
            // Step 1: Check if all fields are filled
            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text) ||
                string.IsNullOrWhiteSpace(txtNewPassword.Text) ||
                string.IsNullOrWhiteSpace(txtRetypePassword.Text))
            {
                MessageBox.Show("Please fill in all password fields.");
                return;
            }

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    // Step 2: Verify the current password
                    string checkSql = @"SELECT Password
                                        FROM Users
                                        WHERE UserID = @UserID";

                    string storedPassword;

                    using (var cmd = new MySqlCommand(checkSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", AppSession.CurrentUserID);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show("User account not found.");
                            return;
                        }

                        storedPassword = result.ToString();
                    }

                    if (txtCurrentPassword.Text != storedPassword)
                    {
                        MessageBox.Show("Current password is incorrect.",
                            "Change Password",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    // Step 3: Check if new passwords match
                    if (txtNewPassword.Text != txtRetypePassword.Text)
                    {
                        MessageBox.Show("New password and retyped password do not match.",
                            "Change Password",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    // Step 4: Check password requirements
                    if (!IsPasswordValid(txtNewPassword.Text))
                    {
                        return;
                    }

                    // Step 5: Update the password
                    string updateSql = @"UPDATE Users
                                         SET Password = @NewPassword
                                         WHERE UserID = @UserID";

                    using (var cmd = new MySqlCommand(updateSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@NewPassword", txtNewPassword.Text);
                        cmd.Parameters.AddWithValue("@UserID", AppSession.CurrentUserID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 1)
                        {
                            MessageBox.Show("Password changed successfully!",
                                "Change Password",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Password was not changed. Please try again.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSavePassword_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text) ||
      string.IsNullOrWhiteSpace(txtNewPassword.Text) ||
      string.IsNullOrWhiteSpace(txtRetypePassword.Text))
            {
                MessageBox.Show("Please fill in all password fields.");
                return;
            }

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    // Step 2: Verify the current password
                    string checkSql = @"SELECT Password
                                FROM Users
                                WHERE UserID = @UserID";

                    string storedPassword;

                    using (var cmd = new MySqlCommand(checkSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", AppSession.CurrentUserID);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show("User account not found.");
                            return;
                        }

                        storedPassword = result.ToString();
                    }

                    if (txtCurrentPassword.Text != storedPassword)
                    {
                        MessageBox.Show("Current password is incorrect.",
                            "Change Password",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    // Step 3: Check if new passwords match
                    if (txtNewPassword.Text != txtRetypePassword.Text)
                    {
                        MessageBox.Show("New password and retyped password do not match.",
                            "Change Password",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    // Step 4: Check password requirements
                    if (!IsPasswordValid(txtNewPassword.Text))
                    {
                        return;
                    }

                    // Step 5: Update the password
                    string updateSql = @"UPDATE Users
                                 SET Password = @NewPassword
                                 WHERE UserID = @UserID";

                    using (var cmd = new MySqlCommand(updateSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@NewPassword", txtNewPassword.Text);
                        cmd.Parameters.AddWithValue("@UserID", AppSession.CurrentUserID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 1)
                        {
                            MessageBox.Show("Password changed successfully!",
                                "Change Password",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Password was not changed. Please try again.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
