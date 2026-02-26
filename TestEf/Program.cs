using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoEF;

namespace TestEf
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EITDatasDbContext db = new EITDatasDbContext();
            Console.Write(db.PatientDiagnosis.Count());
            Console.ReadKey();
        }
    }
}
