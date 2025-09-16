using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace Trenirovky;

public partial class TrenirovkyContext : DbContext
{
    public TrenirovkyContext()
    {
    }

    public TrenirovkyContext(DbContextOptions<TrenirovkyContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Progress> Progresses { get; set; }

    public virtual DbSet<Sportman> Sportmen { get; set; }

    public virtual DbSet<Trenirovky> Trenirovkies { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("userid=student;password=student;database=trenirovky;server=192.168.200.13", Microsoft.EntityFrameworkCore.ServerVersion.Parse("10.3.39-mariadb"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Progress>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Progress");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Comments).HasMaxLength(255);
            entity.Property(e => e.Score).HasColumnType("int(11)");
        });

        modelBuilder.Entity<Sportman>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("sportmen");

            entity.HasIndex(e => e.TrenirovkaId, "FK_sportmen_Trenirovky_id");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.FristName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.LevelofExp)
                .HasMaxLength(100)
                .HasColumnName("LevelofEXP");
            entity.Property(e => e.TrenirovkaId)
                .HasColumnType("int(11)")
                .HasColumnName("TrenirovkaID");

            entity.HasOne(d => d.Trenirovka).WithMany(p => p.Sportmen)
                .HasForeignKey(d => d.TrenirovkaId)
                .HasConstraintName("FK_sportmen_Trenirovky_id");
        });

        modelBuilder.Entity<Trenirovky>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Trenirovky");

            entity.HasIndex(e => e.ProgressId, "FK_Trenirovky_Progress_id");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Duration).HasMaxLength(255);
            entity.Property(e => e.ProgressId)
                .HasColumnType("int(11)")
                .HasColumnName("ProgressID");
            entity.Property(e => e.Title).HasMaxLength(50);
            entity.Property(e => e.Type).HasMaxLength(50);

            entity.HasOne(d => d.Progress).WithMany(p => p.Trenirovkies)
                .HasForeignKey(d => d.ProgressId)
                .HasConstraintName("FK_Trenirovky_Progress_id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
