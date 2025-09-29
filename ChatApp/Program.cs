using Microsoft.EntityFrameworkCore;
using Serilog;
using ChatApp.Data;
using ChatApp.Models;


var builder = WebApplication.CreateBuilder(args);


Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Створити БД при запуску
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    
    SeedTestData(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();

void SeedTestData(AppDbContext db)
{
    if (db.Users.Any()) return; 
    
    var user1 = new User { FirstName = "Ivan", LastName = "Petrov", Email = "ivan@example.com", Password = "123456", Photo = "ivan.jpg" };
    var user2 = new User { FirstName = "Olga", LastName = "Shevchenko", Email = "olga@example.com", Password = "654321", Photo = "olga.jpg" };
    var user3 = new User { FirstName = "Taras", LastName = "Kozak", Email = "taras@example.com", Password = "qwerty", Photo = "taras.jpg" };

    db.Users.AddRange(user1, user2, user3);
    db.SaveChanges();
    
    var group1 = new Group { Name = "Developers", Picture = "dev.png" };
    var group2 = new Group { Name = "Designers", Picture = "design.png" };

    db.Groups.AddRange(group1, group2);
    db.SaveChanges();
    
    var gr1 = new GroupRelation { UserId = user1.Id, GroupId = group1.Id, UserStatus = "active" };
    var gr2 = new GroupRelation { UserId = user2.Id, GroupId = group1.Id, UserStatus = "active" };
    var gr3 = new GroupRelation { UserId = user3.Id, GroupId = group2.Id, UserStatus = "active" };

    db.GroupRelations.AddRange(gr1, gr2, gr3);
    db.SaveChanges();
    
    var msg1 = new Message
    {
        Text = "Привіт, команда!",
        Date = DateTime.UtcNow,
        Picture = null,
        UserSenderId = user1.Id,
        GroupId = group1.Id
    };

    db.Messages.Add(msg1);
    db.SaveChanges();
    
    var gmsg1 = new GMessage
    {
        MessageId = msg1.Id,
        GroupId = group1.Id
    };

    db.GMessages.Add(gmsg1);
    db.SaveChanges();
    
    var privateMsg = new Message
    {
        Text = "Привіт, як справи?",
        Date = DateTime.UtcNow,
        Picture = null,
        UserSenderId = user2.Id,
        ReceiverId = user3.Id
    };

    db.Messages.Add(privateMsg);
    db.SaveChanges();

    var umsg = new UMessage
    {
        MessageId = privateMsg.Id,
        UserReceivedId = user3.Id
    };

    db.UMessages.Add(umsg);
    db.SaveChanges();
}
