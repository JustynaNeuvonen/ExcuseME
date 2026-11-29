using System;
using System.Collections.Generic;

namespace ExcuseMe.Server.Models;

public partial class SavedExcuse
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int RecipientId { get; set; }

    public int AbsurdityLevelId { get; set; }

    public int? Part1Id { get; set; }

    public int? Part2Id { get; set; }

    public int? Part3Id { get; set; }

    public int? Part4Id { get; set; }

    public string FullExcuseText { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual AbsurdityLevel AbsurdityLevel { get; set; } = null!;

    public virtual ExcusePart? Part1 { get; set; }

    public virtual ExcusePart? Part2 { get; set; }

    public virtual ExcusePart? Part3 { get; set; }

    public virtual ExcusePart? Part4 { get; set; }

    public virtual Recipient Recipient { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
