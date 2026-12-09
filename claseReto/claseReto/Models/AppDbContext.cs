using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace claseReto.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext() : base("name=DefaultConnection"){}
        public DbSet<ComidaTipica> ComidasTipicas { get; set; }
    }
}