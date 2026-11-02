using Application.Abstractions.Persistence;
using Domain.Exceptions.Faculty;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Command.Faculty.Delete;

public class DeleteFacultyHandler(IFacultyRepository facultyRepository, IUnitOfWork unitOfWork) : IRequestHandler<DeleteFacultyRequest,DeleteFacultyResponse>
{
    public async Task<DeleteFacultyResponse> Handle(DeleteFacultyRequest request, CancellationToken cancellationToken)
    {
        var faculty = await facultyRepository.GetByIdAsync(request.Id, cancellationToken);
        if (faculty == null)
            throw new FacultyNotFoundException(request.Id);
        faculty.AktifMi =  false;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await facultyRepository.Update(faculty, cancellationToken);
        return new DeleteFacultyResponse(faculty.Id, faculty.Ad);
    }
}