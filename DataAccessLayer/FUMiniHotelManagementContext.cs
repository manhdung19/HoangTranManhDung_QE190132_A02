using BusinessObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class FUMiniHotelManagementContext : DbContext
    {
        public FUMiniHotelManagementContext() { }

        public FUMiniHotelManagementContext(DbContextOptions<FUMiniHotelManagementContext> options)
            : base(options) { }

        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<RoomType> RoomTypes { get; set; }
        public virtual DbSet<RoomInformation> RoomInformations { get; set; }
        public virtual DbSet<BookingReservation> BookingReservations { get; set; }
        public virtual DbSet<BookingDetail> BookingDetails { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(DbConfiguration.GetConnectionString());
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>().ToTable("Customer");
            modelBuilder.Entity<RoomType>().ToTable("RoomType");

            modelBuilder.Entity<BookingReservation>(entity =>
            {
                entity.ToTable("BookingReservation");

                entity.Property(e => e.BookingReservationID).ValueGeneratedNever();
            });

            modelBuilder.Entity<RoomInformation>(entity =>
            {
                entity.HasKey(e => e.RoomID);
                entity.ToTable("RoomInformation");

                entity.Property(e => e.RoomDescription).HasColumnName("RoomDetailDescription");
                entity.Property(e => e.RoomPricePerDate).HasColumnName("RoomPricePerDay");
            });

            modelBuilder.Entity<BookingDetail>(entity =>
            {
                entity.HasKey(e => new { e.BookingReservationID, e.RoomID });
                entity.ToTable("BookingDetail");


                entity.HasOne(d => d.BookingReservation)
                      .WithMany(p => p.BookingDetails)
                      .HasForeignKey(d => d.BookingReservationID)
                      .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasOne(d => d.RoomInformation)
                      .WithMany(p => p.BookingDetails)
                      .HasForeignKey(d => d.RoomID)
                      .OnDelete(DeleteBehavior.ClientSetNull);
            });
        }
    }
}
