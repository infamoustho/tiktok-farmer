using System;

namespace TikTokFarmer.Models
{
    /// <summary>
    /// TikTok account model
    /// </summary>
    public class Account
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string TotpSecret { get; set; }
        public ProxyConfig Proxy { get; set; }

        public Account()
        {
            Username = string.Empty;
            Password = string.Empty;
            TotpSecret = null;
            AvatarPath = null;
            DisplayName = null;
            Proxy = null;
        }

        /// <summary>
        /// Parse account from line format: username|password|totp
        /// </summary>
        public static Account Parse(string line)
        {
            var parts = line.Split('|');
            var account = new Account
            {
                Username = parts[0].Trim(),
                Password = parts[1].Trim()
            };

            if (parts.Length > 2 && !string.IsNullOrWhiteSpace(parts[2]))
                account.TotpSecret = parts[2].Trim();

            return account;
        }

        public override string ToString()
        {
            return Username;
        }
    }

    /// <summary>
    /// Proxy configuration
    /// </summary>
    public class ProxyConfig
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public override string ToString()
        {
            if (!string.IsNullOrEmpty(Username))
                return string.Format("http://{0}:{1}@{2}:{3}", Username, Password, Host, Port);
            return string.Format("http://{0}:{1}", Host, Port);
        }
    }
}
