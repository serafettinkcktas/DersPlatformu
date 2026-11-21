using Domain.Entity;

namespace Application.Feature.Query.Department.GetAll;

public record GetAllDepartmentsResponse()
{
    public List<Bolum> Departments { get; } = new List<Bolum>();
}