using ExcuseMe.Server.Data;
using ExcuseMe.Server.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExcuseMe.Server.Features.Submit;

public record DeletePendingSubmissionCommand(int Id) : IRequest<bool>;

public class DeletePendingSubmissionCommandHandler : IRequestHandler<DeletePendingSubmissionCommand, bool>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUserService _currentUserService;

    public DeletePendingSubmissionCommandHandler(AppDbContext db, ICurrentUserService currentUserService)
    {
        _db = db;
        _currentUserService = currentUserService;
    }

    public async Task<bool> Handle(DeletePendingSubmissionCommand request, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId()
            ?? throw new InvalidOperationException("No user ID available to delete the submission.");

        var submission = await _db.ExcuseSubmissions
            .FirstOrDefaultAsync(s => s.Id == request.Id && s.AuthorUserId == userId, ct);

        if (submission is null)
        {
            return false;
        }

        if (!string.Equals(submission.Status, SubmitExcuseCommandHandler.PendingStatus, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Only pending submissions can be deleted.");
        }

        _db.ExcuseSubmissions.Remove(submission);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}