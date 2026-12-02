using ExcuseMe.Server.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExcuseMe.Server.Features.Excuses;

public record RecipientDto(int Id, string Name);
public record AbsurdityLevelDto(int Id, string Name, int SortOrder);
public record GeneratorOptionsDto(
    List<RecipientDto> Recipients,
    List<AbsurdityLevelDto> AbsurdityLevels
);

public record ExcusePartDto(
    int Id,
    int RecipientId,
    int AbsurdityLevelId,
    byte PartNumber,
    string Content
);

public record GeneratedExcuseDto(
    int RecipientId,
    int AbsurdityLevelId,
    List<ExcusePartDto> Parts
);

public record GetGeneratorOptionsQuery() : IRequest<GeneratorOptionsDto>;

public class GetGeneratorOptionsQueryHandler : IRequestHandler<GetGeneratorOptionsQuery, GeneratorOptionsDto>
{
    private readonly AppDbContext _db;

    public GetGeneratorOptionsQueryHandler(AppDbContext db) => _db = db;

    public async Task<GeneratorOptionsDto> Handle(GetGeneratorOptionsQuery request, CancellationToken ct)
    {
        var recipients = await _db.Recipients
            .AsNoTracking()
            .OrderBy(r => r.Id)
            .Select(r => new RecipientDto(r.Id, r.Name))
            .ToListAsync(ct);

        var levels = await _db.AbsurdityLevels
            .AsNoTracking()
            .OrderBy(l => l.SortOrder)
            .Select(l => new AbsurdityLevelDto(l.Id, l.Name, l.SortOrder))
            .ToListAsync(ct);

        return new GeneratorOptionsDto(recipients, levels);
    }
}

public record GenerateRandomExcuseQuery(
    int RecipientId,
    int AbsurdityLevelId
) : IRequest<GeneratedExcuseDto>;

public class GenerateRandomExcuseQueryHandler : IRequestHandler<GenerateRandomExcuseQuery, GeneratedExcuseDto>
{
    private readonly AppDbContext _db;

    public GenerateRandomExcuseQueryHandler(AppDbContext db) => _db = db;

    public async Task<GeneratedExcuseDto> Handle(GenerateRandomExcuseQuery request, CancellationToken ct)
    {
        var parts = new List<ExcusePartDto>(4);

        for (byte partNumber = 1; partNumber <= 4; partNumber++)
        {
            var candidates = await _db.ExcuseParts
                .AsNoTracking()
                .Where(p => p.IsActive
                         && p.RecipientId == request.RecipientId
                         && p.AbsurdityLevelId == request.AbsurdityLevelId
                         && p.PartNumber == partNumber)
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
                    $"No active parts found for recipient {request.RecipientId}, level {request.AbsurdityLevelId}, and part {partNumber}.");
            }

            var picked = candidates[Random.Shared.Next(candidates.Count)];
            parts.Add(picked);
        }

        return new GeneratedExcuseDto(request.RecipientId, request.AbsurdityLevelId, parts);
    }
}