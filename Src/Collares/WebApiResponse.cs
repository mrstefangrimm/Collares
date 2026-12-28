// Copyright (c) 2020-2026 Stefan Grimm. All rights reserved.
// Licensed under the LGPL-2.1. See LICENSE file in the project root for full license information.
//
using Collares.Base;

namespace Collares {

  public abstract class WebApiResourceResponse<TDATA, TID> : WebApiResourceResponseBase<TDATA, TID> where TDATA : new() {
    public override string Type => WebApiResponseType.Resource.ToString();
    public override TDATA Data { get; set; } = new TDATA();
  }

  public class WebApiCollectionResponse<TRESPONSE> : WebApiCollectionResponseBase<TRESPONSE> where TRESPONSE : IWebApiResponse {
    public override ICollection<TRESPONSE> Data { get; set; } = new List<TRESPONSE>();
  }

  public sealed class WebApiCollectionResponse<TRESPONSE, TDATA> : WebApiCollectionResponse<TRESPONSE> where TRESPONSE : WebApiResponseBase<TDATA> where TDATA : new() {
  }

  public sealed class WebApiInfoResponse<TDATA> : WebApiInfoResponseBase<TDATA> where TDATA : new() {
    public override string Type => WebApiResponseType.Info.ToString();
    public override TDATA Data { get; set; } = new TDATA();
  }

}
