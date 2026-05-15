using Microsoft.EntityFrameworkCore;
using SabandoOcampoResort.Models;

namespace SabandoOcampoResort.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithOne(b => b.Payment)
                .HasForeignKey<Payment>(p => p.BookingID)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================================================
            // ROOMS — Sabando Ocampo Beach Resort
            // ============================================================
            modelBuilder.Entity<Room>().HasData(

                // --- NATIVE ORDINARY ---
                new Room
                {
                    RoomID = 1,
                    RoomName = "Native Ordinary",
                    Capacity = 2,
                    Price = 1000.00m,
                    Status = "Available",
                    Description = "Amenities: Complimentary breakfast, free access to swimming pool and beach, 1 double-sized bed, common CR."
                },

                // --- NATIVE AIRCON ---
                new Room
                {
                    RoomID = 2,
                    RoomName = "Native Aircon",
                    Capacity = 2,
                    Price = 1500.00m,
                    Status = "Available",
                    Description = "Amenities: Complimentary breakfast, free access to swimming pool and beach, air-conditioned room with 1 double-sized bed, toilet & bathroom, lavatory and terrace, bathroom tissue & guest kit."
                },

                // --- VIP TWIN ---
                new Room
                {
                    RoomID = 3,
                    RoomName = "VIP Twin",
                    Capacity = 2,
                    Price = 2000.00m,
                    Status = "Available",
                    Description = "Amenities: Complimentary breakfast, free access to swimming pool and beach, air-conditioned room with 1 double-sized bed, toilet & bathroom, cable TV & refrigerator, sea view, bathroom tissue & guest kit."
                },

                // --- CHALET ROOM ---
                new Room
                {
                    RoomID = 4,
                    RoomName = "Chalet Room",
                    Capacity = 4,
                    Price = 3200.00m,
                    Status = "Available",
                    Description = "Amenities: Complimentary breakfast, free access to swimming pool and beach, air-conditioned room with 2 double-sized beds, toilet & bathroom, cable TV, pool & sea view, bathroom tissue & guest kit."
                },

                // --- VIP QUAD ---
                new Room
                {
                    RoomID = 5,
                    RoomName = "VIP Quad",
                    Capacity = 4,
                    Price = 3500.00m,
                    Status = "Available",
                    Description = "Amenities: Complimentary breakfast, free access to swimming pool and beach, air-conditioned room with 2 double-sized beds, toilet & bathroom, cable TV & refrigerator, sea view, bathroom tissue & guest kit."
                },

                // --- DELUXE QUAD ---
                new Room
                {
                    RoomID = 6,
                    RoomName = "Deluxe Quad",
                    Capacity = 4,
                    Price = 3400.00m,
                    Status = "Available",
                    Description = "Amenities: Complimentary breakfast, free access to pool and beach, air-conditioned room with 2 double-sized beds, toilet & bathroom, cable TV, pool view, bathroom tissue & guest kit."
                },

                // --- DELUXE FAMILY (6 pax) ---
                new Room
                {
                    RoomID = 7,
                    RoomName = "Deluxe Family (6 pax)",
                    Capacity = 6,
                    Price = 4600.00m,
                    Status = "Available",
                    Description = "Amenities: Complimentary breakfast, free access to pool and beach, air-conditioned room with 3 double-sized beds, toilet & bathroom, cable TV & refrigerator, pool view, bathroom tissue & guest kit."
                },

                // --- DELUXE FAMILY (8 pax) RED/BLUE/YELLOW ---
                new Room
                {
                    RoomID = 8,
                    RoomName = "Deluxe Family (8 pax)",
                    Capacity = 8,
                    Price = 6800.00m,
                    Status = "Available",
                    Description = "Available in Red, Blue, or Yellow. Amenities: Complimentary breakfast, free access to pool and beach, air-conditioned room with 4 double-sized beds, toilet & bathroom, cable TV & refrigerator, bathroom tissue & guest kit."
                },

                // --- CABANA (2 pax) ---
                new Room
                {
                    RoomID = 9,
                    RoomName = "Cabana (2 pax)",
                    Capacity = 2,
                    Price = 1800.00m,
                    Status = "Available",
                    Description = "Amenities: Complimentary breakfast, free access to pool and beach, air-conditioned room with 1 double-sized bed, toilet & bathroom, bathroom tissue & guest kit."
                },

                // --- CABANA (3 pax) ---
                new Room
                {
                    RoomID = 10,
                    RoomName = "Cabana (3 pax)",
                    Capacity = 3,
                    Price = 2500.00m,
                    Status = "Available",
                    Description = "Amenities: Complimentary breakfast, free access to pool and beach, air-conditioned room with 1 double-sized bed & 1 single bed, toilet & bathroom, cable TV, bathroom tissue & guest kit."
                },

                // --- STANDARD ROOM ---
                new Room
                {
                    RoomID = 11,
                    RoomName = "Standard Room",
                    Capacity = 4,
                    Price = 2800.00m,
                    Status = "Available",
                    Description = "Amenities: Complimentary breakfast, free access to pool and beach, air-conditioned room with 2 double-sized double-deck beds, toilet & bathroom, cable TV, bathroom tissue & guest kit."
                },

                // --- MAIN HOUSE ---
                new Room
                {
                    RoomID = 12,
                    RoomName = "Main House",
                    Capacity = 12,
                    Price = 12000.00m,
                    Status = "Available",
                    Description = "Amenities: Kitchen utensils, LPG & stove, complimentary breakfast, free access to pool and beach, air-conditioned room with 5 double-sized beds & 2 single beds, 2 toilets & bathrooms, cable TV, pool and beach view, bathroom tissue & guest kit."
                },

                // ============================================================
                // COTTAGES — day/night rates stored as daytime price
                // ============================================================

                // --- SMALL COTTAGE ---
                new Room
                {
                    RoomID = 13,
                    RoomName = "Small Cottage",
                    Capacity = 10,
                    Price = 800.00m,
                    Status = "Available",
                    Description = "Good for 10 persons. Daytime (8AM-5PM): ₱800 | Nighttime (5PM-8AM): ₱900. Cottage rental includes free access to swimming pool and beach."
                },

                // --- MEDIUM COTTAGE ---
                new Room
                {
                    RoomID = 14,
                    RoomName = "Medium Cottage",
                    Capacity = 15,
                    Price = 1200.00m,
                    Status = "Available",
                    Description = "Good for 15 persons. Daytime (8AM-5PM): ₱1,200 | Nighttime (5PM-8AM): ₱1,400. Cottage rental includes free access to swimming pool and beach."
                },

                // --- LARGE COTTAGE ---
                new Room
                {
                    RoomID = 15,
                    RoomName = "Large Cottage",
                    Capacity = 20,
                    Price = 1600.00m,
                    Status = "Available",
                    Description = "Good for 20 persons. Daytime (8AM-5PM): ₱1,600 | Nighttime (5PM-8AM): ₱1,800. Cottage rental includes free access to swimming pool and beach."
                },

                // --- VIP LARGE COTTAGE (20 pax) ---
                new Room
                {
                    RoomID = 16,
                    RoomName = "VIP Large Cottage (20 pax)",
                    Capacity = 20,
                    Price = 1800.00m,
                    Status = "Available",
                    Description = "Good for 20 persons. Daytime (8AM-5PM): ₱1,800 | Nighttime (5PM-8AM): ₱2,000. Cottage rental includes free access to swimming pool and beach."
                },

                // --- VIP LARGE COTTAGE (25 pax) ---
                new Room
                {
                    RoomID = 17,
                    RoomName = "VIP Large Cottage (25 pax)",
                    Capacity = 25,
                    Price = 2250.00m,
                    Status = "Available",
                    Description = "Good for 25 persons. Daytime (8AM-5PM): ₱2,250 | Nighttime (5PM-8AM): ₱2,500. Cottage rental includes free access to swimming pool and beach."
                }
            );

            
        }
    }
}
