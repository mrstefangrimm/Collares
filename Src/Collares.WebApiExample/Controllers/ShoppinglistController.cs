// Stefan Grimm, 2022-2026
// Released to public domain
// Please do not use this as a template for your Web service. This is example code to illustrate Collares.

using Microsoft.AspNetCore.Mvc;

namespace Collares.WebApiExample.Controllers {

  using ShoppinglistItemsResponse = WebApiCollectionResponse<ShoppinglistItemResponse, ShoppingListItem>;

  public class ShoppinglistItemResponse : WebApiResourceResponse<ShoppingListItem, long> { }

  public class ShoppingListItemPatch {
    public string? Product { get; set; }
    public decimal? Price { get; set; }
  }

  public class ShoppinglistInfo {
    public string Name => "Shoppinglist Controller";
    public long NumberOfItems { get; set; }
  }

  /// <summary>
  /// Entity class that would be stored in/managed by Entity Framework.
  /// </summary>
  internal class PersistentShoppingListItem : ShoppingListItem {
    public long Id { get; set; }
  }

  [ApiController]
  [Route("api/[controller]")]
  public class ShoppinglistController : ControllerBase {
    private static readonly object _dbLock = new();
    private static long _nextId = 3;
    private static readonly List<PersistentShoppingListItem> _dbItems = [
      new PersistentShoppingListItem { Id = 1, Product = "apples", Price = 3.49m },
      new PersistentShoppingListItem { Id = 2, Product = "pears",  Price = 2.99m }
    ];

    private readonly ILogger<ShoppinglistController> _logger;

    public ShoppinglistController(ILogger<ShoppinglistController> logger) {
      _logger = logger;
    }

    /// <summary>Gets a raw list of items without HATEOAS metadata.</summary>
    [HttpGet("rawitems")]
    public ActionResult<IEnumerable<ShoppingListItem>> GetRawItems() {
      lock (_dbLock) {
        return Ok(_dbItems.Select(x => new ShoppingListItem().CopyFrom(x)).ToList());
      }
    }

    /// <summary>Gets a list of items.</summary>
    [HttpGet("items")]
    public ActionResult<ShoppinglistItemsResponse> GetItems() {
      ShoppinglistItemsResponse response = new();
      response.AddHref(HrefType.Self, GetItemsHref());
      response.AddHref(HrefType.Post, GetItemsHref());

      lock (_dbLock) {
        foreach (var dbItem in _dbItems) {
          response.Data.Add(ToResourceResponse(dbItem));
        }
      }

      return Ok(response);
    }

    /// <summary>Gets summary information about the shopping list.</summary>
    [HttpGet("items/info")]
    public ActionResult<WebApiInfoResponse<ShoppinglistInfo>> GetItemsInfo() {
      int count;
      lock (_dbLock) {
        count = _dbItems.Count;
      }

      WebApiInfoResponse<ShoppinglistInfo> response = new() {
        Data = new ShoppinglistInfo { NumberOfItems = count }
      };
      response
        .AddHref(HrefType.Self, Url.Action(nameof(GetItemsInfo)) ?? "api/shoppinglist/items/info")
        .AddHref(HrefType.Post, GetItemsHref())
        .AddHref(HrefType.Get, GetItemsHref());

      return Ok(response);
    }

    /// <summary>Gets a single item by id.</summary>
    [HttpGet("items/{id:long}")]
    public ActionResult<ShoppinglistItemResponse> GetItem(long id) {
      PersistentShoppingListItem? dbItem;
      lock (_dbLock) {
        dbItem = _dbItems.FirstOrDefault(x => x.Id == id);
      }

      if (dbItem is null) {
        return NotFound();
      }

      return Ok(ToResourceResponse(dbItem));
    }

    /// <summary>Adds a new item to the shopping list.</summary>
    [HttpPost("items")]
    public ActionResult<ShoppinglistItemResponse> PostItem(ShoppingListItem item) {
      PersistentShoppingListItem dbItem;
      lock (_dbLock) {
        dbItem = new PersistentShoppingListItem { Id = _nextId++ };
        dbItem.CopyFrom(item);
        _dbItems.Add(dbItem);
      }

      _logger.LogInformation("Created shopping list item {ItemId}", dbItem.Id);
      var response = ToResourceResponse(dbItem);
      return CreatedAtAction(nameof(GetItem), new { id = dbItem.Id }, response);
    }

    /// <summary>Creates or replaces an item at the specified id.</summary>
    [HttpPut("items/{id:long}")]
    public ActionResult<ShoppinglistItemResponse> PutItem(long id, ShoppingListItem item) {
      PersistentShoppingListItem? dbItem;
      bool created;
      lock (_dbLock) {
        dbItem = _dbItems.FirstOrDefault(x => x.Id == id);
        if (dbItem is null) {
          dbItem = new PersistentShoppingListItem { Id = id };
          dbItem.CopyFrom(item);
          _dbItems.Add(dbItem);
          if (id >= _nextId) {
            _nextId = id + 1;
          }
          created = true;
        }
        else {
          dbItem.CopyFrom(item);
          created = false;
        }
      }

      var response = ToResourceResponse(dbItem);
      return created
        ? CreatedAtAction(nameof(GetItem), new { id = dbItem.Id }, response)
        : Ok(response);
    }

    /// <summary>Partially updates an existing item.</summary>
    [HttpPatch("items/{id:long}")]
    public ActionResult<ShoppinglistItemResponse> PatchItem(long id, ShoppingListItemPatch patch) {
      PersistentShoppingListItem? dbItem;
      lock (_dbLock) {
        dbItem = _dbItems.FirstOrDefault(x => x.Id == id);
        if (dbItem is null) {
          return NotFound();
        }

        if (patch.Product is not null) {
          dbItem.Product = patch.Product;
        }
        if (patch.Price.HasValue) {
          dbItem.Price = patch.Price.Value;
        }
      }

      return Ok(ToResourceResponse(dbItem));
    }

    /// <summary>Deletes an item by id.</summary>
    [HttpDelete("items/{id:long}")]
    public IActionResult DeleteItem(long id) {
      lock (_dbLock) {
        var dbItem = _dbItems.FirstOrDefault(x => x.Id == id);
        if (dbItem is null) {
          return NotFound();
        }
        _dbItems.Remove(dbItem);
      }

      return NoContent();
    }

    private string GetItemsHref() =>
      Url.Action(nameof(GetItems)) ?? "api/shoppinglist/items";

    private ShoppinglistItemResponse ToResourceResponse(PersistentShoppingListItem dbItem) {
      var itemHref = Url.Action(nameof(GetItem), new { id = dbItem.Id }) ?? $"api/shoppinglist/items/{dbItem.Id}";
      ShoppinglistItemResponse itemResponse = new() { Id = dbItem.Id };
      itemResponse.Data.CopyFrom(dbItem);
      itemResponse
        .AddHref(HrefType.Self, itemHref)
        .AddHref(HrefType.Put, itemHref)
        .AddHref(HrefType.Patch, itemHref)
        .AddHref(HrefType.Delete, itemHref);
      return itemResponse;
    }
  }
}
