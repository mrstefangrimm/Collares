// Copyright (c) 2020-2026 Stefan Grimm. All rights reserved.
// Licensed under the LGPL-2.1. See LICENSE file in the project root for full license information.
//
namespace Collares.Base {

  public abstract class WebApiResponseBase<TDATA> : IWebApiResponse {
    public abstract string Type { get; }
    public abstract TDATA Data { get; set; }
    public IDictionary<string, string> Hrefs { get; set; } = new Dictionary<string, string>();
  }

  public class WebApiResourceResponseBase<TDATA, TID> : WebApiResponseBase<TDATA> {
    public override string Type => WebApiResponseType.Resource.ToString();
    public override TDATA Data { get; set; } = default!;

    public TID Id { get; set; } = default!;
  }

  public class WebApiCollectionResponseBase<TRESPONSE> : WebApiResponseBase<ICollection<TRESPONSE>> where TRESPONSE : IWebApiResponse {
    public override string Type => WebApiResponseType.Collection.ToString();
    public override ICollection<TRESPONSE> Data { get; set; } = default!;
  }

  public class WebApiCollectionResponseBase<TRESPONSE, TDATA> : WebApiCollectionResponseBase<TRESPONSE> where TRESPONSE : WebApiResponseBase<TDATA> {
  }

  public class WebApiInfoResponseBase<TDATA> : WebApiResponseBase<TDATA> {
    public override string Type => WebApiResponseType.Info.ToString();
    public override TDATA Data { get; set; } = default!;
  }

}
