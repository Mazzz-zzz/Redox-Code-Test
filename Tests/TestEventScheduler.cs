using System;
using System.IO;
using System.Threading.Tasks;
using Redox_Code_Test.Data;
using Redox_Code_Test.Models;
using Redox_Code_Test.Services;


namespace Redox_Code_Test.Tests
{
    public class TestEventScheduler
    {
        public static void RunTests()
        {
            // Use a test database file
            var testDbPath = Path.Combine(AppContext.BaseDirectory, "test_events.db");
            if (File.Exists(testDbPath)) File.Delete(testDbPath);

            var store = new EventSqliteStore(testDbPath);
            var scheduler = new EventScheduler(store);
            var time1 = DateTime.Now.AddDays(1).Date.AddHours(4);
            var time2 = DateTime.Now.AddDays(1).Date.AddHours(11);

            // Test scheduling
            scheduler.ScheduleEvent(new Event { Name = "Meeting", Location = "Room A", DateTimeUtc = time1 });
            scheduler.ScheduleEvent(new Event { Name = "Lunch", Location = "Cafeteria", DateTimeUtc = time2 });
            //should have two upcoming events
            Test("Schedule events", scheduler.GetUpcomingEvents().Count == 2);

            // Test conflict detection - schedule event with same time as time1
            try { scheduler.ScheduleEvent(new Event { Name = "ConflictEvent", Location = "Room B", DateTimeUtc = time1 }); Test("Conflict detection", false); }
            catch { Test("Conflict detection", true); }

            // Test cancel
            scheduler.CancelEvent("Meeting");
            //should have one event when we cancel meeting
            Test("Cancel event", scheduler.GetUpcomingEvents().Count == 1);
            //should still have one event when we create a new instance of eventscheduler with same store
            var scheduler2 = new EventScheduler(new EventSqliteStore(testDbPath));
            Test("Cancel persisted", scheduler2.GetUpcomingEvents().Count == 1);

            // Test ACID with concurrent schedulers
            var acidDbPath = Path.Combine(AppContext.BaseDirectory, "acid_test.db");
            if (File.Exists(acidDbPath)) File.Delete(acidDbPath);
            var s1 = new EventScheduler(new EventSqliteStore(acidDbPath));
            var s2 = new EventScheduler(new EventSqliteStore(acidDbPath));
            var sameTime = DateTime.UtcNow.AddDays(5);

            int succeeded = 0, failed = 0;
            var t1 = Task.Run(() => {
                try { s1.ScheduleEvent(new Event { Name = "S1", Location = "A", DateTimeUtc = sameTime }); succeeded++; }
                catch { failed++; }
            });
            var t2 = Task.Run(() => {
                try { s2.ScheduleEvent(new Event { Name = "S2", Location = "B", DateTimeUtc = sameTime }); succeeded++; }
                catch { failed++; }
            });
            Task.WaitAll(t1, t2);
            var finalCount = new EventScheduler(new EventSqliteStore(acidDbPath)).GetUpcomingEvents().Count;
            Test("ACID concurrent (exactly 1 wins)", succeeded == 1 && failed == 1 && finalCount == 1);

            Console.WriteLine("\nDone.");
        }

        static void Test(string name, bool passed) =>
            Console.WriteLine($"{(passed ? "pass" : "fail")} {name}");
    }
}
