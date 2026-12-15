using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EmailSender;

/// <summary>Gửi email qua SMTP bằng MailKit (STARTTLS cổng 587), hỗ trợ tiếng Việt và tệp đính kèm.</summary>
public sealed class MailService
{
    public const string Host = "smtp.gmail.com";
    public const int Port = 587;

    /// <summary>
    /// Gửi một email. Trả về nhật ký giao thức SMTP (EHLO, STARTTLS, AUTH, MAIL FROM, RCPT TO, DATA, 250...).
    /// Mật khẩu ứng dụng bị che trong nhật ký (RedactSecrets = true).
    /// </summary>
    public async Task<string> SendAsync(
        string taiKhoan, string appPassword, string tenHienThi,
        IEnumerable<string> nguoiNhan, string tieuDe, string noiDung,
        IEnumerable<string> tepDinhKem, CancellationToken ct = default)
    {
        var thu = new MimeMessage();
        thu.From.Add(new MailboxAddress(tenHienThi, taiKhoan));
        foreach (var dc in nguoiNhan)
            thu.To.Add(MailboxAddress.Parse(dc.Trim()));
        thu.Subject = tieuDe; // MimeKit tự mã hóa tiêu đề tiếng Việt theo RFC 2047

        var than = new BodyBuilder { TextBody = noiDung }; // UTF-8, tự chọn quoted-printable/base64
        foreach (var tep in tepDinhKem)
            than.Attachments.Add(tep); // tự đặt Content-Type và base64
        thu.Body = than.ToMessageBody();

        using var nhatKy = new MemoryStream();
        using (var logger = new ProtocolLogger(nhatKy) { RedactSecrets = true })
        using (var may = new SmtpClient(logger))
        {
            await may.ConnectAsync(Host, Port, SecureSocketOptions.StartTls, ct);
            await may.AuthenticateAsync(taiKhoan, appPassword, ct);
            await may.SendAsync(thu, ct);
            await may.DisconnectAsync(true, ct);
        }
        return System.Text.Encoding.UTF8.GetString(nhatKy.ToArray());
    }
}
