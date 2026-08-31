using System;
using System.Collections.Generic;
using System.Text;

namespace ADVC_02
{
    #region Question3 

    internal class Transform_Products
    {
        public static List<string> TransformProducts(List<Product> products, Func<Product, string> Transform)
        {
            List<string> result = new List<string>();
            foreach (Product product in products)
            {
                result.Add(Transform(product));
            }
            return result;
        }
    }
}
    #endregion
