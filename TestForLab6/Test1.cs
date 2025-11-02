using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lab_6.ToysDomain.ToysDomain;
using Lab_6.ToysDomain;

namespace Lab_6.Tests
{
    [TestClass]
    public class ToyInventoryTests
    {
        [TestMethod]
        public void Add_Toy_AddedToList()
        {
            var inv = new ToyInventory();
            inv.Add(new SoftToy("Ведмедик", 200m, 3, 10, "плюш"));

            Assert.AreEqual(1, inv.Toys.Count);
            Assert.AreEqual("Ведмедик", inv.Toys[0].Name);
        }

        [TestMethod]
        public void FilterByAgeRange_ReturnsOnlySuitable()
        {
            var inv = new ToyInventory();
            inv.Add(new SoftToy("Ведмедик", 200m, 3, 10, "плюш"));
            inv.Add(new VehicleToy("Машинка", 150m, 5, 12, false));
            inv.Add(new EducationalToy("Алфавіт", 100m, 1, 4, "літери"));

            var filtered = inv.FilterByAgeRange(4, 6).ToList();
            // підходять 1: (3-10) і (5-12), але не (1-4)? 4-6 перетинається з 1-4 теж -> отже 3
            Assert.AreEqual(3, filtered.Count);
            // Перевіримо що відсортовано за ціною
            Assert.IsTrue(filtered[0].Price <= filtered[1].Price);
        }

        [TestMethod]
        public void Sort_Default_SortsByPrice()
        {
            var inv = new ToyInventory();
            inv.Add(new SoftToy("A", 300m, 3, 10, "плюш"));
            inv.Add(new SoftToy("B", 100m, 3, 10, "плюш"));
            inv.Add(new SoftToy("C", 200m, 3, 10, "плюш"));

            inv.Sort();

            Assert.AreEqual("B", inv.Toys[0].Name);
            Assert.AreEqual("C", inv.Toys[1].Name);
            Assert.AreEqual("A", inv.Toys[2].Name);
        }
    }
}
