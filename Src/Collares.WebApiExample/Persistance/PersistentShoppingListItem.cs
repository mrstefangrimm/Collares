// Stefan Grimm, 2022-2026
// Released to public domain
// Please do not use this as a template for your Web service. This is example code to illustrate Collares.

using Collares.WebApiExample.Domain;

namespace Collares.WebApiExample.Persistance {
  /// <summary>
  /// Entity class that would be stored in/managed by Entity Framework.
  /// </summary>
  public class PersistentShoppingListItem : ShoppingListItem {
    public long Id { get; set; }
  }
}
