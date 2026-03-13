using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UserManagementUsingRazor.Models;

namespace UserManagementUsingRazor.Data
{
    public class UserManagementUsingRazorContext : DbContext
    {
        public UserManagementUsingRazorContext(DbContextOptions<UserManagementUsingRazorContext> options)
            : base(options)
        {
        }

        public DbSet<UserManagementUsingRazor.Models.UserModel> User { get; set; } = default!;
    }
}
