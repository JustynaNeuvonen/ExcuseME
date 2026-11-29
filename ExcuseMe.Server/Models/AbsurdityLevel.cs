using System;
using System.Collections.Generic;

namespace ExcuseMe.Server.Models;

public partial class AbsurdityLevel
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int SortOrder { get; set; }

    public virtual ICollection<ExcusePart> ExcuseParts { get; set; } = new List<ExcusePart>();

    public virtual ICollection<ExcuseSubmission> ExcuseSubmissions { get; set; } = new List<ExcuseSubmission>();

    public virtual ICollection<SavedExcuse> SavedExcuses { get; set; } = new List<SavedExcuse>();
}
