using Microsoft.EntityFrameworkCore;
using Younessidrissiagrnid.Data;
using Younessidrissiagrnid.Data;
using Younessidrissiagrnid.Models;
using Younessidrissiagrnid.Services;
using Younessidrissiagrnid.Services;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ILoanService, LoanService>();


// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!context.Authors.Any())
    {
        var author1 = new Author { Name = "Victor Hugo" };
        var author2 = new Author { Name = "Albert Camus" };
        context.Authors.AddRange(author1, author2);
        context.SaveChanges();

        var cat1 = new Category { Name = "Roman" };
        var cat2 = new Category { Name = "Essai" };
        context.Categories.AddRange(cat1, cat2);
        context.SaveChanges();

        context.Books.AddRange(
            new Book { Title = "Les Misérables", Isbn = "978-2-01-000001-1", Stock = 3, AuthorId = author1.Id, CategoryId = cat1.Id },
            new Book { Title = "L'Étranger", Isbn = "978-2-01-000002-2", Stock = 2, AuthorId = author2.Id, CategoryId = cat1.Id },
            new Book { Title = "Le Mythe de Sisyphe", Isbn = "978-2-01-000003-3", Stock = 1, AuthorId = author2.Id, CategoryId = cat2.Id }
        );
        context.SaveChanges();
    }
    var admin = context.Members.FirstOrDefault(m => m.Email == "admin@bibliotheque.com");
    if (admin == null)
    {
        context.Members.Add(new Member
        {
            FullName = "Administrateur",
            Email = "admin@bibliotheque.com",
            PasswordHash = Younessidrissiagrnid.Services.PasswordHasher.Hash("admin123"),
            RegistrationDate = DateTime.Now,
            IsActive = true,
            IsAdmin = true
        });
        context.SaveChanges();
    }
}
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
