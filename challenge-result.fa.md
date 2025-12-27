# گزارش نتیجه چالش

زبان: فارسی | [English](./challenge-result.md)

ریپو: https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT
تاریخ ارزیابی: 2025-12-27

این گزارش جمع‌بندی ارزیابی PRها بر اساس README ریپو و فایل‌های نتیجه در مسیر `solutions/C#/<username>/` است.

## معیارهای ارزیابی

| معیار | وزن |
| --- | ---:|
| درستی (role + scope) | 35% |
| بهترین‌عمل‌های امنیتی | 25% |
| کیفیت و خوانایی کد | 20% |
| تست‌ها/سناریوهای منفی | 10% |
| مستندسازی | 5% |
| سرعت ارسال | 5% |

نکته
- امتیاز سرعت به‌صورت گسسته (اول=100، دوم=70، سوم به بعد=40) و فقط برای PRهای پذیرفته‌شده اعمال شده است.

## PRهای بررسی‌شده

| PR | عنوان | نویسنده | تاریخ ایجاد (UTC) | لینک |
| --- | --- | --- | --- | --- |
| #1 | [Solution] Cinema Ticket JWT Auth - youneskoopaee | @yooneeskoopaee | 2025-12-15T11:08:51Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/1 |
| #2 | [Solution] Cinema Ticket JWT Auth - arash-mosavi | @arash-mosavi | 2025-12-15T12:44:01Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/2 |
| #3 | [Solution] Cinema Ticket JWT Auth - KevinMKM | @KevinMKM | 2025-12-15T15:37:14Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/3 |
| #4 | [Solution] Cinema Ticket JWT Auth - parsapanahpoor | @parsapanahpoor | 2025-12-15T23:42:35Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/4 |
| #5 | [Solution] Cinema Ticket JWT Auth - shahramafshar | @ShahramAfshar | 2025-12-16T20:22:23Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/5 |
| #6 | [Solution] Cinema Ticket JWT Auth - Saffarnejad | @Saffarnejad | 2025-12-17T20:58:13Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/6 |
| #7 | [Solution] Cinema Ticket JWT Auth - habib-asgharzade | @habib-asgharzade | 2025-12-22T23:30:25Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/7 |
| #8 | Cinema Ticket JWT Auth - m.saljoughi | @ShahryarSaljoughi | 2025-12-23T03:15:14Z | https://github.com/dotin-challenge/Cinema-Ticket-Reservation-Authentication-JWT/pull/8 |

## خلاصه نتایج هر PR

- PR #1 (@yooneeskoopaee): `solutions/C#/yooneeskoopaee/result.md`, `solutions/C#/yooneeskoopaee/result.fa.md`
- PR #2 (@arash-mosavi): `solutions/C#/arash-mosavi/result.md`, `solutions/C#/arash-mosavi/result.fa.md`
- PR #3 (@KevinMKM): `solutions/C#/KevinMKM/result.md`, `solutions/C#/KevinMKM/result.fa.md`
- PR #4 (@parsapanahpoor): `solutions/C#/parsapanahpoor/result.md`, `solutions/C#/parsapanahpoor/result.fa.md`
- PR #5 (@ShahramAfshar): `solutions/C#/shahramafshar/result.md`, `solutions/C#/shahramafshar/result.fa.md`
- PR #6 (@Saffarnejad): `solutions/C#/saffarnejad/result.md`, `solutions/C#/saffarnejad/result.fa.md`
- PR #7 (@habib-asgharzade): `solutions/C#/habib-asgharzade/result.md`, `solutions/C#/habib-asgharzade/result.fa.md`
- PR #8 (@ShahryarSaljoughi): `solutions/C#/m.saljoughi/result.md`, `solutions/C#/m.saljoughi/result.fa.md`

PRهای پذیرفته‌شده: #1، #2، #4

## اسکوربورد نهایی

| رتبه | PR | نویسنده | امتیاز کل | پذیرفته‌شده |
| --- | --- | --- | ---:| --- |
| 1 | #2 | @arash-mosavi | 88.80 | بله |
| 2 | #4 | @parsapanahpoor | 83.50 | بله |
| 3 | #1 | @yooneeskoopaee | 68.35 | بله |
| 4 | #6 | @Saffarnejad | 60.75 | خیر |
| 5 | #3 | @KevinMKM | 54.00 | خیر |
| 6 | #5 | @ShahramAfshar | 52.00 | خیر |
| 7 | #7 | @habib-asgharzade | 44.75 | خیر |
| 8 | #8 | @ShahryarSaljoughi | 41.50 | خیر |

## نکات برتر 3 تیم اول

- PR #2 (@arash-mosavi): اعتبارسنجی کامل JWT، رفرش‌توکن با rotation، تست‌های یکپارچه قوی و README کامل.
- PR #4 (@parsapanahpoor): تطابق کامل claims، سیاست‌های دقیق، مستندات و تست‌های گسترده.
- PR #1 (@yooneeskoopaee): سیاست‌ها درست و سریع‌ترین ارسال؛ نیاز به اصلاح تست‌ها و مستندات.

مشاهدات
- ذخیره secrets در config و کرندشال‌ها در چند PR باعث کاهش امتیاز امنیتی شد.
- عدم تطابق نام اسکوپ‌ها و نبود claims الزامی، پرتکرارترین مشکل درستی بود.
- وجود فایل‌های اضافی مثل `bin/`, `obj/` یا فایل‌های IDE در برخی راه‌حل‌ها دیده شد.
