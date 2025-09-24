using System;
using System.Linq;
using System.Web.Mvc;

public class RoomsController : Controller
{
    private readonly HotelDbContext _context;

    public RoomsController()
    {
        _context = new HotelDbContext();
    }

    // GET: Rooms
    public ActionResult Index()
    {
        var rooms = _context.Rooms.ToList();
        return View(rooms);
    }

    // GET: Rooms/Details/5
    public ActionResult Details(int? id)
    {
        if (id == null)
        {
            return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
        }
        Room room = _context.Rooms.Find(id);
        if (room == null)
        {
            return HttpNotFound();
        }
        return View(room);
    }

    // GET: Rooms/Create
    public ActionResult Create()
    {
        return View();
    }

    // POST: Rooms/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create([Bind(Include = "RoomId,SoPhong,LoaiPhong,TrangThai,GiaCoBan,NgayTao")] Room room)
    {
        if (ModelState.IsValid)
        {
            room.NgayTao = DateTime.Now;
            _context.Rooms.Add(room);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(room);
    }

    // GET: Rooms/Edit/5
    public ActionResult Edit(int? id)
    {
        if (id == null)
        {
            return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
        }
        Room room = _context.Rooms.Find(id);
        if (room == null)
        {
            return HttpNotFound();
        }
        return View(room);
    }

    // POST: Rooms/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit([Bind(Include = "RoomId,SoPhong,LoaiPhong,TrangThai,GiaCoBan,NgayTao")] Room room)
    {
        if (ModelState.IsValid)
        {
            var existingRoom = _context.Rooms.Find(room.RoomId);
            if (existingRoom == null)
            {
                return HttpNotFound();
            }
            existingRoom.SoPhong = room.SoPhong;
            existingRoom.LoaiPhong = room.LoaiPhong;
            existingRoom.TrangThai = room.TrangThai;
            existingRoom.GiaCoBan = room.GiaCoBan;
            existingRoom.NgayTao = room.NgayTao;
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(room);
    }

    // GET: Rooms/Delete/5
    public ActionResult Delete(int? id)
    {
        if (id == null)
        {
            return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
        }
        Room room = _context.Rooms.Find(id);
        if (room == null)
        {
            return HttpNotFound();
        }
        return View(room);
    }

    // POST: Rooms/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public ActionResult DeleteConfirmed(int id)
    {
        Room room = _context.Rooms.Find(id);
        if (room == null)
        {
            return HttpNotFound();
        }
        _context.Rooms.Remove(room);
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