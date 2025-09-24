using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Invoice
{
    [Key]
    public int InvoiceId { get; set; }

    public int BookingId { get; set; }

    public decimal TongTien { get; set; }

    [StringLength(50)]
    public string PhuongThucThanhToan { get; set; } // Tiền mặt, Thẻ, Chuyển khoản...

    public DateTime NgayXuatHoaDon { get; set; }

    [StringLength(20)]
    public string TrangThai { get; set; } // Đã thanh toán, Đang chờ, Đã hoàn tiền

    [ForeignKey("BookingId")]
    public Booking Booking { get; set; }
}