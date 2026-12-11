using System.Net;

namespace GymMangmentSystem.Helpers
{
    public static class EmailTemplates
    {
        public static string ResetPassword(string name, string resetLink)
        {
            var safeName = WebUtility.HtmlEncode(name);
            var safeLink = WebUtility.HtmlEncode(resetLink);

            return $"""
<!DOCTYPE html>
<html>
<body style="margin:0;padding:0;background:#f5f7fb;font-family:Segoe UI,Arial,sans-serif;color:#16213a">
  <table width="100%" cellpadding="0" cellspacing="0" style="background:#f5f7fb;padding:32px 0">
    <tr><td align="center">
      <table width="520" cellpadding="0" cellspacing="0" style="background:#ffffff;border:1px solid #e3e8f0;border-radius:14px;overflow:hidden">
        <tr><td style="background:#132849;color:#ffffff;padding:22px 28px;font-weight:800;letter-spacing:.12em">ROUTE <span style="font-weight:400;letter-spacing:0;color:#b7c5df">Gym Management</span></td></tr>
        <tr><td style="padding:28px">
          <h2 style="margin:0 0 10px;font-size:20px">Reset your password</h2>
          <p style="margin:0 0 18px;line-height:1.6;color:#3a4660">Hi {safeName}, we got a request to reset the password of your staff account. Click the button below to choose a new one.</p>
          <p style="margin:0 0 22px"><a href="{safeLink}" style="display:inline-block;background:#1e3a6b;color:#ffffff;text-decoration:none;font-weight:700;padding:12px 22px;border-radius:10px">Reset password</a></p>
          <p style="margin:0;font-size:13px;line-height:1.6;color:#68748c">The link works one time and expires in 2 hours. If you didn't ask for this, you can ignore this email — your password won't change.</p>
        </td></tr>
      </table>
    </td></tr>
  </table>
</body>
</html>
""";
        }
    }
}
