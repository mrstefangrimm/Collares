// Copyright (c) 2026 Stefan Grimm. All rights reserved.
// Licensed under the LGPL-2.1. See LICENSE file in the project root for full license information.
//
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Collares.WebApiExampleTests {

  public class CustomWebApplicationFactory : WebApplicationFactory<Program> {
    protected override void ConfigureWebHost(IWebHostBuilder builder) {
      builder.ConfigureServices(services => {
        // InMemoryShoppingListStore is registered as a singleton per factory instance,
        // giving each test its own isolated in-memory shopping list.
      });
    }
  }
}
