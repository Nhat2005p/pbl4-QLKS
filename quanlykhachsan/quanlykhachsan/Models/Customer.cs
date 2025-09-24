using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Customer
{
    [Key]
    public int CustomerId { get; set; }

    [Required]
    [StringLength(100)]
    public string HoTen { get; set; }

    [Required]
    [StringLength(20)]
    public string SoCMND { get; set; }

    [StringLength(15)]
    public string SoDienThoai { get; set; }

    [StringLength(100)]
    public string Email { get; set; }

    public int DiemTichLuy { get; set; }

    public DateTime NgayTao { get; set; }
}