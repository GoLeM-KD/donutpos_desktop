
using DonutPos.Application.DTOs;
using DonutPos.Application.Enums;
using DonutPos.Application.Interfaces;
using DonutPos.Application.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace DonutPos.Desktop.Views;

public partial class InventoryView : UserControl
{
    private readonly IInventoryService _inventoryService;
    private readonly IProductService _productService;
    private readonly CurrentUserService _currentUserService;

    private InventorySearchMode _searchMode = InventorySearchMode.Name;

    private bool _isAddProductOpen;

    private List<InventoryCategoryDto> _categories = new();

    public InventoryView(
        IInventoryService inventoryService,
        IProductService productService,
        CurrentUserService currentUserService)
    {
        InitializeComponent();

        _inventoryService = inventoryService;
        _productService = productService;
        _currentUserService = currentUserService;

        Loaded += InventoryView_Loaded;
    }

    private async void InventoryView_Loaded(
        object sender, RoutedEventArgs e)
    {
        await LoadCategoriesAsync();
        await LoadItemsAsync();
    }

    private async Task LoadCategoriesAsync()
    {
        try
        {
            _categories = await _inventoryService.GetCategoriesAsync();

            CategoryComboBox.ItemsSource = _categories;

            AddCategoryComboBox.ItemsSource = _categories;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Failed to load categories.\n", "Inventory Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            Debug.WriteLine($"Error loading categories: {ex}");
        }
    }

