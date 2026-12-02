using ExcuseMe.Server.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExcuseMe.Server.Features.Excuses;

public record RerollExcusePartQuery(
    int RecipientId,
    int AbsurdityLevelId,
    byte PartNumber,
    int? ExcludePartId = null
) : IRequest<ExcusePartDto>;

public class RerollExcusePartQueryHandler : IRequestHandler<RerollExcusePartQuery, ExcusePartDto>
{
    private readonly AppDbContext _db;

    public RerollExcusePartQueryHandler(AppDbContext db) => _db = db;

    public async Task<ExcusePartDto> Handle(RerollExcusePartQuery request, CancellationToken ct)
    {
        var candidates = await _db.ExcuseParts
            .AsNoTracking()
            .Where(p => p.IsActive
                     && p.RecipientId == request.RecipientId
                     && p.AbsurdityLevelId == request.AbsurdityLevelId
                     && p.PartNumber == request.PartNumber)
            .Select(p => new ExcusePartDto(
                p.Id,
                p.RecipientId,
                p.AbsurdityLevelId,
                p.PartNumber,
                p.Content))
            .ToListAsync(ct);

        if (candidates.Count == 0)
        {
            throw new InvalidOperationException(
                $"No active parts found for recipient {request.RecipientId}, level {request.AbsurdityLevelId}, and part {request.PartNumber}.");
        }

        var pool = request.ExcludePartId.HasValue && candidates.Count > 1
            ? candidates.Where(c => c.Id != request.ExcludePartId.Value).ToList()
            : candidates;

        return pool[Random.Shared.Next(pool.Count)];
    }
}