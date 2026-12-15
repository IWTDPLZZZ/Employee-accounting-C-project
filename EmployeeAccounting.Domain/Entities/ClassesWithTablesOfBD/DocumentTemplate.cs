namespace EmployeeAccounting.Domain.Entities;

public class DocumentTemplate
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public byte[] Content { get; set; } = Array.Empty<byte>();
}
