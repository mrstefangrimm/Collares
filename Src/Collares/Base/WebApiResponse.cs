// Copyright (c) 2020-2026 Stefan Grimm. All rights reserved.
// Licensed under the LGPL-2.1. See LICENSE file in the project root for full license information.
//
namespace Collares.Base {

  public interface IWebApiResponse {
    string Type { get; }
    IDictionary<string, string> Hrefs { get; }
  }
}
