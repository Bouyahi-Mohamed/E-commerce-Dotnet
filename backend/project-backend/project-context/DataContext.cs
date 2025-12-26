using Microsoft.EntityFrameworkCore;
using project_entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace project_context
{
    public class DataContext:DbContext
    {
        public DataContext (DbContextOptions<DataContext> options) : base(options)
        {

        }      
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Roles> Roles { get; set; }

    }
}
