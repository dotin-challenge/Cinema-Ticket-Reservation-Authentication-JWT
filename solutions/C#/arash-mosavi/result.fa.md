نتیجه - PR #2 ([Solution] Cinema Ticket JWT Auth - arash-mosavi)

زبان: فارسی | [English](./result.md)

نویسنده: @arash-mosavi
لینک: https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/2

خلاصه:
- پیاده‌سازی JWT با اعتبارسنجی issuer/audience/lifetime و claims نقش/اسکوپ.
- EF Core InMemory با کاربران Admin/User و هش BCrypt.
- اعمال scopeهای `tickets:reserve` و `screenings:write` به‌همراه نقش Admin.
- رفرش‌توکن با rotation و revoke اضافه شده است.
- تست‌های یکپارچه پوشش خوبی از سناریوهای مثبت و منفی دارند.

جزئیات امتیاز:
| معیار | وزن | امتیاز (0-100) | امتیاز وزنی | توضیح |
| --- | ---:| ---:| ---:| --- |
| درستی (role + scope) | 35% | 92 | 32.20 | جریان‌های اصلی مطابق نیازها اجرا می‌شوند. |
| بهترین‌عمل‌های امنیتی | 25% | 88 | 22.00 | کلید امضا از env؛ BCrypt و rotation رفرش‌توکن. |
| کیفیت و خوانایی کد | 20% | 88 | 17.60 | لایه‌بندی و DI واضح و قابل‌تست. |
| تست‌ها/سناریوهای منفی | 10% | 90 | 9.00 | پوشش 401/403 و رفرش‌توکن مناسب است. |
| مستندسازی | 5% | 90 | 4.50 | README کامل و قابل اجرا. |
| سرعت ارسال | 5% | 70 | 3.50 | دومین PR پذیرفته‌شده. |
| **جمع کل** | **100%** |  | **88.80** |  |

نقاط قوت:
- کلید امضا از env و اعتبارسنجی کامل با ClockSkew صفر.
- رفرش‌توکن با rotation و revoke پیاده‌سازی و تست شده است.
- README با توضیح claims، endpointها و کاربران seed دقیق است.

موارد قابل بهبود:
- برای رزرو بلیت، نقش را هم اعمال کنید (در کنار scope).
- اعتبارسنجی ورودی‌ها (DataAnnotations یا FluentValidation) را کامل‌تر کنید.
- یک نمونه `.env` یا اسکریپت کوتاه برای تنظیم `JWT_SIGNING_KEY` اضافه شود.
