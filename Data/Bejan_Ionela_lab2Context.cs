using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Bejan_Ionela_lab2.Models;

namespace Bejan_Ionela_lab2.Data
{
    public class Bejan_Ionela_lab2Context : DbContext
    {
        public Bejan_Ionela_lab2Context (DbContextOptions<Bejan_Ionela_lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Bejan_Ionela_lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Bejan_Ionela_lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Bejan_Ionela_lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Bejan_Ionela_lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Bejan_Ionela_lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Bejan_Ionela_lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
