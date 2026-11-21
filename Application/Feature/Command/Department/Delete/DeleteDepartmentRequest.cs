using MediatR;

namespace Application.Feature.Command.Department.Delete;

public class DeleteDepartmentRequest(Guid id) : IRequest<DeleteDepartmentResponse>
{
    public Guid Id { get; set; } = id;
}