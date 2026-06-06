using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.ObjectModel;

namespace Robrigado_SortingSearch
{

    public partial class MainWindow : Window
    {

        public ObservableCollection<Items> Item { get; set; }
        public ObservableCollection<basket> cartz { get; set; }

        private ICollectionView itemsView { get; set; }
        private ICollectionView cartzView { get; set; }
        private bool sortAscending = true;

        public class basket
        {
            public int Id { get; set; }
            public string Name { get; set; } = " ";
            public string Description { get; set; } = " ";
            public decimal Price { get; set; }
        }
        public class Items
        {
            public int Id { get; set; }
            public string Name { get; set; } = " ";
            public string Description { get; set; } = " ";
            public decimal Price { get; set; }
        }
        public MainWindow()
        {
            InitializeComponent();
            cartz = new ObservableCollection<basket>();
            Item = new ObservableCollection<Items>
            {
                new Items
                {
                    Id = 1,
                    Name = "Laptop",
                    Description = "A high-performance laptop",
                    Price = 40000
                },

                new Items
                {
                    Id = 2,
                    Name = "Smartphone",
                    Description = "A sleek smartphone with wide storage",
                    Price = 7000
                },

                new Items
                {
                    Id = 3,
                    Name = "Desktop",
                    Description = "An advanced desktop with high-power GPU",
                    Price = 50000
                }
            };


            itemsView = CollectionViewSource.GetDefaultView(Item);
            itemz.ItemsSource = itemsView;

            cartzView = CollectionViewSource.GetDefaultView(cartz);
            cartzz.ItemsSource = cartzView;

            this.DataContext = this;
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(NameAdd.Text) &&
                !string.IsNullOrEmpty(DescAdd.Text) &&
                !string.IsNullOrEmpty(PriceAdd.Text) &&
                !string.IsNullOrEmpty(IdAdd.Text))

                {
                    {
                        string deets =
                            $"Product ID: {IdAdd.Text}\n" +
                            $"Product Name: {NameAdd.Text}\n" +
                            $"Description: {DescAdd.Text}\n" +
                            $"Price: ₱{PriceAdd.Text}\n\n" +
                            "Do you want to add this product?";

                        MessageBoxResult result = MessageBox.Show(
                            deets,
                            "Confirm Add Product",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            Item.Add(new Items
                            {
                                Id = int.Parse(IdAdd.Text),
                                Name = NameAdd.Text,
                                Description = DescAdd.Text,
                                Price = decimal.Parse(PriceAdd.Text)
                            });

                            itemsView.Refresh();

                            IdAdd.Clear();
                            NameAdd.Clear();
                            DescAdd.Clear();
                            PriceAdd.Clear();

                            MessageBox.Show("Item added successfully!");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please fill all the necessary fields!");
                }
            }
            catch
            {
                MessageBox.Show("Please fill all the necessary fields correctly!");
            }
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            RemoveClick(sender, e);
        }

        private void RemoveClick(object sender, RoutedEventArgs e)
        {
            if (itemz.SelectedItem != null)
            {
                Items selectedItem = itemz.SelectedItem as Items;

                if (selectedItem != null)
                {
                    string details =
                        $"Product ID: {selectedItem.Id}\n" +
                        $"Product Name: {selectedItem.Name}\n" +
                        $"Description: {selectedItem.Description}\n" +
                        $"Price: ₱{selectedItem.Price}\n\n" +
                        "Do you want to remove this product?";

                    MessageBoxResult result = MessageBox.Show(
                        details,
                        "Confirm Remove Product",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        Item.Remove(selectedItem);
                        itemsView.Refresh();

                        MessageBox.Show("Item removed from Available Items.");
                    }

                    return;
                }
            }

            MessageBox.Show("Please select an item to remove.");
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            IdAdd.Clear();
            NameAdd.Clear();
            DescAdd.Clear();
            PriceAdd.Clear();
        }

        private void AddCart_Click(object sender, RoutedEventArgs e)
        {
            Items selectedItem = itemz.SelectedItem as Items;

            if (selectedItem != null)
            {
                string details =
                    $"Product ID: {selectedItem.Id}\n" +
                    $"Product Name: {selectedItem.Name}\n" +
                    $"Description: {selectedItem.Description}\n" +
                    $"Price: ₱{selectedItem.Price}\n\n" +
                    "Do you want to add this product to the cart?";

                MessageBoxResult result = MessageBox.Show(
                    details,
                    "Confirm Add To Cart",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    basket newItemForCart = new basket
                    {
                        Id = selectedItem.Id,
                        Name = selectedItem.Name,
                        Description = selectedItem.Description,
                        Price = selectedItem.Price
                    };

                    cartz.Add(newItemForCart);
                    cartzView.Refresh();

                    MessageBox.Show("Item added to cart!");
                }
            }
            else
            {
                MessageBox.Show("Please select an item from the shop to add to your cart!");
            }
        }

        private void RemoveCart_Click(object sender, RoutedEventArgs e)
        {
            if (cartzz.SelectedItem is basket selectedCartItem)
            {
                string details =
                    $"Product ID: {selectedCartItem.Id}\n" +
                    $"Product Name: {selectedCartItem.Name}\n" +
                    $"Description: {selectedCartItem.Description}\n" +
                    $"Price: ₱{selectedCartItem.Price}\n\n" +
                    "Do you want to remove this product from the cart?";

                MessageBoxResult result = MessageBox.Show(
                    details,
                    "Confirm Remove From Cart",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    cartz.Remove(selectedCartItem);
                    cartzView.Refresh();

                    MessageBox.Show("Item removed from cart!");
                }
            }
            else
            {
                MessageBox.Show("Please select an item from the cart.");
            }
        }

        private void Sort_Click(object sender, RoutedEventArgs e)
        {
            itemsView.SortDescriptions.Clear();
            cartzView.SortDescriptions.Clear();

            if (sortAscending)
            {
                itemsView.SortDescriptions.Add(
                    new SortDescription("Id", ListSortDirection.Ascending));

                cartzView.SortDescriptions.Add(
                    new SortDescription("Id", ListSortDirection.Ascending));

                sortAscending = false;
            }
            else
            {
                itemsView.SortDescriptions.Add(
                    new SortDescription("Id", ListSortDirection.Descending));

                cartzView.SortDescriptions.Add(
                    new SortDescription("Id", ListSortDirection.Descending));

                sortAscending = true;
            }

            itemsView.Refresh();
            cartzView.Refresh();
        }

        private void SearchBox_TextChange(object sender, TextChangedEventArgs e)
        {
            if (itemsView == null || cartzView == null)
                return;

            string searchText = SearchBox.Text?.ToLower().Trim() ?? "";

            itemsView.Filter = obj =>
            {
                if (string.IsNullOrWhiteSpace(searchText))
                    return true;

                Items p = obj as Items;

                if (p == null)
                    return false;

                return p.Id.ToString().Contains(searchText) ||
                       p.Name.ToLower().Contains(searchText) ||
                       p.Description.ToLower().Contains(searchText) ||
                       p.Price.ToString().Contains(searchText);
            };

            cartzView.Filter = obj =>
            {
                if (string.IsNullOrWhiteSpace(searchText))
                    return true;

                basket p = obj as basket;

                if (p == null)
                    return false;

                return p.Id.ToString().Contains(searchText) ||
                       p.Name.ToLower().Contains(searchText) ||
                       p.Description.ToLower().Contains(searchText) ||
                       p.Price.ToString().Contains(searchText);
            };

            itemsView.Refresh();
            cartzView.Refresh();

        }
    }
}
