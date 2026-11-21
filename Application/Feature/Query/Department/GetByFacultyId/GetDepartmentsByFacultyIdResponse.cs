using Domain.Entity;

namespace Application.Feature.Query.Department.GetByFacultyId;

public sealed record GetDepartmentsByFacultyIdResponse()
{
    public List<Bolum> Departments { get; set; }
}