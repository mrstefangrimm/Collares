// Copyright (c) 2026 Stefan Grimm. All rights reserved.
// Licensed under the LGPL-2.1. See LICENSE file in the project root for full license information.
//
using Collares.Base;
using Microsoft.AspNetCore.Mvc;

namespace Collares.AspNetCore {

  public static class WebApiResponseUrlExtensions {

    public static TResponse AddHref<TResponse, THREF>(
      this TResponse target,
      Val2Type<THREF> type,
      IUrlHelper urlHelper,
      string? action,
      object? routeValues = null)
      where TResponse : IWebApiResponse {
      return target.AddHref(type, urlHelper, action, controller: null, routeValues);
    }

    public static TResponse AddHref<TResponse, THREF>(
      this TResponse target,
      Val2Type<THREF> type,
      IUrlHelper urlHelper,
      string? action,
      string? controller,
      object? routeValues = null)
      where TResponse : IWebApiResponse {
      if (target is null) throw new ArgumentNullException(nameof(target));
      if (type is null) throw new ArgumentNullException(nameof(type));
      if (urlHelper is null) throw new ArgumentNullException(nameof(urlHelper));

      var href = urlHelper.Action(action, controller, routeValues)
        ?? throw new InvalidOperationException(
          $"Could not generate URL for action '{action ?? "(current)"}' on controller '{controller ?? "(current)"}'.");

      return target.AddHref(type, href);
    }
  }
}
