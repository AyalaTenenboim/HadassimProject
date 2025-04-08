using System;
using System.Collections.Generic;
using DBEntity.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public partial class DbsuperMarketContext : DbContext
{
    public DbsuperMarketContext()
    {
    }

    public DbsuperMarketContext(DbContextOptions<DbsuperMarketContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Orders> Orders { get; set; }

    public virtual DbSet<OwnerSuperMarket> OwnerSuperMarkets { get; set; }

    public virtual DbSet<ProductDetails> ProductDetails { get; set; }

    public virtual DbSet<ProductInOrder> ProductInOrders { get; set; }

    public virtual DbSet<ProductInSuperMarket> ProductInSuperMarkets { get; set; }

    public virtual DbSet<SupplierDetails> SupplierDetails { get; set; }

    public virtual DbSet<SuppliersProducts> SuppliersProducts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\ProjectModels;Initial Catalog=DBSuperMarket;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Orders>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK_OrderId");
            entity.Property(e => e.StatusOrder)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.DateOrder)
          .HasDefaultValueSql("(getdate())")
          .HasColumnType("datetime")
          .HasColumnName("DateOrder");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierId");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Orders)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_SupplierDetails");
        });

        modelBuilder.Entity<OwnerSuperMarket>(entity =>
        {
            entity.HasKey(e => e.OwnerSuperMarketId).HasName("PK_OwnerSuperMarket");

            entity.ToTable("OwnerSuperMarket");

            entity.Property(e => e.OwnerSuperMarketMail).HasMaxLength(50);
            entity.Property(e => e.OwnerSuperMarketName).HasMaxLength(20);
            entity.Property(e => e.OwnerSuperMarketPhone)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<ProductDetails>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK_ProductDetails");

            entity.Property(e => e.ProductName).HasMaxLength(20);
            entity.Property(e => e.ProductPrice).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.ProductMinAmount).HasColumnName("ProductMinAmount");

        });

        modelBuilder.Entity<ProductInOrder>(entity =>
        {
            entity.HasKey(e => e.ProductInOrderId).HasName("PK_ProductInOrder");

            entity.ToTable("ProductInOrder");

            entity.Property(e => e.ProductAmount).HasColumnName("ProductAmount");

            entity.HasOne(d => d.Order).WithMany(p => p.ProductInOrders)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductInOrder_Orders");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductInOrders)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductInOrder_ProductDetails");
        });

        modelBuilder.Entity<ProductInSuperMarket>(entity =>
        {
            entity.HasKey(e => e.ProductInSuperMarketId).HasName("PK_ProductInSuperMarket");

            entity.ToTable("ProductInSuperMarket");

            entity.Property(e => e.ProductName).HasMaxLength(20).HasColumnName("ProductName");
            entity.Property(e => e.ProductMinAmount).HasColumnName("ProductMinAmount");
            entity.Property(e => e.ProductAmount).HasColumnName("ProductAmount");
        });

        modelBuilder.Entity<SupplierDetails>(entity =>
        {
            entity.HasKey(e => e.SupplierId).HasName("PK_ProductInSuperMarket");

            entity.Property(e => e.CompanyName).HasMaxLength(20);
            entity.Property(e => e.RepresentativeName).HasMaxLength(20);
            entity.Property(e => e.SupplierName).HasMaxLength(20);
            entity.Property(e => e.SupplierPhoneNumber)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<SuppliersProducts>(entity =>
        {
            entity.HasKey(e => e.SuppliersProductsId).HasName("PK_SuppliersProducts");

            entity.HasOne(d => d.Product).WithMany(p => p.SuppliersProducts)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SuppliersProducts_ProductDetails");

            entity.HasOne(d => d.Supplier).WithMany(p => p.SuppliersProducts)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SuppliersProducts_SupplierDetails");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
