using Lab_6.ToysDomain.ToysDomain;
using Lab_6.ToysDomain;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace Lab_6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ToyInventory _inventory = new ToyInventory();
        private ObservableCollection<Toy> _viewItems = new ObservableCollection<Toy>();
        public MainWindow()
        {
            InitializeComponent();

            _inventory.Add(new SoftToy("Ведмедик", 250m, 3, 10, "плюш"));
            _inventory.Add(new EducationalToy("Алфавіт", 180m, 4, 7, "літери"));
            _inventory.Add(new VehicleToy("Машинка", 120m, 2, 8, false));
            _inventory.Add(new VehicleToy("Гелікоптер", 400m, 5, 12, true));

            RefreshView();
            ToysGrid.DataContext = _viewItems;
        }

        private void RefreshView()
        {
            _viewItems.Clear();
            foreach (var t in _inventory.Toys)
                _viewItems.Add(t);
        }

        private void FilterButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int from = int.Parse(FromAgeTextBox.Text);
                int to = int.Parse(ToAgeTextBox.Text);

                var filtered = _inventory.FilterByAgeRange(from, to);
                _viewItems.Clear();
                foreach (var t in filtered)
                    _viewItems.Add(t);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowAllButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshView();
        }

        private void SortButton_Click(object sender, RoutedEventArgs e)
        {
            _inventory.Sort(); // за ціною
            RefreshView();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // для скорочення — просто додамо одну тестову
            var toy = new SoftToy("Нова іграшка", 99m, 3, 6, "бавовна");
            _inventory.Add(toy);
            RefreshView();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ToysGrid.SelectedItem is Toy toy)
            {
                _inventory.Remove(toy);
                RefreshView();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog
            {
                Filter = "JSON files|*.json|All files|*.*"
            };
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    _inventory.SaveToFile(dlg.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "JSON files|*.json|All files|*.*"
            };
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    _inventory.LoadFromFile(dlg.FileName);
                    RefreshView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}