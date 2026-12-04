using MailKit.Net.Smtp; 
using MailKit;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;
using Polly;           
using Polly.Retry;

namespace COMP2139_ICE.Services;

public class EmailSender : IEmailSender
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailSender> _logger;
    private readonly ResiliencePipeline _retry;

    public EmailSender(IConfiguration config, ILogger<EmailSender> logger)
    {
        _config = config;
        _logger = logger;
        
        _retry = new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromSeconds(2),
                BackoffType = DelayBackoffType.Exponential
            })
            .Build();
    }

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var smtp = _config.GetSection("SmtpSettings");
        
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(smtp["SenderName"], smtp["SenderEmail"]));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = htmlMessage };
        
        await _retry.ExecuteAsync(async ct =>
        {
            using var client = new SmtpClient();
            await client.ConnectAsync(smtp["Host"], int.Parse(smtp["Port"]!), SecureSocketOptions.StartTls, ct);
            await client.AuthenticateAsync(smtp["Username"], smtp["Password"], ct);
            await client.SendAsync(message, ct);
            await client.DisconnectAsync(true, ct);
        });

        _logger.LogInformation("Sent email '{Subject}' to {Email}", subject, email);
    }
}