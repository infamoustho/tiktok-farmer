# Hướng dẫn Build & Run

## Cách 1: Dùng Visual Studio (Khuyến nghị)

### Bước 1: Mở project
1. Double-click file `TikTokFarmer.sln`
2. Visual Studio sẽ mở project

### Bước 2: Build project
1. Nhấn **Ctrl + Shift + B** (hoặc menu **Build** → **Build Solution**)
2. Đợi build xong (xem Output window)

### Bước 3: Run
1. Nhấn **F5** (hoặc click nút ▶️ Start)
2. Ứng dụng sẽ chạy

---

## Cách 2: Build bằng MSBuild (Command Line)

### Bước 1: Mở Developer Command Prompt
- Tìm "Developer Command Prompt for VS" trong Start Menu
- Hoặc mở CMD thường và chạy:
  ```
  "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\Common7\Tools\VsDevCmd.bat"
  ```

### Bước 2: Build
```bash
cd path\to\tiktok-farmer
msbuild TikTokFarmer.sln /p:Configuration=Release
```

### Bước 3: Run
```bash
cd TikTokFarmer\bin\Release
TikTokFarmer.exe
```

---

## Cách 3: Build bằng dotnet CLI (nếu có .NET SDK)

```bash
cd path\to\tiktok-farmer
dotnet build TikTokFarmer.sln
dotnet run --project TikTokFarmer\TikTokFarmer.csproj
```

---

## ⚠️ Lỗi thường gặp

### Lỗi: "Visual Studio cannot start debugging..."
**Nguyên nhân:** Project chưa được build lần đầu

**Giải pháp:**
1. Nhấn **Ctrl + Shift + B** để build
2. Sau đó nhấn **F5** để run

### Lỗi: "MSBuild not found"
**Giải pháp:** Dùng Developer Command Prompt for VS

### Lỗi: "The project file is incomplete"
**Giải pháp:** 
1. Close Visual Studio
2. Delete folder `.vs` (hidden folder)
3. Mở lại `TikTokFarmer.sln`

---

## 📁 File exe sau khi build

```
TikTokFarmer\bin\Debug\TikTokFarmer.exe       # Debug build
TikTokFarmer\bin\Release\TikTokFarmer.exe     # Release build
```

---

## 🚀 Quick Start

1. Clone repo
2. Mở `TikTokFarmer.sln` bằng Visual Studio
3. Nhấn **Ctrl + Shift + B** (build)
4. Nhấn **F5** (run)
5. Done! ✅
