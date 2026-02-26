using DemoEF.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF.Utils
{
    public class Utils
    {
        public static void CopyPropertiesValue<T>(T source, T destination)
        {
            foreach (var property in source.GetType().GetProperties())
            {
                var value = property.GetValue(source);
                if (value != null)
                {
                    property.SetValue(destination, value);
                }
            }
        }
    }
}
