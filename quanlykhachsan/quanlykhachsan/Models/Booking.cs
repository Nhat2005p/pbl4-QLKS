using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Booking
{
    [Key]
    public int BookingId { get; set; }

    public int RoomId { get; set; }

    public int CustomerId { get; set; }

    public DateTime NgayNhanPhong { get; set; }

    public DateTime NgayTraPhong { get; set; }

    [StringLength(20)]
    public string TrangThai { get; set; } // Đã xác nhận, Đã hủy, Hoàn thành

    public decimal TienCoc { get; set; }

    public decimal TongTien { get; set; }

    public DateTime NgayTao { get; set; }

    [ForeignKey("RoomId")]
    public Room Room { get; set; }

    [ForeignKey("CustomerId")]
    public Customer Customer { get; set; }
}