// Copyright (c) 2020-2021 Stefan Grimm. All rights reserved.
// Licensed under the GPL. See LICENSE file in the project root for full license information.
//
namespace Collares.Base {

  public interface WebApiResponse {
    string Type { get; }
    IDictionary<string, string> Hrefs { get; }
  }
}
