using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kollokvium2
{
    internal class Booking
    {
        public Equipment Equipment { get; set; }
        public string ForemanName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public Booking(Equipment equipment, string foremanName, DateTime startDate, DateTime endDate)
        {
            Equipment = equipment;
            ForemanName = foremanName;
            StartDate = startDate;
            EndDate = endDate;
        }

        public string GetInfo()
        {
            return $"{Equipment.Type} {Equipment.Brand} | Прораб: {ForemanName} | С {StartDate.ToShortDateString()} по {EndDate.ToShortDateString()}";
        }
    }
}
