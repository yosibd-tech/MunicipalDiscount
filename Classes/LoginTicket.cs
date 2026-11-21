using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace MunicipalDiscount.Classes
{
    /// <summary>
    /// Login handed over by MonicipalYBD's "הנחות" button, so the user logs in
    /// once for both apps (user, 2026-11-21). YBD starts this app with an
    /// environment variable holding "userId|UTC ticks", encrypted with DPAPI
    /// for the current Windows user — only the same Windows user on the same
    /// machine can open it. Accepted for one minute; the user is checked again
    /// in tbUsers (active). Anything else — no ticket, a bad or old one, an
    /// inactive user — and Program shows the normal login screen.
    ///
    /// The variable name and the entropy must match
    /// MonicipalYBD\Classes\DiscountLauncher.cs.
    /// </summary>
    public static class LoginTicket
    {
        public const string TicketVariable = "MUNICIPAL_LOGIN_TICKET";
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("GoSupport-LoginTicket-v1");
        private static readonly TimeSpan MaxAge = TimeSpan.FromMinutes(1);

        public static bool TryLogin(out int userId, out string identityCard, out string fullName)
        {
            userId = 0;
            identityCard = "";
            fullName = "";

            string ticket = Environment.GetEnvironmentVariable(TicketVariable);
            // read once: not left for the Python scripts this app starts
            Environment.SetEnvironmentVariable(TicketVariable, null);
            if (string.IsNullOrWhiteSpace(ticket)) return false;

            try
            {
                string payload = Encoding.UTF8.GetString(ProtectedData.Unprotect(
                    Convert.FromBase64String(ticket), Entropy, DataProtectionScope.CurrentUser));
                string[] parts = payload.Split('|');
                if (parts.Length != 2
                    || !int.TryParse(parts[0], out int id)
                    || !long.TryParse(parts[1], out long ticks))
                    return false;

                TimeSpan age = DateTime.UtcNow - new DateTime(ticks, DateTimeKind.Utc);
                if (age > MaxAge || age < TimeSpan.FromSeconds(-5)) return false;

                using var connection = new SqlConnection(DatabaseConfig.ConnectionString);
                connection.Open();
                using var cmd = new SqlCommand(
                    "SELECT IdentityCard, FullName FROM tbUsers WHERE ID = @id AND IsActive = 1", connection);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return false;

                userId = id;
                identityCard = reader["IdentityCard"]?.ToString() ?? "";
                fullName = reader["FullName"]?.ToString() ?? "";
                return true;
            }
            catch
            {
                // a ticket from another Windows user, a damaged value, no database:
                // the login screen handles it
                return false;
            }
        }
    }
}
