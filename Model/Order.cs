namespace BlazingPizza;
using System.Globalization;

public class Order
{
    private static readonly CultureInfo MoneyCulture = new("es-AR"); // o "cs-CZ", etc.

    public int OrderId { get; set; }

    public string UserId { get; set; }

    public DateTime CreatedTime { get; set; }

    public Address DeliveryAddress { get; set; } = new Address();

    public List<Pizza> Pizzas { get; set; } = new List<Pizza>();

    public decimal GetTotalPrice() => Pizzas.Sum(p => p.GetTotalPrice());

    public string GetFormattedTotalPrice() => GetTotalPrice().ToString("C", MoneyCulture);
}
