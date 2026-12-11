using DevExpress.XtraEditors;
using GoSupport.Licensing;
using MunicipalDiscount.Classes;

namespace MunicipalDiscount
{
    /// <summary>
    /// The license screen. Lock mode: opened at startup when the license does not
    /// allow running (LicenseGate) — it shows why, the server fingerprint to send
    /// to the provider, and loads a .golic file; closing it without a valid
    /// license ends the app. Info mode: the "רישיון" ribbon button — the same
    /// details and the same load, nothing locked.
    /// </summary>
    public partial class frLicense : XtraForm
    {
        private readonly bool _lockMode;
        private readonly string? _connectionString;

        // For the designer only.
        public frLicense() : this(false, null) { }

        public frLicense(bool lockMode, string? connectionString)
        {
            InitializeComponent();
            _lockMode = lockMode;
            _connectionString = connectionString;
        }

        private void frLicense_Load(object sender, EventArgs e)
        {
            ThemeHelper.ApplyTheme(this);
            FormSizeHelper.Register(this);
            ShowStatus();
        }

        private void ShowStatus()
        {
            LicenseStatus status;
            try { status = LicenseGate.Check(_connectionString); }
            catch (Exception ex)
            {
                lblStatus.Text = "בדיקת הרישיון נכשלה: " + ex.Message;
                txtFingerprint.Text = SafeFingerprint();
                return;
            }

            // A development build never needs a license (user, 2026-12-10): no
            // red "no license" text on the developer's PC.
            if (!LicenseGate.Enforced)
            {
                lblStatus.Text = "גרסת פיתוח — אין צורך ברישיון.";
                lblStatus.Appearance.ForeColor = ThemeHelper.SuccessColor;
            }
            else
            {
                string text = status.Message;
                if (_lockMode && !status.CanRun)
                    text += "\n\nהתוכנה חסומה עד לטעינת קובץ רישיון תקין.";
                lblStatus.Text = text;
                lblStatus.Appearance.ForeColor = status.CanRun && !status.ShouldWarn ? ThemeHelper.SuccessColor : ThemeHelper.DangerColor;
            }

            txtMunicipality.Text = status.Municipality;
            txtExpiry.Text = status.Expiry?.ToString("dd/MM/yyyy") ?? "";
            txtFingerprint.Text = status.Fingerprint;
            lblContact.Text = status.ContactLine;
        }

        private static string SafeFingerprint()
        {
            try { return LicenseService.CurrentFingerprint; } catch { return ""; }
        }

        private void btnCopyFingerprint_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFingerprint.Text)) return;
            try
            {
                Clipboard.SetText(txtFingerprint.Text);
                XtraMessageBox.Show("טביעת האצבע הועתקה. יש לשלוח אותה לספק.", "רישיון",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("ההעתקה נכשלה: " + ex.Message, "רישיון",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLoadLicense_Click(object sender, EventArgs e)
        {
            if (openFileDialogLicense.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                LicenseService.Apply(openFileDialogLicense.FileName);
            }
            catch (LicenseApplyException ex)
            {
                XtraMessageBox.Show("הרישיון לא נטען.\n\n" + ex.Message, "רישיון",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("טעינת הרישיון נכשלה.\n\n" + ex.Message, "רישיון",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ShowStatus();
            var status = LicenseGate.Check(_connectionString);
            XtraMessageBox.Show("הרישיון נטען.\n\n" + status.Message, "רישיון",
                MessageBoxButtons.OK, status.CanRun ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (_lockMode && status.CanRun)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}
