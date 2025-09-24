using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Net.Mail;

namespace quanlykhachsan.Controllers
{
    public class BookingsController : Controller
    {
        private HotelDbContext db = new HotelDbContext();

        // GET: Bookings
        public ActionResult Index()
        {
            var bookings = db.Bookings.Include(b => b.Customer).Include(b => b.Room);
            return View(bookings.ToList());
        }

        // GET: Bookings/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Booking booking = db.Bookings.Find(id);
            if (booking == null)
            {
                return HttpNotFound();
            }
            return View(booking);
        }

        // GET: Kiểm tra phòng trống theo thời gian thực
        [HttpGet]
        public JsonResult CheckAvailability(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var conflictingBookings = db.Bookings
                .Where(b => b.RoomId == roomId && b.TrangThai != "Đã hủy" &&
                            ((checkIn >= b.NgayNhanPhong && checkIn < b.NgayTraPhong) ||
                             (checkOut > b.NgayNhanPhong && checkOut <= b.NgayTraPhong) ||
                             (checkIn <= b.NgayNhanPhong && checkOut >= b.NgayTraPhong)))
                .Any();

            return Json(new { isAvailable = !conflictingBookings }, JsonRequestBehavior.AllowGet);
        }

        // GET: Lấy giá phòng theo ngày
        [HttpGet]
        public JsonResult GetRoomPrice(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var room = db.Rooms.Find(roomId);
            if (room == null) return Json(new { price = 0, details = new List<object>() }, JsonRequestBehavior.AllowGet);

            decimal totalPrice = 0m;
            var priceDetails = new List<object>();

            for (var date = checkIn; date < checkOut; date = date.AddDays(1))
            {
                // Kiểm tra xem ngày hiện tại có nằm trong khoảng giá đặc biệt không
                var specialPrice = db.RoomPricings
                    .Where(rp => rp.RoomId == roomId && rp.NgayBatDau <= date && rp.NgayKetThuc >= date)
                    .FirstOrDefault();

                decimal price;
                string description;
                if (specialPrice != null)
                {
                    // Sử dụng giá đặc biệt nếu có
                    price = specialPrice.Gia;
                    description = specialPrice.MoTa; // Lấy mô tả giá đặc biệt
                }
                else
                {
                    // Nếu không có giá đặc biệt, sử dụng giá cơ bản và tăng 20% vào cuối tuần
                    price = room.GiaCoBan;
                    if (date.DayOfWeek == DayOfWeek.Friday || date.DayOfWeek == DayOfWeek.Saturday)
                    {
                        price = price * 1.2m; // Tăng giá 20% vào cuối tuần
                        description = "Giá cơ bản (tăng 20% vào cuối tuần)";
                    }
                    else
                    {
                        description = "Giá cơ bản";
                    }
                }
                totalPrice += price;

                // Thêm chi tiết giá vào danh sách
                priceDetails.Add(new
                {
                    date = date.ToString("dd/MM"),
                    price = price,
                    description = description
                });
            }

            return Json(new { price = totalPrice, details = priceDetails }, JsonRequestBehavior.AllowGet);
        }

        // GET: Bookings/Create
        public ActionResult Create()
        {
            ViewBag.CustomerId = new SelectList(db.Customers, "CustomerId", "HoTen");
            ViewBag.RoomId = new SelectList(db.Rooms, "RoomId", "SoPhong");
            return View();
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "BookingId,RoomId,CustomerId,NgayNhanPhong,NgayTraPhong,TrangThai,TienCoc,TongTien,NgayTao")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra phòng trống trước khi đặt
                var conflictingBookings = db.Bookings
                    .Where(b => b.RoomId == booking.RoomId && b.TrangThai != "Đã hủy" &&
                                ((booking.NgayNhanPhong >= b.NgayNhanPhong && booking.NgayNhanPhong < b.NgayTraPhong) ||
                                 (booking.NgayTraPhong > b.NgayNhanPhong && booking.NgayTraPhong <= b.NgayTraPhong) ||
                                 (booking.NgayNhanPhong <= b.NgayNhanPhong && booking.NgayTraPhong >= b.NgayTraPhong)))
                    .Any();

