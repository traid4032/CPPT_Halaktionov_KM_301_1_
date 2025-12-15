using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace lab2_4.Request;

public class GetReceiptRequest
{
    private static readonly Random _random = new();

    public static async Task<(bool, int, int)> Send()
    {
        await Task.Delay(200);

        if (!GetBucket.CartItemIds.Any())
        {
            MessageBox.Show("Кошик порожній, неможливо оформити замовлення.");
            return (false, 0, 0);
        }

        int points = GetBucket.CartItemIds.Count * 5;

        int orderNumber = _random.Next(100000, 999999);

        GetBucket.CartItemIds.Clear();

        return (true, orderNumber, points);
    }
}