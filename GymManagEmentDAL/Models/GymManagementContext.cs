using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GymManagementDAL.Models;

public partial class GymManagementContext : DbContext
{
    public GymManagementContext()
    {
    }

    public GymManagementContext(DbContextOptions<GymManagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<MemberSession> MemberSessions { get; set; }

    public virtual DbSet<MemberShip> MemberShips { get; set; }

    public virtual DbSet<Plan> Plans { get; set; }

    public virtual DbSet<Session> Sessions { get; set; }

    public virtual DbSet<Trainer> Trainers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=GymManagement;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(e => e.CategoryName)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasIndex(e => e.Email, "IX_Members_Email").IsUnique();

            entity.HasIndex(e => e.Phone, "IX_Members_Phone").IsUnique();

            entity.Property(e => e.City)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Height).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.JoinDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(11)
                .IsUnicode(false);
            entity.Property(e => e.Street)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Weight).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<MemberSession>(entity =>
        {
            entity.HasKey(e => new { e.MemberId, e.SessionId });

            entity.HasIndex(e => e.SessionId, "IX_MemberSessions_SessionId");

            entity.Property(e => e.BookingDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Member).WithMany(p => p.MemberSessions).HasForeignKey(d => d.MemberId);

            entity.HasOne(d => d.Session).WithMany(p => p.MemberSessions).HasForeignKey(d => d.SessionId);
        });

        modelBuilder.Entity<MemberShip>(entity =>
        {
            entity.HasKey(e => new { e.MemberId, e.PlanId });

            entity.HasIndex(e => e.PlanId, "IX_MemberShips_PlanId");

            entity.Property(e => e.StartDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Member).WithMany(p => p.MemberShips).HasForeignKey(d => d.MemberId);

            entity.HasOne(d => d.Plan).WithMany(p => p.MemberShips).HasForeignKey(d => d.PlanId);
        });

        modelBuilder.Entity<Plan>(entity =>
        {
            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasIndex(e => e.CategoryId, "IX_Sessions_CategoryId");

            entity.HasIndex(e => e.TrainerId, "IX_Sessions_TrainerId");

            entity.HasOne(d => d.Category).WithMany(p => p.Sessions).HasForeignKey(d => d.CategoryId);

            entity.HasOne(d => d.Trainer).WithMany(p => p.Sessions).HasForeignKey(d => d.TrainerId);
        });

        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.HasIndex(e => e.Email, "IX_Trainers_Email").IsUnique();

            entity.HasIndex(e => e.Phone, "IX_Trainers_Phone").IsUnique();

            entity.Property(e => e.City)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.HireData).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(11)
                .IsUnicode(false);
            entity.Property(e => e.Street)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
