using Entities;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace Client_Recepies_WpfApp1
{
    public partial class KitchenListWindow : Window
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7013/")
        };

        public KitchenListWindow()
        {
            InitializeComponent();
            Loaded += KitchenListWindow_Loaded;
        }

        private async void KitchenListWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                List<Kitchen>? kitchens = await _httpClient.GetFromJsonAsync<List<Kitchen>>("api/Kitchen");
                KitchensDataGrid.ItemsSource = kitchens;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בטעינת הנתונים מהשרת (ודאי שפרויקט ה-API רץ): {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}