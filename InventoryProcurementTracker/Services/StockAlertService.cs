public class StockAlertService
{
    private readonly ApplicationDbContext _context;
    private readonly EmailService _emailService;

    public StockAlertService(ApplicationDbContext context, EmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    public void CheckStockLevels()
    {
        var lowStockItems = _context.Stocks
            .Where(s => s.Quantity < s.Threshold)
            .ToList();

        foreach (var item in lowStockItems)
        {
            _emailService.SendEmail("admin@company.com",
                $"Low Stock Alert: {item.ItemName}",
                $"Stock for {item.ItemName} has dropped below {item.Threshold}. Current quantity: {item.Quantity}");
        }
    }
}
