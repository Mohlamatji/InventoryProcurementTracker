public class AssetsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AssetsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View(_context.Assets.ToList());
    }

    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(Asset asset)
    {
        if (ModelState.IsValid)
        {
            _context.Assets.Add(asset);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(asset);
    }

    public IActionResult Edit(int id)
    {
        var asset = _context.Assets.Find(id);
        return View(asset);
    }

    [HttpPost]
    public IActionResult Edit(Asset asset)
    {
        if (ModelState.IsValid)
        {
            _context.Assets.Update(asset);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(asset);
    }

    public IActionResult Details(int id)
    {
        var asset = _context.Assets.Find(id);
        return View(asset);
    }

    public IActionResult Delete(int id)
    {
        var asset = _context.Assets.Find(id);
        _context.Assets.Remove(asset);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}
