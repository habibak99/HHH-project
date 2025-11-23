using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HHH.Models;

namespace HHH.Data
{
    public class HHHContext : DbContext
    {
        public HHHContext (DbContextOptions<HHHContext> options)
            : base(options)
        {
        }

        public DbSet<HHH.Models.Class> Class { get; set; } = default!;
    }
}
