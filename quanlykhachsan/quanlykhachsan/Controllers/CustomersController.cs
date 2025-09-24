using System;
using System.Linq;
using System.Web.Mvc;
using SendGrid;
using SendGrid.Helpers.Mail;

public class CustomersController : Controller
{
    private readonly HotelDbContext _context;

    public CustomersController()
    {
        _context = new HotelDbContext();
    }

    // GET: Customers
    public ActionResult Index(string searchString)
    {
        var customers = _context.Customers.AsQueryable();

        // Tìm kiếm theo Họ tên hoặc Số CMND
        if (!string.IsNullOrEmpty(searchString))
        {
            customers = customers.Where(c => c.HoTen.Contains(searchString) || c.SoCMND.Contains(searchString));
        }

        return View(customers.ToList());
    }

    // GET: Customers/Details/5
    public ActionResult Details(int? id)
    {
        if (id == null)
        {
            return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
        }
        Customer customer = _context.Customers.Find(id);
        if (customer == null)
        {
            return HttpNotFound();
        }
        return View(customer);
    }

    // GET: Customers/Create
    public ActionResult Create()
    {
        return View();
    }

    // POST: Customers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create([Bind(Include = "CustomerId,HoTen,SoCMND,SoDienThoai,Email,DiemTichLuy,NgayTao")] Customer customer)
    {
        if (ModelState.IsValid)
        {
            customer.NgayTao = DateTime.Now;
            _context.Customers.Add(customer);
            _context.SaveChanges();

            // Gửi email chào mừng
            if (!string.IsNullOrEmpty(customer.Email))
            {
                SendWelcomeEmail(customer);
            }

            return RedirectToAction("Index");
        }
        return View(customer);
    }

    // Gửi email chào mừng qua SendGrid
    private async void SendWelcomeEmail(Customer customer)
    {
        var apiKey = "your_sendgrid_api_key"; // Thay bằng API Key của SendGrid
        var client = new SendGridClient(apiKey);
        var from = new EmailAddress("your_email@example.com", "Khách sạn Quản Lý");
        var subject = "Chào mừng bạn đến với Khách sạn Quản Lý!";
        var to = new EmailAddress(customer.Email, customer.HoTen);
        var plainTextContent = $"Chào {customer.HoTen},\n\nCảm ơn bạn đã đăng ký tại Khách sạn Quản Lý. Chúng tôi rất vui được phục vụ bạn!\n\nTrân trọng,\nĐội ngũ Quản Lý";
        var htmlContent = $"<h3>Chào {customer.HoTen},</h3><p>Cảm ơn bạn đã đăng ký tại <strong>Khách sạn Quản Lý</strong>. Chúng tôi rất vui được phục vụ bạn!</p><p>Trân trọng,<br>Đội ngũ Quản Lý</p>";
        var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
        await client.SendEmailAsync(msg);
    }

    // GET: Customers/Edit/5
    public ActionResult Edit(int? id)
    {
        if (id == null)
        {
            return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
        }
        Customer customer = _context.Customers.Find(id);
        if (customer == null)
        {
            return HttpNotFound();
        }
        return View(customer);
    }

    // POST: Customers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit([Bind(Include = "CustomerId,HoTen,SoCMND,SoDienThoai,Email,DiemTichLuy,NgayTao")] Customer customer)
    {
        if (ModelState.IsValid)
        {
            var existingCustomer = _context.Customers.Find(customer.CustomerId);
            if (existingCustomer == null)
            {
                return HttpNotFound();
            }
            existingCustomer.HoTen = customer.HoTen;
            existingCustomer.SoCMND = customer.SoCMND;
            existingCustomer.SoDienThoai = customer.SoDienThoai;
            existingCustomer.Email = customer.Email;
            existingCustomer.DiemTichLuy = customer.DiemTichLuy;
            existingCustomer.NgayTao = customer.NgayTao;
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(customer);
    }

    // GET: Customers/Delete/5
    public ActionResult Delete(int? id)
    {
        if (id == null)
        {
            return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
        }
        Customer customer = _context.Customers.Find(id);
        if (customer == null)
        {
            return HttpNotFound();
        }
        return View(customer);
    }

    // POST: Customers/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public ActionResult DeleteConfirmed(int id)
    {
        Customer customer = _context.Customers.Find(id);
        if (customer == null)
        {
            return HttpNotFound();
        }
        _context.Customers.Remove(customer);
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