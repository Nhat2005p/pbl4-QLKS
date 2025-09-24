using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Service
{
    [Key]
    public int ServiceId { get; set; }

    [Required]
    [StringLength(100)]
    public string TenDichVu { get; set; }

    public decimal Gia { get; set; }

    public bool TuDongTinhPhi { get; set; }

    [StringLength(50)]
    public string DanhMuc { get; set; } // Ăn uống, Giặt ủi, Spa...
}