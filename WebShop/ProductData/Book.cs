using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop.ProductData
{
    public class Book : Product
    {
        public string Author;
        public override string ProductInformation()
        {
            return $"The book {Name} is written by {Author} published by {Brand} and cost {Price} ";
        }

    }
}
