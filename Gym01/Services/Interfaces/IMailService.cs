using Gym01.MailHelpers;

namespace Gym01.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmail(Email email);
    }
}
