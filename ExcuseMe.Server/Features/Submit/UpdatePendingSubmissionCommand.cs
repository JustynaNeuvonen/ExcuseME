using ExcuseMe.Server.Data;
using ExcuseMe.Server.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExcuseMe.Server.Features.Submit;

public record UpdatePendingSubmissionRequest(
    string Part1Content,
    string Part2Content,
    string Part3Content,
    string Part4Content
);

public record UpdatePendingSubmissionCommand(
    int Id,
    string Part1Content,
    string Part2Content,
    string Part3Content,
    string Part4Content
) : IRequest<bool>;

public class UpdatePendingSubmissionCommandHandler : IRequestHandler<UpdatePendingSubmissionCommand, bool>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUserService _currentUserService;

    public UpdatePendingSubmissionCommandHandler(AppDbContext db, ICurrentUserService currentUserService)
    {
        _db = db;
        _currentUserService = currentUserService;
    }

    public async Task<bool> Handle(UpdatePendingSubmissionCommand request, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId()
            ?? throw new InvalidOperationException("No user ID available to update the submission.");

        var submission = await _db.ExcuseSubmissions
            .FirstOrDefaultAsync(s => s.Id == request.Id && s.AuthorUserId == userId, ct);

        if (submission is null)
        {
            return false;
        }

        if (!string.Equals(submission.Status, SubmitExcuseCommandHandler.PendingStatus, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Only pending submissions can be edited.");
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

        submission.Part1Content = part1;
        submission.Part2Content = part2;
        submission.Part3Content = part3;
        submission.Part4Content = part4;

        await _db.SaveChangesAsync(ct);
        return true;
    }
}