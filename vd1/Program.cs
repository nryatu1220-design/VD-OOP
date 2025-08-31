using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vd1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SinhVien sv = new SinhVien("Sv01","NTP");
            Console.WriteLine(sv.InThongTin());
        }
    }
}
