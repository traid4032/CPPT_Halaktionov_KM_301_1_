using System.Threading.Tasks;
using System.Windows;

namespace lab2_4.Request;

public class DeleteFromBucketRequest
{
    public static async Task<bool> Send(int itemId)
    {
        await Task.Delay(100);

        var removed = GetBucket.CartItemIds.Remove(itemId);
        if (!removed)
        {
            MessageBox.Show("Товару з таким ID немає в кошику.");
            return false;
        }

        return true;
    }
}