using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace quanlykhachsan.Controllers
{
    public class VoucherUsagesController : Controller
    {
        private HotelDbContext db = new HotelDbContext();

        // GET: VoucherUsages
        public ActionResult Index()
        {
            var voucherUsages = db.VoucherUsages
                .Include(vu => vu.Voucher)
                .Include(vu => vu.Booking)
                .ToList();
            return View(voucherUsages);
        }

        // GET: VoucherUsages/Apply?bookingId=5
        public ActionResult Apply(int? bookingId)
        {
            if (bookingId == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var booking = db.Bookings.Find(bookingId);
            if (booking == null)
            {
                return HttpNotFound();
            }

            // Lấy danh sách voucher còn hiệu lực
            var currentDate = DateTime.Now;
            var availableVouchers = db.Vouchers
                .Where(v => v.TrangThaiHoatDong &&
                            v.NgayBatDau <= currentDate &&
                            v.NgayKetThuc >= currentDate &&
                            v.SoLuongDaSuDung < v.SoLuongSuDungToiDa)
                .ToList();

            ViewBag.Booking = booking;
            ViewBag.VoucherId = new SelectList(availableVouchers, "VoucherId", "MaGiamGia");
            return View(new VoucherUsage { BookingId = booking.BookingId, NgaySuDung = DateTime.Now });
        }

        // POST: VoucherUsages/Apply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Apply([Bind(Include = "VoucherUsageId,VoucherId,BookingId,SoTienGiam,NgaySuDung")] VoucherUsage voucherUsage)
        {
            var booking = db.Bookings.Find(voucherUsage.BookingId);
            var voucher = db.Vouchers.Find(voucherUsage.VoucherId);

            if (booking == null || voucher == null)
            {
                return HttpNotFound();
            }

            if (ModelState.IsValid)
            {
                // Kiểm tra điều kiện áp dụng voucher
                var currentDate = DateTime.Now;
                if (!voucher.TrangThaiHoatDong ||
                    voucher.NgayBatDau > currentDate ||
                    voucher.NgayKetThuc < currentDate ||
                    voucher.SoLuongDaSuDung >= voucher.SoLuongSuDungToiDa)
                {
                    ModelState.AddModelError("", "Mã giảm giá không hợp lệ hoặc đã hết lượt sử dụng.");
                }
                else if (booking.TongTien < voucher.SoTienDatToiThieu)
                {
                    ModelState.AddModelError("", $"Tổng tiền đặt phòng phải đạt tối thiểu {voucher.SoTienDatToiThieu.ToString("N0")} VND để sử dụng mã này.");
                }
                else
                {
                    // Tính số tiền giảm
                    decimal soTienGiam = 0;
                    if (voucher.LoaiGiamGia == "Phần trăm")
                    {
                        soTienGiam = booking.TongTien * (voucher.GiaTriGiam / 100);
                        if (voucher.GiamGiaToiDa.HasValue && soTienGiam > voucher.GiamGiaToiDa.Value)
                        {
                            soTienGiam = voucher.GiamGiaToiDa.Value;
                        }
                    }
                    else // Cố định
                    {
                        soTienGiam = voucher.GiaTriGiam;
                    }

                    // Cập nhật tổng tiền của booking
                    booking.TongTien -= soTienGiam;
                    db.Entry(booking).State = EntityState.Modified;

                    // Cập nhật số lượng đã sử dụng của voucher
                    voucher.SoLuongDaSuDung++;
                    db.Entry(voucher).State = EntityState.Modified;

                    // Lưu voucher usage
                    voucherUsage.SoTienGiam = soTienGiam;
                    db.VoucherUsages.Add(voucherUsage);
                    db.SaveChanges();

                    TempData["Message"] = $"Áp dụng mã giảm giá {voucher.MaGiamGia} thành công! Số tiền giảm: {soTienGiam.ToString("N0")} VND.";
                    return RedirectToAction("Details", "Bookings", new { id = voucherUsage.BookingId });
                }
            }

            ViewBag.Booking = booking;
            ViewBag.VoucherId = new SelectList(db.Vouchers
                .Where(v => v.TrangThaiHoatDong &&
                            v.NgayBatDau <= DateTime.Now &&
                            v.NgayKetThuc >= DateTime.Now &&
                            v.SoLuongDaSuDung < v.SoLuongSuDungToiDa)
                .ToList(), "VoucherId", "MaGiamGia", voucherUsage.VoucherId);
            return View(voucherUsage);
        }

        // GET: VoucherUsages/Cancel/5
        public ActionResult Cancel(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var voucherUsage = db.VoucherUsages
                .Include(vu => vu.Voucher)
                .Include(vu => vu.Booking)
                .FirstOrDefault(vu => vu.VoucherUsageId == id);

            if (voucherUsage == null)
            {
                return HttpNotFound();
            }

            return View(voucherUsage);
        }

        // POST: VoucherUsages/Cancel/5
        [HttpPost, ActionName("Cancel")]
        [ValidateAntiForgeryToken]
        public ActionResult CancelConfirmed(int id)
        {
            var voucherUsage = db.VoucherUsages
                .Include(vu => vu.Voucher)
                .Include(vu => vu.Booking)
                .FirstOrDefault(vu => vu.VoucherUsageId == id);

            if (voucherUsage == null)
            {
                return HttpNotFound();
            }

            // Hoàn lại số tiền giảm vào tổng tiền của booking
            voucherUsage.Booking.TongTien += voucherUsage.SoTienGiam;
            db.Entry(voucherUsage.Booking).State = EntityState.Modified;

            // Giảm số lượng đã sử dụng của voucher
            voucherUsage.Voucher.SoLuongDaSuDung--;
            db.Entry(voucherUsage.Voucher).State = EntityState.Modified;

            // Xóa bản ghi voucher usage
            db.VoucherUsages.Remove(voucherUsage);
            db.SaveChanges();

            TempData["Message"] = $"Hủy áp dụng mã giảm giá {voucherUsage.Voucher.MaGiamGia} thành công! Hoàn lại: {voucherUsage.SoTienGiam.ToString("N0")} VND.";
            return RedirectToAction("Details", "Bookings", new { id = voucherUsage.BookingId });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}