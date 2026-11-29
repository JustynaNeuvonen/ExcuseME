using System;
using System.Collections.Generic;
using ExcuseMe.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace ExcuseMe.Server.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AbsurdityLevel> AbsurdityLevels { get; set; }

    public virtual DbSet<ExcusePart> ExcuseParts { get; set; }

    public virtual DbSet<ExcuseSubmission> ExcuseSubmissions { get; set; }

    public virtual DbSet<Recipient> Recipients { get; set; }

    public virtual DbSet<SavedExcuse> SavedExcuses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserStat> UserStats { get; set; }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AbsurdityLevel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__absurdit__3213E83FEE366FD1");

            entity.ToTable("absurdity_levels");

            entity.HasIndex(e => e.SortOrder, "UQ__absurdit__462D4AFBFEBE4108").IsUnique();

            entity.HasIndex(e => e.Name, "UQ__absurdit__72E12F1B9CE8DCFB").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.SortOrder).HasColumnName("sort_order");
        });

        modelBuilder.Entity<ExcusePart>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__excuse_p__3213E83F2226ADC0");

            entity.ToTable("excuse_parts");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AbsurdityLevelId).HasColumnName("absurdity_level_id");
            entity.Property(e => e.Content)
                .HasMaxLength(300)
                .HasColumnName("content");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.PartNumber).HasColumnName("part_number");
            entity.Property(e => e.RecipientId).HasColumnName("recipient_id");

            entity.HasOne(d => d.AbsurdityLevel).WithMany(p => p.ExcuseParts)
                .HasForeignKey(d => d.AbsurdityLevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_excuse_parts_absurdity_levels");

            entity.HasOne(d => d.Recipient).WithMany(p => p.ExcuseParts)
                .HasForeignKey(d => d.RecipientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_excuse_parts_recipients");
        });

        modelBuilder.Entity<ExcuseSubmission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__excuse_s__3213E83F67D0096F");

            entity.ToTable("excuse_submissions");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AbsurdityLevelId).HasColumnName("absurdity_level_id");
            entity.Property(e => e.AuthorUserId).HasColumnName("author_user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("created_at");
            entity.Property(e => e.Part1Content)
                .HasMaxLength(300)
                .HasColumnName("part1_content");
            entity.Property(e => e.Part2Content)
                .HasMaxLength(300)
                .HasColumnName("part2_content");
            entity.Property(e => e.Part3Content)
                .HasMaxLength(300)
                .HasColumnName("part3_content");
            entity.Property(e => e.Part4Content)
                .HasMaxLength(300)
                .HasColumnName("part4_content");
            entity.Property(e => e.RecipientId).HasColumnName("recipient_id");
            entity.Property(e => e.RejectionReason)
                .HasMaxLength(500)
                .HasColumnName("rejection_reason");
            entity.Property(e => e.ReviewedAt).HasColumnName("reviewed_at");
            entity.Property(e => e.ReviewedByUserId).HasColumnName("reviewed_by_user_id");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending")
                .HasColumnName("status");

            entity.HasOne(d => d.AbsurdityLevel).WithMany(p => p.ExcuseSubmissions)
                .HasForeignKey(d => d.AbsurdityLevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_submissions_level");

            entity.HasOne(d => d.AuthorUser).WithMany(p => p.ExcuseSubmissionAuthorUsers)
                .HasForeignKey(d => d.AuthorUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_submissions_author");

            entity.HasOne(d => d.Recipient).WithMany(p => p.ExcuseSubmissions)
                .HasForeignKey(d => d.RecipientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_submissions_recipient");

            entity.HasOne(d => d.ReviewedByUser).WithMany(p => p.ExcuseSubmissionReviewedByUsers)
                .HasForeignKey(d => d.ReviewedByUserId)
                .HasConstraintName("FK_submissions_reviewer");
        });

        modelBuilder.Entity<Recipient>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__recipien__3213E83F5B5AFE7A");

            entity.ToTable("recipients");

            entity.HasIndex(e => e.Name, "UQ__recipien__72E12F1B97B17877").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<SavedExcuse>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__saved_ex__3213E83FD243280C");

            entity.ToTable("saved_excuses");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AbsurdityLevelId).HasColumnName("absurdity_level_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("created_at");
            entity.Property(e => e.FullExcuseText)
                .HasMaxLength(1200)
                .HasColumnName("full_excuse_text");
            entity.Property(e => e.Part1Id).HasColumnName("part1_id");
            entity.Property(e => e.Part2Id).HasColumnName("part2_id");
            entity.Property(e => e.Part3Id).HasColumnName("part3_id");
            entity.Property(e => e.Part4Id).HasColumnName("part4_id");
            entity.Property(e => e.RecipientId).HasColumnName("recipient_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.AbsurdityLevel).WithMany(p => p.SavedExcuses)
                .HasForeignKey(d => d.AbsurdityLevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_saved_excuses_absurdity_levels");

            entity.HasOne(d => d.Part1).WithMany(p => p.SavedExcusePart1s)
                .HasForeignKey(d => d.Part1Id)
                .HasConstraintName("FK_saved_excuses_part1");

            entity.HasOne(d => d.Part2).WithMany(p => p.SavedExcusePart2s)
                .HasForeignKey(d => d.Part2Id)
                .HasConstraintName("FK_saved_excuses_part2");

            entity.HasOne(d => d.Part3).WithMany(p => p.SavedExcusePart3s)
                .HasForeignKey(d => d.Part3Id)
                .HasConstraintName("FK_saved_excuses_part3");

            entity.HasOne(d => d.Part4).WithMany(p => p.SavedExcusePart4s)
                .HasForeignKey(d => d.Part4Id)
                .HasConstraintName("FK_saved_excuses_part4");

            entity.HasOne(d => d.Recipient).WithMany(p => p.SavedExcuses)
                .HasForeignKey(d => d.RecipientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_saved_excuses_recipients");

            entity.HasOne(d => d.User).WithMany(p => p.SavedExcuses)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_saved_excuses_users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__users__3213E83F8983A552");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "UQ__users__AB6E6164346F7C5B").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("created_at");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(100)
                .HasColumnName("display_name");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
        });

        modelBuilder.Entity<UserStat>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__user_sta__B9BE370F7781623B");

            entity.ToTable("user_stats");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("user_id");
            entity.Property(e => e.BossCount).HasColumnName("boss_count");
            entity.Property(e => e.CrazyCount).HasColumnName("crazy_count");
            entity.Property(e => e.CurrentStreak).HasColumnName("current_streak");
            entity.Property(e => e.FamilyCount).HasColumnName("family_count");
            entity.Property(e => e.FriendsCount).HasColumnName("friends_count");
            entity.Property(e => e.LastActiveDate).HasColumnName("last_active_date");
            entity.Property(e => e.LongestStreak).HasColumnName("longest_streak");
            entity.Property(e => e.PartnerCount).HasColumnName("partner_count");
            entity.Property(e => e.PossibleCount).HasColumnName("possible_count");
            entity.Property(e => e.TeacherCount).HasColumnName("teacher_count");
            entity.Property(e => e.TotalGenerated).HasColumnName("total_generated");
            entity.Property(e => e.WildCount).HasColumnName("wild_count");

            entity.HasOne(d => d.User).WithOne(p => p.UserStat)
                .HasForeignKey<UserStat>(d => d.UserId)
                .HasConstraintName("FK_user_stats_users");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
