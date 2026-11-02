using Domain.Entity;

namespace Application.Feature.Query.Faculty.GetAll;

public sealed record GetAllFacultiesResponse
{
    public List<Fakulte> Faculties { get; set; } = new List<Fakulte>();
}