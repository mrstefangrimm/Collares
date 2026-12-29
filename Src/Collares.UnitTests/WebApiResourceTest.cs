// Copyright (c) 2021-2026 Stefan Grimm. All rights reserved.
// Licensed under the LGPL-2.1. See LICENSE file in the project root for full license information.
//
using Collares.Base;
using Collares.UnitTests.TestModel;
using System.Text.Json;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Collares.UnitTests.Resource {
#pragma warning restore IDE0130 // Namespace does not match folder structure

  // Not recommended: uses Collares.Base directly without `where TDATA : new()`,
  // so `Data` defaults to null and must be instantiated manually by the caller.
  using ResourceResponseNotRecommended = WebApiResourceResponseBase<ShoppingList, long>;

  using ShoppingListItems = WebApiCollectionResponse<ShoppingItemResponse, ShoppingItem>;

  class ShoppingItemResponse : WebApiResourceResponse<ShoppingItem, long> {
  }

  class ShoppingItemGuidResponse : WebApiResourceResponse<ShoppingItem, Guid> {
  }

  class ShoppingListResponse : WebApiResourceResponse<ShoppingList, long> {
    public ShoppingListItems Items { get; set; } = new ShoppingListItems();
  }

  // Not recommended: inherits from WebApiResourceResponseBase instead of WebApiResourceResponse
  // and leaves `Items` uninitialized (compare with ShoppingListResponse above).
  class ResourceResponseNotRecommended2 : WebApiResourceResponseBase<ShoppingList, long> {
    public ShoppingListItems? Items { get; set; }
  }

  [TestClass]
  public class WebApiResourceTest {

    [TestMethod]
    public void ResourceResponse_WithNestedCollectionAndHrefs_RoundTripsJson() {

      const string hrefDelete = "/api/shoppinglists/4";

      var item1Response = new ShoppingItemResponse { Id = 1 };
      item1Response.Data.Product = "apples";
      item1Response.Data.Price = 3.49m;
      var item2Response = new ShoppingItemResponse { Id = 2 };
      item2Response.Data.Product = "pears";
      item2Response.Data.Price = 2.99m;

      var resp1 = new ResourceResponseNotRecommended() {
        Id = 1,
        Data = new ShoppingList() { Shopper = "S. Hopper" },
        Hrefs = new Dictionary<string, string>() { { HrefType.Delete.ToString().ToLowerInvariant(), hrefDelete } }
      };

      var resp2 = new ShoppingListResponse {
        Id = 4
      };
      resp2.Data.Shopper = "S. Hopper";
      resp2.Data.CreationTime = DateTime.Now;
      resp2.Items.Data.Add(item1Response);
      resp2.Items.Data.Add(item2Response);
      resp2.AddHref(HrefType.Delete, hrefDelete);

      var resp3 = new ResourceResponseNotRecommended2() {
        Id = 3,
        Data = new ShoppingList() { Shopper = "S. Hopper" },
        Items = new ShoppingListItems(),
        Hrefs = new Dictionary<string, string>() { { HrefType.Delete.ToString().ToLowerInvariant(), hrefDelete } }
      };
      resp3.Items.Data.Add(item1Response);
      resp3.Items.Data.Add(item2Response);

      string jsonResp1 = JsonSerializer.Serialize(resp1);
      string jsonResp2 = JsonSerializer.Serialize(resp2);
      string jsonResp3 = JsonSerializer.Serialize(resp3);

      var desResp1 = JsonSerializer.Deserialize<ResourceResponseNotRecommended>(jsonResp1);
      var desResp2 = JsonSerializer.Deserialize<ShoppingListResponse>(jsonResp2);
      var desResp3 = JsonSerializer.Deserialize<ResourceResponseNotRecommended2>(jsonResp3);

      Assert.AreEqual("resource", desResp1!.Type);
      Assert.AreEqual(hrefDelete, desResp1.Hrefs["delete"]);
      Assert.AreEqual("S. Hopper", desResp1.Data.Shopper);

      Assert.AreEqual("resource", desResp2!.Type);
      Assert.AreEqual(hrefDelete, desResp2.Hrefs["delete"]);
      Assert.AreEqual(4, desResp2.Id);
      Assert.AreEqual("S. Hopper", desResp2.Data.Shopper);
      Assert.AreEqual("apples", desResp2.Items.Data.First().Data.Product);
      Assert.AreEqual("pears", desResp2.Items.Data.Last().Data.Product);

      Assert.AreEqual("resource", desResp3!.Type);
      Assert.AreEqual(hrefDelete, desResp3.Hrefs["delete"]);
      Assert.AreEqual("S. Hopper", desResp3.Data.Shopper);
      Assert.AreEqual("apples", desResp3.Items?.Data.First().Data.Product);
      Assert.AreEqual("pears", desResp3.Items?.Data.Last().Data.Product);
    }

    [TestMethod]
    public void ResourceResponse_WithCustomGuidId_RoundTripsJson() {
      var id = Guid.NewGuid();
      var resp = new ShoppingItemGuidResponse { Id = id };
      resp.Data.Product = "bananas";
      resp.Data.Price = 1.99m;

      string json = JsonSerializer.Serialize(resp);
      var deserialized = JsonSerializer.Deserialize<ShoppingItemGuidResponse>(json);

      Assert.IsNotNull(deserialized);
      Assert.AreEqual("resource", deserialized.Type);
      Assert.AreEqual(id, deserialized.Id);
      Assert.AreEqual("bananas", deserialized.Data.Product);
    }
  }
}
