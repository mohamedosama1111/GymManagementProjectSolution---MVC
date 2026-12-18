namespace GymManagementProject___MVC.Settings
{
    public class EmailSettings
    {
        public string FromEmail { get; set; } = default!;
        public string FromName { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string SmtpServer { get; set; } = default!;
        public int Port { get; set; }
    }
}