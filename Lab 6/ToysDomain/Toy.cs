using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_6.ToysDomain
{
    public abstract class Toy : IComparable<Toy>
    {
        public string Name { get; }
        public decimal Price { get; }
        public int MinAge { get; }
        public int MaxAge { get; }

        protected Toy(string name, decimal price, int minAge, int maxAge)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Назва іграшки не може бути порожньою.", nameof(name));

            if (price < 0)
                throw new ArgumentException("Вартість не може бути від’ємною.", nameof(price));

            if (minAge < 0 || maxAge < 0)
                throw new ArgumentException("Вік не може бути від’ємним.");

            if (minAge > maxAge)
                throw new ArgumentException("Мінімальний вік не може бути більшим за максимальний.");

            Name = name;
            Price = price;
            MinAge = minAge;
            MaxAge = maxAge;
        }

        // За замовчуванням порівнюємо за ціною
        public int CompareTo(Toy other)
        {
            if (other == null) return 1;
            return Price.CompareTo(other.Price);
        }

        public override string ToString()
        {
            return $"{Name} ({Price} грн) [{MinAge}-{MaxAge}]";
        }
    }
}
