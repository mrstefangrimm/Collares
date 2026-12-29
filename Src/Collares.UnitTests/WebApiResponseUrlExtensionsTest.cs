// Copyright (c) 2026 Stefan Grimm. All rights reserved.
// Licensed under the LGPL-2.1. See LICENSE file in the project root for full license information.
//
using Collares.AspNetCore;
using Collares.UnitTests.TestModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;

namespace Collares.UnitTests.AspNetCore {

  [TestClass]
  public class WebApiResponseUrlExtensionsTest {

    class TestItemResponse : WebApiResourceResponse<ShoppingItem, long> { }

    sealed class StubUrlHelper(string? resultUrl) : IUrlHelper {
      public ActionContext ActionContext => new();
      public string? LastAction { get; private set; }
      public string? LastController { get; private set; }
      public object? LastValues { get; private set; }

      public string? Action(UrlActionContext actionContext) {
        LastAction = actionContext.Action;
        LastController = actionContext.Controller;
        LastValues = actionContext.Values;
        return resultUrl;
      }

      public string? Content(string? contentPath) => contentPath;
      public bool IsLocalUrl(string? url) => true;
      public string? Link(string? routeName, object? values) => resultUrl;
      public string? RouteUrl(UrlRouteContext routeContext) => resultUrl;
    }

    [TestMethod]
    public void AddHref_WithUrlHelper_AddsResolvedUrlAndSupportsChaining() {
      var urlHelper = new StubUrlHelper("/api/shoppinglist/items/42");
      var response = new TestItemResponse { Id = 42 };

      var returned = response.AddHref(HrefType.Self, urlHelper, "GetItem", new { id = 42 });

      Assert.AreSame(response, returned);
      Assert.AreEqual("/api/shoppinglist/items/42", response.Hrefs["self"]);
      Assert.AreEqual("GetItem", urlHelper.LastAction);
      Assert.IsNull(urlHelper.LastController);
    }

    [TestMethod]
    public void AddHref_WithController_PassesControllerToUrlHelper() {
      var urlHelper = new StubUrlHelper("/api/orders/1");
      var response = new TestItemResponse { Id = 1 };

      response.AddHref(HrefType.Get, urlHelper, "GetOrder", "Orders", new { id = 1 });

      Assert.AreEqual("/api/orders/1", response.Hrefs["get"]);
      Assert.AreEqual("GetOrder", urlHelper.LastAction);
      Assert.AreEqual("Orders", urlHelper.LastController);
    }

    [TestMethod]
    public void AddHref_WhenUrlHelperReturnsNull_ThrowsInvalidOperationException() {
      var urlHelper = new StubUrlHelper(null);
      var response = new TestItemResponse { Id = 1 };

      Assert.Throws<InvalidOperationException>(() =>
        response.AddHref(HrefType.Self, urlHelper, "MissingAction"));
    }
  }
}
