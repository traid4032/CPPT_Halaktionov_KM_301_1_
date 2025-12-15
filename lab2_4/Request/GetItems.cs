using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using lab2_4.Entity;

namespace lab2_4.Request;

public class MedicineService
{
    public static async Task<List<Item>> Send()
    {
        await Task.Delay(150);
        var items = GetBucket.AllItems.ToList();
        if (!items.Any())
        {
            MessageBox.Show("Список товарів порожній.");
        }

        return items;
    }

    public static List<Item> FilterMedicines(List<Item> items, string searchName, string selectedCategory)
    {
        var filtered = items.Where(medicine =>
            (string.IsNullOrEmpty(searchName) || medicine.Name.ToLower().Contains(searchName.ToLower())) &&
            (selectedCategory == "Усі" || medicine.Type == selectedCategory)).ToList();

        return new List<Item>(filtered);
    }
}