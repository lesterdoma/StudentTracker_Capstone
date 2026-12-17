using Microsoft.Data.SqlClient;

namespace StudentTracker;

static class AuthService
{
    // Returns null on success, or a friendly error message.
    public static string Register(string username, string password)
    {
        username = (username ?? "").Trim();
        if (username.Length < 3 || username.Length > 50) return "Username must be 3 to 50 characters.";
        if ((password ?? "").Length < 8) return "Password must be at least 8 characters.";
        try
        {
            var (salt, hash) = PasswordHasher.Create(password);
            using var con = new SqlConnection(Db.ConnectionString);
            using var cmd = new SqlCommand(
                "INSERT INTO Users (Username, Salt, Hash) VALUES (@u, @s, @h)", con);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.Add("@s", System.Data.SqlDbType.VarBinary, 16).Value = salt;
            cmd.Parameters.Add("@h", System.Data.SqlDbType.VarBinary, 32).Value = hash;
            con.Open();
            cmd.ExecuteNonQuery();
            Logger.Log("INFO", "Account created: " + username);
            return null;
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            return "That username is already taken.";
        }
        catch (Exception ex)
        {
            Logger.Log("ERROR", "Register failed for " + username + ": " + ex.Message);
            return "Could not create the account. Please try again.";
        }
    }

    // ok=false with error!=null means a system problem; ok=false with error==null means bad credentials.
    public static bool Login(string username, string password, out string error)
    {
        error = null;
        username = (username ?? "").Trim();
        try
        {
            byte[] salt = null, stored = null;
            using (var con = new SqlConnection(Db.ConnectionString))
            using (var cmd = new SqlCommand("SELECT Salt, Hash FROM Users WHERE Username = @u", con))
            {
                cmd.Parameters.AddWithValue("@u", username);
                con.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read()) { salt = (byte[])r["Salt"]; stored = (byte[])r["Hash"]; }
            }

            bool ok;
            if (salt == null)
            {
                PasswordHasher.Create(password ?? ""); // same work as a real check, so timing does not reveal the user
                ok = false;
            }
            else ok = PasswordHasher.Verify(password ?? "", salt, stored);

            if (!ok) Logger.Log("WARN", "Failed login for user: " + username); // never the password
            else Logger.Log("INFO", "Login OK: " + username);
            return ok;
        }
        catch (Exception ex)
        {
            Logger.Log("ERROR", "Login system error: " + ex.Message);
            error = "Cannot reach the database. Check your connection and try again.";
            return false;
        }
    }
}
