using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assingnment6_oop.thirdProject
{
    internal abstract class User
    {
        public string? Name { get; set; }
        public abstract Discount GetDiscount();

    }
}
