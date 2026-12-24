using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace VeriTabani.Models;

public partial class OgrenciDbContext : DbContext
{
    public OgrenciDbContext(DbContextOptions<OgrenciDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Ogrenci> Ogrencis { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ogrenci>(entity =>
        {
            entity.ToTable("Ogrenci");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
