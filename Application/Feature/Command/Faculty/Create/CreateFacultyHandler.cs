using Application.Abstractions.Persistence;
using Domain.Entity;
using Domain.Exceptions.Faculty;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Command.Faculty.Create;

public class CreateFacultyHandler(IFacultyRepository facultyRepository, IUnitOfWork unitOfWork) : IRequestHandler<CreateFacultyRequest, CreateFacultyResponse>
{
    public async Task<CreateFacultyResponse> Handle(CreateFacultyRequest request, CancellationToken cancellationToken)
    {
        var exists = await facultyRepository.ExistsByNameAsync(request.Ad,cancellationToken);
        if (exists)
            throw new FacultyNameExistsException(request.Ad);
        var fakulte = new Fakulte
        {
            Id =  Guid.NewGuid(),
            Ad = request.Ad,
            Bolumler = new List<Bolum>()
        };
        facultyRepository.Add(fakulte, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new CreateFacultyResponse(fakulte.Id,fakulte.Ad);
    }
}