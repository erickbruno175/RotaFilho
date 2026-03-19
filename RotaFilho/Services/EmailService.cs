using Microsoft.Extensions.Options;
using RotaFilho.Entity;
using System.Net;
using System.Net.Mail;

namespace RotaFilho.Services
{
    public class EmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        private async Task SendEmailAsync(string to, string subject, string body)
        {
            Console.WriteLine($"TO: {to}");
            Console.WriteLine($"FROM: {_settings.Email}");
            var message = new MailMessage();
            message.From = new MailAddress(_settings.Email);
            message.To.Add(to);
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true;

            using var client = new SmtpClient(_settings.Host, _settings.Port)
            {
                Credentials = new NetworkCredential(_settings.Email, _settings.Password),
                EnableSsl = true
            };

            await client.SendMailAsync(message);
        }

        public async Task EnviarCodigoAsync(string email, string codigo)
        {

            string assunto = "Código de Ativação";

            string corpo = $@"
<div style='font-family: Arial, sans-serif; background-color:#f4f6f8; padding:20px;'>
    
    <div style='max-width:500px; margin:auto; background:white; padding:30px; border-radius:10px; text-align:center;'>
        
        <!-- LOGO -->
        <img src='https://seusite.com/logo.png' 
             alt='Logo' 
             style='max-width:150px; margin-bottom:20px;' />

        <h2 style='color:#333;'>🔐 Código de Ativação</h2>
        
        <p style='color:#555; font-size:16px;'>
            Use o código abaixo para ativar o app:
        </p>

        <div style='margin:30px 0;'>
            <span style='
                display:inline-block;
                font-size:32px;
                letter-spacing:8px;
                font-weight:bold;
                color:#2563eb;
                background:#f1f5ff;
                padding:15px 25px;
                border-radius:8px;
            '>
                {codigo}
            </span>
        </div>

        <!-- BOTÃO DOWNLOAD -->
        <p style='color:#555; font-size:14px; margin-bottom:10px;'>
            Baixe o app para começar:
        </p>

        <a href='https://seulink.com/app' 
           style='
                display:inline-block;
                padding:12px 25px;
                background:#2563eb;
                color:white;
                text-decoration:none;
                border-radius:8px;
                font-weight:bold;
                margin-bottom:20px;
           '>
            📲 Baixar Aplicativo
        </a>

        <hr style='margin:30px 0; border:none; border-top:1px solid #eee;' />

        <p style='font-size:12px; color:#aaa;'>
            Se você não solicitou este código, ignore este e-mail.
        </p>

    </div>

</div>
";
            await SendEmailAsync(email, assunto, corpo);
        }


        public async Task EnviarSenhaTemporariaAsync(string email, string senha)
        {
            string assunto = "Recuperação de Senha";

            string corpo = $@"
<div style='font-family: Arial, sans-serif; background-color:#f4f6f8; padding:20px;'>

    <div style='max-width:500px; margin:auto; background:white; padding:30px; border-radius:10px; text-align:center;'>

        <!-- LOGO -->
        <img src='https://seusite.com/logo.png' 
             alt='Logo' 
             style='max-width:150px; margin-bottom:20px;' />

        <h2 style='color:#333;'>🔑 Recuperação de Senha</h2>

        <p style='color:#555; font-size:16px;'>
            Uma nova senha foi gerada para você:
        </p>

        <div style='margin:30px 0;'>
            <span style='
                display:inline-block;
                font-size:24px;
                font-weight:bold;
                color:#2563eb;
                background:#f1f5ff;
                padding:10px 20px;
                border-radius:8px;
            '>
                {senha}
            </span>
        </div>

        <p style='color:#555; font-size:14px; margin-bottom:10px;'>
            Use esta senha para acessar sua conta e lembre-se de alterá-la depois.
        </p>

        <hr style='margin:30px 0; border:none; border-top:1px solid #eee;' />

        <p style='font-size:12px; color:#aaa;'>
            Se você não solicitou esta alteração, ignore este e-mail.
        </p>

    </div>

</div>
";

            await SendEmailAsync(email, assunto, corpo);
        }
    }
}
