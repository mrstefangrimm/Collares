// Copyright (c) 2026 Stefan Grimm. All rights reserved.
// Licensed under the LGPL-2.1. See LICENSE file in the project root for full license information.
//
using Collares.WebApiExample.Controllers;
using Collares.WebApiExample.Domain;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Collares.WebApiExampleTests {

  public class ShoppinglistApiTests {

    [Fact]
    public async Task GetItems_ReturnsCollectionWithLowercaseHrefsAndInitialItems() {
      using var factory = new CustomWebApplicationFactory();
      using var client = factory.CreateClient();

      var response = await client.GetFromJsonAsync<WebApiCollectionResponse<ShoppinglistItemResponse, ShoppingListItem>>("/api/shoppinglist/items", cancellationToken: TestContext.Current.CancellationToken);

      Assert.NotNull(response);
      Assert.Equal("collection", response.Type);
      Assert.Equal("/api/shoppinglist/items", response.Hrefs["self"]);
      Assert.Equal("/api/shoppinglist/items", response.Hrefs["post"]);

      Assert.Equal(2, response.Data.Count);
      var first = response.Data.First();
      Assert.Equal("resource", first.Type);
      Assert.Equal(1, first.Id);
      Assert.Equal("apples", first.Data.Product);
      Assert.Equal(3.49m, first.Data.Price);
      Assert.Equal("/api/shoppinglist/items/1", first.Hrefs["self"]);
      Assert.Equal("/api/shoppinglist/items/1", first.Hrefs["delete"]);
    }

    [Fact]
    public async Task GetItemsInfo_ReturnsInfoWithItemCountAndHrefs() {
      using var factory = new CustomWebApplicationFactory();
      using var client = factory.CreateClient();

      var response = await client.GetFromJsonAsync<WebApiInfoResponse<ShoppinglistInfo>>("/api/shoppinglist/items/info", cancellationToken: TestContext.Current.CancellationToken);

      Assert.NotNull(response);
      Assert.Equal("info", response.Type);
      Assert.Equal("Shoppinglist Controller", response.Data.Name);
      Assert.Equal(2, response.Data.NumberOfItems);
      Assert.Equal("/api/shoppinglist/items/info", response.Hrefs["self"]);
      Assert.Equal("/api/shoppinglist/items", response.Hrefs["get"]);
      Assert.Equal("/api/shoppinglist/items", response.Hrefs["post"]);
    }

    [Fact]
    public async Task GetItem_ExistingId_ReturnsResourceWithHrefs() {
      using var factory = new CustomWebApplicationFactory();
      using var client = factory.CreateClient();

      var response = await client.GetFromJsonAsync<ShoppinglistItemResponse>("/api/shoppinglist/items/2", cancellationToken: TestContext.Current.CancellationToken);

      Assert.NotNull(response);
      Assert.Equal("resource", response.Type);
      Assert.Equal(2, response.Id);
      Assert.Equal("pears", response.Data.Product);
      Assert.Equal(2.99m, response.Data.Price);
      Assert.Equal("/api/shoppinglist/items/2", response.Hrefs["self"]);
    }

    [Fact]
    public async Task GetItem_UnknownId_ReturnsNotFound() {
      using var factory = new CustomWebApplicationFactory();
      using var client = factory.CreateClient();

      var httpResponse = await client.GetAsync("/api/shoppinglist/items/999", TestContext.Current.CancellationToken);

      Assert.Equal(HttpStatusCode.NotFound, httpResponse.StatusCode);
    }

    [Fact]
    public async Task PostItem_CreatesNewItemAndFollowsSelfHref() {
      using var factory = new CustomWebApplicationFactory();
      using var client = factory.CreateClient();

      var newItem = new ShoppingListItem { Product = "bananas", Price = 1.99m };
      var postResponse = await client.PostAsJsonAsync("/api/shoppinglist/items", newItem, cancellationToken: TestContext.Current.CancellationToken);

      Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
      var created = await postResponse.Content.ReadFromJsonAsync<ShoppinglistItemResponse>(cancellationToken: TestContext.Current.CancellationToken);
      Assert.NotNull(created);
      Assert.Equal("bananas", created.Data.Product);
      Assert.Equal(1.99m, created.Data.Price);

      var fetched = await client.GetFromJsonAsync<ShoppinglistItemResponse>(created.Hrefs["self"], cancellationToken: TestContext.Current.CancellationToken);
      Assert.NotNull(fetched);
      Assert.Equal(created.Id, fetched.Id);
      Assert.Equal("bananas", fetched.Data.Product);
    }

    [Fact]
    public async Task PutItem_WhenMissingCreates201_WhenExistingReplaces200() {
      using var factory = new CustomWebApplicationFactory();
      using var client = factory.CreateClient();

      var initial = new ShoppingListItem { Product = "oranges", Price = 4.29m };
      var createResponse = await client.PutAsJsonAsync("/api/shoppinglist/items/50", initial, cancellationToken: TestContext.Current.CancellationToken);
      Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

      var created = await createResponse.Content.ReadFromJsonAsync<ShoppinglistItemResponse>(cancellationToken: TestContext.Current.CancellationToken);
      Assert.NotNull(created);
      Assert.Equal(50, created.Id);
      Assert.Equal("oranges", created.Data.Product);

      var replacement = new ShoppingListItem { Product = "blood oranges", Price = 5.49m };
      var updateResponse = await client.PutAsJsonAsync(created.Hrefs["put"], replacement, cancellationToken: TestContext.Current.CancellationToken);
      Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

      var updated = await updateResponse.Content.ReadFromJsonAsync<ShoppinglistItemResponse>(cancellationToken: TestContext.Current.CancellationToken);
      Assert.NotNull(updated);
      Assert.Equal(50, updated.Id);
      Assert.Equal("blood oranges", updated.Data.Product);
      Assert.Equal(5.49m, updated.Data.Price);
    }

    [Fact]
    public async Task PatchItem_UpdatesProvidedFieldsOnly() {
      using var factory = new CustomWebApplicationFactory();
      using var client = factory.CreateClient();

      var patch = new ShoppingListItemPatch { Price = 4.99m };
      var patchResponse = await client.PatchAsJsonAsync("/api/shoppinglist/items/1", patch, cancellationToken: TestContext.Current.CancellationToken);

      Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);
      var updated = await patchResponse.Content.ReadFromJsonAsync<ShoppinglistItemResponse>(cancellationToken: TestContext.Current.CancellationToken);
      Assert.NotNull(updated);
      Assert.Equal(1, updated.Id);
      Assert.Equal("apples", updated.Data.Product);
      Assert.Equal(4.99m, updated.Data.Price);
    }

    [Fact]
    public async Task DeleteItem_RemovesItemAndSubsequentGetReturnsNotFound() {
      using var factory = new CustomWebApplicationFactory();
      using var client = factory.CreateClient();

      var item = await client.GetFromJsonAsync<ShoppinglistItemResponse>("/api/shoppinglist/items/2", cancellationToken: TestContext.Current.CancellationToken);
      Assert.NotNull(item);

      var deleteResponse = await client.DeleteAsync(item.Hrefs["delete"], TestContext.Current.CancellationToken);
      Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

      var getAfterDelete = await client.GetAsync(item.Hrefs["self"], TestContext.Current.CancellationToken);
      Assert.Equal(HttpStatusCode.NotFound, getAfterDelete.StatusCode);
    }
  }
}
