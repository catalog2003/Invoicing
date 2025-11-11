using Microsoft.EntityFrameworkCore;
using Invoicing.Models;
using System;
using System.Collections.Generic;

namespace Invoicing.Entity;

public partial class InvoicingDbContext : DbContext
{
    public InvoicingDbContext()
    {
    }

    public InvoicingDbContext(DbContextOptions<InvoicingDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblCompany> TblCompanies { get; set; }

    public virtual DbSet<TblFormat> TblFormats { get; set; }

    public virtual DbSet<TblInvoice> TblInvoices { get; set; }

    public virtual DbSet<TblInvoiceLineItem> TblInvoiceLineItems { get; set; }

    public virtual DbSet<TblItem> TblItems { get; set; }

    public virtual DbSet<TblLabour> TblLabours { get; set; }

    public virtual DbSet<TblMenu> TblMenus { get; set; }

    public virtual DbSet<TblPermission> TblPermissions { get; set; }

    public virtual DbSet<TblRole> TblRoles { get; set; }

    public virtual DbSet<TblUser> TblUsers { get; set; }

    public virtual DbSet<TblTemplate> TblTemplates { get; set; }

    


  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
     => optionsBuilder.UseSqlServer("Name=ConnectionStrings:DBConnection");
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        


        modelBuilder.Entity<TblCompany>(entity =>
        {
            entity.ToTable("TBL_Company");

            entity.Property(e => e.Address)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            ;
            entity.Property(e => e.CompanyName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Project)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblFormat>(entity =>
        {
            entity.ToTable("TBL_Format");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.FormatName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });



        modelBuilder.Entity<TblInvoice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TBL_Invoice1");

            entity.ToTable("TBL_Invoice");

            
           
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.HasOne(d => d.Template).WithMany(p => p.TblInvoices)
                .HasForeignKey(d => d.TemplateId)
                .HasConstraintName("FK_TBL_Invoice_TBL_Template");
            entity.HasOne(d => d.Company).WithMany(p => p.TblInvoices)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_TBL_Invoice_TBL_Company");

            entity.HasOne(d => d.Labour).WithMany(p => p.TblInvoices)
                .HasForeignKey(d => d.LabourId)
                .HasConstraintName("FK_TBL_Invoice_TBL_Labour");

            entity.HasMany(d => d.Items)
        .WithOne(p => p.Invoice)
        .HasForeignKey(p => p.InvoiceId)
        
        .HasConstraintName("FK_TBL_Item_TBL_Invoice");
        });



        modelBuilder.Entity<TblItem>(entity =>
        {
            // 🔑 Primary key
            entity.HasKey(e => e.Id).HasName("PK_TBL_Item");

            // 🔠 Table name
            entity.ToTable("TBL_Item");

            // 🧱 Property configurations
            entity.Property(e => e.ItemName)
                .HasMaxLength(200)
                .IsRequired(false);

            entity.Property(e => e.Measurement)
                .HasMaxLength(50)
                .IsRequired(false);

            entity.Property(e => e.PricePerSqFt)
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime");

            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime");

            // 🔗 Relationship: each Item belongs to ONE Invoice
            entity.HasOne(d => d.Invoice)
                .WithMany(p => p.Items)
                .HasForeignKey(d => d.InvoiceId)
                
                .HasConstraintName("FK_TBL_Item_TBL_Invoice");
        });


        modelBuilder.Entity<TblTemplate>(entity =>
        {
            // 🔑 Primary key
            entity.HasKey(e => e.Id).HasName("PK_TBL_Template");

            // 🔠 Table name
            entity.ToTable("TBL_Template");

            // 🧱 Property configurations
            entity.Property(e => e.TemplateName)
                .HasMaxLength(200)
                .IsRequired(false);

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime");

            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime");

            // ✅ Optional fields like IsActive, CreatedBy etc. handled by convention

            // 🔁 Relationship: One Template can be used in many Invoices
            entity.HasMany(d => d.TblInvoices)
                .WithOne(p => p.Template)
                .HasForeignKey(p => p.TemplateId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TBL_Invoice_TBL_Template");
        });


        modelBuilder.Entity<TblLabour>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Table1");

            entity.ToTable("TBL_Labour");

            entity.Property(e => e.AccountNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Address)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.Bank)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Branch)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.IFSC)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IFSC");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PAN)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Format).WithMany(p => p.TblLabours)
                .HasForeignKey(d => d.FormatId)
                .HasConstraintName("FK_TBL_Labour_TBL_Format");
        });

        modelBuilder.Entity<TblMenu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tbl_Menu");

            entity.ToTable("TBL_Menu");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Actions).IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Icon)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.Url)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblPermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tbl_Permission");

            entity.ToTable("TBL_Permission");

            entity.Property(e => e.Actions).IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.MenuId).HasColumnName("Menu_Id");
            entity.Property(e => e.RoleId).HasColumnName("Role_Id");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("User_Id");

            entity.HasOne(d => d.Menu).WithMany(p => p.TblPermissions)
                .HasForeignKey(d => d.MenuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Permission_Tbl_Menu");

            entity.HasOne(d => d.Role).WithMany(p => p.TblPermissions)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Permission_Tbl_Role");

            entity.HasOne(d => d.User).WithMany(p => p.TblPermissions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Permission_Tbl_User");
        });

        modelBuilder.Entity<TblRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tbl_Role");

            entity.ToTable("TBL_Role");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tbl_User");

            entity.ToTable("TBL_User");

            entity.Property(e => e.Address)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ContactNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RoleId).HasColumnName("Role_Id");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Role).WithMany(p => p.TblUsers)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_User_Tbl_Role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
