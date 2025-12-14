using Microsoft.EntityFrameworkCore;
using Redox_Code_Test.Data;
using Redox_Code_Test.Models;
using System;
using System.Collections.Generic;


namespace Redox_Code_Test.Services
{
    //ideally restrict to a singleton later to ensure that multiple instances are not created
    public class EventScheduler

    {
        //private List<Event> _events = new List<Event>();
        //Ensure we use a hashset for O(1) time complexity instead of O(n) for lookup
        //the disadvantage is we have O(2n) instead of O(n) space complexity (store same list twice)
        //private HashSet<DateTime> _bookedTimes = new HashSet<DateTime>();

        //no need for hashset or even an event schema if we are purely using SQLite
        private readonly EventSqliteStore _store;


        

        // NEW: pass store in (console app will create it)
        public EventScheduler(EventSqliteStore store)
        {
            _store = store;
            //LoadPersistant(); // now loads from SQLite
        }



        public void ScheduleEvent(Event e)
        {
            try
            {
                _store.Insert(e);
            }
            catch (DbUpdateException)
            {
                throw new InvalidOperationException("Time already booked.");
            }
        }
        //cancel ALL events with the name
        public int CancelEvent(string name)
        {
            return _store.DeleteByName(name);
        }
        public List<Event> GetUpcomingEvents()
        {
            return _store.GetUpcoming();
        }
    }
}