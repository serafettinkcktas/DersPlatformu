using AutoMapper;
using Domain.Entity;
using Domain.Enum;
using Domain.Interface;
using MediatR;

namespace Application.Feature.Command.User.Create;

public sealed class RegisterHandler(IUserRepository userRepository, IMapper mapper)
    : IRequestHandler<RegisterRequest, RegisterResponse>
{
    private readonly IMapper _mapper = mapper;

    public async Task<RegisterResponse> Handle(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (request.BolumId == Guid.Empty)
            throw new ArgumentException("BolumId boş Guid olamaz.", nameof(request));

        Kullanici kullanici = _mapper.Map<Kullanici>(request);
        kullanici.Rol = Rol.OGRENCI;
        await userRepository.AddAsync(kullanici, cancellationToken);
        return new();
    }
}