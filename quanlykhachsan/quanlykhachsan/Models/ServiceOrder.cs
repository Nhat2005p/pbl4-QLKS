using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class ServiceOrder
{
    [Key]
    public int OrderId { get; set; }

    public int BookingId { get; set; }

    public int ServiceId { get; set; }

    public int SoLuong { get; set; }

    public DateTime NgayDat { get; set; }

    public decimal TongGia { get; set; }

    [ForeignKey("BookingId")]
    public Booking Booking { get; set; }

    [ForeignKey("ServiceId")]
    public Service Service { get; set; }
}