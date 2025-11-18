using System.Text;
using ZoomDanismanlik.Entities;

namespace ZoomDanismanlik.Tools
{
    public class MailTemplates
    {
      public static string ContactFormTemplate(ContactForm contactForm)
{
    var sb = new StringBuilder();

    sb.Append($@"
<div style='font-family: Arial, sans-serif; max-width:650px; margin:auto; background:#fafafa; border:1px solid #eee; border-radius:10px; overflow:hidden;'>

    <!-- Header -->
    <div style='background:#db6c4b; color:#fff; padding:25px; text-align:center;'>
        <h2 style='margin:0; font-size:22px;'>Zoom Danışmanlık İletişim Başvurusu</h2>
        <p style='margin-top:10px; font-size:14px;'>Sayın {contactForm.Name}, mesajınız başarıyla alınmıştır.</p>
    </div>

    <!-- İçerik -->
    <div style='padding:25px;'>
        <h3 style='color:#0b3d91; border-bottom:2px solid #e5e5e5; padding-bottom:8px;'>📋 Gönderilen Bilgiler</h3>

        <table style='width:100%; border-collapse:collapse; margin-top:15px; font-size:15px;'>
            <tbody>
                <tr>
                    <td style='padding:8px; font-weight:bold; width:40%;'>Ad Soyad:</td>
                    <td style='padding:8px;'>{contactForm.Name}</td>
                </tr>

                <tr style='background:#f9f9f9;'>
                    <td style='padding:8px; font-weight:bold;'>E-posta:</td>
                    <td style='padding:8px;'>{contactForm.Email}</td>
                </tr>

                {(string.IsNullOrEmpty(contactForm.Phone) ? "" : $@"
                <tr>
                    <td style='padding:8px; font-weight:bold;'>Telefon:</td>
                    <td style='padding:8px;'>{contactForm.Phone}</td>
                </tr>")}

                {(string.IsNullOrEmpty(contactForm.Subject) ? "" : $@"
                <tr style='background:#f9f9f9;'>
                    <td style='padding:8px; font-weight:bold;'>Konu:</td>
                    <td style='padding:8px;'>{contactForm.Subject}</td>
                </tr>")}

                <tr>
                    <td style='padding:8px; font-weight:bold;'>Mesaj:</td>
                    <td style='padding:8px;'>{contactForm.Message}</td>
                </tr>

                <tr style='background:#f9f9f9;'>
                    <td style='padding:8px; font-weight:bold;'>Gönderim Tarihi:</td>
                    <td style='padding:8px;'>{contactForm.CreateDate?.ToString("dd.MM.yyyy HH:mm")}</td>
                </tr>
            </tbody>
        </table>
    </div>

    <!-- Footer -->
    <div style='background:#0b3d91; color:#fff; padding:15px; text-align:center; font-size:14px;'>
        <p style='margin:5px 0;'>Mesajınız tarafımıza ulaşmıştır. En kısa sürede dönüş yapılacaktır.</p>
        <p style='margin:0;'>© {DateTime.Now.Year} Zoom Danışmanlık | zoomdanismanlik.com</p>
    </div>

</div>");

    return sb.ToString();
}
    }
}
