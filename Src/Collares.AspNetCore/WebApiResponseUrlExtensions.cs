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
      object? routeValues = null) where THREF : notnull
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
      where TResponse : IWebApiResponse
      where THREF : notnull {
      ArgumentNullException.ThrowIfNull(target);
      ArgumentNullException.ThrowIfNull(type);
      ArgumentNullException.ThrowIfNull(urlHelper);

      var href = urlHelper.Action(action, controller, routeValues)
        ?? throw new InvalidOperationException(
          $"Could not generate URL for action '{action ?? "(current)"}' on controller '{controller ?? "(current)"}'.");

      return target.AddHref(type, href);
    }
  }
}
