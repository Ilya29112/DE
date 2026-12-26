using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using WpfApp1.Models;

namespace WpfApp1
{
    public partial class ProductsWindow : Window
    {
        private List<Tovar> _all = new();
        private bool _ready = false;

        public ProductsWindow()
        {
            InitializeComponent();

            authTextBlock.Text = AppState.DisplayName;

            filterPanel.Visibility = AppState.CanSearch ? Visibility.Visible : Visibility.Collapsed;
            addButton.Visibility = AppState.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            usersButton.Visibility = AppState.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            rolesButton.Visibility = AppState.IsAdmin ? Visibility.Visible : Visibility.Collapsed;

            if (AppState.CanSearch)
                LoadProviders();

            LoadProducts();

            _ready = true;
            ApplyFilters();
        }

        private void LoadProviders()
        {
            try
            {
                using var db = new sshopContext();
                var providers = db.ProviderOrders.OrderBy(x => x.ProviderName).ToList();

                providers.Insert(0, new ProviderOrder { Idprovider = 0, ProviderName = "Все поставщики" });

                providerComboBox.ItemsSource = providers;
                providerComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(DbHelper.Describe(ex));
            }
        }

        private void LoadProducts()
        {
            try
            {
                using var db = new sshopContext();
                _all = db.Tovars
                    .Include(x => x.Category)
                    .Include(x => x.Manufacturer)
                    .Include(x => x.Provider)
                    .AsNoTracking()
                    .OrderBy(x => x.Idtovar)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(DbHelper.Describe(ex));
            }
        }

        private void ApplyFilters()
        {
            if (!_ready) return;

            IEnumerable<Tovar> query = _all;

            if (AppState.CanSearch)
            {
                string text = searchBox.Text.Trim();
                if (text.Length > 0)
                {
                    var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    query = query.Where(t =>
                    {
                        var fields = GetTextFields(t);
                        return words.All(w => fields.Any(f => f.Contains(w, StringComparison.OrdinalIgnoreCase)));
                    });
                }

                if (providerComboBox.SelectedValue is int providerId && providerId != 0)
                    query = query.Where(t => t.ProviderId == providerId);

                switch (sortComboBox.SelectedIndex)
                {
                    case 1:
                        query = query.OrderBy(t => t.QuantityInStock ?? 0);
                        break;
                    case 2:
                        query = query.OrderByDescending(t => t.QuantityInStock ?? 0);
                        break;
                }
            }

            var result = query.ToList();
            productsList.ItemsSource = result;
            countTextBlock.Text = $"Показано {result.Count} из {_all.Count}";
        }

        private static List<string> GetTextFields(Tovar t)
        {
            return new List<string>
            {
                t.ArticleNumber ?? "",
                t.ProductName ?? "",
                t.Unit ?? "",
                t.ProductDescription ?? "",
                t.Provider?.ProviderName ?? "",
                t.Manufacturer?.ManufactrerName ?? "",
                t.Category?.CategoryName ?? ""
            };
        }

        private void searchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();

        private void providerComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void productsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_ready || !AppState.IsAdmin) return;
            if (productsList.SelectedItem is not Tovar item) return;

            var window = new ProductEditWindow(item.Idtovar) { Owner = this };
            window.ShowDialog();

            productsList.SelectedItem = null;
            LoadProducts();
            ApplyFilters();
        }

        private void addButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new ProductEditWindow { Owner = this };
            window.ShowDialog();

            LoadProducts();
            ApplyFilters();
        }

        private void usersButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new MainWindow { Owner = this };
            window.ShowDialog();
        }

        private void rolesButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new RolesWindow { Owner = this };
            window.ShowDialog();
        }

        private void exitButton_Click(object sender, RoutedEventArgs e)
        {
            AppState.CurrentUser = null;
            var auth = new AuthWindow();
            auth.Show();
            Close();
        }
    }
}
