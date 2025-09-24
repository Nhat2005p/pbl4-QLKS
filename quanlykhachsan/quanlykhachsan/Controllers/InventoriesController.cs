using System;
using System.Linq;
using System.Web.Mvc;

public class InventoriesController : Controller
{
    private readonly HotelDbContext _context;

    public InventoriesController()
    {
        _context = new HotelDbContext();
    }

    // GET: Inventories
    public ActionResult Index(string searchString)
    {
        var inventories = _context.Inventories.AsQueryable();

        // Tìm kiếm theo Tên mặt hàng
        if (!string.IsNullOrEmpty(searchString))
        {
            inventories = inventories.Where(i => i.TenMatHang.Contains(searchString));
        }

        return View(inventories.ToList());
    }

    // GET: Inventories/GetChartData
    [HttpGet]
    public JsonResult GetChartData()
    {
        var inventories = _context.Inventories
            .Select(i => new { i.TenMatHang, i.SoLuong })
            .ToList();

        var labels = inventories.Select(i => i.TenMatHang).ToArray();
        var data = inventories.Select(i => i.SoLuong).ToArray();

        return Json(new { labels, data }, JsonRequestBehavior.AllowGet);
    }

    // GET: Inventories/Details/5
    public ActionResult Details(int? id)
    {
        if (id == null)
        {
            return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
        }
        Inventory inventory = _context.Inventories.Find(id);
        if (inventory == null)
        {
            return HttpNotFound();
        }
        return View(inventory);
    }

    // GET: Inventories/Create
    public ActionResult Create()
    {
        return View();
    }

    // POST: Inventories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create([Bind(Include = "ItemId,TenMatHang,SoLuong,DonGia,NgayCapNhat")] Inventory inventory)
    {
        if (ModelState.IsValid)
        {
            inventory.NgayCapNhat = DateTime.Now;
            _context.Inventories.Add(inventory);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(inventory);
    }

    // GET: Inventories/Edit/5
    public ActionResult Edit(int? id)
    {
        if (id == null)
        {
            return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
        }
        Inventory inventory = _context.Inventories.Find(id);
        if (inventory == null)
        {
            return HttpNotFound();
        }
        return View(inventory);
    }

    // POST: Inventories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit([Bind(Include = "ItemId,TenMatHang,SoLuong,DonGia,NgayCapNhat")] Inventory inventory)
    {
        if (ModelState.IsValid)
        {
            var existingInventory = _context.Inventories.Find(inventory.ItemId);
            if (existingInventory == null)
            {
                return HttpNotFound();
            }
            existingInventory.TenMatHang = inventory.TenMatHang;
            existingInventory.SoLuong = inventory.SoLuong;
            existingInventory.DonGia = inventory.DonGia;
            existingInventory.NgayCapNhat = DateTime.Now;
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(inventory);
    }

    // GET: Inventories/Delete/5
    public ActionResult Delete(int? id)
    {
        if (id == null)
        {
            return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
        }
        Inventory inventory = _context.Inventories.Find(id);
        if (inventory == null)
        {
            return HttpNotFound();
        }
        return View(inventory);
    }

    // POST: Inventories/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public ActionResult DeleteConfirmed(int id)
    {
        Inventory inventory = _context.Inventories.Find(id);
        if (inventory == null)
        {
            return HttpNotFound();
        }
        _context.Inventories.Remove(inventory);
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