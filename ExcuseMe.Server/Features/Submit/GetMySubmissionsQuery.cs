using ExcuseMe.Server.Data;
using ExcuseMe.Server.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExcuseMe.Server.Features.Submit;

public record MySubmissionDto(
    int Id,
    int RecipientId,
    int AbsurdityLevelId,
    string Part1Content,
    string Part2Content,
    string Part3Content,
    string Part4Content,
    string Status,
    string? RejectionReason,
    DateTime CreatedAt,
    DateTime? ReviewedAt
);

public record GetMySubmissionsQuery() : IRequest<List<MySubmissionDto>>;

public class GetMySubmissionsQueryHandler : IRequestHandler<GetMySubmissionsQuery, List<MySubmissionDto>>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUserService _currentUserService;

    public GetMySubmissionsQueryHandler(AppDbContext db, ICurrentUserService currentUserService)
    {
        _db = db;
        _currentUserService = currentUserService;
    }

    public async Task<List<MySubmissionDto>> Handle(GetMySubmissionsQuery request, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId()
            ?? throw new InvalidOperationException("No user ID available to load submissions.");

        return await _db.ExcuseSubmissions
            .AsNoTracking()
            .Where(s => s.AuthorUserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new MySubmissionDto(
                s.Id,
                s.RecipientId,
                s.AbsurdityLevelId,
                s.Part1Content,
                s.Part2Content,
                s.Part3Content,
                s.Part4Content,
                s.Status,
                s.RejectionReason,
                s.CreatedAt,
                s.ReviewedAt))
            .ToListAsync(ct);
    }
}