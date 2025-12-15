using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace lab2_4.Request;

public class GetMedicineCategories
{
    public static async Task<List<string>> Send()
    {
        await Task.Delay(150);

        var items = GetBucket.AllItems;

        if (items.Count == 0)
        {
            MessageBox.Show("Немає товарів для формування списку категорій.");
            return new List<string>();
        }

        var categories = items
            .Select(i => i.Type)
            .Distinct()
            .OrderBy(c => c)
            .ToList();
        
        categories.Insert(0, "Усі");

        return categories;
    }
}