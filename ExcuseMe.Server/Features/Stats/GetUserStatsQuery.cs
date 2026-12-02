using ExcuseMe.Server.Data;
using ExcuseMe.Server.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExcuseMe.Server.Features.Stats;

public record StatBreakdownItemDto(
    int Id,
    string Label,
    int Count,
    double Percentage
);

public record UserStatsDto(
    int TotalGenerated,
    int SavedCount,
    int CurrentStreak,
    int LongestStreak,
    DateOnly? LastActiveDate,
    string? FavoriteRecipient,
    string? FavoriteAbsurdityLevel,
    double AbsurdityScorePercent,
    int ApprovedSubmissionsCount,
    int PendingSubmissionsCount,
    double ApprovalRatePercent,
    List<StatBreakdownItemDto> RecipientBreakdown,
    List<StatBreakdownItemDto> AbsurdityBreakdown
);

public record GetUserStatsQuery() : IRequest<UserStatsDto>;

public class GetUserStatsQueryHandler : IRequestHandler<GetUserStatsQuery, UserStatsDto>
{
    private const int MaxAbsurdityWeight = 3;

    private readonly AppDbContext _db;
    private readonly ICurrentUserService _currentUserService;

    public GetUserStatsQueryHandler(AppDbContext db, ICurrentUserService currentUserService)
    {
        _db = db;
        _currentUserService = currentUserService;
    }

    public async Task<UserStatsDto> Handle(GetUserStatsQuery request, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId()
            ?? throw new InvalidOperationException("No user ID available to load user stats.");

        var stat = await _db.UserStats
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);

        var savedCount = await _db.SavedExcuses
            .AsNoTracking()
            .CountAsync(s => s.UserId == userId, ct);

        var submissionCounts = await _db.ExcuseSubmissions
            .AsNoTracking()
            .Where(s => s.AuthorUserId == userId)
            .GroupBy(s => s.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var approvedCount = submissionCounts
            .FirstOrDefault(x => string.Equals(x.Status, "Approved", StringComparison.OrdinalIgnoreCase))?.Count ?? 0;

        var pendingCount = submissionCounts
            .FirstOrDefault(x => string.Equals(x.Status, "Pending", StringComparison.OrdinalIgnoreCase))?.Count ?? 0;

        var rejectedCount = submissionCounts
            .FirstOrDefault(x => string.Equals(x.Status, "Rejected", StringComparison.OrdinalIgnoreCase))?.Count ?? 0;

        var reviewedTotal = approvedCount + rejectedCount;
        var approvalRatePercent = reviewedTotal > 0
            ? Math.Round((double)approvedCount / reviewedTotal * 100, 1)
            : 0.0;

        if (stat is null)
        {
            return new UserStatsDto(
                TotalGenerated: 0,
                SavedCount: savedCount,
                CurrentStreak: 0,
                LongestStreak: 0,
                LastActiveDate: null,
                FavoriteRecipient: null,
                FavoriteAbsurdityLevel: null,
                AbsurdityScorePercent: 0.0,
                ApprovedSubmissionsCount: approvedCount,
                PendingSubmissionsCount: pendingCount,
                ApprovalRatePercent: approvalRatePercent,
                RecipientBreakdown: new List<StatBreakdownItemDto>(),
                AbsurdityBreakdown: new List<StatBreakdownItemDto>());
        }

        var todayUtc = DateOnly.FromDateTime(DateTime.UtcNow);
        var yesterdayUtc = todayUtc.AddDays(-1);

        var effectiveCurrentStreak = stat.LastActiveDate is not null && stat.LastActiveDate >= yesterdayUtc
            ? stat.CurrentStreak
            : 0;

        var recipientItems = new List<(int Id, string Label, int Count)>
        {
            (1, "Teacher", stat.TeacherCount),
            (2, "Boss", stat.BossCount),
            (3, "Partner", stat.PartnerCount),
            (4, "Family", stat.FamilyCount),
            (5, "Friends", stat.FriendsCount)
        };

        var recipientTotal = recipientItems.Sum(x => x.Count);
        var recipientBreakdown = recipientItems
            .Select(x => new StatBreakdownItemDto(
                x.Id,
                x.Label,
                x.Count,
                recipientTotal > 0 ? Math.Round((double)x.Count / recipientTotal * 100, 1) : 0.0))
            .ToList();

        var topRecipient = recipientItems
            .OrderByDescending(x => x.Count)
            .FirstOrDefault();

        var favoriteRecipient = topRecipient.Count > 0 ? topRecipient.Label : null;

        var absurdityItems = new List<(int Id, string Label, int Count, int Weight)>
        {
            (1, "Possible", stat.PossibleCount, 1),
            (2, "Wild", stat.WildCount, 2),
            (3, "Crazy", stat.CrazyCount, 3)
        };

        var absurdityTotal = absurdityItems.Sum(x => x.Count);
        var absurdityBreakdown = absurdityItems
            .Select(x => new StatBreakdownItemDto(
                x.Id,
                x.Label,
                x.Count,
                absurdityTotal > 0 ? Math.Round((double)x.Count / absurdityTotal * 100, 1) : 0.0))
            .ToList();

        var topAbsurdity = absurdityItems
            .OrderByDescending(x => x.Count)
            .FirstOrDefault();

        var favoriteAbsurdityLevel = topAbsurdity.Count > 0 ? topAbsurdity.Label : null;

        var weightedSum = absurdityItems.Sum(x => x.Count * x.Weight);
        var absurdityScorePercent = absurdityTotal > 0
            ? Math.Round((double)weightedSum / (absurdityTotal * MaxAbsurdityWeight) * 100, 1)
            : 0.0;

        return new UserStatsDto(
            TotalGenerated: stat.TotalGenerated,
            SavedCount: savedCount,
            CurrentStreak: effectiveCurrentStreak,
            LongestStreak: stat.LongestStreak,
            LastActiveDate: stat.LastActiveDate,
            FavoriteRecipient: favoriteRecipient,
            FavoriteAbsurdityLevel: favoriteAbsurdityLevel,
            AbsurdityScorePercent: absurdityScorePercent,
            ApprovedSubmissionsCount: approvedCount,
            PendingSubmissionsCount: pendingCount,
            ApprovalRatePercent: approvalRatePercent,
            RecipientBreakdown: recipientBreakdown,
            AbsurdityBreakdown: absurdityBreakdown);
    }
}