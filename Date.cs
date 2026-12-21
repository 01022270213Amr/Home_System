using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home_System
{
    public class Date
    {
        public List<int> DayList()
        {
            return Enumerable.Range(1, DateTime.Now.Day).ToList();
        }

        public List<int> MonthList()
        {
            return Enumerable.Range(1, DateTime.Now.Month).ToList();
        }

        public List<int> yearList() 
        {
            const int startYear = 1999;
            return Enumerable.Range(startYear, DateTime.Now.Year - startYear + 1).ToList();
        }

        public List<int> HouerList() 
        {
            return Enumerable.Range(0,12).Select(h => h == 0 ? 12 : h).ToList();
        }

        public List<string> MintesList()
        {
            return Enumerable.Range(0, 60).Select(m => m.ToString("00")).ToList();
        }

        public List<string> TTList() 
        {
            return new List<string> { "AM", "PM" };
        }
    }
}
