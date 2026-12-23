using Application.Abstractions.Persistence;
using Domain.Entity;
using Domain.Enum;
using Domain.Exceptions.Semester;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Command.Semester.Create;

public class CreateSemesterHandler(IUnitOfWork unitOfWork, IAcademicTermRepository repository)
    : IRequestHandler<CreateSemesterRequest,CreateSemesterResponse>
{
    public async Task<CreateSemesterResponse> Handle(CreateSemesterRequest request, CancellationToken cancellationToken)
    {
        // Bitiş tarihi verildiyse başlangıçtan sonra olmalı (EndDate nullable olsa da olmasa da çalışır)
        DateOnly? bitis = request.EndDate;
        if (bitis.HasValue && bitis.Value <= request.StartDate)
            throw new SemesterEndDateInvalidException(request.StartDate, bitis.Value);

        // Şimdilik aynı anda yalnız bir açık dönem olabilir; yenisi için önce o kapatılmalı
        var aktifDonem = await repository.GetActiveAsync(cancellationToken);
        if (aktifDonem is not null)
            throw new ActiveSemesterExistsException(aktifDonem.Id, aktifDonem.Ad);

        string name = string.IsNullOrWhiteSpace(request.Name)
            ? CreateTermName(request.StartDate, request.EndDate)
            : request.Name.Trim();

        var donem = new AkademikDonem
        {
            Id = Guid.NewGuid(),
            Ad = name,
            BaslangicTarihi = request.StartDate,
            BitisTarihi = request.EndDate,
            Durum = DonemDurumu.AKTIF,
            AktifMi = true
        };
        repository.Create(donem, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new CreateSemesterResponse(donem.Id,donem.Ad);
    }
    
    private static string CreateTermName(DateOnly startDate, DateOnly? endDate)
    {
        var tur = startDate.Month switch
        {
            >= 9 or 1   => "Güz",  
            >= 2 and <= 6 => "Bahar", 
            _           => "Yaz"    
        };

        // Güz Ocak'ta başlarsa bir önceki akademik yıla ait sayılır
        int akademikYilBaslangic = startDate.Month >= 9 ? startDate.Year : startDate.Year - 1;

        return $"{akademikYilBaslangic}-{akademikYilBaslangic + 1} {tur} Dönemi";
    }
}