using Microsoft.EntityFrameworkCore;

public class MessengerWebVersion2Context(DbContextOptions<MessengerWebVersion2Context> options) : DbContext(options)
{
    public DbSet<MessengerWebVersion2.Components.Models.User> Users { get; set; } = default!;
    public DbSet<MessengerWebVersion2.Components.Models.Contact> Contacts { get; set; } = default!;
}
