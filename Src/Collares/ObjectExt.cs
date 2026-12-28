// Copyright (c) 2020-2026 Stefan Grimm. All rights reserved.
// Licensed under the LGPL-2.1. See LICENSE file in the project root for full license information.
//
using System.Collections.Concurrent;
using System.Reflection;

namespace Collares {

  public static class ObjectExt {
    private static readonly ConcurrentDictionary<(Type Source, Type Destination), (PropertyInfo Source, PropertyInfo Destination)[]> _propertyMapCache = new();

    public static T1 CopyFrom<T1, T2>(this T1 destination, T2 source) where T1 : class where T2 : class {
      if (destination is null) throw new ArgumentNullException(nameof(destination));
      if (source is null) throw new ArgumentNullException(nameof(source));

      var pairs = _propertyMapCache.GetOrAdd(
        (source.GetType(), destination.GetType()),
        static key => BuildPropertyMap(key.Source, key.Destination));

      foreach (var (srcProp, destProp) in pairs) {
        destProp.SetValue(destination, srcProp.GetValue(source, null), null);
      }

      return destination;
    }

    private static (PropertyInfo Source, PropertyInfo Destination)[] BuildPropertyMap(Type sourceType, Type destinationType) {
      PropertyInfo[] srcFields = sourceType.GetProperties(BindingFlags.Instance | BindingFlags.Public);
      PropertyInfo[] destFields = destinationType.GetProperties(BindingFlags.Instance | BindingFlags.Public);

      var destByName = new Dictionary<string, PropertyInfo>(destFields.Length, StringComparer.Ordinal);
      foreach (var dest in destFields) {
        if (dest.CanWrite && dest.GetSetMethod(nonPublic: false) is not null) {
          destByName[dest.Name] = dest;
        }
      }

      var matches = new List<(PropertyInfo Source, PropertyInfo Destination)>();
      foreach (var src in srcFields) {
        if (!src.CanRead || src.GetGetMethod(nonPublic: false) is null) {
          continue;
        }
        if (destByName.TryGetValue(src.Name, out var dest) && dest.PropertyType == src.PropertyType) {
          matches.Add((src, dest));
        }
      }

      return matches.ToArray();
    }
  }
}
