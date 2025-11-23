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
        private List<AuditLog> _pendingAuditLogs = new List<AuditLog>();
        private bool _isSavingAuditLogs = false;

        // Synchronous version
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            if (_isSavingAuditLogs)
                return base.SavingChanges(eventData, result);

            CollectAuditLogs(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        // Async version
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (_isSavingAuditLogs)
                return base.SavingChangesAsync(eventData, result, cancellationToken);

            CollectAuditLogs(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        // Synchronous SavedChanges
        public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
        {
            SaveAuditLogsSync(eventData.Context);
            return base.SavedChanges(eventData, result);
        }

        // Async SavedChanges
        public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            await SaveAuditLogsAsync(eventData.Context, cancellationToken);
            return await base.SavedChangesAsync(eventData, result, cancellationToken);
        }

        private void CollectAuditLogs(DbContext context)
        {
            _pendingAuditLogs.Clear();

            foreach (var entry in context.ChangeTracker.Entries())
            {
                if (entry.Entity is AuditLog)
                    continue;

                if (entry.State == EntityState.Added || entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
                {
                    _pendingAuditLogs.Add(new AuditLog
                    {
                        TableName = entry.Entity.GetType().Name,
                        Action = entry.State.ToString(),
                        EntityKey = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue?.ToString(),
                        Changes = entry.State == EntityState.Modified ? 
                            string.Join(", ", entry.Properties.Where(p => p.IsModified)
                                .Select(p => $"{p.Metadata.Name}: {p.OriginalValue} -> {p.CurrentValue}")) : null,
                        Date = DateTime.UtcNow
                    });
                }
            }
        }

        private void SaveAuditLogsSync(DbContext context)
        {
            if (_pendingAuditLogs.Count > 0 && !_isSavingAuditLogs)
            {
                var movieContext = context as MovieApplicationContext;
                if (movieContext != null)
                {
                    try
                    {
                        _isSavingAuditLogs = true;
                        // Save each audit log individually to get proper auto-increment IDs
                        foreach (var auditLog in _pendingAuditLogs)
                        {
                            movieContext.AuditLog.Add(auditLog);
                            movieContext.SaveChanges();
                        }
                    }
                    finally
                    {
                        _isSavingAuditLogs = false;
                        _pendingAuditLogs.Clear();
                    }
                }
            }
        }

        private async Task SaveAuditLogsAsync(DbContext context, CancellationToken cancellationToken)
        {
            if (_pendingAuditLogs.Count > 0 && !_isSavingAuditLogs)
            {
                var movieContext = context as MovieApplicationContext;
                if (movieContext != null)
                {
                    try
                    {
                        _isSavingAuditLogs = true;
                        // Save each audit log individually to get proper auto-increment IDs
                        foreach (var auditLog in _pendingAuditLogs)
                        {
                            movieContext.AuditLog.Add(auditLog);
                            await movieContext.SaveChangesAsync(cancellationToken);
                        }
                    }
                    finally
                    {
                        _isSavingAuditLogs = false;
                        _pendingAuditLogs.Clear();
                    }
                }
            }
        }
    }

    public class MovieApplicationContext : DbContext
    {
        private readonly AuditLogInterceptor _auditInterceptor;

        public MovieApplicationContext(DbContextOptions<MovieApplicationContext> options, AuditLogInterceptor auditInterceptor = null)
            : base(options)
        {
            // Use provided interceptor or create a new one (for migrations/seeding)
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
