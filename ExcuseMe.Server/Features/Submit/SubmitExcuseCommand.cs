using ExcuseMe.Server.Data;
using ExcuseMe.Server.Models;
using ExcuseMe.Server.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExcuseMe.Server.Features.Submit;

public record SubmitExcuseCommand(
    int RecipientId,
    int AbsurdityLevelId,
    string Part1Content,
    string Part2Content,
    string Part3Content,
    string Part4Content
) : IRequest<int>;

public class SubmitExcuseCommandHandler : IRequestHandler<SubmitExcuseCommand, int>
{
    public const int MaxSubmissionsPerDay = 5;
    public const string PendingStatus = "Pending";

    private readonly AppDbContext _db;
    private readonly ICurrentUserService _currentUserService;

    public SubmitExcuseCommandHandler(AppDbContext db, ICurrentUserService currentUserService)
    {
        _db = db;
        _currentUserService = currentUserService;
    }

    public async Task<int> Handle(SubmitExcuseCommand request, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId()
            ?? throw new InvalidOperationException("No user ID available to submit an excuse.");

        var nowUtc = DateTime.UtcNow;
        var dayStartUtc = nowUtc.Date;
        var nextDayStartUtc = dayStartUtc.AddDays(1);

        var submittedTodayCount = await _db.ExcuseSubmissions
            .AsNoTracking()
            .CountAsync(s => s.AuthorUserId == userId
                          && s.CreatedAt >= dayStartUtc
                          && s.CreatedAt < nextDayStartUtc, ct);

        if (submittedTodayCount >= MaxSubmissionsPerDay)
        {
            throw new InvalidOperationException(
                $"You can submit up to {MaxSubmissionsPerDay} excuses per day.");
        }

        var part1 = request.Part1Content.Trim();
        var part2 = request.Part2Content.Trim();
        var part3 = request.Part3Content.Trim();
        var part4 = request.Part4Content.Trim();

        if (string.IsNullOrWhiteSpace(part1) ||
            string.IsNullOrWhiteSpace(part2) ||
            string.IsNullOrWhiteSpace(part3) ||
            string.IsNullOrWhiteSpace(part4))
        {
            throw new InvalidOperationException("All four excuse parts must be non-empty.");
        }

        var submission = new ExcuseSubmission
        {
            AuthorUserId = userId,
            RecipientId = request.RecipientId,
            AbsurdityLevelId = request.AbsurdityLevelId,
            Part1Content = part1,
            Part2Content = part2,
            Part3Content = part3,
            Part4Content = part4,
            Status = PendingStatus,
            RejectionReason = null,
            CreatedAt = nowUtc,
            ReviewedAt = null,
            ReviewedByUserId = null
        };

        _db.ExcuseSubmissions.Add(submission);
        await _db.SaveChangesAsync(ct);

        return submission.Id;
    }
}