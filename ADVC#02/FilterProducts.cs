using System;
using System.Collections.Generic;
using System.Text;

namespace ADVC_02
{
    #region Question4

    internal class FilterProducts
    {
        public  static List<Product> FilterProduct( List<Product>products,Predicate<Product> filterr)
        {
            List<Product> productsList = new();
            foreach (Product product in products)
            {
                if (filterr(product))
                     productsList.Add(product);
            }
            return productsList;
        }
    }
}
    #endregion
