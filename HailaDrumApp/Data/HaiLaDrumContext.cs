using System;
using System.Collections.Generic;
using HailaDrumApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HailaDrumApp.Data;

public partial class HaiLaDrumContext : DbContext
{
    public HaiLaDrumContext()
    {
    }

    public HaiLaDrumContext(DbContextOptions<HaiLaDrumContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Trip> Trips { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=tcp:hai-la-drum-sql.database.windows.net,1433;Initial Catalog=hai-la-drum;Persist Security Info=False;User ID=hailadrumadmin;Password=ParolameaDrum123;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Trip>(entity =>
        {
            entity.Property(e => e.Stops).HasDefaultValue("[]");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
