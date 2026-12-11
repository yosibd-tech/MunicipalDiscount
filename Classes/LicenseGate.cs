using DevExpress.XtraEditors;
using GoSupport.Licensing;

namespace MunicipalDiscount.Classes
{
    /// <summary>
    /// The license check at startup (GoSupportLicensing\LicenseCore — one license
    /// file per server for all three apps, installed by GoSupportLicense.exe or by
    /// "טעינת קובץ רישיון" in frLicense).
    ///
    /// Enforced only in package builds: build_install_package.ps1 passes
    /// -p:EnforceLicense=true, which defines ENFORCE_LICENSE. A plain dotnet build
    /// (development, "גרסת פיתוח") never locks; the "רישיון" button still shows
    /// the status there. Nothing a customer can set turns the check off.
    /// </summary>
    public static class LicenseGate
    {
        public const string App = LicensedApp.MunicipalDiscount;

#if ENFORCE_LICENSE
        public static bool Enforced => true;
#else
        public static bool Enforced => false;
#endif

        public static LicenseStatus Check(string? connectionString)
            => LicenseService.Check(App, connectionString);

        /// <summary>
        /// Interactive start: a locked license opens frLicense (lock mode) until a
        /// valid license is loaded or the user closes it; returns false → exit.
        /// A license near or past its expiry (grace) shows a warning and runs.
        /// </summary>
        public static bool CheckInteractive(string? connectionString)
        {
            if (!Enforced) return true;

            var status = Check(connectionString);
            if (!status.CanRun)
            {
                using var lockForm = new frLicense(lockMode: true, connectionString);
                lockForm.ShowDialog();
                status = Check(connectionString);
                if (!status.CanRun) return false;
            }

            if (status.ShouldWarn)
                XtraMessageBox.Show(status.Message + "\n\n" + status.ContactLine, "רישיון",
                    MessageBoxButtons.OK,
                    status.Result == LicenseResult.Grace ? MessageBoxIcon.Error : MessageBoxIcon.Warning);
            return true;
        }
    }
}
