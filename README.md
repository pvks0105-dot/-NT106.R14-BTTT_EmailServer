# EmailSender – Bài tập cá nhân Chương 5 (NT106)

Chương trình WinForms (.NET 9) gửi email qua Gmail SMTP bằng MailKit: hỗ trợ tiếng Việt (UTF-8, tiêu đề RFC 2047) và nhiều tệp đính kèm; hiển thị nhật ký giao thức SMTP.

## Chuẩn bị tài khoản Gmail
1. Bật xác minh 2 bước cho tài khoản Google.
2. Vào https://myaccount.google.com/apppasswords, tạo App password (16 ký tự).
3. Nhập Gmail và App password vào chương trình (không lưu trong mã nguồn).

## Chạy
```
dotnet run --project EmailSender
```
SMTP: smtp.gmail.com, cổng 587, STARTTLS.
