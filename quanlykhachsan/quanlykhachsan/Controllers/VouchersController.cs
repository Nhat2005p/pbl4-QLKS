using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace quanlykhachsan.Controllers
{
    public class VouchersController : Controller
    {
        private HotelDbContext db = new HotelDbContext();

        // GET: Vouchers
        public ActionResult Index()
        {
            var vouchers = db.Vouchers.ToList();
            return View(vouchers);
        }

        // GET: Vouchers/Create
        public ActionResult Create()
        {
            return View(new Voucher { NgayTao = DateTime.Now, NgayBatDau = DateTime.Now, NgayKetThuc = DateTime.Now.AddDays(30), TrangThaiHoatDong = true });
        }

        // POST: Vouchers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "VoucherId,MaGiamGia,LoaiGiamGia,GiaTriGiam,SoTienDatToiThieu,GiamGiaToiDa,NgayBatDau,NgayKetThuc,TrangThaiHoatDong,SoLuongSuDungToiDa,SoLuongDaSuDung,MoTa,NgayTao")] Voucher voucher)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra mã giảm giá trùng lặp
                if (db.Vouchers.Any(v => v.MaGiamGia == voucher.MaGiamGia))
                {
                    ModelState.AddModelError("MaGiamGia", "Mã giảm giá đã tồn tại.");
                    return View(voucher);
                }

                // Đảm bảo SoLuongDaSuDung không vượt quá SoLuongSuDungToiDa
                if (voucher.SoLuongDaSuDung > voucher.SoLuongSuDungToiDa)
                {
                    ModelState.AddModelError("SoLuongDaSuDung", "Số lượng đã sử dụng không thể lớn hơn số lượng tối đa.");
                    return View(voucher);
                }

                // Đảm bảo ngày kết thúc không nhỏ hơn ngày bắt đầu
                if (voucher.NgayKetThuc < voucher.NgayBatDau)
                {
                    ModelState.AddModelError("NgayKetThuc", "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu.");
                    return View(voucher);
                }

                db.Vouchers.Add(voucher);
                db.SaveChanges();
                TempData["Message"] = "Tạo mã giảm giá thành công!";
                return RedirectToAction("Index");
            }

            return View(voucher);
        }

        // GET: Vouchers/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Voucher voucher = db.Vouchers.Find(id);
            if (voucher == null)
            {
                return HttpNotFound();
            }
            return View(voucher);
        }

        // POST: Vouchers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "VoucherId,MaGiamGia,LoaiGiamGia,GiaTriGiam,SoTienDatToiThieu,GiamGiaToiDa,NgayBatDau,NgayKetThuc,TrangThaiHoatDong,SoLuongSuDungToiDa,SoLuongDaSuDung,MoTa,NgayTao")] Voucher voucher)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra mã giảm giá trùng lặp (trừ chính voucher đang sửa)
                if (db.Vouchers.Any(v => v.MaGiamGia == voucher.MaGiamGia && v.VoucherId != voucher.VoucherId))
                {
                    ModelState.AddModelError("MaGiamGia", "Mã giảm giá đã tồn tại.");
                    return View(voucher);
                }

                // Đảm bảo SoLuongDaSuDung không vượt quá SoLuongSuDungToiDa
                if (voucher.SoLuongDaSuDung > voucher.SoLuongSuDungToiDa)
                {
                    ModelState.AddModelError("SoLuongDaSuDung", "Số lượng đã sử dụng không thể lớn hơn số lượng tối đa.");
                    return View(voucher);
                }

                // Đảm bảo ngày kết thúc không nhỏ hơn ngày bắt đầu
                if (voucher.NgayKetThuc < voucher.NgayBatDau)
                {
                    ModelState.AddModelError("NgayKetThuc", "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu.");
                    return View(voucher);
                }

                db.Entry(voucher).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Message"] = "Cập nhật mã giảm giá thành công!";
                return RedirectToAction("Index");
            }
            return View(voucher);
        }

        // GET: Vouchers/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Voucher voucher = db.Vouchers.Find(id);
            if (voucher == null)
            {
                return HttpNotFound();
            }
            return View(voucher);
        }

        // POST: Vouchers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Voucher voucher = db.Vouchers.Find(id);
            if (voucher != null)
            {
                db.Vouchers.Remove(voucher);
                db.SaveChanges();
                TempData["Message"] = "Xóa mã giảm giá thành công!";
            }
            return RedirectToAction("Index");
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