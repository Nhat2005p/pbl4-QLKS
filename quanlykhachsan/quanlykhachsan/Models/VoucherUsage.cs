    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class VoucherUsage
    {
        [Key]
        public int VoucherUsageId { get; set; }

        public int VoucherId { get; set; }

        public int BookingId { get; set; }

        public decimal SoTienGiam { get; set; }

        public DateTime NgaySuDung { get; set; }

        [ForeignKey("VoucherId")]
        public Voucher Voucher { get; set; }

        [ForeignKey("BookingId")]
        public Booking Booking { get; set; }
    }