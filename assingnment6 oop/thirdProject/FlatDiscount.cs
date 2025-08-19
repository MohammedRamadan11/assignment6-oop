using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assingnment6_oop.thirdProject
{
    internal class FlatDiscount : Discount
    {
        private decimal flatAmount;
        public FlatDiscount(decimal amount)
        {
            flatAmount = amount;
            Name = "Flat Discount";
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return flatAmount * Math.Min(quantity, 1);
        }



    }
}
