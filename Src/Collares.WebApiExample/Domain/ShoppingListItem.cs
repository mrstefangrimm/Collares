// Stefan Grimm, 2022-2026
// Released to public domain
// Please do not use this as a template for your Web service. This is example code to illustrate Collares.

namespace Collares.WebApiExample.Domain {

  /// <summary>
  /// Represents an item in a shopping list.
  /// </summary>
  /// <remarks>
  /// Includes the item's product name and optional price.
  /// This is the paylod class used in the Web API and by the persistence layer.
  /// </remarks>
  public class ShoppingListItem {
        public string? Product { get; set; }
        public decimal? Price { get; set; }
    }
}
