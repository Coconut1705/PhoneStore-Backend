
# PhoneStore-Backend

Backend API (ASP.NET Core / .NET) cho ứng dụng bán điện thoại.

---

## 1) Yêu cầu trước khi cài (Prerequisites)

* **.NET SDK** (khuyến nghị: .NET 7 hoặc .NET 8)
* **SQL Server** (SQL Server Express/Developer đều được) + (tuỳ chọn) **SQL Server Management Studio (SSMS)**
* **Visual Studio 2022** hoặc **VS Code**

Kiểm tra .NET đã cài:

```bash
dotnet --version
```

---

## 2) Tải project về máy

### Cách A: Clone bằng Git

```bash
git clone <link-repo-backend>
cd PhoneStore-Backend
```

### Cách B: Download ZIP

* Vào repo → **Code** → **Download ZIP**
* Giải nén và mở thư mục project

---

## 3) Cấu hình & chạy Backend

### 3.1 Cấu hình Connection String

Mở file `appsettings.json` (và/hoặc `appsettings.Development.json`) và chỉnh **connection string** cho đúng SQL Server của bạn.

Ví dụ (tham khảo):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PhoneStoreDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

> Tên key có thể khác tuỳ bạn đặt trong `Program.cs` (ví dụ: `DefaultConnection`). Hãy đảm bảo tên key khớp.

### 3.2 Restore package

Trong thư mục project:

```bash
dotnet restore
```

### 3.3 Tạo database & chạy migration (nếu dùng EF Core)

Nếu project đã có thư mục `Migrations/` thì thường đang dùng **Entity Framework Core**.

Chạy lệnh sau (đứng đúng thư mục chứa file `.csproj`, ví dụ `PhoneStoreAPI.csproj`):

```bash
dotnet ef database update
```

> Nếu báo thiếu `dotnet-ef`, cài tool:

```bash
dotnet tool install --global dotnet-ef
```

### 3.4 Chạy API

```bash
dotnet run
```

Hoặc chạy đúng project:

```bash
dotnet run --project PhoneStoreAPI.csproj
```

Mặc định API sẽ chạy theo cấu hình trong `Properties/launchSettings.json` (nếu có) hoặc theo log hiển thị ở Terminal.

---

## 4) Test API

File `PhoneStoreAPI.http` có thể dùng để test nhanh (mở bằng Visual Studio / VS Code).

Ngoài ra, nếu có Swagger, bạn mở đường dẫn dạng:

* `https://localhost:<port>/swagger`

---

## 5) Lỗi thường gặp

### A) Không kết nối được SQL Server

* Kiểm tra lại `Server`, tên `Database`, user/password (nếu dùng SQL Auth)
* Nếu dùng Windows Auth: đảm bảo `Trusted_Connection=True`
* Thêm `TrustServerCertificate=True` nếu lỗi chứng chỉ

### B) Lỗi EF Core tools

* Cài dotnet-ef:

```bash
dotnet tool install --global dotnet-ef
```

* Kiểm tra package EF Core đã có trong `.csproj`

### C) Port bị trùng

* Đổi port trong `Properties/launchSettings.json` hoặc tắt app đang chiếm port

---

# PhoneStore-Backend (English)

Backend API (ASP.NET Core / .NET) for the phone store application.

---

## 1) Prerequisites

* **.NET SDK** (recommended: .NET 7 or .NET 8)
* **SQL Server** (Express/Developer) + optional **SSMS**
* **Visual Studio 2022** or **VS Code**

Check .NET installation:

```bash
dotnet --version
```

---

## 2) Download the project

### Option A: Clone with Git

```bash
git clone <backend-repo-link>
cd PhoneStore-Backend
```

### Option B: Download ZIP

* Repository → **Code** → **Download ZIP**
* Extract and open the project folder

---

## 3) Configure & run the Backend

### 3.1 Configure the Connection String

Open `appsettings.json` (and/or `appsettings.Development.json`) and update the **connection string** to match your SQL Server.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PhoneStoreDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

> The key name may differ depending on your `Program.cs` (e.g., `DefaultConnection`). Make sure they match.

### 3.2 Restore packages

```bash
dotnet restore
```

### 3.3 Create DB & apply migrations (if using EF Core)

If you have a `Migrations/` folder, the project likely uses **Entity Framework Core**.

Run this in the folder that contains the `.csproj` file:

```bash
dotnet ef database update
```

> If `dotnet-ef` is missing, install it:

```bash
dotnet tool install --global dotnet-ef
```

### 3.4 Run the API

```bash
dotnet run
```

Or specify the project file:

```bash
dotnet run --project PhoneStoreAPI.csproj
```

The URL/port will be shown in the terminal output (or defined in `Properties/launchSettings.json`).

---

## 4) Test the API

* Use `PhoneStoreAPI.http` for quick requests (Visual Studio / VS Code).
* If Swagger is enabled, open:

  * `https://localhost:<port>/swagger`

---

## 5) Common issues

### A) SQL Server connection errors

* Double-check `Server`, `Database`, and credentials
* For Windows Auth: `Trusted_Connection=True`
* Add `TrustServerCertificate=True` for certificate-related errors

### B) EF Core tools errors

* Install `dotnet-ef`:

```bash
dotnet tool install --global dotnet-ef
```

* Ensure EF Core packages exist in the `.csproj`

### C) Port already in use

* Change the port in `Properties/launchSettings.json` or stop the process using that port

---
