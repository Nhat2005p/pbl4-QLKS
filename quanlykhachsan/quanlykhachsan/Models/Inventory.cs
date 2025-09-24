using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Inventory
{
    [Key]
    public int ItemId { get; set; }

    [Required]
    [StringLength(100)]
    public string TenMatHang { get; set; }

    public int SoLuong { get; set; }

    public decimal DonGia { get; set; }

    public DateTime NgayCapNhat { get; set; }
}