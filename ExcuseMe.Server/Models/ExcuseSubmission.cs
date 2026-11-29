using System;
using System.Collections.Generic;

namespace ExcuseMe.Server.Models;

public partial class ExcuseSubmission
{
    public int Id { get; set; }

    public int AuthorUserId { get; set; }

    public int RecipientId { get; set; }

    public int AbsurdityLevelId { get; set; }

    public string Part1Content { get; set; } = null!;

    public string Part2Content { get; set; } = null!;

    public string Part3Content { get; set; } = null!;

    public string Part4Content { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string? RejectionReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReviewedByUserId { get; set; }

    public virtual AbsurdityLevel AbsurdityLevel { get; set; } = null!;

    public virtual User AuthorUser { get; set; } = null!;

    public virtual Recipient Recipient { get; set; } = null!;

    public virtual User? ReviewedByUser { get; set; }
}
