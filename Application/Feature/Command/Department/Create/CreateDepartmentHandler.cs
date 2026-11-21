using Application.Abstractions.Persistence;
using Domain.Entity;
using Domain.Exceptions.Department;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Command.Department.Create;

public class CreateDepartmentHandler (IDepartmentRepository repository,IUnitOfWork unitOfWork) : IRequestHandler<CreateDepartmentRequest,CreateDepartmentResponse>
{
    public async Task<CreateDepartmentResponse> Handle(CreateDepartmentRequest request, CancellationToken cancellationToken)
    {
        var isExists = await repository.ExistsByNameAsync(request.FakulteId,request.Ad, cancellationToken);
        if (isExists != null)
            throw new DepartmentNameExistsException(request.Ad, isExists.Id); 
        Bolum bolum = new Bolum();
        bolum.Ad = request.Ad;
        bolum.Id = Guid.NewGuid();
        bolum.FakulteId = request.FakulteId;
        bolum.AktifMi = true;
        bolum.OlusturulmaZamani = DateTime.UtcNow;
        repository.Add(bolum, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        CreateDepartmentResponse response = new CreateDepartmentResponse(bolum.Id,bolum.Ad);
        return response;
    }
}