using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class RoomPricing
{
    [Key]
    public int PricingId { get; set; }

    public int RoomId { get; set; }

    public DateTime NgayBatDau { get; set; }

    public DateTime NgayKetThuc { get; set; }

    public decimal Gia { get; set; }

    [StringLength(200)]
    public string MoTa { get; set; }

    [ForeignKey("RoomId")]
    public Room Room { get; set; }
}