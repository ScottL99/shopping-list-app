using System.ComponentModel.DataAnnotations;

public class ShoppingListItem
{
    public int Id { get; set; }

    public required string Name { get; set; }

    [Range(1, 9999)]
    public int Quantity { get; set; } = 1;

    public bool IsPurchased { get; set; }
}
// common reference types:
//  string
//  List<T>
//  Dictionary<K,V>
//  HashSet<T>
//  自訂 class
//  array