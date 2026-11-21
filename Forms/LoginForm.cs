using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Microsoft.Data.SqlClient;
using MunicipalDiscount.Classes;

namespace MunicipalDiscount
{
    /// <summary>
    /// מסך הכניסה. הפריסה ב-LoginForm.Designer.cs וניתנת לעריכה בדיזיינר;
    /// כאן רק בדיקת המשתמש מול tbUsers.
    /// </summary>
    public partial class LoginForm : XtraForm
    {
        public int LoggedInUserId { get; private set; }
        public string LoggedInIdentityCard { get; private set; }
        public string LoggedInFullName { get; private set; }

        public LoginForm()
        {
            InitializeComponent();

            // הסמל נקבע בקוד כמו בשאר הטפסים — AppIcons הוא המקור היחיד שלו
            IconOptions.SvgImage = AppIcons.Login;
            IconOptions.SvgImageSize = new Size(32, 32);
            IconOptions.ShowIcon = true;

            // כניסה / ביטול — הסמלים לפי הכיתוב, כמו בשאר הטפסים
            AppIcons.ApplyToButtons(this);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                XtraMessageBox.Show("נא להזין שם משתמש", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                XtraMessageBox.Show("נא להזין סיסמה", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(DatabaseConfig.ConnectionString))
                {
                    connection.Open();

                    // tbUsers / tbUserPermissions and the default admin come from
                    // the installer's database scripts — the app creates nothing.
                    string query = @"SELECT ID, IdentityCard, FullName
                                     FROM tbUsers
                                     WHERE Username = @username AND Password = @password AND IsActive = 1";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = txtUsername.Text.Trim();
                    cmd.Parameters.Add("@password", SqlDbType.NVarChar, 100).Value = txtPassword.Text.Trim();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            LoggedInUserId = Convert.ToInt32(reader["ID"]);
                            LoggedInIdentityCard = reader["IdentityCard"]?.ToString() ?? "";
                            LoggedInFullName = reader["FullName"].ToString();

                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            XtraMessageBox.Show("שם משתמש או סיסמה שגויים", "שגיאה",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtPassword.Text = "";
                            txtPassword.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"שגיאה בחיבור למסד נתונים:\n{ex.Message}", "שגיאה",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