    private async Task LoadItemsAsync()
    {
        try
        {
            string? searchText = SearchBox.Text?.Trim();

            string? categoryId =
                CategoryComboBox.SelectedValue as string;

            var items = await _inventoryService.GetItemsAsync(
                searchText,
                categoryId,
                _searchMode);

            InventoryGrid.ItemsSource = items;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to load inventory item \n",
                "Inventory Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error
                );
             Debug.WriteLine($"Error loading inventory items: {ex}");
        }
    }

    private async void SearchModeButton_Click(
        object sender, RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.Tag is not string mode)
            return;

        _searchMode = mode switch
        {
            "Name" => InventorySearchMode.Name,
            "ItemId" => InventorySearchMode.ItemId,
            "Barcode" => InventorySearchMode.Barcode,
            _ => InventorySearchMode.Name
        };

        UpdateSearchModeButtons();

        await LoadItemsAsync();
    }

    private void UpdateSearchModeButtons()
    {
        SearchNameButton.Style = (Style)FindResource(
            _searchMode == InventorySearchMode.Name
                ? "SelectedSearchButtonStyle"
                : "SearchButtonStyle");

        SearchIdButton.Style = (Style)FindResource(
            _searchMode == InventorySearchMode.ItemId
                ? "SelectedSearchButtonStyle"
                : "SearchButtonStyle");

        SearchBarcodeButton.Style = (Style)FindResource(
            _searchMode == InventorySearchMode.Barcode
                ? "SelectedSearchButtonStyle"
                : "SearchButtonStyle");
    }

    private async void SearchBox_TextChanged(
        object sender, TextChangedEventArgs e)
    {
        await LoadItemsAsync();
    }

    private async void CategoryComboBox_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        await LoadItemsAsync();
    }

    private void ToggleAddProductPanel()
    {
        var animation = new DoubleAnimation
        {
            Duration = TimeSpan.FromMilliseconds(250),
            EasingFunction = new CubicEase
            {
                EasingMode = EasingMode.EaseOut
            }
        };

        if (!_isAddProductOpen)
        {
            AddProductPanel.Visibility = Visibility.Visible;
            AddProductPanel.MaxHeight = 0;
            AddProductPanel.Opacity = 0;

            animation.From = 0;
            animation.To = 500;

            AddProductPanel.BeginAnimation(
                FrameworkElement.MaxHeightProperty,
                animation);

            AddProductPanel.BeginAnimation(
                UIElement.OpacityProperty,
                new DoubleAnimation(
                    0, 1, TimeSpan.FromMilliseconds(200)));

            _isAddProductOpen = true;
        }
        else
        {
            animation.From = AddProductPanel.ActualHeight;
            animation.To = 0;

            animation.Completed += (_, _) =>
            {
                AddProductPanel.Visibility = Visibility.Collapsed;

                AddProductPanel.BeginAnimation(
                    FrameworkElement.MaxHeightProperty, null);

                AddProductPanel.MaxHeight = 0;
            };

            AddProductPanel.BeginAnimation(
                FrameworkElement.MaxHeightProperty,
                animation);

            AddProductPanel.BeginAnimation(
                UIElement.OpacityProperty,
                new DoubleAnimation(
                    1, 0, TimeSpan.FromMilliseconds(200)));

            _isAddProductOpen = false;
        }
    }

    private void AddProductButton_Click(
        object sender, RoutedEventArgs e)
    {
        ToggleAddProductPanel();
    }

    private void CancelAddProductButton_Click(
        object sender, RoutedEventArgs e)
    {
        ToggleAddProductPanel();
    }

    private async void SaveProductButton_Click(
        object sender, RoutedEventArgs e)
    {
        string itemName = ItemNameTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(itemName))
        {
            MessageBox.Show("Please enter an item name.");
            ItemNameTextBox.Focus();
            return;
        }

        if (!decimal.TryParse(
                BuyPriceTextBox.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal buyPrice) ||

            !decimal.TryParse(
                SellPriceTextBox.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal sellPrice) ||

            !decimal.TryParse(
                QtyTextBox.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal qty))
        {
            MessageBox.Show("Please enter valid numeric values.");
            return;
        }


        if (AddCategoryComboBox.SelectedValue is not string categoryId)
        {
            MessageBox.Show("Please select a category.");
            AddCategoryComboBox.Focus();
            return;
        }

        string? userId = _currentUserService.UserId;

        if (string.IsNullOrWhiteSpace(userId))
        {
            MessageBox.Show("Unable to identify the logged-in user.");
            return;
        }

        var product = new CreateProductDto
        {
            ItemName = itemName,

            SinName = string.IsNullOrWhiteSpace(SinNameTextBox.Text)
                ? null
                : SinNameTextBox.Text.Trim(),

            BuyPrice = buyPrice,
            SellPrice = sellPrice,
            Qty = qty,

            CategoryId = categoryId,

            Barcode = string.IsNullOrWhiteSpace(BarcodeTextBox.Text)
                ? null
                : BarcodeTextBox.Text.Trim(),

            IsWeighted = VariableWeightCheckBox.IsChecked == true,

            CreatedBy = userId
        };

        try
        {
            SaveProductButton.IsEnabled = false;
            SaveProductButton.Content = "Saving...";

            await _productService.CreateProductAsync(product);

            MessageBox.Show(
                "Product added successfully!",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            ClearProductForm();

            await LoadItemsAsync();
        }
        catch (Exception ex)
        {
            var sqlException = ex switch
            {
                SqlException sqlEx => sqlEx,
                DbUpdateException { InnerException: SqlException sqlEx } => sqlEx,
                _ => ex.InnerException as SqlException
            };

            if (sqlException?.Number == 2601 || sqlException?.Number == 2627)
            {
                MessageBox.Show(
                    "This barcode is already assigned to another product.",
                    "Duplicate Barcode",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            else
            {
                MessageBox.Show(
                    "Unable to add product. Please try again.",
                    "Product Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }

            Debug.WriteLine($"Error adding product: {ex}");
        }
        finally
        {
            SaveProductButton.IsEnabled = true;
            SaveProductButton.Content = "Save Product";
        }
    }

    private void ClearProductForm()
    {
        ItemNameTextBox.Clear();
        SinNameTextBox.Clear();

        BuyPriceTextBox.Clear();
        SellPriceTextBox.Clear();

        QtyTextBox.Text = "0";

        BarcodeTextBox.Clear();

        VariableWeightCheckBox.IsChecked = false;

 
    }
}
