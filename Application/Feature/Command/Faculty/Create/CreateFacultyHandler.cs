using Application.Abstractions.Persistence;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Command.Faculty.Create;

public class CreateFacultyHandler(IFacultyRepository facultyRepository, IUnitOfWork unitOfWork) : IRequestHandler<CreateFacultyRequest, CreateFacultyResponse>
{
    public  Task<CreateFacultyResponse> Handle(CreateFacultyRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}