using System;
using System.Linq;
using System.Web.Mvc;

public class RoomPricingsController : Controller
{
    private readonly HotelDbContext _context;

    public RoomPricingsController()
    {
        _context = new HotelDbContext();
    }

    // GET: RoomPricings
    public ActionResult Index(string searchRoom, string filterDate)
    {
        var roomPricings = _context.RoomPricings.Include("Room").AsQueryable();

        if (!string.IsNullOrEmpty(searchRoom))
        {
            roomPricings = roomPricings.Where(rp => rp.Room.SoPhong.Contains(searchRoom));
        }

        if (!string.IsNullOrEmpty(filterDate) && DateTime.TryParse(filterDate, out DateTime selectedDate))
        {
            roomPricings = roomPricings.Where(rp => rp.NgayBatDau <= selectedDate && rp.NgayKetThuc >= selectedDate);
        }

        return View(roomPricings.ToList());
    }

    // GET: RoomPricings/Details
    public ActionResult Details(int id)
    {
        var roomPricing = _context.RoomPricings.Include("Room").FirstOrDefault(rp => rp.PricingId == id);
        if (roomPricing == null)
        {
            return HttpNotFound();
        }
        return View(roomPricing);
    }

    // GET: RoomPricings/Create
    public ActionResult Create()
    {
        ViewBag.RoomId = new SelectList(_context.Rooms, "RoomId", "SoPhong");
        return View();
    }

    // POST: RoomPricings/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create([Bind(Include = "PricingId,RoomId,NgayBatDau,NgayKetThuc,Gia,MoTa")] RoomPricing roomPricing)
    {
        if (ModelState.IsValid)
        {
            // Kiểm tra ngày hợp lệ
            if (roomPricing.NgayBatDau >= roomPricing.NgayKetThuc)
            {
                ModelState.AddModelError("", "Ngày bắt đầu phải nhỏ hơn ngày kết thúc.");
                ViewBag.RoomId = new SelectList(_context.Rooms, "RoomId", "SoPhong", roomPricing.RoomId);
                return View(roomPricing);
            }

            _context.RoomPricings.Add(roomPricing);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        ViewBag.RoomId = new SelectList(_context.Rooms, "RoomId", "SoPhong", roomPricing.RoomId);
        return View(roomPricing);
    }

    // GET: RoomPricings/Edit
    public ActionResult Edit(int id)
    {
        var roomPricing = _context.RoomPricings.Find(id);
        if (roomPricing == null)
        {
            return HttpNotFound();
        }
        ViewBag.RoomId = new SelectList(_context.Rooms, "RoomId", "SoPhong", roomPricing.RoomId);
        return View(roomPricing);
    }

    // POST: RoomPricings/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit([Bind(Include = "PricingId,RoomId,NgayBatDau,NgayKetThuc,Gia,MoTa")] RoomPricing roomPricing)
    {
        if (ModelState.IsValid)
        {
            // Kiểm tra ngày hợp lệ
            if (roomPricing.NgayBatDau >= roomPricing.NgayKetThuc)
            {
                ModelState.AddModelError("", "Ngày bắt đầu phải nhỏ hơn ngày kết thúc.");
                ViewBag.RoomId = new SelectList(_context.Rooms, "RoomId", "SoPhong", roomPricing.RoomId);
                return View(roomPricing);
            }

            _context.Entry(roomPricing).State = System.Data.Entity.EntityState.Modified;
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        ViewBag.RoomId = new SelectList(_context.Rooms, "RoomId", "SoPhong", roomPricing.RoomId);
        return View(roomPricing);
    }

    // GET: RoomPricings/Delete
    public ActionResult Delete(int id)
    {
        var roomPricing = _context.RoomPricings.Include("Room").FirstOrDefault(rp => rp.PricingId == id);
        if (roomPricing == null)
        {
            return HttpNotFound();
        }
        return View(roomPricing);
    }

    // POST: RoomPricings/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public ActionResult DeleteConfirmed(int id)
    {
        var roomPricing = _context.RoomPricings.Find(id);
        if (roomPricing != null)
        {
            _context.RoomPricings.Remove(roomPricing);
            _context.SaveChanges();
        }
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