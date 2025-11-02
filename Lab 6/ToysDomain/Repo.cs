using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_6.ToysDomain
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text.Json;

    namespace ToysDomain
    {
        public class ToyInventory
        {
            private readonly List<Toy> _toys = new List<Toy>();

            public IReadOnlyList<Toy> Toys => _toys;

            public void Add(Toy toy)
            {
                if (toy == null) throw new ArgumentNullException(nameof(toy));
                _toys.Add(toy);
            }

            public bool Remove(Toy toy)
            {
                return _toys.Remove(toy);
            }

            public IEnumerable<Toy> FilterByAgeRange(int fromAge, int toAge)
            {
                if (fromAge < 0 || toAge < 0) throw new ArgumentException("Вік не може бути від’ємним.");
                if (fromAge > toAge) throw new ArgumentException("Невірний діапазон віку.");

                // Іграшка підходить, якщо її діапазон перекриває [fromAge, toAge]
                return _toys
                    .Where(t => t.MinAge <= toAge && t.MaxAge >= fromAge)
                    .OrderBy(t => t.Price)
                    .ToList();
            }

            public void Sort(IComparer<Toy> comparer = null)
            {
                if (comparer == null)
                    _toys.Sort();         // Використає IComparable<Toy> — тобто за ціною
                else
                    _toys.Sort(comparer); // Кастом
            }

            public void SaveToFile(string path)
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    // Щоб серіалізувались похідні типи
                    IncludeFields = false
                };

                // Щоб зберегти тип, збережемо обгортку
                var data = _toys.Select(t => new SerializableToy(t)).ToList();
                var json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(path, json);
            }

            public void LoadFromFile(string path)
            {
                if (!File.Exists(path))
                    throw new FileNotFoundException("Файл не знайдено.", path);

                var json = File.ReadAllText(path);
                var data = JsonSerializer.Deserialize<List<SerializableToy>>(json);
                _toys.Clear();
                if (data != null)
                {
                    foreach (var st in data)
                    {
                        _toys.Add(st.ToToy());
                    }
                }
            }

            // Допоміжний клас для поліморфної серіалізації
            private class SerializableToy
            {
                public string Type { get; set; }
                public string Name { get; set; }
                public decimal Price { get; set; }
                public int MinAge { get; set; }
                public int MaxAge { get; set; }
                public string Material { get; set; }
                public string Subject { get; set; }
                public bool IsRemoteControlled { get; set; }

                public SerializableToy() { }

                public SerializableToy(Toy toy)
                {
                    switch (toy)
                    {
                        case SoftToy s:
                            Type = nameof(SoftToy);
                            Name = s.Name;
                            Price = s.Price;
                            MinAge = s.MinAge;
                            MaxAge = s.MaxAge;
                            Material = s.Material;
                            break;
                        case EducationalToy e:
                            Type = nameof(EducationalToy);
                            Name = e.Name;
                            Price = e.Price;
                            MinAge = e.MinAge;
                            MaxAge = e.MaxAge;
                            Subject = e.Subject;
                            break;
                        case VehicleToy v:
                            Type = nameof(VehicleToy);
                            Name = v.Name;
                            Price = v.Price;
                            MinAge = v.MinAge;
                            MaxAge = v.MaxAge;
                            IsRemoteControlled = v.IsRemoteControlled;
                            break;
                        default:
                            throw new NotSupportedException("Невідомий тип іграшки.");
                    }
                }

                public Toy ToToy()
                {
                    return Type switch
                    {
                        nameof(SoftToy) => new SoftToy(Name, Price, MinAge, MaxAge, Material),
                        nameof(EducationalToy) => new EducationalToy(Name, Price, MinAge, MaxAge, Subject),
                        nameof(VehicleToy) => new VehicleToy(Name, Price, MinAge, MaxAge, IsRemoteControlled),
                        _ => throw new NotSupportedException("Невідомий тип іграшки при читанні.")
                    };
                }
            }
        }
    }

}
