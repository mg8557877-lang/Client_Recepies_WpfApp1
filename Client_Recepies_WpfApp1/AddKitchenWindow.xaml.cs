using Entities;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;

namespace Client_Recepies_WpfApp1
{
    public partial class AddKitchenWindow : Window
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7013/")
        };

        public AddKitchenWindow()
        {
            InitializeComponent();
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string name = KitchenNameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("חובה להזין שם מטבח", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newKitchen = new Kitchen
            {
                Name = name,
                Menus = new List<Entities.Menu>()
            };

            try
            {
                HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/Kitchen", newKitchen);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("המטבח נוסף בהצלחה!", "הצלחה", MessageBoxButton.OK, MessageBoxImage.Information);
                    KitchenNameTextBox.Clear();
                    this.Close();
                }
                else
                {
                    string errorText = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"שגיאה בהוספה ({response.StatusCode}): {errorText}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאת תקשורת מול השרת (ודאי שפרויקט ה-API רץ): {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}