using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using TikTokFarmer.Models;

namespace TikTokFarmer.Services
{
    /// <summary>
    /// TikTok automation using Playwright CLI
    /// </summary>
    public class TikTokAutomation
    {
        public delegate void LogEventHandler(string message);
        public event LogEventHandler OnLog;

        private string _accountsFolder;
        private string _videosFolder;
        private string _avatarsFolder;

        public void SetFolders(string accountsFolder, string videosFolder, string avatarsFolder)
        {
            _accountsFolder = accountsFolder;
            _videosFolder = videosFolder;
            _avatarsFolder = avatarsFolder;
        }

        private void Log(string message)
        {
            OnLog?.Invoke(message);
        }

        /// <summary>
        /// Get random file from folder
        /// </summary>
        private string GetRandomFile(string folder, string[] extensions)
        {
            if (!Directory.Exists(folder))
                return null;

            var files = Directory.GetFiles(folder);
            var validFiles = new System.Collections.Generic.List<string>();

            foreach (var file in files)
            {
                var ext = Path.GetExtension(file).ToLower();
                foreach (var validExt in extensions)
                {
                    if (ext == validExt.ToLower())
                    {
                        validFiles.Add(file);
                        break;
                    }
                }
            }

            if (validFiles.Count == 0)
                return null;

            var random = new Random();
            return validFiles[random.Next(validFiles.Count)];
        }

        /// <summary>
        /// Run task using Playwright CLI
        /// </summary>
        public async Task RunTaskAsync(Account account, string wsUrl)
        {
            try
            {
                Log($"[{account.Username}] Starting automation...");

                // Get random video and avatar
                var randomVideo = GetRandomFile(_videosFolder, new[] { ".mp4", ".mov", ".avi" });
                var randomAvatar = GetRandomFile(_avatarsFolder, new[] { ".jpg", ".jpeg", ".png" });

                if (randomVideo != null)
                    Log($"[{account.Username}] Selected video: {Path.GetFileName(randomVideo)}");
                if (randomAvatar != null)
                    Log($"[{account.Username}] Selected avatar: {Path.GetFileName(randomAvatar)}");

                // Create JavaScript automation script
                var scriptPath = CreateAutomationScript(account, wsUrl, randomVideo, randomAvatar);

                // Run with Node.js
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "node",
                        Arguments = scriptPath,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    }
                };

                process.OutputDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                        Log(e.Data);
                };

