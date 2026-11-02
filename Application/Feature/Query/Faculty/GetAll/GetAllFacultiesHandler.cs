using Domain.Interface;
using MediatR;

namespace Application.Feature.Query.Faculty.GetAll;

public class GetAllFacultiesHandler(IFacultyRepository facultyRepository) : IRequestHandler<GetAllFacultiesRequest,GetAllFacultiesResponse>
{
    
    public async Task<GetAllFacultiesResponse> Handle(GetAllFacultiesRequest request, CancellationToken cancellationToken)
    {
        GetAllFacultiesResponse response =  new GetAllFacultiesResponse();
        var faculties = await facultyRepository.GetAllAsync(cancellationToken);
        foreach(var faculty in faculties)
        {
            response.Faculties.Add(faculty);
        }
        return response;
    }
}