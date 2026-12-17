using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Stockroom.DataAccess.Database
{
    // Identity tables are in the same SQLite DB as app data.
    public class StockroomDbContext(DbContextOptions<StockroomDbContext> options) : IdentityDbContext<IdentityUser>(options)
    {
    }
}