                process.ErrorDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                        Log($"ERROR: {e.Data}");
                };

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                await Task.Run(() => process.WaitForExit());

                if (process.ExitCode != 0)
                {
                    throw new Exception($"Automation failed with exit code {process.ExitCode}");
                }

                Log($"[{account.Username}] ✅ Task completed successfully!");
            }
            catch (Exception ex)
            {
                Log($"[{account.Username}] ❌ Error: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Create JavaScript automation script
        /// </summary>
        private string CreateAutomationScript(Account account, string wsUrl, string videoPath, string avatarPath)
        {
            var scriptPath = Path.Combine(
                Path.GetTempPath(),
                $"tiktok_automation_{Guid.NewGuid()}.js"
            );

            var videoPathEscaped = videoPath?.Replace("\\", "\\\\") ?? "";
            var avatarPathEscaped = avatarPath?.Replace("\\", "\\\\") ?? "";

            var script = $@"
const {{ chromium }} = require('playwright');

(async () => {{
    const browser = await chromium.connectOverCDP('{wsUrl}');
    const context = browser.contexts()[0];
    const page = await context.newPage();

    try {{
        // Login
        console.log('[{account.Username}] Logging in...');
        await page.goto('https://www.tiktok.com/login/phone-or-email/email');
        await page.waitForLoadState('networkidle');
        
        await page.fill('input[name=""username""]', '{account.Username}');
        await page.waitForTimeout(1000 + Math.random() * 1000);
        
        await page.fill('input[type=""password""]', '{account.Password}');
        await page.waitForTimeout(1000 + Math.random() * 1000);
        
        await page.click('button[type=""submit""]');
        
        {(string.IsNullOrEmpty(account.TotpSecret) ? "// No 2FA" : $@"
        // Handle 2FA
        try {{
            await page.waitForSelector('input[placeholder*=""code""', {{ timeout: 5000 }});
            // Note: TOTP code should be generated here
            const code = '000000'; // Placeholder - implement TOTP generation
            await page.fill('input[placeholder*=""code""]', code);
            await page.waitForTimeout(1000);
            await page.click('button[type=""submit""]');
        }} catch {{}}
        ")}
        
        await page.waitForURL('**/foryou', {{ timeout: 30000 }});
        console.log('[{account.Username}] Logged in successfully');

        // Watch videos
        console.log('[{account.Username}] Watching videos...');
        for (let i = 0; i < 5; i++) {{
            console.log(`  Watching video ${{i + 1}}/5...`);
            await page.waitForTimeout(5000 + Math.random() * 5000);
            
            // Random like
            if (Math.random() > 0.5) {{
                try {{
                    await page.click('span[data-e2e=""like-icon""]');
                    console.log('  Liked video');
                }} catch {{}}
            }}
            
            await page.keyboard.press('ArrowDown');
            await page.waitForTimeout(1000);
        }}

        // Update profile (avatar)
        {(string.IsNullOrEmpty(avatarPath) ? "// No avatar to upload" : $@"
        console.log('[{account.Username}] Uploading avatar...');
        try {{
            await page.goto('https://www.tiktok.com/setting/profile');
            await page.waitForLoadState('networkidle');
            await page.waitForTimeout(2000);
            
            const fileInput = page.locator('input[type=""file""]').first();
            await fileInput.setInputFiles('{avatarPathEscaped}');
            await page.waitForTimeout(3000);
            
            const saveBtn = page.locator('button:has-text(""Save"")').first();
            if (await saveBtn.isVisible()) {{
                await saveBtn.click();
                await page.waitForTimeout(2000);
            }}
            console.log('[{account.Username}] Avatar uploaded');
        }} catch (error) {{
            console.log('[{account.Username}] Avatar upload failed:', error.message);
        }}
        ")}

        // Upload video
        {(string.IsNullOrEmpty(videoPath) ? "// No video to upload" : $@"
        console.log('[{account.Username}] Uploading video...');
        try {{
            await page.goto('https://www.tiktok.com/creator-center/upload');
            await page.waitForLoadState('networkidle');
            await page.waitForTimeout(3000);
            
            const fileInput = page.locator('input[type=""file""]').first();
            await fileInput.setInputFiles('{videoPathEscaped}');
            console.log('[{account.Username}] Video file selected');
            await page.waitForTimeout(5000);
            
            // Wait for upload to complete
            console.log('[{account.Username}] Waiting for video to process...');
            await page.waitForTimeout(30000);
            
            // Add caption
            const captionInput = page.locator('div[data-e2e=""caption-input""]').first();
            if (await captionInput.isVisible()) {{
                await captionInput.fill('#fyp #viral #trending');
                await page.waitForTimeout(1000);
            }}
            
            // Click post button
            const postBtn = page.locator('button:has-text(""Post"")').first();
            if (await postBtn.isVisible()) {{
                await postBtn.click();
                console.log('[{account.Username}] Video posted!');
                await page.waitForTimeout(5000);
            }}
        }} catch (error) {{
            console.log('[{account.Username}] Video upload failed:', error.message);
        }}
        ")}

        console.log('[{account.Username}] ✅ Done!');
    }} catch (error) {{
        console.error('[{account.Username}] ❌ Error:', error.message);
        process.exit(1);
    }} finally {{
        await browser.close();
    }}
}})();
";

            File.WriteAllText(scriptPath, script);
            return scriptPath;
        }
    }
}
