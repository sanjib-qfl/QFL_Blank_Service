namespace QFinance.Web.Utilities
{
    public interface IEmailUtility
    {
        void SendEmail(string email, string subject, string body);
    }
}
