// Copyright (c) 2021-2026 Stefan Grimm. All rights reserved.
// Licensed under the LGPL-2.1. See LICENSE file in the project root for full license information.
//
using Collares.Base;
using Collares.UnitTests.TestModel;
using System.Text.Json;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Collares.UnitTests.Collection {
#pragma warning restore IDE0130 // Namespace does not match folder structure

  using ShoppingItemsResponse = WebApiCollectionResponse<ShoppingItemResponse, ShoppingItem>;
  using ShoppingItemsGuidResponse = WebApiCollectionResponse<ShoppingItemGuidResponse>;

  class ShoppingItemResponse : WebApiResourceResponse<ShoppingItem, long> {
  }
  class ShoppingItemGuidResponse : WebApiResourceResponse<ShoppingItem, Guid> {
  }

  // Not recommended: inherits from WebApiResourceResponseBase instead of WebApiResourceResponse
  // and leaves `Data` uninitialized (compare with ShoppingListResponse above).
  class CollectionResponseNotRecommended : WebApiCollectionResponseBase<ShoppingItemResponse, ShoppingItem> {
  }

  [TestClass]
  public class WebApiCollectionTest {

    [TestMethod]
    public void CollectionResponse_WithItemsAndHrefs_RoundTripsJson() {

      const string hrefPost = "/api/shoppinglists/4/items";

      var item1Response = new ShoppingItemResponse() {
        Id = 1
      };
      item1Response.Data.Product = "apples";
      item1Response.Data.Price = 3.49m;
      item1Response.AddHref(HrefType.Delete, hrefPost + "/1");

      var item2Response = new ShoppingItemResponse() {
        Id = 2
      };
      item2Response.Data.Product = "pears";
      item2Response.Data.Price = 2.99m;
      item2Response.AddHref(HrefType.Delete, hrefPost + "/2");

      var resp1 = new ShoppingItemsResponse();
      resp1.Data.Add(item1Response);
      resp1.Data.Add(item2Response);
      resp1.AddHref(HrefType.Post, hrefPost);

      var resp2 = new CollectionResponseNotRecommended {
        Data = []
      };
      resp2.Data.Add(item1Response);
      resp2.Data.Add(item2Response);
      resp2.AddHref(HrefType.Post, hrefPost);

      string jsonResp1 = JsonSerializer.Serialize(resp1);
      string jsonResp2 = JsonSerializer.Serialize(resp2);

      var desResp1 = JsonSerializer.Deserialize<ShoppingItemsResponse>(jsonResp1);
      var desResp2 = JsonSerializer.Deserialize<CollectionResponseNotRecommended>(jsonResp2);

      Assert.AreEqual("collection", desResp1!.Type);
      Assert.AreEqual("collection", desResp2!.Type);
      Assert.HasCount(2, desResp1.Data);
      Assert.HasCount(2, desResp2.Data);

      Assert.AreEqual(1, desResp1.Data.First().Id);
      Assert.AreEqual(2, desResp1.Data.Last().Id);
      Assert.AreEqual("apples", desResp1.Data.First().Data.Product);
      Assert.AreEqual("apples", desResp2.Data.First().Data.Product);
      Assert.AreEqual("pears", desResp1.Data.Last().Data.Product);
      Assert.AreEqual("pears", desResp2.Data.Last().Data.Product);

      Assert.AreEqual(hrefPost, desResp1.Hrefs["post"]);
      Assert.AreEqual(hrefPost, desResp2.Hrefs["post"]);
      Assert.AreEqual(hrefPost + "/1", desResp1.Data.First().Hrefs["delete"]);
      Assert.AreEqual(hrefPost + "/2", desResp1.Data.Last().Hrefs["delete"]);
    }

    [TestMethod]
    public void CollectionResponse_WithSingleGenericParameterAndGuidId_RoundTripsJson() {
      var id = Guid.NewGuid();
      var item = new ShoppingItemGuidResponse { Id = id };
      item.Data.Product = "apples";
      item.Data.Price = 3.49m;

      var collection = new ShoppingItemsGuidResponse();
      collection.Data.Add(item);
      collection.AddHref(HrefType.Self, "/api/shoppinglists/items");

      string json = JsonSerializer.Serialize(collection);
      var deserialized = JsonSerializer.Deserialize<ShoppingItemsGuidResponse>(json);

      Assert.IsNotNull(deserialized);
      Assert.AreEqual("collection", deserialized.Type);
      Assert.HasCount(1, deserialized.Data);
      Assert.AreEqual(id, deserialized.Data.First().Id);
      Assert.AreEqual("apples", deserialized.Data.First().Data.Product);
    }
  }
}
