using System;
using System.Collections.Generic;

namespace ExcuseMe.Server.Models;

public partial class User
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string? PasswordHash { get; set; }

    public string DisplayName { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<ExcuseSubmission> ExcuseSubmissionAuthorUsers { get; set; } = new List<ExcuseSubmission>();

    public virtual ICollection<ExcuseSubmission> ExcuseSubmissionReviewedByUsers { get; set; } = new List<ExcuseSubmission>();

    public virtual ICollection<SavedExcuse> SavedExcuses { get; set; } = new List<SavedExcuse>();

    public virtual UserStat? UserStat { get; set; }
}