                if (conflictingBookings)
                {
                    ModelState.AddModelError("", "Phòng đã được đặt trong khoảng thời gian này.");
                    ViewBag.CustomerId = new SelectList(db.Customers, "CustomerId", "HoTen", booking.CustomerId);
                    ViewBag.RoomId = new SelectList(db.Rooms, "RoomId", "SoPhong", booking.RoomId);
                    return View(booking);
                }

                // Đặt ngày tạo và trạng thái mặc định
                booking.NgayTao = DateTime.Now;
                if (string.IsNullOrEmpty(booking.TrangThai))
                {
                    booking.TrangThai = "Đang chờ";
                }

                db.Bookings.Add(booking);
                db.SaveChanges();

                // Gửi email xác nhận
                try
                {
                    var smtpClient = new SmtpClient("smtp.gmail.com")
                    {
                        Port = 587,
                        Credentials = new NetworkCredential("your-email@gmail.com", "your-app-password"),
                        EnableSsl = true,
                    };

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress("your-email@gmail.com"),
                        Subject = $"Xác nhận đặt phòng #{booking.BookingId} - Khách sạn Sang Trọng",
                        Body = $@"<h2>Xác nhận đặt phòng #{booking.BookingId}</h2>
                                 <p>Khách hàng: {booking.Customer.HoTen}</p>
                                 <p>Số phòng: {booking.Room.SoPhong}</p>
                                 <p>Ngày nhận phòng: {booking.NgayNhanPhong:dd/MM/yyyy}</p>
                                 <p>Ngày trả phòng: {booking.NgayTraPhong:dd/MM/yyyy}</p>
                                 <p>Tổng tiền: {booking.TongTien:N0} VND</p>
                                 <p>Tiền cọc: {booking.TienCoc:N0} VND</p>
                                 <p>Trạng thái: {booking.TrangThai}</p>
                                 <p>Cảm ơn quý khách đã sử dụng dịch vụ của chúng tôi!</p>",
                        IsBodyHtml = true,
                    };
                    mailMessage.To.Add(booking.Customer.Email);

                    smtpClient.Send(mailMessage);
                    TempData["Message"] = "Đặt phòng thành công. Email xác nhận đã được gửi.";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Đặt phòng thành công, nhưng lỗi khi gửi email: {ex.Message}";
                }

                return RedirectToAction("Index");
            }

            ViewBag.CustomerId = new SelectList(db.Customers, "CustomerId", "HoTen", booking.CustomerId);
            ViewBag.RoomId = new SelectList(db.Rooms, "RoomId", "SoPhong", booking.RoomId);
            return View(booking);
        }

        // GET: Bookings/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Booking booking = db.Bookings.Find(id);
            if (booking == null)
            {
                return HttpNotFound();
            }
            ViewBag.CustomerId = new SelectList(db.Customers, "CustomerId", "HoTen", booking.CustomerId);
            ViewBag.RoomId = new SelectList(db.Rooms, "RoomId", "SoPhong", booking.RoomId);
            return View(booking);
        }

        // POST: Bookings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "BookingId,RoomId,CustomerId,NgayNhanPhong,NgayTraPhong,TrangThai,TienCoc,TongTien,NgayTao")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                db.Entry(booking).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CustomerId = new SelectList(db.Customers, "CustomerId", "HoTen", booking.CustomerId);
            ViewBag.RoomId = new SelectList(db.Rooms, "RoomId", "SoPhong", booking.RoomId);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Booking booking = db.Bookings.Find(id);
            if (booking == null)
            {
                return HttpNotFound();
            }
            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Booking booking = db.Bookings.Find(id);
            db.Bookings.Remove(booking);
            db.SaveChanges();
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