using Domain.Interface;
using MediatR;

namespace Application.Feature.Query.Semester.GetAll;

public sealed class GetAllSemestersHandler(IAcademicTermRepository repository)
    : IRequestHandler<GetAllSemestersRequest, GetAllSemestersResponse>
{
    public async Task<GetAllSemestersResponse> Handle(GetAllSemestersRequest request, CancellationToken cancellationToken)
    {
        var donemler = await repository.GetAllAsync(cancellationToken);
        var dtos = donemler
            .Select(d => new SemesterDto(d.Id, d.Ad, d.BaslangicTarihi, d.BitisTarihi, d.Durum.ToString()))
            .ToList();
        return new GetAllSemestersResponse(dtos);
    }
}
