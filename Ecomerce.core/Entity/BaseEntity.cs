  using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerce.core.Entity
{
    public  class BaseEntity <T> 
    {
        public T id { get; set; }
    }
}
