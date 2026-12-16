using SailingLibrary.Interfaces;
using SailingLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Services
{
    public class EventRepository : IEventRepository
    {
        #region Instance fields
        private Dictionary<int, IEvent> _events;
        #endregion
        #region properties
        public int Count { get { return _events.Count; } }
        #endregion
        #region constructor
        public EventRepository()
        {
            _events = new Dictionary<int, IEvent>();
        }
        #endregion
        #region methods
        public void AddEvent(IEvent theEvent)
        {
            if (_events.ContainsKey(theEvent.ID))
                throw new ArgumentException("Event already exists");
            _events.Add(theEvent.ID, theEvent);
        }
        public void RemoveEvent(int id)
        {
            if (_events.ContainsKey(id)) _events.Remove(id);
            else throw new ArgumentException("Event doesn't exist!");
        }
        
        public void UpdateEvent(int id, string? info, DateTime? startDate, DateTime? endDate)
        {
            if (!_events.ContainsKey(id)) throw new ArgumentException("Event doesn't exist!");

            if (info != null) _events[id].Info = info;
            if (startDate != null) _events[id].StartDate = (DateTime) startDate;
            if (endDate != null) _events[id].EndDate = (DateTime) endDate;
        }

        public void RegisterForEvent(int id, bool registered, int noOfPeople, IMember member, string? comment)
        {
            if (!_events.ContainsKey(id)) throw new ArgumentException("Event doesn't exist!");
            _events[id].Registrations.Add(new Registration(registered, noOfPeople, comment, member));
        }

        public void ViewAllRegistered(int id)
        {
            if (!_events.ContainsKey(id)) throw new ArgumentException("Event doesn't exist!");
            _events[id].PrintAllRegistered();
        }

        public List<IEvent> GetAll()
        {
            return _events.Values.ToList<IEvent>();
        }

        public void PrintAll()
        {
            foreach(IEvent e in _events.Values)
            {
                Console.WriteLine(e.ToString());
            }
        }

        public override string ToString()
        {
            string ret = $"Count: {Count},\nEvents:";
            if (Count == 0) ret += "\n| No events :(";
            else
            {
                foreach(IEvent e in _events.Values)
                {
                    ret += $"\n| {e.ToString()}";
                }
            }

            return ret;
        }
        #endregion
    }
}
