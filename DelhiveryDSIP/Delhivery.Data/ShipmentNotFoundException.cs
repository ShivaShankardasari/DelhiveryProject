using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delhivery.Data
{
    public class ShipmentNotFoundException: Exception
    {
        public ShipmentNotFoundException(string message)
            : base(message)
        {

        }
    }
}
