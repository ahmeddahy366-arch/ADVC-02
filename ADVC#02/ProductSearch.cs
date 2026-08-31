using System;
using System.Collections.Generic;
using System.Text;

namespace ADVC_02
{
    #region Question1
    internal class ProductSearch
    {
       public static List<Product> SearchProducts(List<Product> products, Func<Product,bool> filiter)
        {

            List<Product> result = new List<Product>();
            foreach (Product product in products)
            {
               if( filiter(product))
               result.Add(product);

            }
            return result;


        }
    }
}
#endregion
