using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WpfApp1;

public partial class RpmprojectContext : DbContext
{
    public RpmprojectContext()
    {
    }

    public RpmprojectContext(DbContextOptions<RpmprojectContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Group> Groups { get; set; }

    public virtual DbSet<Progress> Progresses { get; set; }

    public virtual DbSet<Trenirovki> Trenirovkis { get; set; }

    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<UserGroup> UserGroups { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost\\SQLserver;Initial Catalog=rpmproject;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Groups__3213E83FA202383F");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.TrenerId).HasColumnName("trener_id");

            entity.HasOne(d => d.Trener).WithMany(p => p.Groups)
                .HasForeignKey(d => d.TrenerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Groups_Trener");
        });

        modelBuilder.Entity<Progress>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Progress__3213E83FA2717CF0");

            entity.ToTable("Progress");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MarkDate)
                .HasDefaultValueSql("(CONVERT([date],getdate()))")
                .HasColumnName("mark_date");
            entity.Property(e => e.Status)
                .HasMaxLength(15)
                .HasDefaultValue("не_выполнено")
                .HasColumnName("status");
            entity.Property(e => e.TrenirovkiId).HasColumnName("trenirovki_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Trenirovki).WithMany(p => p.Progresses)
                .HasForeignKey(d => d.TrenirovkiId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Prog_trenirovki");

            entity.HasOne(d => d.User).WithMany(p => p.Progresses)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Prog_User");
        });

        modelBuilder.Entity<Trenirovki>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__trenirov__3213E83FBFA58C81");

            entity.ToTable("trenirovki");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CrDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("cr_date");
            entity.Property(e => e.Diff)
                .HasMaxLength(20)
                .HasColumnName("diff");
            entity.Property(e => e.Duration).HasColumnName("duration");
            entity.Property(e => e.Exercises).HasColumnName("exercises");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Opis)
                .HasMaxLength(1000)
                .HasColumnName("opis");
            entity.Property(e => e.TrenerId).HasColumnName("trener_id");

            entity.HasOne(d => d.Trener).WithMany(p => p.Trenirovkis)
                .HasForeignKey(d => d.TrenerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_trenirovki_Trener");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3213E83F8178E33B");

            entity.HasIndex(e => e.Email, "UQ__Users__AB6E6164E2EDF8FD").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Fio)
                .HasMaxLength(100)
                .HasColumnName("fio");
            entity.Property(e => e.Passw)
                .HasMaxLength(255)
                .HasColumnName("passw");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.RegDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("reg_date");
            entity.Property(e => e.Role)
                .HasMaxLength(10)
                .HasDefaultValue("user")
                .HasColumnName("role");

            
        });
        modelBuilder.Entity<UserGroup>(entity =>
        {
            // Составной первичный ключ
            entity.HasKey(e => new { e.UserId, e.GroupId })
                  .HasName("PK__User_Gro__A4E94E5591B7286F");

            entity.ToTable("User_Group");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.GroupId).HasColumnName("group_id");

            // Связь с User
            entity.HasOne(d => d.User)
                .WithMany(p => p.UserGroups)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UG_User");

            // Связь с Group
            entity.HasOne(d => d.Group)
                .WithMany(p => p.UserGroups)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UG_Group");
            // ... в OnModelCreating
            modelBuilder.Entity<UserGroup>()
                .HasKey(ug => new { ug.UserId, ug.GroupId });

            modelBuilder.Entity<UserGroup>()
                .HasOne(ug => ug.User)
                .WithMany(u => u.UserGroups)
                .HasForeignKey(ug => ug.UserId);

            modelBuilder.Entity<UserGroup>()
                .HasOne(ug => ug.Group)
                .WithMany(g => g.UserGroups)
                .HasForeignKey(ug => ug.GroupId);
        });
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
