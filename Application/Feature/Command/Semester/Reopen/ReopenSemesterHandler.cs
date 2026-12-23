using Application.Abstractions.Persistence;
using Domain.Enum;
using Domain.Exceptions.Semester;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Command.Semester.Reopen;

public class ReopenSemesterHandler(IUnitOfWork unitOfWork, IAcademicTermRepository repository)
    : IRequestHandler<ReopenSemesterRequest, ReopenSemesterResponse>
{
    public async Task<ReopenSemesterResponse> Handle(ReopenSemesterRequest request, CancellationToken cancellationToken)
    {
        var donem = await repository.GetByIdAsync(request.Id, cancellationToken)
                    ?? throw new SemesterNotFoundException(request.Id);

        if (donem.Durum == DonemDurumu.AKTIF)
            throw new SemesterAlreadyActiveException(donem.Ad);

        // Aynı anda tek açık dönem kuralı yeniden açmada da geçerli
        var aktifDonem = await repository.GetActiveAsync(cancellationToken);
        if (aktifDonem is not null)
            throw new ActiveSemesterExistsException(aktifDonem.Id, aktifDonem.Ad);

        donem.Durum = DonemDurumu.AKTIF;
        await repository.Update(donem, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new ReopenSemesterResponse(donem.Id, donem.Ad);
    }
}
