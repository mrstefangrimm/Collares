// Stefan Grimm, 2022-2026
// Released to public domain
// Please do not use this as a template for your Web service. This is example code to illustrate Collares.

using Collares.AspNetCore;
using Collares.WebApiExample.Domain;
using Collares.WebApiExample.Persistance;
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

  [ApiController]
  [Route("api/[controller]")]
  public class ShoppinglistController : ControllerBase {
    private readonly IShoppingListStore _store;
    private readonly ILogger<ShoppinglistController> _logger;

    public ShoppinglistController(IShoppingListStore store, ILogger<ShoppinglistController> logger) {
      _store = store;
      _logger = logger;
    }

    /// <summary>Gets a raw list of items without HATEOAS metadata.</summary>
    [HttpGet("rawitems")]
    public ActionResult<IEnumerable<ShoppingListItem>> GetRawItems() {
      return Ok(_store.GetAll().Select(x => new ShoppingListItem().CopyFrom(x)).ToList());
    }

    /// <summary>Gets a list of items.</summary>
    [HttpGet("items")]
    public ActionResult<ShoppinglistItemsResponse> GetItems() {
      ShoppinglistItemsResponse response = new();
      response
        .AddHref(HrefType.Self, Url, nameof(GetItems))
        .AddHref(HrefType.Post, Url, nameof(PostItem));

      foreach (var dbItem in _store.GetAll()) {
        response.Data.Add(ToResourceResponse(dbItem));
      }

      return Ok(response);
    }

    /// <summary>Gets summary information about the shopping list.</summary>
    [HttpGet("items/info")]
    public ActionResult<WebApiInfoResponse<ShoppinglistInfo>> GetItemsInfo() {
      var count = _store.GetAll().Count;

      WebApiInfoResponse<ShoppinglistInfo> response = new() {
        Data = new ShoppinglistInfo { NumberOfItems = count }
      };
      response
        .AddHref(HrefType.Self, Url, nameof(GetItemsInfo))
        .AddHref(HrefType.Post, Url, nameof(PostItem))
        .AddHref(HrefType.Get, Url, nameof(GetItems));

      return Ok(response);
    }

    /// <summary>Gets a single item by id.</summary>
    [HttpGet("items/{id:long}")]
    public ActionResult<ShoppinglistItemResponse> GetItem(long id) {
      var dbItem = _store.GetById(id);
      if (dbItem is null) {
        return NotFound();
      }

      return Ok(ToResourceResponse(dbItem));
    }

    /// <summary>Adds a new item to the shopping list.</summary>
    [HttpPost("items")]
    public ActionResult<ShoppinglistItemResponse> PostItem(ShoppingListItem item) {
      var dbItem = _store.Add(item);

      _logger.LogInformation("Created shopping list item {ItemId}", dbItem.Id);
      var response = ToResourceResponse(dbItem);
      return CreatedAtAction(nameof(GetItem), new { id = dbItem.Id }, response);
    }

    /// <summary>Creates or replaces an item at the specified id.</summary>
    [HttpPut("items/{id:long}")]
    public ActionResult<ShoppinglistItemResponse> PutItem(long id, ShoppingListItem item) {
      var (dbItem, created) = _store.Upsert(id, item);

      var response = ToResourceResponse(dbItem);
      return created
        ? CreatedAtAction(nameof(GetItem), new { id = dbItem.Id }, response)
        : Ok(response);
    }

    /// <summary>Partially updates an existing item.</summary>
    [HttpPatch("items/{id:long}")]
    public ActionResult<ShoppinglistItemResponse> PatchItem(long id, ShoppingListItemPatch patch) {
      var dbItem = _store.Patch(id, patch);
      if (dbItem is null) {
        return NotFound();
      }

      return Ok(ToResourceResponse(dbItem));
    }

    /// <summary>Deletes an item by id.</summary>
    [HttpDelete("items/{id:long}")]
    public IActionResult DeleteItem(long id) {
      if (!_store.Delete(id)) {
        return NotFound();
      }

      return NoContent();
    }

    private ShoppinglistItemResponse ToResourceResponse(PersistentShoppingListItem dbItem) {
      var routeValues = new { id = dbItem.Id };
      ShoppinglistItemResponse itemResponse = new() { Id = dbItem.Id };
      itemResponse.Data.CopyFrom(dbItem);
      itemResponse
        .AddHref(HrefType.Self, Url, nameof(GetItem), routeValues)
        .AddHref(HrefType.Put, Url, nameof(PutItem), routeValues)
        .AddHref(HrefType.Patch, Url, nameof(PatchItem), routeValues)
        .AddHref(HrefType.Delete, Url, nameof(DeleteItem), routeValues);
      return itemResponse;
    }
  }
}
