using System;
using Microsoft.EntityFrameworkCore;
using electronica.Models;

namespace electronica.Data
{

    public class ElectronicaDbContext : DbContext
    {
        public ElectronicaDbContext(DbContextOptions<ElectronicaDbContext> options) : base(options) { }

        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Participant> Participants { get; set; }


    }



}

