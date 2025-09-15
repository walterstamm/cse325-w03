namespace BlazingPizza;
using System.Globalization;


/// <summary>
/// Represents a pre-configured template for a pizza a user can order
/// </summary>
public class PizzaSpecial
{
    public int Id { get; set; }
    private static readonly CultureInfo MoneyCulture = new("es-AR"); // o "cs-CZ", etc.


    public string Name { get; set; }

    public decimal BasePrice { get; set; }

    public string Description { get; set; }

    public string ImageUrl { get; set; }

    public string GetFormattedBasePrice() => BasePrice.ToString("C", MoneyCulture);
}
