using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace lab2_4.Request;

public class PutInBucketRequest
{
    public static async Task<bool> Send(int itemId)
    {
        await Task.Delay(100);

        var exists = GetBucket.AllItems.Any(i => i.Id == itemId);
        if (!exists)
        {
            MessageBox.Show("Товар не знайдено.");
            return false;
        }

        GetBucket.CartItemIds.Add(itemId);
        return true;
    }
}