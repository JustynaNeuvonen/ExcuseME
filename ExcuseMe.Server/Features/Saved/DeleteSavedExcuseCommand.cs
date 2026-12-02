using ExcuseMe.Server.Data;
using ExcuseMe.Server.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExcuseMe.Server.Features.Saved;

public record DeleteSavedExcuseCommand(int Id) : IRequest<bool>;

public class DeleteSavedExcuseCommandHandler : IRequestHandler<DeleteSavedExcuseCommand, bool>
{
    private readonly AppDbContext _db;
    private readonly ICurrentUserService _currentUserService;

    public DeleteSavedExcuseCommandHandler(AppDbContext db, ICurrentUserService currentUserService)
    {
        _db = db;
        _currentUserService = currentUserService;
    }

    public async Task<bool> Handle(DeleteSavedExcuseCommand request, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId()
            ?? throw new InvalidOperationException("No user ID available to delete the saved excuse.");

        var savedExcuse = await _db.SavedExcuses
            .FirstOrDefaultAsync(s => s.Id == request.Id && s.UserId == userId, ct);

        if (savedExcuse is null)
        {
            return false;
        }

        _db.SavedExcuses.Remove(savedExcuse);
        await _db.SaveChangesAsync(ct);

        return true;
    }
}
