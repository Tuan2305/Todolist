using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using TodoBackend.Models;

namespace TodoBackend.Data
{
    public class ApplicationnBbContextcs : DbContext
    {
        public ApplicationnBbContextcs(DbContextOptions<ApplicationnBbContextcs> options) : base(options) { }

        public DbSet<TodoItem> TodoItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TodoItem>().HasKey(t => t.Id);
            
        }

    }
}