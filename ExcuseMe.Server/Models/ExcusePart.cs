using System;
using System.Collections.Generic;

namespace ExcuseMe.Server.Models;

public partial class ExcusePart
{
    public int Id { get; set; }

    public int RecipientId { get; set; }

    public int AbsurdityLevelId { get; set; }

    public byte PartNumber { get; set; }

    public string Content { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual AbsurdityLevel AbsurdityLevel { get; set; } = null!;

    public virtual Recipient Recipient { get; set; } = null!;

    public virtual ICollection<SavedExcuse> SavedExcusePart1s { get; set; } = new List<SavedExcuse>();

    public virtual ICollection<SavedExcuse> SavedExcusePart2s { get; set; } = new List<SavedExcuse>();

    public virtual ICollection<SavedExcuse> SavedExcusePart3s { get; set; } = new List<SavedExcuse>();

    public virtual ICollection<SavedExcuse> SavedExcusePart4s { get; set; } = new List<SavedExcuse>();
}
