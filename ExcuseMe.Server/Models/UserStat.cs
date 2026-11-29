using System;
using System.Collections.Generic;

namespace ExcuseMe.Server.Models;

public partial class UserStat
{
    public int UserId { get; set; }

    public int TotalGenerated { get; set; }

    public int TeacherCount { get; set; }

    public int BossCount { get; set; }

    public int PartnerCount { get; set; }

    public int FamilyCount { get; set; }

    public int FriendsCount { get; set; }

    public int PossibleCount { get; set; }

    public int WildCount { get; set; }

    public int CrazyCount { get; set; }

    public int CurrentStreak { get; set; }

    public int LongestStreak { get; set; }

    public DateOnly? LastActiveDate { get; set; }

    public virtual User User { get; set; } = null!;
}
