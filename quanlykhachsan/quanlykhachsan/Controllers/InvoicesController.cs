using System;
using System.Linq;
using System.Web.Mvc;
using System.Net.Mail;
using System.Net;

public class InvoicesController : Controller
{
    private readonly HotelDbContext _context;

    public InvoicesController()
    {
        _context = new HotelDbContext();
    }

    // GET: Invoices
    public ActionResult Index(string searchBooking, string filterStatus)
    {
        var invoices = _context.Invoices.Include("Booking").Include("Booking.Customer").AsQueryable();

        if (!string.IsNullOrEmpty(searchBooking))
        {
            invoices = invoices.Where(i => i.BookingId.ToString().Contains(searchBooking) ||
                                          i.Booking.Customer.HoTen.Contains(searchBooking));
        }

        if (!string.IsNullOrEmpty(filterStatus) && filterStatus != "Tất cả")
        {
            invoices = invoices.Where(i => i.TrangThai == filterStatus);
        }

        return View(invoices.ToList());
    }

    // GET: Invoices/Create (Xuất hóa đơn khi check-out)
    public ActionResult Create(int bookingId)
    {
        var booking = _context.Bookings.Include("Customer").Include("Room")
            .FirstOrDefault(b => b.BookingId == bookingId);

        if (booking == null)
        {
            return HttpNotFound();
        }

        // Kiểm tra xem hóa đơn đã được tạo chưa
        if (_context.Invoices.Any(i => i.BookingId == bookingId))
        {
            TempData["Error"] = "Hóa đơn cho đặt phòng này đã được tạo.";
            return RedirectToAction("Index");
        }

        // Tạo hóa đơn mới
        var invoice = new Invoice
        {
            BookingId = bookingId,
            TongTien = booking.TongTien,
            NgayXuatHoaDon = DateTime.Now,
            TrangThai = "Đang chờ",
            PhuongThucThanhToan = "Tiền mặt" // Mặc định
        };

        ViewBag.PhongThucThanhToan = new SelectList(new[]
        {
            "Tiền mặt",
            "Thẻ tín dụng",
            "Chuyển khoản",
            "Ví điện tử"
        });

        return View(invoice);
    }

    // POST: Invoices/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create([Bind(Include = "InvoiceId,BookingId,TongTien,PhuongThucThanhToan,NgayXuatHoaDon,TrangThai")] Invoice invoice)
    {
        if (ModelState.IsValid)
        {
            invoice.NgayXuatHoaDon = DateTime.Now;
            _context.Invoices.Add(invoice);
            _context.SaveChanges();

            // Cập nhật trạng thái đặt phòng (check-out)
            var booking = _context.Bookings.Find(invoice.BookingId);
            if (booking != null)
            {
                booking.TrangThai = "Đã check-out";
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        ViewBag.PhongThucThanhToan = new SelectList(new[]
        {
            "Tiền mặt",
            "Thẻ tín dụng",
            "Chuyển khoản",
            "Ví điện tử"
        }, invoice.PhuongThucThanhToan);

        return View(invoice);
    }

    // GET: Invoices/Details (Xem và in hóa đơn)
    public ActionResult Details(int id)
    {
        var invoice = _context.Invoices.Include("Booking").Include("Booking.Customer").Include("Booking.Room")
            .FirstOrDefault(i => i.InvoiceId == id);

        if (invoice == null)
        {
            return HttpNotFound();
        }

        return View(invoice);
    }

    // POST: Invoices/SendInvoice (Gửi hóa đơn qua email)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult SendInvoice(int id)
    {
        var invoice = _context.Invoices.Include("Booking").Include("Booking.Customer")
            .FirstOrDefault(i => i.InvoiceId == id);

        if (invoice == null)
        {
            return HttpNotFound();
        }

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
                Subject = $"Hóa đơn #{invoice.InvoiceId} - Khách sạn Sang Trọng",
                Body = $@"<h2>Hóa đơn #{invoice.InvoiceId}</h2>
                         <p>Khách hàng: {invoice.Booking.Customer.HoTen}</p>
                         <p>Tổng tiền: {invoice.TongTien:N0} VND</p>
                         <p>Phương thức thanh toán: {invoice.PhuongThucThanhToan}</p>
                         <p>Ngày xuất hóa đơn: {invoice.NgayXuatHoaDon:dd/MM/yyyy}</p>
                         <p>Trạng thái: {invoice.TrangThai}</p>
                         <p>Cảm ơn quý khách đã sử dụng dịch vụ của chúng tôi!</p>",
                IsBodyHtml = true,
            };
            mailMessage.To.Add(invoice.Booking.Customer.Email);

            smtpClient.Send(mailMessage);
            TempData["Message"] = "Hóa đơn đã được gửi qua email thành công.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Lỗi khi gửi email: {ex.Message}";
        }

        return RedirectToAction("Details", new { id });
    }

    // GET: Invoices/Refund (Hoàn tiền hoặc hủy dịch vụ)
    public ActionResult Refund(int id)
    {
        var invoice = _context.Invoices.Include("Booking").FirstOrDefault(i => i.InvoiceId == id);
        if (invoice == null)
        {
            return HttpNotFound();
        }

        if (invoice.TrangThai == "Đã hoàn tiền" || invoice.TrangThai == "Đã hủy")
        {
            TempData["Error"] = "Hóa đơn này đã được hoàn tiền hoặc hủy.";
            return RedirectToAction("Index");
        }

        return View(invoice);
    }

    // POST: Invoices/Refund
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Refund(int id, string actionType)
    {
        var invoice = _context.Invoices.Include("Booking").FirstOrDefault(i => i.InvoiceId == id);
        if (invoice == null)
        {
            return HttpNotFound();
        }

        if (actionType == "Refund")
        {
            invoice.TrangThai = "Đã hoàn tiền";
            invoice.Booking.TrangThai = "Đã hủy";
            // Logic hoàn tiền qua Stripe hoặc phương thức khác nếu cần
            TempData["Message"] = "Hoàn tiền thành công.";
        }
        else if (actionType == "Cancel")
        {
            invoice.TrangThai = "Đã hủy";
            invoice.Booking.TrangThai = "Đã hủy";
            TempData["Message"] = "Hóa đơn và dịch vụ đã được hủy.";
        }

        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _context.Dispose();
        }
        base.Dispose(disposing);
    }
}