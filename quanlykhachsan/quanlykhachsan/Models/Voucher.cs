using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Voucher
{
    [Key]
    public int VoucherId { get; set; }

    [Required]
    [StringLength(50)]
    public string MaGiamGia { get; set; }

    [StringLength(20)]
    public string LoaiGiamGia { get; set; } // Phần trăm hoặc Cố định

    public decimal GiaTriGiam { get; set; }

    public decimal SoTienDatToiThieu { get; set; }

    public decimal? GiamGiaToiDa { get; set; }

    public DateTime NgayBatDau { get; set; }

    public DateTime NgayKetThuc { get; set; }

    public bool TrangThaiHoatDong { get; set; }

    public int SoLuongSuDungToiDa { get; set; }

    public int SoLuongDaSuDung { get; set; }

    [StringLength(200)]
    public string MoTa { get; set; }

    public DateTime NgayTao { get; set; }
}