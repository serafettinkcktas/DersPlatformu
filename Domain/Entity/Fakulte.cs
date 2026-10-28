namespace Domain.Entity;

public class Fakulte
{
    public Guid Id  { get; set; }
    public string Ad { get; set; } = string.Empty;
    public List<Bolum> Bolumler { get; set; } = new List<Bolum>();
}