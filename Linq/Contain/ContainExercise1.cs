using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq.Contain
{
    public class ContainExercise1
    {
        public bool IsAppointmentDateAvailable(DateTime date, IEnumerable<DateTime> existingAppointmentDates)
        {
            //TODO your code goes here
            return !existingAppointmentDates.Contains(date); // validasi mendaftarkan tanggal yang sama 
        }
    }
}
