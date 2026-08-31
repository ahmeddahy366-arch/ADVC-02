using System;
using System.Collections.Generic;
using System.Text;

namespace ADVC_02
{
    internal class Print_Reports
    {
       public static void PrintReport( List<Product>products,Action<Product> reportActio)
        {
            foreach(Product product in products)
            {
                reportActio(product);

            }
        }
    }
}
