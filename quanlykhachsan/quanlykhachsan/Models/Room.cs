using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Room
{
    [Key]
    public int RoomId { get; set; }

    [Required]
    [StringLength(50)]
    public string SoPhong { get; set; }

    [StringLength(50)]
    public string LoaiPhong { get; set; } // VIP, Thường, Đơn, Đôi

    [StringLength(20)]
    public string TrangThai { get; set; } // Trống, Đã đặt, Đang sử dụng

    public decimal GiaCoBan { get; set; }

    public DateTime NgayTao { get; set; }
}