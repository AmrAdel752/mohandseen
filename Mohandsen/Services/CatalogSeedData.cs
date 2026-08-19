using Microsoft.EntityFrameworkCore;
using Mohandsen.Data;
using Mohandsen.Models;

namespace Mohandsen.Services
{
    /// <summary>
    /// Seeds the product catalog from the legacy hard-coded homepage cards so the
    /// database-driven catalog (Phase 5) ships with the same demo content instead of an empty grid.
    /// Runs only in Development or when SeedDemoData=true, and only if the catalog is empty.
    /// </summary>
    public static class CatalogSeedData
    {
        public static async Task SeedAsync(IServiceProvider services, IWebHostEnvironment environment, IConfiguration configuration)
        {
            var seedEnabled = environment.IsDevelopment() || configuration.GetValue<bool>("SeedDemoData");
            if (!seedEnabled)
            {
                return;
            }

            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (await context.Categories.AnyAsync() || await context.Products.AnyAsync())
            {
                return;
            }

            var steel = new Category { Name = "حديد ومعادن", IconClass = "fa-solid fa-industry", SortOrder = 1, Description = "حديد تسليح وإضافات معدنية للخرسانة" };
            var cement = new Category { Name = "أسمنت", IconClass = "fa-solid fa-cubes-stacked", SortOrder = 2, Description = "أسمنت سايب ومعبأ بجميع الأنواع" };
            var concrete = new Category { Name = "خرسانة جاهزة", IconClass = "fa-solid fa-truck-ramp-box", SortOrder = 3, Description = "خرسانة جاهزة لكل عناصر المبنى" };
            var blocks = new Category { Name = "طوب وبلوك", IconClass = "fa-solid fa-border-all", SortOrder = 4, Description = "طوب أحمر وبلوك أسمنتي بجميع المقاسات" };
            var tiles = new Category { Name = "بلاط وإنترلوك", IconClass = "fa-solid fa-grip", SortOrder = 5, Description = "بلاط أرضيات وإنترلوك للطرق والأرصفة" };
            var sand = new Category { Name = "رمل ومواد خام", IconClass = "fa-solid fa-mound", SortOrder = 6, Description = "رمل خشن وحرش لأعمال البناء والتشطيب" };
            var electric = new Category { Name = "مواد كهربائية", IconClass = "fa-solid fa-bolt", SortOrder = 7, Description = "لوحات توزيع، إضاءة، وحلول طاقة شمسية" };

            context.Categories.AddRange(steel, cement, concrete, blocks, tiles, sand, electric);

            var products = new List<Product>
            {
                new()
                {
                    Name = "حديد تسليح",
                    Category = steel,
                    Unit = "طن",
                    Price = 32000,
                    Tags = "عز, المصريين, العتال",
                    Description = "حديد تسليح مصري معتمد بجميع الأقطار، مناسب للأساسات والأعمدة والأسقف.",
                    ImagePath = "/img/1.webp",
                    IsFeatured = true
                },
                new()
                {
                    Name = "أسمنت سايب",
                    Category = cement,
                    Unit = "طن",
                    Price = 3400,
                    Tags = "أسمنت السويس, بني سويف, السويدي",
                    Description = "أسمنت سايب بورتلاندي عادي، توريد بالجملة لمواقع البناء الكبيرة.",
                    ImagePath = "/img/2.webp",
                    IsFeatured = true
                },
                new()
                {
                    Name = "أسمنت معبأ",
                    Category = cement,
                    Unit = "شيكارة",
                    Price = 175,
                    Tags = "أسمنت السويس, شكاير أسمنت, شيكارة",
                    Description = "أسمنت معبأ في شكاير 50 كجم، مناسب لأعمال التشطيب والمقاولات الصغيرة.",
                    ImagePath = "/img/3.webp"
                },
                new()
                {
                    Name = "خرسانة جاهزة",
                    Category = concrete,
                    Unit = "م³",
                    Price = 2200,
                    Tags = "قواعد, أعمدة, بلاطات",
                    Description = "خرسانة جاهزة بمقاومات مختلفة حسب عنصر الصب، توريد بالميكسر.",
                    ImagePath = "/img/4.webp",
                    IsFeatured = true
                },
                new()
                {
                    Name = "طوب أحمر طفلي مفرغ",
                    Category = blocks,
                    Unit = "ألف طوبة",
                    Price = 2600,
                    Tags = "طوب أحمر مفرغ, مقاس عادي, مقاس دوبل",
                    Description = "طوب أحمر طفلي مفرغ عالي الجودة لحوائط المباني السكنية والإدارية.",
                    ImagePath = "/img/5.webp"
                },
                new()
                {
                    Name = "طوب أسمنتي مصمت",
                    Category = blocks,
                    Unit = "ألف طوبة",
                    Price = 3100,
                    Tags = "نص آلي, آلي, أسمنتي مصمت",
                    Description = "طوب أسمنتي مصمت يتحمل أحمال أعلى، مناسب للحوائط الحاملة والأسوار.",
                    ImagePath = "/img/6.webp"
                },
                new()
                {
                    Name = "بلوك أسمنتي مفرغ",
                    Category = blocks,
                    Unit = "ألف بلوكة",
                    Price = 2900,
                    Tags = "نص آلي, آلي, أسمنتي مفرغ",
                    Description = "بلوك أسمنتي مفرغ خفيف الوزن يسرّع تنفيذ الحوائط الخارجية والداخلية.",
                    ImagePath = "/img/7.webp"
                },
                new()
                {
                    Name = "بلاط موزايكو",
                    Category = tiles,
                    Unit = "م²",
                    Price = 140,
                    Tags = "بلاط حصوة, بلاط أسمنتي, موزايكو",
                    Description = "بلاط موزايكو بتشكيلة ألوان وأحجام متعددة للأرضيات الداخلية.",
                    ImagePath = "/img/8.webp"
                },
                new()
                {
                    Name = "بلاط انترلوك",
                    Category = tiles,
                    Unit = "م²",
                    Price = 160,
                    Tags = "انترلوك, بلاط رصيف, خرساني متداخل",
                    Description = "بلاط إنترلوك خرساني عالي المقاومة للطرق الداخلية والأرصفة والحدائق.",
                    ImagePath = "/img/9.webp"
                },
                new()
                {
                    Name = "ألياف حديدية للخرسانة",
                    Category = steel,
                    Unit = "كجم",
                    Price = 65,
                    Tags = "إضافات خرسانية, استيل فايبر",
                    Description = "ألياف حديدية تضاف للخرسانة لتحسين مقاومة الشد ومنع التشققات.",
                    ImagePath = "/img/10.webp"
                },
                new()
                {
                    Name = "رمل",
                    Category = sand,
                    Unit = "م³",
                    Price = 350,
                    Tags = "رمل خشن, رمل حرش",
                    Description = "رمل بناء بأنواعه للاستخدام في الخرسانة والمباني والتشطيبات.",
                    ImagePath = "/img/11.webp"
                },
                new()
                {
                    Name = "مواد كهربائية",
                    Category = electric,
                    Unit = "طلب",
                    Price = 0,
                    Tags = "لوحات توزيع, إضاءة, طاقة شمسية",
                    Description = "مستلزمات كهربائية متكاملة من لوحات التوزيع للإضاءة وحلول الطاقة الشمسية.",
                    ImagePath = "/img/12.webp"
                }
            };

            context.Products.AddRange(products);
            await context.SaveChangesAsync();
        }
    }
}
