using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LinqExample.DataContext.Entities;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Group> Groups { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    public virtual DbSet<TeachersGroup> TeachersGroups { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SqlExpress;Database=PA402AcademyDemo;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasIndex(e => e.GroupId, "IX_Students_GroupId");

            entity.HasOne(d => d.Group).WithMany(p => p.Students).HasForeignKey(d => d.GroupId);
        });

        modelBuilder.Entity<TeachersGroup>(entity =>
        {
            entity.ToTable("TeachersGroup");

            entity.HasIndex(e => e.GroupId, "IX_TeachersGroup_GroupId");

            entity.HasIndex(e => e.TeacherId, "IX_TeachersGroup_TeacherId");

            entity.HasOne(d => d.Group).WithMany(p => p.TeachersGroups).HasForeignKey(d => d.GroupId);

            entity.HasOne(d => d.Teacher).WithMany(p => p.TeachersGroups).HasForeignKey(d => d.TeacherId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
