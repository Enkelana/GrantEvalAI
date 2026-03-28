using GrantEvalAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GrantEvalAI.Infrastructure.Persistence;

public class GrantEvalAIDbContext : DbContext
{
    public GrantEvalAIDbContext(DbContextOptions<GrantEvalAIDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<GrantApplication> GrantApplications => Set<GrantApplication>();
    public DbSet<EvaluationCriterion> EvaluationCriteria => Set<EvaluationCriterion>();
    public DbSet<ApplicationScore> ApplicationScores => Set<ApplicationScore>();
    public DbSet<AiEvaluation> AiEvaluations => Set<AiEvaluation>();
    public DbSet<EvaluationReport> EvaluationReports => Set<EvaluationReport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(150).IsRequired();
            entity.Property(x => x.PasswordHash).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<GrantApplication>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Sector).HasMaxLength(100).IsRequired();
            entity.Property(x => x.ProblemStatement).HasMaxLength(4000).IsRequired();
            entity.Property(x => x.Objectives).HasMaxLength(4000).IsRequired();
            entity.Property(x => x.TargetBeneficiaries).HasMaxLength(2000).IsRequired();
            entity.Property(x => x.ProposedActivities).HasMaxLength(4000).IsRequired();
            entity.Property(x => x.ExpectedImpact).HasMaxLength(4000).IsRequired();
            entity.Property(x => x.BudgetSummary).HasMaxLength(2000).IsRequired();
            entity.Property(x => x.Timeline).HasMaxLength(1000).IsRequired();

            entity.HasOne(x => x.SubmittedByUser)
                .WithMany(x => x.GrantApplications)
                .HasForeignKey(x => x.SubmittedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EvaluationCriterion>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(1000).IsRequired();
            entity.Property(x => x.Weight).HasColumnType("decimal(5,2)");
        });

        modelBuilder.Entity<ApplicationScore>(entity =>
        {
            entity.Property(x => x.Score).HasColumnType("decimal(5,2)");
            entity.Property(x => x.Comment).HasMaxLength(1000);

            entity.HasOne(x => x.Application)
                .WithMany(x => x.Scores)
                .HasForeignKey(x => x.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Criterion)
                .WithMany(x => x.ApplicationScores)
                .HasForeignKey(x => x.CriterionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AiEvaluation>(entity =>
        {
            entity.Property(x => x.Summary).HasMaxLength(4000).IsRequired();
            entity.Property(x => x.Strengths).HasMaxLength(4000);
            entity.Property(x => x.Weaknesses).HasMaxLength(4000);
            entity.Property(x => x.MissingElements).HasMaxLength(4000);
            entity.Property(x => x.Suggestions).HasMaxLength(4000);
            entity.Property(x => x.CategoryPrediction).HasMaxLength(200);

            entity.HasOne(x => x.Application)
                .WithMany(x => x.AiEvaluations)
                .HasForeignKey(x => x.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EvaluationReport>(entity =>
        {
            entity.Property(x => x.TotalScore).HasColumnType("decimal(5,2)");
            entity.Property(x => x.FinalComment).HasMaxLength(2000);
            entity.Property(x => x.Recommendation).HasMaxLength(1000);

            entity.HasOne(x => x.Application)
                .WithMany(x => x.EvaluationReports)
                .HasForeignKey(x => x.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
