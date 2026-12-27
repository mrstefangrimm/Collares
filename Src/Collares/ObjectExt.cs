// Copyright (c) 2020-2023 Stefan Grimm. All rights reserved.
// Licensed under the GPL. See LICENSE file in the project root for full license information.
//
using System.Reflection;

namespace Collares {

  public static class ObjectExt {
    public static T1 CopyFrom<T1, T2>(this T1 destination, T2 source) where T1 : class where T2 : class {
      if (destination is null) throw new ArgumentNullException(nameof(destination));
      if (source is null) throw new ArgumentNullException(nameof(source));

      PropertyInfo[] srcFields = source.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty);
      PropertyInfo[] destFields = destination.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.SetProperty);

      foreach (var property in srcFields) {
        var dest = destFields.FirstOrDefault(x => x.Name == property.Name && x.PropertyType == property.PropertyType);
        if (dest != null && dest.CanWrite) {
          dest.SetValue(destination, property.GetValue(source, null), null);
        }
      }

      return destination;
    }
  }
}
