using System.IO;
using System.Windows;
using Microsoft.Win32;
using WpfApp1.Models;

namespace WpfApp1
{
    public partial class ProductEditWindow : Window
    {
        private int? id = null;
        private byte[]? photo = null;

        public ProductEditWindow()
        {
            InitializeComponent();
            LoadLookups();

            Title = "Добавление товара";
            saveButton.Content = "Добавить";
            deleteButton.Visibility = Visibility.Collapsed;
            ShowPhoto();
        }

        public ProductEditWindow(int productId)
        {
            InitializeComponent();
            LoadLookups();

            try
            {
                using var db = new sshopContext();
                var t = db.Tovars.FirstOrDefault(x => x.Idtovar == productId);

                if (t == null)
                {
                    MessageBox.Show("Товар не найден!");
                    Loaded += (_, _) => Close();
                    return;
                }

                id = t.Idtovar;
                idTextBlock.Text = $"ID товара: {t.Idtovar}";
                idTextBlock.Visibility = Visibility.Visible;

                articleTextBox.Text = t.ArticleNumber;
                nameTextBox.Text = t.ProductName;
                unitTextBox.Text = t.Unit;
                priceTextBox.Text = t.Price?.ToString() ?? "";
                discountTextBox.Text = (t.CurrentDiscount ?? 0).ToString();
                quantityTextBox.Text = (t.QuantityInStock ?? 0).ToString();
                descriptionTextBox.Text = t.ProductDescription;
                categoryComboBox.SelectedValue = t.CategoryId;
                manufacturerComboBox.SelectedValue = t.ManufacturerId;
                providerComboBox.SelectedValue = t.ProviderId;
                photo = t.Photo;
            }
            catch (Exception ex)
            {
                MessageBox.Show(DbHelper.Describe(ex));
            }

            Title = "Редактирование товара";
            saveButton.Content = "Сохранить";
            ShowPhoto();
        }

        private void LoadLookups()
        {
            try
            {
                using var db = new sshopContext();
                categoryComboBox.ItemsSource = db.CategoryOrders.OrderBy(x => x.CategoryName).ToList();
                manufacturerComboBox.ItemsSource = db.ManufactrerOrders.OrderBy(x => x.ManufactrerName).ToList();
                providerComboBox.ItemsSource = db.ProviderOrders.OrderBy(x => x.ProviderName).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(DbHelper.Describe(ex));
            }
        }

        private void ShowPhoto()
        {
            photoImage.Source = (System.Windows.Media.ImageSource?)ImageHelper.FromBytes(photo) ?? ImageHelper.Placeholder();
        }

        private void addFileButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите изображение",
                Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Multiselect = false
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var bytes = File.ReadAllBytes(dialog.FileName);

                    if (ImageHelper.FromBytes(bytes) == null)
                    {
                        MessageBox.Show("Не удалось открыть файл как изображение");
                        return;
                    }

                    photo = bytes;
                    ShowPhoto();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void clearPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            photo = null;
            ShowPhoto();
        }

        private void saveButton_Click(object sender, RoutedEventArgs e)
        {
            string article = articleTextBox.Text.Trim();
            string name = nameTextBox.Text.Trim();
            string unit = unitTextBox.Text.Trim();

            if (!AppValidation.HasRequiredProductFields(article, name))
            {
                MessageBox.Show("Заполните артикул и наименование товара");
                return;
            }

            if (!int.TryParse(priceTextBox.Text.Trim(), out int price) || !AppValidation.IsValidPrice(price))
            {
                MessageBox.Show("Цена должна быть целым неотрицательным числом");
                return;
            }

            if (!int.TryParse(discountTextBox.Text.Trim(), out int discount) || !AppValidation.IsValidDiscount(discount))
            {
                MessageBox.Show("Скидка должна быть числом от 0 до 100");
                return;
            }

            if (!int.TryParse(quantityTextBox.Text.Trim(), out int quantity) || !AppValidation.IsValidQuantity(quantity))
            {
                MessageBox.Show("Количество на складе должно быть целым неотрицательным числом");
                return;
            }

            if (categoryComboBox.SelectedValue is not int categoryId ||
                manufacturerComboBox.SelectedValue is not int manufacturerId ||
                providerComboBox.SelectedValue is not int providerId)
            {
                MessageBox.Show("Выберите категорию, производителя и поставщика");
                return;
            }

            try
            {
                using var db = new sshopContext();

                if (db.Tovars.Any(x => x.ArticleNumber == article && x.Idtovar != (id ?? 0)))
                {
                    MessageBox.Show("Товар с таким артикулом уже существует");
                    return;
                }

                Tovar? t;

                if (id == null)
                {
                    t = new Tovar { Idtovar = DbHelper.NextId(db, "tovar") };
                    db.Tovars.Add(t);
                }
                else
                {
                    t = db.Tovars.FirstOrDefault(x => x.Idtovar == id.Value);

                    if (t == null)
                    {
                        MessageBox.Show("Товар не найден!");
                        return;
                    }
                }

                t.ArticleNumber = article;
                t.ProductName = name;
                t.Unit = unit;
                t.Price = price;
                t.CurrentDiscount = discount;
                t.QuantityInStock = quantity;
                t.CategoryId = categoryId;
                t.ManufacturerId = manufacturerId;
                t.ProviderId = providerId;
                t.ProductDescription = descriptionTextBox.Text.Trim();
                t.Photo = photo;

                db.SaveChanges();

                MessageBox.Show(id == null ? "Товар успешно добавлен!" : "Товар успешно обновлён!");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить:\n" + DbHelper.Describe(ex));
            }
        }

        private void deleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (id == null) return;

            var result = MessageBox.Show(
                "Вы действительно хотите удалить товар?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                using var db = new sshopContext();
                var t = db.Tovars.FirstOrDefault(x => x.Idtovar == id.Value);

                if (t != null)
                {
                    db.Tovars.Remove(t);
                    db.SaveChanges();
                }

                MessageBox.Show("Товар удалён!");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить товар:\n" + DbHelper.Describe(ex));
            }
        }
    }
}
