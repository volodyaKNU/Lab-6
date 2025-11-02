using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_6.ToysDomain
{
    public class SoftToy : Toy
    {
        public string Material { get; }

        public SoftToy(string name, decimal price, int minAge, int maxAge, string material)
            : base(name, price, minAge, maxAge)
        {
            Material = material;
        }
    }

    public class EducationalToy : Toy
    {
        public string Subject { get; }

        public EducationalToy(string name, decimal price, int minAge, int maxAge, string subject)
            : base(name, price, minAge, maxAge)
        {
            Subject = subject;
        }
    }

    public class VehicleToy : Toy
    {
        public bool IsRemoteControlled { get; }

        public VehicleToy(string name, decimal price, int minAge, int maxAge, bool isRemoteControlled)
            : base(name, price, minAge, maxAge)
        {
            IsRemoteControlled = isRemoteControlled;
        }
    }

}
