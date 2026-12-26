#nullable disable
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace WpfApp1.Models;

public partial class sshopContext : DbContext
{
    public sshopContext()
    {
    }

    public sshopContext(DbContextOptions<sshopContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<CategoryOrder> CategoryOrders { get; set; }

    public virtual DbSet<ManufactrerOrder> ManufactrerOrders { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderStatus> OrderStatuses { get; set; }

    public virtual DbSet<ProviderOrder> ProviderOrders { get; set; }

    public virtual DbSet<RoleEmployee> RoleEmployees { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;database=sshop;uid=root;pwd=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.40-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_ru_0900_as_cs")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(e => e.Idaddress).HasName("PRIMARY");

            entity.ToTable("address");

            entity.Property(e => e.Idaddress)
                .ValueGeneratedNever()
                .HasColumnName("idaddress");
            entity.Property(e => e.Address1)
                .HasMaxLength(45)
                .HasColumnName("address");
        });

        modelBuilder.Entity<CategoryOrder>(entity =>
        {
            entity.HasKey(e => e.Idcategory).HasName("PRIMARY");

            entity.ToTable("category_order");

            entity.Property(e => e.Idcategory)
                .ValueGeneratedNever()
                .HasColumnName("idcategory");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(45)
                .HasColumnName("category_name");
        });

        modelBuilder.Entity<ManufactrerOrder>(entity =>
        {
            entity.HasKey(e => e.Idmanufactrer).HasName("PRIMARY");

            entity.ToTable("manufactrer_order");

            entity.Property(e => e.Idmanufactrer)
                .ValueGeneratedNever()
                .HasColumnName("idmanufactrer");
            entity.Property(e => e.ManufactrerName)
                .HasMaxLength(45)
                .HasColumnName("manufactrer_name");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Idorder).HasName("PRIMARY");

            entity.ToTable("order");

            entity.HasIndex(e => e.AddressId, "address_id_idx");

            entity.HasIndex(e => e.OrderStatusId, "order_status_id_idx");

            entity.Property(e => e.Idorder)
                .ValueGeneratedNever()
                .HasColumnName("idorder");
            entity.Property(e => e.AddressId).HasColumnName("address_id");
            entity.Property(e => e.ArticleOrder)
                .HasMaxLength(45)
                .HasColumnName("article_order");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Fio).HasColumnName("fio");
            entity.Property(e => e.OrderDate).HasColumnName("order date");
            entity.Property(e => e.OrderPickupCode).HasColumnName("order_pickup_code");
            entity.Property(e => e.OrderStatusId).HasColumnName("order_status_id");

            entity.HasOne(d => d.Address).WithMany(p => p.Orders)
                .HasForeignKey(d => d.AddressId)
                .HasConstraintName("address_id");

            entity.HasOne(d => d.OrderStatus).WithMany(p => p.Orders)
                .HasForeignKey(d => d.OrderStatusId)
                .HasConstraintName("order_status_id");
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity.HasKey(e => e.IdorderStatus).HasName("PRIMARY");

            entity.ToTable("order_status");

            entity.Property(e => e.IdorderStatus)
                .ValueGeneratedNever()
                .HasColumnName("idorder_status");
        });

        modelBuilder.Entity<ProviderOrder>(entity =>
        {
            entity.HasKey(e => e.Idprovider).HasName("PRIMARY");

            entity.ToTable("provider_order");

            entity.Property(e => e.Idprovider)
                .ValueGeneratedNever()
                .HasColumnName("idprovider");
            entity.Property(e => e.ProviderName)
                .HasMaxLength(45)
                .HasColumnName("provider_name");
        });

        modelBuilder.Entity<RoleEmployee>(entity =>
        {
            entity.HasKey(e => e.IdroleEmployee).HasName("PRIMARY");

            entity.ToTable("role_employee");

            entity.Property(e => e.IdroleEmployee)
                .ValueGeneratedNever()
                .HasColumnName("idrole_employee");
            entity.Property(e => e.RoleEmployeeName)
                .HasMaxLength(45)
                .HasColumnName("role_employee_name");
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Idtovar).HasName("PRIMARY");

            entity.ToTable("tovar");

            entity.HasIndex(e => e.ArticleNumber, "artikul_UNIQUE").IsUnique();

            entity.HasIndex(e => e.CategoryId, "category_id_idx");

            entity.HasIndex(e => e.ManufacturerId, "manufacturer_id_idx");

            entity.HasIndex(e => e.ProviderId, "provider_id_idx");

            entity.Property(e => e.Idtovar)
                .ValueGeneratedNever()
                .HasColumnName("idtovar");
            entity.Property(e => e.ArticleNumber)
                .IsRequired()
                .HasMaxLength(45)
                .HasColumnName("article_number");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CurrentDiscount).HasColumnName("current_discount");
            entity.Property(e => e.ManufacturerId).HasColumnName("manufacturer_id");
            entity.Property(e => e.Photo)
                .HasColumnType("blob")
                .HasColumnName("photo");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.ProductDescription)
                .HasMaxLength(100)
                .HasColumnName("product description");
            entity.Property(e => e.ProductName)
                .HasMaxLength(45)
                .HasColumnName("product_name");
            entity.Property(e => e.ProviderId).HasColumnName("provider_id");
            entity.Property(e => e.QuantityInStock).HasColumnName("quantity_in_stock");
            entity.Property(e => e.Unit)
                .HasMaxLength(45)
                .HasColumnName("unit");

            entity.HasOne(d => d.Category).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("category_id");

            entity.HasOne(d => d.Manufacturer).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.ManufacturerId)
                .HasConstraintName("manufacturer_id");

            entity.HasOne(d => d.Provider).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.ProviderId)
                .HasConstraintName("provider_id");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Iduser).HasName("PRIMARY");

            entity.ToTable("user");

            entity.HasIndex(e => e.Fio, "fio_UNIQUE").IsUnique();

            entity.HasIndex(e => e.RoleEmployeeId, "role_employee_id_idx");

            entity.Property(e => e.Iduser)
                .ValueGeneratedNever()
                .HasColumnName("iduser");
            entity.Property(e => e.Fio)
                .HasMaxLength(45)
                .HasColumnName("fio");
            entity.Property(e => e.Login)
                .HasMaxLength(45)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(45)
                .HasColumnName("password");
            entity.Property(e => e.RoleEmployeeId).HasColumnName("role_employee_id");

            entity.HasOne(d => d.RoleEmployee).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleEmployeeId)
                .HasConstraintName("role_employee_id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}