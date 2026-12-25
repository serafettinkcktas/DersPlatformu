using MediatR;

namespace Application.Feature.Query.Semester.GetAll;

public sealed record GetAllSemestersRequest : IRequest<GetAllSemestersResponse>;
