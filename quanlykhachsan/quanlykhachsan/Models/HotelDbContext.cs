using System.Data.Entity;
using Microsoft.AspNet.Identity.EntityFramework;

public class HotelDbContext : IdentityDbContext<IdentityUser>
{
    public HotelDbContext() : base("HotelDbContext") { }

    // DbSet cho các bảng
    public DbSet<Room> Rooms { get; set; }
    public DbSet<RoomPricing> RoomPricings { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<ServiceOrder> ServiceOrders { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<Inventory> Inventories { get; set; }
    public DbSet<Voucher> Vouchers { get; set; }
    public DbSet<VoucherUsage> VoucherUsages { get; set; }

    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Cấu hình DECIMAL(18,2) cho các cột tiền tệ
        modelBuilder.Entity<Room>().Property(r => r.GiaCoBan).HasPrecision(18, 2);
        modelBuilder.Entity<RoomPricing>().Property(rp => rp.Gia).HasPrecision(18, 2);
        modelBuilder.Entity<Booking>().Property(b => b.TienCoc).HasPrecision(18, 2);
        modelBuilder.Entity<Booking>().Property(b => b.TongTien).HasPrecision(18, 2);
        modelBuilder.Entity<Service>().Property(s => s.Gia).HasPrecision(18, 2);
        modelBuilder.Entity<ServiceOrder>().Property(so => so.TongGia).HasPrecision(18, 2);
        modelBuilder.Entity<Invoice>().Property(i => i.TongTien).HasPrecision(18, 2);
        modelBuilder.Entity<Inventory>().Property(i => i.DonGia).HasPrecision(18, 2);
        modelBuilder.Entity<Voucher>().Property(v => v.GiaTriGiam).HasPrecision(18, 2);
        modelBuilder.Entity<Voucher>().Property(v => v.SoTienDatToiThieu).HasPrecision(18, 2);
        modelBuilder.Entity<Voucher>().Property(v => v.GiamGiaToiDa).HasPrecision(18, 2);
        modelBuilder.Entity<VoucherUsage>().Property(vu => vu.SoTienGiam).HasPrecision(18, 2);

        // Cấu hình UNIQUE cho SoPhong
        modelBuilder.Entity<Room>().HasIndex(r => r.SoPhong).IsUnique();

        // Cấu hình UNIQUE cho SoCMND
        modelBuilder.Entity<Customer>().HasIndex(c => c.SoCMND).IsUnique();

        // Cấu hình UNIQUE cho MaGiamGia
        modelBuilder.Entity<Voucher>().HasIndex(v => v.MaGiamGia).IsUnique();
    }
}