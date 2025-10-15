using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDespachoPaquetes
{
    public class Package
    {
        public string ID { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public DateTime ArrivedAt { get; set; }

        public override string ToString()
        {
            return $"{ID} - {City}, {State}";
        }
    }

}
