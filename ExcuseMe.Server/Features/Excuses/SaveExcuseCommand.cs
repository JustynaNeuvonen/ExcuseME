using ExcuseMe.Server.Data;
using ExcuseMe.Server.Models;
using ExcuseMe.Server.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExcuseMe.Server.Features.Excuses;

public record SaveExcuseCommand(
    int RecipientId,
    int AbsurdityLevelId,
    int Part1Id,
    int Part2Id,
    int Part3Id,
    int Part4Id
) : IRequest<int>;

public class SaveExcuseCommandHandler : IRequestHandler<SaveExcuseCommand, int>
{
    public const int MaxSavedPerCombination = 10;

    private readonly AppDbContext _db;
    private readonly ICurrentUserService _currentUserService;

    public SaveExcuseCommandHandler(AppDbContext db, ICurrentUserService currentUserService)
    {
        _db = db;
        _currentUserService = currentUserService;
    }

    public async Task<int> Handle(SaveExcuseCommand request, CancellationToken ct)
    {
        var userId = _currentUserService.GetCurrentUserId()
            ?? throw new InvalidOperationException("No user ID available to save the excuse.");

        var currentCount = await _db.SavedExcuses
            .AsNoTracking()
            .CountAsync(s => s.UserId == userId
                          && s.RecipientId == request.RecipientId
                          && s.AbsurdityLevelId == request.AbsurdityLevelId, ct);

        if (currentCount >= MaxSavedPerCombination)
        {
            throw new InvalidOperationException(
                $"You can save up to {MaxSavedPerCombination} excuses per recipient and absurdity level. Delete one before saving a new excuse.");
        }

        var partIds = new[] { request.Part1Id, request.Part2Id, request.Part3Id, request.Part4Id };

        var partsById = await _db.ExcuseParts
            .AsNoTracking()
            .Where(p => partIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.Content, ct);

        if (!partsById.ContainsKey(request.Part1Id) ||
            !partsById.ContainsKey(request.Part2Id) ||
            !partsById.ContainsKey(request.Part3Id) ||
            !partsById.ContainsKey(request.Part4Id))
        {
            throw new InvalidOperationException("One or more excuse part IDs do not exist.");
        }

        var assembledExcuse = string.Join(" ",
            partsById[request.Part1Id].Trim(),
            partsById[request.Part2Id].Trim(),
            partsById[request.Part3Id].Trim(),
            partsById[request.Part4Id].Trim());

        var entity = new SavedExcuse
        {
            UserId = userId,
            RecipientId = request.RecipientId,
            AbsurdityLevelId = request.AbsurdityLevelId,
            Part1Id = request.Part1Id,
            Part2Id = request.Part2Id,
            Part3Id = request.Part3Id,
            Part4Id = request.Part4Id,
            FullExcuseText = assembledExcuse,
            CreatedAt = DateTime.UtcNow
        };

        _db.SavedExcuses.Add(entity);
        await _db.SaveChangesAsync(ct);

        return entity.Id;
    }
}