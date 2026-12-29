// Stefan Grimm, 2022-2026
// Released to public domain
// Please do not use this as a template for your Web service. This is example code to illustrate Collares.

using Collares.WebApiExample.Controllers;
using Collares.WebApiExample.Domain;

namespace Collares.WebApiExample.Persistance {

  public class InMemoryShoppingListStore : IShoppingListStore {
    private readonly Lock _lock = new();
    private long _nextId = 3;
    private readonly List<PersistentShoppingListItem> _items = [
      new PersistentShoppingListItem { Id = 1, Product = "apples", Price = 3.49m },
      new PersistentShoppingListItem { Id = 2, Product = "pears",  Price = 2.99m }
    ];

    public IReadOnlyList<PersistentShoppingListItem> GetAll() {
      lock (_lock) {
        return [.. _items.Select(x => new PersistentShoppingListItem { Id = x.Id }.CopyFrom(x))];
      }
    }

    public PersistentShoppingListItem? GetById(long id) {
      lock (_lock) {
        var item = _items.FirstOrDefault(x => x.Id == id);
        return item is null ? null : new PersistentShoppingListItem { Id = item.Id }.CopyFrom(item);
      }
    }

    public PersistentShoppingListItem Add(ShoppingListItem item) {
      lock (_lock) {
        var dbItem = new PersistentShoppingListItem { Id = _nextId++ };
        dbItem.CopyFrom(item);
        _items.Add(dbItem);
        return new PersistentShoppingListItem { Id = dbItem.Id }.CopyFrom(dbItem);
      }
    }

    public (PersistentShoppingListItem Item, bool Created) Upsert(long id, ShoppingListItem item) {
      lock (_lock) {
        var dbItem = _items.FirstOrDefault(x => x.Id == id);
        bool created;
        if (dbItem is null) {
          dbItem = new PersistentShoppingListItem { Id = id };
          dbItem.CopyFrom(item);
          _items.Add(dbItem);
          if (id >= _nextId) {
            _nextId = id + 1;
          }
          created = true;
        }
        else {
          dbItem.CopyFrom(item);
          created = false;
        }
        return (new PersistentShoppingListItem { Id = dbItem.Id }.CopyFrom(dbItem), created);
      }
    }

    public PersistentShoppingListItem? Patch(long id, ShoppingListItemPatch patch) {
      lock (_lock) {
        var dbItem = _items.FirstOrDefault(x => x.Id == id);
        if (dbItem is null) {
          return null;
        }
        if (patch.Product is not null) {
          dbItem.Product = patch.Product;
        }
        if (patch.Price.HasValue) {
          dbItem.Price = patch.Price.Value;
        }
        return new PersistentShoppingListItem { Id = dbItem.Id }.CopyFrom(dbItem);
      }
    }

    public bool Delete(long id) {
      lock (_lock) {
        var dbItem = _items.FirstOrDefault(x => x.Id == id);
        if (dbItem is null) {
          return false;
        }
        _items.Remove(dbItem);
        return true;
      }
    }
  }
}
