using Application.Abstractions.Persistence;
using Domain.Interface;
using MediatR;
using Domain.Exceptions.Department;
namespace Application.Feature.Command.Department.Delete;

public class DeleteDepartmentHandler(IDepartmentRepository repository,IUnitOfWork unitOfWork) : IRequestHandler<DeleteDepartmentRequest,DeleteDepartmentResponse>
{
    public async Task<DeleteDepartmentResponse> Handle(DeleteDepartmentRequest request, CancellationToken cancellationToken)
    {
        var response = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (response is not { AktifMi: true })
            throw new DepartmentNotFoundException(request.Id);
        response.AktifMi = false;
        await repository.Update(response,cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new DeleteDepartmentResponse(response.Id,response.Ad);
    }
}