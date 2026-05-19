using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using TikTokFarmer.Models;
using TikTokFarmer.Services;

namespace TikTokFarmer.Forms
{
    public partial class MainForm : Form
    {
        private string _gologinApiToken = "";
        private List<Account> _accounts = new List<Account>();
        private bool _isRunning = false;
        private GoLoginClient _gologin;
        private TikTokAutomation _automation;
        private string _accountsFolder = "Accounts";
        private string _videosFolder = "Videos";
        private string _avatarsFolder = "Avatars";

        public MainForm()
        {
            InitializeComponent();
            _automation = new TikTokAutomation();
            _automation.OnLog += LogMessage;
            _automation.SetFolders(_accountsFolder, _videosFolder, _avatarsFolder);
            
            // Create folders if not exist
            Directory.CreateDirectory(_accountsFolder);
            Directory.CreateDirectory(_videosFolder);
            Directory.CreateDirectory(_avatarsFolder);
            
            // Auto-load accounts if file exists
            var defaultAccountFile = Path.Combine(_accountsFolder, "accounts.txt");
            if (File.Exists(defaultAccountFile))
            {
                txtAccountsFile.Text = defaultAccountFile;
                LoadAccounts(defaultAccountFile);
            }
        }

        private void btnSelectAccounts_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                ofd.Title = "Select accounts file";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtAccountsFile.Text = ofd.FileName;
                    LoadAccounts(ofd.FileName);
                }
            }
        }

        private void LoadAccounts(string filePath)
        {
            try
            {
                _accounts.Clear();
                var lines = File.ReadAllLines(filePath);

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                        continue;

                    try
                    {
                        var account = Account.Parse(line);
                        _accounts.Add(account);
                    }
                    catch (Exception ex)
                    {
                        LogMessage($"⚠️ Failed to parse: {line} - {ex.Message}");
                    }
                }

                lblAccountsCount.Text = $"Loaded: {_accounts.Count} accounts";
                LogMessage($"✅ Loaded {_accounts.Count} accounts from {filePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load accounts: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveToken_Click(object sender, EventArgs e)
        {
            _gologinApiToken = txtApiToken.Text.Trim();
            if (string.IsNullOrEmpty(_gologinApiToken))
            {
                MessageBox.Show("Please enter GoLogin API token", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _gologin = new GoLoginClient(_gologinApiToken);
            LogMessage("✅ GoLogin API token saved");
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (_isRunning)
            {
                MessageBox.Show("Already running!", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(_gologinApiToken))
            {
                MessageBox.Show("Please enter GoLogin API token first", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_accounts.Count == 0)
            {
                MessageBox.Show("Please load accounts file first", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isRunning = true;
            btnStart.Enabled = false;
            btnStop.Enabled = true;

            try
            {
                await RunAllAccounts();
            }
            finally
            {
                _isRunning = false;
                btnStart.Enabled = true;
                btnStop.Enabled = false;
            }
        }

        private async Task RunAllAccounts()
        {
            int successCount = 0;
            int failCount = 0;

            for (int i = 0; i < _accounts.Count; i++)
            {
                if (!_isRunning)
                {
                    LogMessage("⏹️ Stopped by user");
                    break;
                }

                var account = _accounts[i];
                lblStatus.Text = $"Processing: {i + 1}/{_accounts.Count}";
                LogMessage($"\n=== [{i + 1}/{_accounts.Count}] Processing {account.Username} ===");

                string profileId = null;
                try
                {
                    // 1. Create temp profile
                    LogMessage("Creating temporary profile...");
                    profileId = await _gologin.CreateTempProfileAsync(account.Proxy);
                    LogMessage($"Profile created: {profileId}");

                    // 2. Start browser
                    LogMessage("Starting browser...");
                    var wsUrl = await _gologin.StartProfileAsync(profileId);
                    LogMessage($"Browser started");

                    // 3. Run automation
                    await _automation.RunTaskAsync(account, wsUrl);

                    // 4. Stop browser
                    LogMessage("Stopping browser...");
                    await _gologin.StopProfileAsync(profileId);

                    // 5. Delete profile
                    LogMessage("Deleting profile...");
                    await _gologin.DeleteProfileAsync(profileId);
                    LogMessage("Profile deleted");

                    successCount++;

                    // 6. Delay before next account
                    if (i < _accounts.Count - 1 && _isRunning)
                    {
                        LogMessage("Waiting 60s before next account...");
                        await Task.Delay(60000);
                    }
                }
                catch (Exception ex)
                {
                    failCount++;
                    LogMessage($"❌ Failed: {ex.Message}");

                    // Cleanup on error
                    if (profileId != null)
                    {
                        try
                        {
                            await _gologin.StopProfileAsync(profileId);
                            await _gologin.DeleteProfileAsync(profileId);
                            LogMessage("Cleaned up profile");
                        }
                        catch { }
                    }
                }

                // Update progress
                progressBar.Value = (int)((i + 1) * 100.0 / _accounts.Count);
            }

            LogMessage($"\n✅ Completed! Success: {successCount}, Failed: {failCount}");
            lblStatus.Text = $"Done! Success: {successCount}, Failed: {failCount}";
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _isRunning = false;
            LogMessage("⏹️ Stopping...");
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
        }

        private void LogMessage(string message)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() => LogMessage(message)));
                return;
            }

            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();
        }
    }
}
