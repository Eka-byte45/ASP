using Microsoft.EntityFrameworkCore;

public class CashFlowContext(DbContextOptions<CashFlowContext> options) : DbContext(options)
{
    public DbSet<CashFlow.Components.Models.User> Users { get; set; } = default!;
    public DbSet<CashFlow.Components.Models.Account> Accounts{ get; set; } = default!;
    public DbSet<CashFlow.Components.Models.Category> Categories{ get; set; } = default!;
    public DbSet<CashFlow.Components.Models.Transaction> Transactions{ get; set; } = default!;
}
