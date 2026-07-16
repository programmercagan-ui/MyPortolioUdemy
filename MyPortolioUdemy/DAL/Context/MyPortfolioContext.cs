using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using MyPortolioUdemy.DAL.Entities;

namespace MyPortolioUdemy.DAL.Context
{
    public class MyPortfolioContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;initial Catalog=MyPortfolioDB;integrated Security=true;");


        }
        public DbSet<About> Abouts { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Experience> experiences { get; set; }
        public DbSet<Feature> Features { get; set; }
        public DbSet<Message> messages { get; set; }
        public DbSet<Portfoloio>Portfoloios  { get; set; }
        public DbSet<Skill> skills { get; set; }
        public DbSet<SocialMedia> socialMedias { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<ToDoList> ToDoLists { get; set; }
    }
}
