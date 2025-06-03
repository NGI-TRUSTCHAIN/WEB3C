using WB3C.DataAccess.Enums;

namespace WB3C.DataAccess.Models
{
    public  class SendEmail
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public EmailTemplateEnum TemplateEmail { get; set; }
        public bool Send { get; set; }
        public DateTime? SentTime { get; set; }
        public DateTime DataInserimento { get; set; }
        public string? SendError { get; set; }
    }
}
