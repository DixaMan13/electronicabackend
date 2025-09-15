using System;
using Microsoft.EntityFrameworkCore;
using electronica.Models;

namespace electronica.Data
{

    public class ElectronicaDbContext : DbContext
    {
        public ElectronicaDbContext(DbContextOptions<ElectronicaDbContext> options) : base(options) { }

        public DbSet<FeedbackMod> Feedbacks { get; set; }
        public DbSet<NotificationMod> Notifications { get; set; }
    }



}

