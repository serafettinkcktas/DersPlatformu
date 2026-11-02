using Domain.Exceptions.Faculty;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Query.Faculty.GetById;

public class GetFacultyByIdHandler(IFacultyRepository facultyRepository)
    : IRequestHandler<GetFacultyByIdRequest, GetFacultyByIdResponse>
{
    public async Task<GetFacultyByIdResponse> Handle(GetFacultyByIdRequest request, CancellationToken cancellationToken)
    {
        var fakulte = await facultyRepository.GetByIdAsync(request.Id, cancellationToken)
                      ?? throw new FacultyNotFoundException(request.Id);

        return new GetFacultyByIdResponse(fakulte.Id, fakulte.Ad);
    }
}