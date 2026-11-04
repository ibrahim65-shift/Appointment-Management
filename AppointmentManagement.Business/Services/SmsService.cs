using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AppointmentManagement.Business.Services
{
    public class SmsService : ISmsService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient; 
        private readonly ILogger<SmsService> _logger;

        public SmsService(IConfiguration configuration, HttpClient httpClient, ILogger<SmsService> logger)
        {
            _configuration = configuration;
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<bool> SendSmsAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
        {
            try
            {
                var botToken = _configuration["TelegramSettings:BotToken"];
                var chatId = _configuration["TelegramSettings:DefaultChatId"];

                if (string.IsNullOrWhiteSpace(botToken) || string.IsNullOrWhiteSpace(chatId))
                {
                    _logger.LogError("Telegram settings are missing in appsettings.json.");
                    return false;
                }

                // تجهيز النص مع رقم الجوال ليكون التتبع واضحاً
                string fullMessage = $"📱 [SMS Verification Code]\nPhone: {phoneNumber}\n{message}";

                // رابط Telegram SendMessage API
                string url = $"https://api.telegram.org/bot{botToken}/sendMessage?chat_id={chatId}&text={Uri.EscapeDataString(fullMessage)}";

                // استخدام الـ _httpClient مباشرة بدون CreateClient
                var response = await _httpClient.GetAsync(url, cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("OTP successfully sent via Telegram Bot for Phone: {Phone}", phoneNumber);
                    return true;
                }

                var errorResponse = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("Failed to send OTP via Telegram. Status: {Status}, Response: {Error}", response.StatusCode, errorResponse);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending Telegram OTP for Phone: {Phone}", phoneNumber);
                return false;
            }
        }
    }
}