using CamelAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace CamelAPI.Data
{
    public class CamelDbContext : DbContext
    {
        public CamelDbContext(DbContextOptions<CamelDbContext> options) : base(options) { }
        public DbSet<Camel> Camels => Set<Camel>();
    }
}
