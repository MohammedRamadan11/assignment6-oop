using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assingnment6_oop.thirdProject
{
    internal class PremiumUser : User
    {
        public override Discount GetDiscount() => new FlatDiscount(100);

    }
}
