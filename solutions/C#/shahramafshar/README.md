# 🎬 CinemaReservation API

یک سیستم رزرواسیون بلیط سینما با احراز هویت و مجوزدهی مبتنی بر **JWT**.  
پروژه با معماری **Clean Architecture** و فریم‌ورک **ASP.NET Core 10 Web API** پیاده‌سازی شده است.

---

## ✨ ویژگی‌ها
- احراز هویت با JWT (Access Token)
- مجوزدهی ترکیبی Role + Scope
- نقش‌ها: `User` و `Admin`
- Scopeها: 
  - `tickets.reserve` → رزرو بلیط
  - `screenings.create` → ایجاد اکران
- هش رمز عبور با **BCrypt**
- اعتبارسنجی کامل JWT (امضا، انقضا، issuer، audience)
- HealthCheck endpoint (`/health`)
- تست‌های واحد (Unit Tests) و انتها-به-انتها (Integration Tests)

---

## 📂 ساختار پروژه

CinemaReservation/ ├─ src/ │ ├─ Cinema.Domain/ # موجودیت‌ها و قراردادها │ ├─ Cinema.Application/ # DTOها و سرویس‌های کاربردی │ ├─ Cinema.Infrastructure/ # ریپازیتوری‌ها و سرویس JWT │ └─ Cinema.WebApi/ # کنترلرها و کانفیگ API ├─ tests/ │ ├─ Cinema.UnitTests/ # تست‌های واحد │


---

## 🚀 نحوه اجرا

### پیش‌نیازها
- .NET 6 SDK
- تنظیم کلید JWT در فایل `appsettings.json` یا Environment Variable

### اجرای پروژه
```bash
dotnet build
dotnet run --project src/Cinema.WebApi

دسترسی به Swagger
https://localhost:5001/swagger


📡 Endpointها
Auth
POST /api/auth/login → ورود و دریافت JWT

POST /api/auth/register → ثبت‌نام کاربر جدید

Screenings
GET /api/screenings → لیست اکران‌ها

POST /api/screenings → ایجاد اکران (فقط Admin با scope)

Tickets
POST /api/tickets/reserve → رزرو بلیط (User یا Admin با scope)

Health
GET /health → بررسی سلامت سرویس

اجرای تست‌ها
dotnet test


پوشش تست‌ها
Unit Tests: منطق AuthService و TicketService

Integration Tests: جریان کامل Login → Create Screening → Reserve Ticket

⚠️ نکات امنیتی
رمز عبور همیشه با BCrypt هش می‌شود.

JWT با کلید امن امضا می‌شود.

عمر توکن کوتاه (۳۰ دقیقه).

اطلاعات حساس داخل JWT قرار نمی‌گیرد.

پیام‌های خطا بدون افشای جزئیات امنیتی.

نحوه اجرا
ساخت ایمیج:

bash
docker build -t cinema-api ./src/Cinema.WebApi
اجرای کانتینر:

bash
docker run -d -p 5000:80 -p 5001:443 -e JWT_SECRET="یک_کلید_خیلی_طولانی_و_تصادفی" cinema-api
یا با Compose:

bash
docker-compose up --build

