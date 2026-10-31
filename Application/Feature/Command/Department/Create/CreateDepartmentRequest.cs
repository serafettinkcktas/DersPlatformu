namespace Application.Feature.Command.Department.Create;

public sealed record CreateDepartmentRequest
{
    public string Ad { get; set; } = string.Empty;
    public string Kod { get; set; } = string.Empty;
    public Guid FakulteId { get; set; }
    public Guid? BolumYoneticiId { get; set; }
}