using CustomerSession;
using CustomerSession.Entities;

using var context = new AppDbContext();

DbSeeder.Seed(context);

Console.WriteLine("Database seeded!");
