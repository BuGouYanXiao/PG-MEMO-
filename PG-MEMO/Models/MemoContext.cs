using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PG_MEMO.Models;

public partial class MemoContext : DbContext
{
    public MemoContext()
    {
    }

    public MemoContext(DbContextOptions<MemoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Memo> Memos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\chives.liu\\source\\repos\\PG-MEMO\\PG-MEMO\\Database.mdf;Integrated Security=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Memo>(entity =>
        {
            entity.HasKey(e => e.MemoId).HasName("PK__Memo__8D6CC126C0BE532C");

            entity.ToTable("Memo");

            entity.Property(e => e.MemoDate).HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
