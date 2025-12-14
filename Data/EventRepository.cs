using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Redox_Code_Test.Models;

namespace Redox_Code_Test.Data
{
    //EF Core context for SQLite - creates tables and indexes automatically from Event model
    public class EventDbContext : DbContext
    {
        public DbSet<Event> Events { get; set; }
        private readonly string _dbPath;

        public EventDbContext(string dbPath)
        {
            _dbPath = dbPath;
            //creates DB and tables if they don't exist
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite($"Data Source={_dbPath}");
    }

    //data access layer - all DB operations go through here
    public class EventSqliteStore
    {
        private readonly string _dbPath;

        public EventSqliteStore(string dbPath)
        {
            _dbPath = dbPath;
            //trigger DB creation on startup
            using var db = new EventDbContext(dbPath);
        }

        //O(log n) insert - uses  index on DateTimeUtc for uniqueness check
        public void Insert(Event e)
        {
            using var db = new EventDbContext(_dbPath);
            db.Events.Add(new Event
            {
                Name = e.Name,
                Location = e.Location,
                DateTimeUtc = e.DateTimeUtc.ToUniversalTime()
            });
            db.SaveChanges();
        }

        //O(log n) delete - uses index on Name, deletes ALL events with matching name
        //ExecuteDelete runs SQL directly without loading entities into memory
        // deletes ALL by name. (we should implement deleteByID if we want to delete single events)
        public int DeleteByName(string name)
        {
            using var db = new EventDbContext(_dbPath);
            return db.Events.Where(e => e.Name == name).ExecuteDelete();
        }

        //O(log n + k) where k is number of results - uses index on DateTimeUtc
        public List<Event> GetUpcoming()
        {
            using var db = new EventDbContext(_dbPath);
            return db.Events
                .Where(e => e.DateTimeUtc > DateTime.UtcNow)
                .OrderBy(e => e.DateTimeUtc)
                .ToList();
        }
    }
}
