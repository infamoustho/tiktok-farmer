# TikTok Farmer - WinForms Edition

Công cụ tự động hóa TikTok với giao diện WinForms, sử dụng GoLogin để tránh phát hiện.

## ✨ Tính năng

- ✅ Đăng nhập TikTok tự động (username/password + 2FA)
- ✅ Xem video và thả tim ngẫu nhiên
- ✅ Upload avatar ngẫu nhiên từ folder
- ✅ Upload video ngẫu nhiên từ folder
- ✅ Tích hợp GoLogin API (antidetect browser)
- ✅ Giao diện WinForms đơn giản
- ✅ Real-time logs

## 📋 Yêu cầu

- **Windows 7/8/10/11**
- **.NET Framework 4.7.2** (có sẵn trên Windows 10/11)
- **Node.js** - https://nodejs.org/
- **Playwright** - Cài qua npm
- **GoLogin** - Tài khoản + API token

## 🚀 Cài đặt

### 1. Clone repository

```bash
git clone https://github.com/YOUR_USERNAME/tiktok-farmer.git
cd tiktok-farmer
```

### 2. Cài Node.js + Playwright

```bash
# Download Node.js từ: https://nodejs.org/
# Sau khi cài xong, chạy:

npm install -g playwright
playwright install chromium
```

### 3. Build project

**Dùng Visual Studio:**
1. Mở `TikTokFarmer.sln` hoặc `TikTokFarmer.csproj`
2. Nhấn **F5** để build & run

**Hoặc dùng MSBuild:**
```bash
msbuild TikTokFarmer.csproj /p:Configuration=Release
```

## 📁 Cấu trúc thư mục

```
TikTokFarmer/
├── Accounts/
│   └── accounts.txt          # File chứa accounts (username|password|2fa)
├── Videos/
│   ├── video1.mp4            # Video để upload (random)
│   ├── video2.mp4
│   └── ...
├── Avatars/
│   ├── avatar1.jpg           # Avatar để upload (random)
│   ├── avatar2.png
│   └── ...
└── TikTokFarmer.exe          # Executable
```

## 📝 Cấu hình

### 1. Tạo file accounts.txt

Tạo file `Accounts/accounts.txt` với format:

```
username1|password1|TOTP_SECRET
username2|password2|
username3|password3|TOTP_SECRET
```

- **username**: Tên đăng nhập TikTok
- **password**: Mật khẩu
- **2fa_secret**: TOTP secret (để trống nếu không có 2FA)

### 2. Thêm videos

Copy các file video (.mp4, .mov, .avi) vào folder `Videos/`

### 3. Thêm avatars

Copy các file ảnh (.jpg, .png) vào folder `Avatars/`

### 4. Lấy GoLogin API Token

1. Mở GoLogin app
2. Vào **Settings** → **API**
3. Copy **API Token**

## 🎮 Sử dụng

1. **Chạy ứng dụng**: Double-click `TikTokFarmer.exe`

2. **Nhập GoLogin API Token**:
   - Paste token vào textbox
   - Click "Save Token"

3. **Load accounts**:
   - Click "Browse..." để chọn file `accounts.txt`
   - Hoặc để mặc định (tự động load từ `Accounts/accounts.txt`)

4. **Start**:
   - Click "Start" để bắt đầu
   - Tool sẽ tự động:
     - Tạo profile GoLogin tạm thời
     - Đăng nhập TikTok
     - Xem 5 video + thả tim ngẫu nhiên
     - Upload avatar ngẫu nhiên
     - Upload video ngẫu nhiên
     - Xóa profile sau khi xong

5. **Xem logs**: Theo dõi tiến trình trong cửa sổ log

## ⚙️ Cách hoạt động

Với mỗi account, tool sẽ:

1. ✅ Tạo profile tạm trong GoLogin (fingerprint random)
2. ✅ Mở browser từ profile đó
3. ✅ Đăng nhập TikTok (username/password + 2FA nếu có)
4. ✅ Xem 5 video (scroll feed, mỗi video 5-10 giây)
5. ✅ Thả tim ngẫu nhiên (50% chance)
6. ✅ Chọn avatar ngẫu nhiên từ folder `Avatars/` → Upload
7. ✅ Chọn video ngẫu nhiên từ folder `Videos/` → Upload với caption `#fyp #viral #trending`
8. ✅ Đóng browser
9. ✅ Xóa profile
10. ✅ Chờ 60 giây trước khi làm account tiếp theo

## 🛠️ Troubleshooting

### Lỗi: "Node.js not found"
→ Cài Node.js từ https://nodejs.org/

### Lỗi: "Playwright not installed"
→ Chạy: `npm install -g playwright && playwright install chromium`

### Lỗi: "GoLogin API error"
→ Kiểm tra token đúng chưa

### Lỗi: "Login failed"
→ Kiểm tra username/password
→ TikTok có thể yêu cầu captcha (cần xử lý thủ công)

### Lỗi: "No videos found"
→ Thêm file video vào folder `Videos/`

### Lỗi: "No avatars found"
→ Thêm file ảnh vào folder `Avatars/`

## ⚠️ Lưu ý

- **GoLogin free tier**: Giới hạn 3 profiles → Tool tạo/xóa xoay vòng
- **Rate limiting**: Chờ 60 giây giữa mỗi account để tránh spam
- **Video upload**: Mất ~30 giây để xử lý video
- **Captcha**: Nếu TikTok yêu cầu captcha, cần xử lý thủ công

## 📄 License

MIT License - Free to use

## 👤 Author

Made with 🌸 by Tiểu Mỹ

## 🤝 Contributing

Pull requests are welcome!

## 📞 Support

Nếu gặp lỗi, tạo issue trên GitHub hoặc liên hệ qua Telegram.
