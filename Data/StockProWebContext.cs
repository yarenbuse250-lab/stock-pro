using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ClassLibrary2;

namespace StockProWeb.Data
{
    public class StockProWebContext : DbContext
    {
        public StockProWebContext(DbContextOptions<StockProWebContext> options)
            : base(options)
        {
        }

        public DbSet<ClassLibrary2.product> product { get; set; } = default!;
        public DbSet<ClassLibrary2.review> review { get; set; } = default!;
        public DbSet<ClassLibrary2.stock_item> stock_item { get; set; } = default!;
        public DbSet<ClassLibrary2.stock_movement> stock_movement { get; set; } = default!;
        public DbSet<ClassLibrary2.warehouse> warehouse { get; set; } = default!;
        public DbSet<ClassLibrary2.supplier> supplier { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- REVIEW (YENİ EKLENEN KISIM) ---
            modelBuilder.Entity<review>(entity =>
            {
                // Sütun isimlerini sabitle (Hatanın Çözümü)
                entity.Property(e => e.Product_id).HasColumnName("Product_id");
                entity.Property(e => e.User_id).HasColumnName("User_id");

                // İlişkileri (Foreign Key) sabitle
                entity.HasOne(d => d.product)
                      .WithMany()
                      .HasForeignKey(d => d.Product_id);

                entity.HasOne(d => d.user)
                      .WithMany()
                      .HasForeignKey(d => d.User_id);
            });

            // --- STOCK_MOVEMENT AYARLARI ---
            modelBuilder.Entity<stock_movement>(entity =>
            {
                // Trigger varsa
                // entity.ToTable(tb => tb.HasTrigger("SomeTrigger")); 

                entity.Property(e => e.Product_id).HasColumnName("Product_id");
                entity.Property(e => e.Warehouse_id).HasColumnName("Warehouse_id");
                entity.Property(e => e.User_id).HasColumnName("User_id");

                entity.HasOne(d => d.product).WithMany().HasForeignKey(d => d.Product_id);
                entity.HasOne(d => d.warehouse).WithMany().HasForeignKey(d => d.Warehouse_id);
                entity.HasOne(d => d.user).WithMany().HasForeignKey(d => d.User_id);
            });

            // --- STOCK_ITEM AYARLARI ---
            modelBuilder.Entity<stock_item>(entity =>
            {
                entity.Property(e => e.Product_id).HasColumnName("Product_id");
                entity.Property(e => e.Warehouse_id).HasColumnName("Warehouse_id");
                entity.Property(e => e.Last_purchase_price).HasColumnName("Last_purchase_price");

                entity.HasOne(d => d.product).WithMany().HasForeignKey(d => d.Product_id);
                entity.HasOne(d => d.warehouse).WithMany().HasForeignKey(d => d.Warehouse_id);
            });
        }
    }
}