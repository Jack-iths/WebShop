using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop.ProductData
{
    public class Electronics : Product 
    {
        public int WarrantyYears;
        public override string ProductInformation()
        {
            return $"{Name} is made by {Brand} costs {Price} and has {WarrantyYears} of warranty.";
        }

    }
}
