
using DonutPos.Application.Interfaces;
using System.Windows;
using System.Windows.Controls;

namespace DonutPos.Desktop.Views;

public partial class InventoryView : UserControl
{
    private readonly IInventoryService _inventoryService;

    public InventoryView(IInventoryService inventoryService)
    {
        InitializeComponent();

        _inventoryService = inventoryService;

        Loaded += InventoryView_Loaded;
    }

    private async void InventoryView_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        await LoadCategoriesAsync();
        await LoadItemsAsync();
    }

    private async Task LoadCategoriesAsync()
    {
        try
        {
            var categories =
                await _inventoryService.GetCategoriesAsync();

            CategoryComboBox.ItemsSource = categories;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to load categories.\n{ex.Message}",
                "Inventory Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private async Task LoadItemsAsync()
    {
        try
        {
            string? searchText = SearchBox.Text;

            string? categoryId =
                CategoryComboBox.SelectedValue as string;

            var items = await _inventoryService.GetItemsAsync(
                searchText,
                categoryId);

            InventoryGrid.ItemsSource = items;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to load inventory.\n{ex.Message}",
                "Inventory Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private async void SearchBox_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        await LoadItemsAsync();
    }

    private async void CategoryComboBox_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        await LoadItemsAsync();
    }
}
