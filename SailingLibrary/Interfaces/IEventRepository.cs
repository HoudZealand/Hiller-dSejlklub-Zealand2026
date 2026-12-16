using System;
using System.Collections.Generic;
using System.Text;

namespace SailingLibrary.Interfaces
{
    public interface IEventRepository
    {
        #region Properties
        public int Count { get; }
        #endregion Properties

        #region Methods
        public void AddEvent(IEvent theEvent);
        public void RemoveEvent(int id);
        public void UpdateEvent(int id, string? info, DateTime? startDate, DateTime? endDate);
        public List<IEvent> GetAll();
        public void PrintAll();
        public string ToString();
        #endregion Methods
    }
}
