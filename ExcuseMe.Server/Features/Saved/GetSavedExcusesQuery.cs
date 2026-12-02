using ExcuseMe.Server.Data;
using ExcuseMe.Server.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExcuseMe.Server.Features.Saved;

public record SavedExcuseItemDto(
    int Id,
    int RecipientId,
    string RecipientName,
    int AbsurdityLevelId,
    string AbsurdityLevelName,
    string FullExcuseText,
    DateTime CreatedAt
);

public record SavedExcusesScreenDto(
    int RecipientId,
    int AbsurdityLevelId,
    int Count,
    int MaxLimit,
    List<SavedExcuseItemDto> Items
);

public record GetSavedExcusesQuery(
    int RecipientId,
    int AbsurdityLevelId
) : IRequest<SavedExcusesScreenDto>;

public class GetSavedExcusesQueryHandler : IRequestHandler<GetSavedExcusesQuery, SavedExcusesScreenDto>
{
    public const int MaxSavedPerCombination = 10;

    private readonly AppDbContext _db;
    private readonly ICurrentUserService _currentUserService;

    public GetSavedExcusesQueryHandler(AppDbContext db, ICurrentUserService currentUserService)
    {
        _db = db;
        _currentUserService = currentUserService;
    }

    public async Task<SavedExcusesScreenDto> Handle(GetSavedExcusesQuery request, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId()
            ?? throw new InvalidOperationException("No user ID available to load saved excuses.");

        // Load up to 10 most recent saved excuses for the selected recipient and absurdity level.
        var items = await _db.SavedExcuses
            .AsNoTracking()
            .Where(s => s.UserId == userId
                     && s.RecipientId == request.RecipientId
                     && s.AbsurdityLevelId == request.AbsurdityLevelId)
            .OrderByDescending(s => s.CreatedAt)
            .Take(MaxSavedPerCombination)
            .Select(s => new SavedExcuseItemDto(
                s.Id,
                s.RecipientId,
                s.Recipient.Name,
                s.AbsurdityLevelId,
                s.AbsurdityLevel.Name,
                s.FullExcuseText,
                s.CreatedAt))
            .ToListAsync(ct);

        return new SavedExcusesScreenDto(
            request.RecipientId,
            request.AbsurdityLevelId,
            items.Count,
            MaxSavedPerCombination,
            items);
    }
}