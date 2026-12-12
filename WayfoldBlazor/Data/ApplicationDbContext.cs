using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Wayfold.Domain;

// Groups this class under the data part of your WayfoldBlazor project.
namespace WayfoldBlazor.Data
{
    // Inherits support for ApplicationUser accounts.
    // The options contain the database settings for this context.
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        // Each DbSet gives you access to records of one type.
        // In DbSet<Place> Places, Place is the class name.
        // Places is the property name you use in code, as in context.Places.
        public DbSet<Wayfold.Domain.Expense> Expense { get; set; } = default!;
        // Each DbSet gives you access to records of one type.
        // In DbSet<Place> Places, Place is the class name.
        // Places is the property name you use in code, as in context.Places.
        public DbSet<Wayfold.Domain.ItineraryItem> ItineraryItem { get; set; } = default!;
        // Each DbSet gives you access to records of one type.
        // In DbSet<Place> Places, Place is the class name.
        // Places is the property name you use in code, as in context.Places.
        public DbSet<Wayfold.Domain.ChecklistItem> ChecklistItem { get; set; } = default!;
        // Each DbSet gives you access to records of one type.
        // In DbSet<Place> Places, Place is the class name.
        // Places is the property name you use in code, as in context.Places.
        public DbSet<Wayfold.Domain.Day> Day { get; set; } = default!;
        // Each DbSet gives you access to records of one type.
        // In DbSet<Place> Places, Place is the class name.
        // Places is the property name you use in code, as in context.Places.
        public DbSet<Wayfold.Domain.Trip> Trip { get; set; } = default!;
        // Each DbSet gives you access to records of one type.
        // In DbSet<Place> Places, Place is the class name.
        // Places is the property name you use in code, as in context.Places.
        public DbSet<Place> Places { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Day> Days { get; set; }
        public DbSet<ChecklistItem> ChecklistItems { get; set; }
        public DbSet<ItineraryItem> ItineraryItems { get; set; }
        public DbSet<Expense> Expenses { get; set; }



        // EF Core calls this method when it builds the model.
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Keep the existing rules for user accounts.
            base.OnModelCreating(builder);
            // Store expense amounts with up to 18 digits total, including 2 after the decimal.
            builder.Entity<Expense>()
                .Property(expense => expense.Amount)
                .HasPrecision(18, 2);
            //I DONT KNOW WHY AI TOLD ME TO DO THIS
            // Read and save Trip records in the existing SQL table named Trips
            // Tell EF Core the exact table name for each class.
            builder.Entity<Trip>().ToTable("Trips");
            builder.Entity<Day>().ToTable("Days");
            builder.Entity<ChecklistItem>().ToTable("ChecklistItems");
            builder.Entity<ItineraryItem>().ToTable("ItineraryItems");
            builder.Entity<Expense>().ToTable("Expenses");


            // 1. Each day belongs to one trip. A trip can have many days.
            builder.Entity<Day>()
                .HasOne<Trip>()
                .WithMany()
                .HasForeignKey(day => day.TripId);

            // 2. Each checklist item belongs to one trip.
            builder.Entity<ChecklistItem>()
                .HasOne<Trip>()
                .WithMany()
                .HasForeignKey(item => item.TripId);

            // 3. Each trip belongs to one user. A user can own many trips.
            builder.Entity<Trip>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(trip => trip.UserId);

            // 4. Each activity is scheduled on one day.
            builder.Entity<ItineraryItem>()
                .HasOne<Day>()
                .WithMany()
                .HasForeignKey(item => item.DayId);

            // 5. Each activity visits one place. A place can be visited many times.
            builder.Entity<ItineraryItem>()
                .HasOne<Place>()
                .WithMany()
                .HasForeignKey(item => item.PlaceId);

            // 6. Each expense belongs to one trip.
            builder.Entity<Expense>()
                .HasOne<Trip>()
                .WithMany()
                .HasForeignKey(expense => expense.TripId);

            // 7. An expense can also link to an activity.
            // For a trip-wide expense, ItineraryItemId can be null.
            builder.Entity<Expense>()
                .HasOne<ItineraryItem>()
                .WithMany()
                .HasForeignKey(expense => expense.ItineraryItemId);
        } // End of OnModelCreating
    } // End of ApplicationDbContext
} // End of namespace