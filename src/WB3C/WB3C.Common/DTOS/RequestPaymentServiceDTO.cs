namespace WB3C.Common.DTOS;

public class RequestPaymentServiceDTO
{
    public Guid DuplicationRequestId { get; set; }
    public double TotalPrice { get; set; }
    public string NameCompanyName { get; set; }
    public string MailUser { get; set; }
    public string Descrizione { get; set; }
    public Guid SelectedBlockchain { get; set; }
}

public class RequestPaymentDTO
{
    public Guid DuplicationRequestId { get; set; }
    public Guid SelectedBlockchain { get; set; }
    public string NameCompanyName { get; set; }
    public string MailUser { get; set; }
}
