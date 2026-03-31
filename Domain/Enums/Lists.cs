using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingERP.Domain.Enums
{
    public enum ProductCategory
    {
        Shirt = 1,
        TShirt = 2,
        Jeans = 3,
        Kurta = 4,
        Hoodie = 5,
        Trouser = 6,
        Sweatshirts = 7
    }

    public enum GenderType
    {
        Men = 1,
        Women = 2,
        Unisex = 3
    }

    //public enum ProductSize
    //{
    //    S = 1,
    //    M = 2,
    //    L = 3,
    //    XL = 4,
    //    XXL = 5,
    //    _28 = 6,
    //    _30 = 7,
    //    _32 = 8,
    //    _34 = 9,
    //    _36 = 10,
    //    _38 = 11,
    //    _40 = 12,
    //    _42 = 13
    //}



    public enum ProductSize
    {
        Unknown = 0,   // ✅ ADD THIS
        S = 1,
        M = 2,
        L = 3,
        XL = 4,
        XXL = 5,
        _28 = 6,
        _30 = 7,
        _32 = 8,
        _34 = 9,
        _36 = 10,
        _38 = 11,
        _40 = 12,
        _42 = 13
    }


    public enum Status
    {
        Active = 1,
        Inactive = 2,
        LowStock = 3
    }
}
