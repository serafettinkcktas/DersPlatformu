using Application.Abstractions.Persistence;
using Domain.Enum;
using Domain.Exceptions.Semester;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Command.Semester.Close;

public class CloseSemesterHandler(IUnitOfWork unitOfWork, IAcademicTermRepository repository)
    : IRequestHandler<CloseSemesterRequest, CloseSemesterResponse>
{
    public async Task<CloseSemesterResponse> Handle(CloseSemesterRequest request, CancellationToken cancellationToken)
    {
        var donem = await repository.GetByIdAsync(request.Id, cancellationToken)
                    ?? throw new SemesterNotFoundException(request.Id);

        if (donem.Durum == DonemDurumu.KAPANDI)
            throw new SemesterAlreadyClosedException(donem.Ad);

        donem.Durum = DonemDurumu.KAPANDI;
        await repository.Update(donem, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new CloseSemesterResponse(donem.Id, donem.Ad);
    }
}
