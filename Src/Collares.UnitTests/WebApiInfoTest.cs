// Copyright (c) 2021-2026 Stefan Grimm. All rights reserved.
// Licensed under the LGPL-2.1. See LICENSE file in the project root for full license information.
//
using Collares.UnitTests.TestModel;
using System.Text.Json;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Collares.UnitTests.Info {
#pragma warning restore IDE0130 // Namespace does not match folder structure

  using ShoppingListInfoResponse = WebApiInfoResponse<object>;
  using ShoppingListItemsInfoResponse = WebApiInfoResponse<ShoppingListItemsInfo>;

  [TestClass]
  public class WebApiInfoTest {

    [TestMethod]
    public void InfoResponse_WithAndWithoutData_RoundTripsJson() {

      var resp1 = new ShoppingListItemsInfoResponse();
      resp1.Data.TotalPrice = 6.48m;
      resp1.Data.AvgPrice = 3.24m;

      var resp2 = new ShoppingListInfoResponse();

      string jsonResp1 = JsonSerializer.Serialize(resp1);
      string jsonResp2 = JsonSerializer.Serialize(resp2);

      var desResp1 = JsonSerializer.Deserialize<ShoppingListItemsInfoResponse>(jsonResp1);
      var desResp2 = JsonSerializer.Deserialize<ShoppingListInfoResponse>(jsonResp2);

      Assert.AreEqual("info", desResp1!.Type);
      Assert.AreEqual("info", desResp2!.Type);
      Assert.AreEqual(6.48m, desResp1.Data.TotalPrice);
      Assert.AreEqual(3.24m, desResp1.Data.AvgPrice);
      Assert.IsNotNull(desResp2.Data);
    }

    [TestMethod]
    public void InfoResponse_WithHref_RoundTripsJson() {

      const string hrefPost = "/api/shoppinglists/info";

      var resp2 = new ShoppingListInfoResponse();
      resp2.AddHref(HrefType.Post, hrefPost);
     
      string jsonResp2 = JsonSerializer.Serialize(resp2);

      var desResp2 = JsonSerializer.Deserialize<ShoppingListInfoResponse>(jsonResp2);

      Assert.IsNotNull(desResp2!.Data);

      Assert.AreEqual(hrefPost, desResp2.Hrefs["post"]);
    }

    [TestMethod]
    public void AddHref_PreservesUrlCasing_SupportsFluentChainingAndOverwrite() {
      const string mixedCaseUrl = "/api/ShoppingLists/AbC123?token=XyZ";
      const string updatedUrl = "/api/ShoppingLists/Updated";

      var resp = new ShoppingListInfoResponse()
        .AddHref(HrefType.Self, mixedCaseUrl)
        .AddHref(HrefType.Post, mixedCaseUrl)
        .AddHref(HrefType.Post, updatedUrl);

      Assert.AreEqual(mixedCaseUrl, resp.Hrefs["self"]);
      Assert.AreEqual(updatedUrl, resp.Hrefs["post"]);
    }

  }
}
