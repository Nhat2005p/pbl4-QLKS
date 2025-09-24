using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace quanlykhachsan.Controllers
{
    public class ServiceOrdersController : Controller
    {
        private HotelDbContext db = new HotelDbContext();

        // GET: ServiceOrders
        public ActionResult Index()
        {
            var serviceOrders = db.ServiceOrders
                .Include(so => so.Booking)
                .Include(so => so.Service)
                .ToList();
            return View(serviceOrders);
        }

        // GET: ServiceOrders/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ServiceOrder serviceOrder = db.ServiceOrders
                .Include(so => so.Booking)
                .Include(so => so.Service)
                .FirstOrDefault(so => so.OrderId == id);
            if (serviceOrder == null)
            {
                return HttpNotFound();
            }
            return View(serviceOrder);
        }

        // GET: ServiceOrders/Create
        public ActionResult Create()
        {
            ViewBag.BookingId = new SelectList(db.Bookings, "BookingId", "BookingId");
            ViewBag.ServiceId = new SelectList(db.Services, "ServiceId", "TenDichVu");
            return View(new ServiceOrder { NgayDat = DateTime.Now, SoLuong = 1 });
        }

        // POST: ServiceOrders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "OrderId,BookingId,ServiceId,SoLuong,NgayDat,TongGia")] ServiceOrder serviceOrder)
        {
            if (ModelState.IsValid)
            {
                // Tính tổng giá dựa trên số lượng và giá dịch vụ
                var service = db.Services.Find(serviceOrder.ServiceId);
                if (service != null)
                {
                    serviceOrder.TongGia = service.Gia * serviceOrder.SoLuong;

                    // Nếu dịch vụ có TuDongTinhPhi = true, cập nhật TongTien của Booking
                    if (service.TuDongTinhPhi)
                    {
                        var booking = db.Bookings.Find(serviceOrder.BookingId);
                        if (booking != null)
                        {
                            booking.TongTien += serviceOrder.TongGia;
                            db.Entry(booking).State = EntityState.Modified;
                        }
                    }
                }

                db.ServiceOrders.Add(serviceOrder);
                db.SaveChanges();
                TempData["Message"] = "Tạo đơn đặt dịch vụ thành công!";
                return RedirectToAction("Index");
            }

            ViewBag.BookingId = new SelectList(db.Bookings, "BookingId", "BookingId", serviceOrder.BookingId);
            ViewBag.ServiceId = new SelectList(db.Services, "ServiceId", "TenDichVu", serviceOrder.ServiceId);
            return View(serviceOrder);
        }

        // GET: ServiceOrders/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ServiceOrder serviceOrder = db.ServiceOrders.Find(id);
            if (serviceOrder == null)
            {
                return HttpNotFound();
            }
            ViewBag.BookingId = new SelectList(db.Bookings, "BookingId", "BookingId", serviceOrder.BookingId);
            ViewBag.ServiceId = new SelectList(db.Services, "ServiceId", "TenDichVu", serviceOrder.ServiceId);
            return View(serviceOrder);
        }

        // POST: ServiceOrders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "OrderId,BookingId,ServiceId,SoLuong,NgayDat,TongGia")] ServiceOrder serviceOrder)
        {
            if (ModelState.IsValid)
            {
                // Lấy đơn đặt dịch vụ cũ để cập nhật TongTien của Booking
                var oldServiceOrder = db.ServiceOrders.AsNoTracking().FirstOrDefault(so => so.OrderId == serviceOrder.OrderId);
                var service = db.Services.Find(serviceOrder.ServiceId);
                var booking = db.Bookings.Find(serviceOrder.BookingId);

                if (oldServiceOrder != null && service != null && booking != null)
                {
                    // Trừ giá cũ nếu dịch vụ có TuDongTinhPhi = true
                    if (service.TuDongTinhPhi)
                    {
                        booking.TongTien -= oldServiceOrder.TongGia;
                    }

                    // Tính lại tổng giá mới
                    serviceOrder.TongGia = service.Gia * serviceOrder.SoLuong;

                    // Cộng giá mới nếu TuDongTinhPhi = true
                    if (service.TuDongTinhPhi)
                    {
                        booking.TongTien += serviceOrder.TongGia;
                        db.Entry(booking).State = EntityState.Modified;
                    }
                }

                db.Entry(serviceOrder).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Message"] = "Cập nhật đơn đặt dịch vụ thành công!";
                return RedirectToAction("Index");
            }
            ViewBag.BookingId = new SelectList(db.Bookings, "BookingId", "BookingId", serviceOrder.BookingId);
            ViewBag.ServiceId = new SelectList(db.Services, "ServiceId", "TenDichVu", serviceOrder.ServiceId);
            return View(serviceOrder);
        }

        // GET: ServiceOrders/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ServiceOrder serviceOrder = db.ServiceOrders
                .Include(so => so.Booking)
                .Include(so => so.Service)
                .FirstOrDefault(so => so.OrderId == id);
            if (serviceOrder == null)
            {
                return HttpNotFound();
            }
            return View(serviceOrder);
        }

        // POST: ServiceOrders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            ServiceOrder serviceOrder = db.ServiceOrders.Find(id);
            if (serviceOrder != null)
            {
                // Trừ TongGia khỏi TongTien của Booking nếu TuDongTinhPhi = true
                var service = db.Services.Find(serviceOrder.ServiceId);
                var booking = db.Bookings.Find(serviceOrder.BookingId);
                if (service != null && booking != null && service.TuDongTinhPhi)
                {
                    booking.TongTien -= serviceOrder.TongGia;
                    db.Entry(booking).State = EntityState.Modified;
                }

                db.ServiceOrders.Remove(serviceOrder);
                db.SaveChanges();
                TempData["Message"] = "Xóa đơn đặt dịch vụ thành công!";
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