// Stefan Grimm, 2022-2026
// Released to public domain
// Please do not use this as a template for your Web service. This is example code to illustrate Collares.

using Collares.WebApiExample.Controllers;

namespace Collares.WebApiExample {

  /// <summary>
  /// Entity class that would be stored in/managed by Entity Framework.
  /// </summary>
  public class PersistentShoppingListItem : ShoppingListItem {
    public long Id { get; set; }
  }

  public interface IShoppingListStore {
    IReadOnlyList<PersistentShoppingListItem> GetAll();
    PersistentShoppingListItem? GetById(long id);
    PersistentShoppingListItem Add(ShoppingListItem item);
    (PersistentShoppingListItem Item, bool Created) Upsert(long id, ShoppingListItem item);
    PersistentShoppingListItem? Patch(long id, ShoppingListItemPatch patch);
    bool Delete(long id);
  }
}
