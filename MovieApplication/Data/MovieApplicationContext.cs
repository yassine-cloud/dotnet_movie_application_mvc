using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MovieApplication.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace MovieApplication.Data
{
    public class AuditLogInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            var context = eventData.Context;
            var auditLogs = new List<AuditLog>();

            foreach (var entry in context.ChangeTracker.Entries())
            {
                if (entry.State == EntityState.Added || entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
                {
                    auditLogs.Add(new AuditLog
                    {
                        TableName = entry.Entity.GetType().Name,
                        Action = entry.State.ToString(),
                        EntityKey = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue?.ToString(),
                        Changes = entry.State == EntityState.Modified ? string.Join(", ", entry.Properties.Where(p => p.IsModified).Select(p => $"{p.Metadata.Name}: {p.OriginalValue} -> {p.CurrentValue}")) : null,
                        Date = DateTime.UtcNow
                    });
                }
            }

            if (auditLogs.Count > 0)
            {
                context.Set<AuditLog>().AddRange(auditLogs);
            }

            return base.SavingChanges(eventData, result);
        }
    }

    public class MovieApplicationContext : DbContext
    {
        private readonly AuditLogInterceptor _auditInterceptor;

        public MovieApplicationContext(DbContextOptions<MovieApplicationContext> options, AuditLogInterceptor auditInterceptor = null)
            : base(options)
        {
            _auditInterceptor = auditInterceptor ?? new AuditLogInterceptor();
        }

        public DbSet<MovieApplication.Models.Customer> Customer { get; set; } = default!;
        public DbSet<MovieApplication.Models.Genre> Genre { get; set; } = default!;
        public DbSet<MovieApplication.Models.Movie> Movie { get; set; } = default!;
        public DbSet<MovieApplication.Models.AuditLog> AuditLog { get; set; } = default!;
        public DbSet<MovieApplication.Models.MembershipType> MembershipType { get; set; } = default!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.AddInterceptors(_auditInterceptor);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Genre>()
                .HasMany(g => g.Movies)
                .WithOne(m => m.Genre)
                .IsRequired();
            base.OnModelCreating(modelBuilder);
        }

        // Runtime JSON seeding method
        public static void SeedMoviesFromJsonIfEmpty(MovieApplicationContext context)
        {
            if (!context.Movie.Any())
            {
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Movies.Json");
                if (File.Exists(jsonPath))
                {
                    string movJson = File.ReadAllText(jsonPath);
                    List<Movie> movies = JsonSerializer.Deserialize<List<Movie>>(movJson);
                    if (movies != null)
                    {
                        context.Movie.AddRange(movies);
                        context.SaveChanges();
                    }
                }
            }
        }
    }
}
