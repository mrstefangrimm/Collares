// Copyright (c) 2020-2026 Stefan Grimm. All rights reserved.
// Licensed under the LGPL-2.1. See LICENSE file in the project root for full license information.
//
using Collares.Base;

namespace Collares {

  public enum PredefinedWebApiResponseType {
    Resource,
    Collection,
    Info
  }

  public static class WebApiResponseType {
    public static readonly Val2Type<PredefinedWebApiResponseType> Resource = new(PredefinedWebApiResponseType.Resource);
    public static readonly Val2Type<PredefinedWebApiResponseType> Collection = new(PredefinedWebApiResponseType.Collection);
    public static readonly Val2Type<PredefinedWebApiResponseType> Info = new(PredefinedWebApiResponseType.Info);
  }

  public enum GenericHrefType {
    Self,
    Get,
    Post,
    Put,
    Patch,
    Delete
  }

  public static class HrefType {
    public static readonly Val2Type<GenericHrefType> Self = new(GenericHrefType.Self);
    public static readonly Val2Type<GenericHrefType> Get = new(GenericHrefType.Get);
    public static readonly Val2Type<GenericHrefType> Post = new(GenericHrefType.Post);
    public static readonly Val2Type<GenericHrefType> Put = new(GenericHrefType.Put);
    public static readonly Val2Type<GenericHrefType> Patch = new(GenericHrefType.Patch);
    public static readonly Val2Type<GenericHrefType> Delete = new(GenericHrefType.Delete);
  }

  public static class WebApiUtil {

    public static TResponse AddHref<TResponse, THREF>(this TResponse target, Val2Type<THREF> type, string value) where THREF : notnull
      where TResponse : IWebApiResponse {
      if (target is null || type.ToString() is null) throw new ArgumentNullException(nameof(target));
      if (type is null) throw new ArgumentNullException(nameof(type));
      if (value is null) throw new ArgumentNullException(nameof(value));

      target.Hrefs[type.ToString()!] = value;
      return target;
    }
  }

  public class Val2Type<T> where T : notnull {

    public Val2Type(T val) {
      if (val is null) throw new ArgumentNullException(nameof(val));

      Val = val;
    }

    public T Val { get; }

    public override string ToString() => Val.ToString()!.ToLowerInvariant();

  }

}