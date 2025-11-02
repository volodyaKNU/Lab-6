using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_6.ToysDomain
{
    public class ToyNameComparer : IComparer<Toy>
    {
        public int Compare(Toy x, Toy y)
        {
            return string.Compare(x?.Name, y?.Name, System.StringComparison.CurrentCulture);
        }
    }

    public class ToyAgeRangeComparer : IComparer<Toy>
    {
        public int Compare(Toy x, Toy y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            int cmp = x.MinAge.CompareTo(y.MinAge);
            if (cmp != 0) return cmp;
            return x.MaxAge.CompareTo(y.MaxAge);
        }
    }
}
