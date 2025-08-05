
using Microsoft.EntityFrameworkCore;
using ProductAPI.Data;
using ProductAPI.Models;
using System;

namespace ProductAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddRazorPages();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();
            app.MapRazorPages();


            // SEEDING START
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                if (!context.Products.Any())
                {
                    context.Products.AddRange(new List<Products>
                    {
                        new Products { Name = "Wireless Earbuds", Description = "Noise-cancelling Bluetooth earbuds with charging case", Price = 39.99M, Promo = "20% Off Deal" },
                        new Products { Name = "Smart Watch", Description = "Fitness tracker with heart rate monitor and step counter", Price = 59.95M, Promo = "Limited Time Offer" },
                        new Products { Name = "Gaming Mouse", Description = "RGB ergonomic gaming mouse with 7 programmable buttons", Price = 29.99M, Promo = "Flash Sale" },
                        new Products { Name = "4K HDMI Cable", Description = "6ft braided 4K UHD HDMI cable", Price = 8.99M, Promo = "Buy 1 Get 1" },
                        new Products { Name = "Portable SSD 1TB", Description = "High-speed USB-C portable solid state drive", Price = 99.99M, Promo = "Today Only" },
                        new Products { Name = "Laptop Stand", Description = "Adjustable aluminum laptop riser for desk", Price = 24.49M, Promo = "Back to School Deal" },
                        new Products { Name = "USB-C Hub", Description = "6-in-1 USB-C hub with HDMI, USB, and SD reader", Price = 34.99M, Promo = "Amazon's Choice" },
                        new Products { Name = "Bluetooth Speaker", Description = "Portable waterproof Bluetooth speaker with 12-hour playtime", Price = 44.90M, Promo = "Limited Stock" },
                        new Products { Name = "Mechanical Keyboard", Description = "RGB backlit mechanical keyboard with blue switches", Price = 49.99M, Promo = "Best Seller" },
                        new Products { Name = "Streaming Webcam", Description = "1080p USB webcam with built-in microphone and privacy cover", Price = 36.95M, Promo = "Save 15%" },
                        new Products { Name = "Ring Light", Description = "Selfie ring light with adjustable brightness for video calls", Price = 18.49M, Promo = "Daily Deal" },
                        new Products { Name = "Smart Plug", Description = "Wi-Fi smart plug with voice control (2-pack)", Price = 17.99M, Promo = "2 for 1" },
                        new Products { Name = "Air Fryer", Description = "Compact air fryer with temperature control and timer", Price = 64.99M, Promo = "Summer Sale" },
                        new Products { Name = "Electric Toothbrush", Description = "Rechargeable electric toothbrush with 3 modes", Price = 29.95M, Promo = "Prime Deal" },
                        new Products { Name = "Fitness Tracker", Description = "Waterproof fitness tracker with sleep monitoring", Price = 19.99M, Promo = "Trending Now" },
                        new Products { Name = "Smart Light Bulbs", Description = "Multicolor smart bulbs compatible with Alexa (4-pack)", Price = 23.99M, Promo = "Bundle Deal" },
                        new Products { Name = "Mini Projector", Description = "1080p portable mini projector with screen and remote", Price = 79.99M, Promo = "Deal of the Day" },
                        new Products { Name = "Wireless Charger", Description = "Fast wireless charging pad for iPhone and Android", Price = 15.99M, Promo = "Lightning Deal" },
                        new Products { Name = "Noise Cancelling Headphones", Description = "Over-ear wireless headphones with ANC and long battery life", Price = 129.00M, Promo = "Top Pick" },
                        new Products { Name = "Adjustable Dumbbells", Description = "Set of 2 adjustable dumbbells (5-25 lbs)", Price = 159.99M, Promo = "Home Gym Special" }
                    });

                    context.SaveChanges();
                }
            }
            // SEEDING END

            app.Run();



        }
    }
}
