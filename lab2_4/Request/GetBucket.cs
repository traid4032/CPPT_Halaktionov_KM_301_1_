using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using lab2_4.Entity;

namespace lab2_4.Request;

public class GetBucket
{
    internal static List<Item> AllItems { get; } = new()
    {
        new Item("Парацетамол", "Жарознижуюче")       { Id = 1 },
        new Item("Ношпа", "Знеболююче")              { Id = 2 },
        new Item("Активоване вугілля", "Для шлунку") { Id = 3 },
        new Item("Назальний спрей", "Від застуди")   { Id = 4 },
        new Item("Вітамін C", "Вітаміни")            { Id = 5 },
    };
    
    internal static List<int> CartItemIds { get; } = new();

    public static async Task<List<Item>> Send()
    {
        await Task.Delay(150);

        var result = CartItemIds
            .Select(id => AllItems.FirstOrDefault(i => i.Id == id))
            .Where(i => i != null)
            .ToList()!;

        return result;
    }
}