

using ApiProjeKampi.WebApi.Entities;
using Microsoft.EntityFrameworkCore;


namespace ApiProjeKampi.WebApi.Context
{
    //Microsoft.EntityFrameworkCore; DbContext eklendi ctrl + . ile bakılabilir
    public class ApiContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=Hasan_Bilgin;Initial Catalog=ApiYummyDb;Integrated Security=true;Encrypt=True;Trust Server Certificate=True");
            
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Chef> Chefs { get; set; }

        public DbSet<Contact> Contacts { get; set; }

        public DbSet<Feature> Features { get; set; }

        public DbSet<Image> Images { get; set; }

        public DbSet<Message> Messages { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Reservation> Reservations { get; set; }

        public DbSet<Service> Services { get; set; }

        public DbSet<Testimonial> Testimonials { get; set; }
    }
}

//apiContext olşuturuldu api ve tablolarda(entites) yapıldı ve package manager console ile amaç oluşturduğumuz tabloları sqle de oluşturmak(migration ile). package manager console  ekranında add-migration mig1 yazdık veritabanını bir nevi scripti çıktı diyebilibiliriz ve ardından  update-database diyerek veritabanında veritabanı oluşacaktır. ve bir değişiklik yapmak için kolon veri türünü değiştirdik mesela önce package manager console  ekranında add-migration mig2 sonra update-database ile veritabanınıda güncellemiş olduk
