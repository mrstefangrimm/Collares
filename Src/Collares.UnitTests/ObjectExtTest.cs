// Copyright (c) 2023-2026 Stefan Grimm. All rights reserved.
// Licensed under the LGPL-2.1. See LICENSE file in the project root for full license information.
//

namespace Collares.UnitTests.ObjectExtension {

  [TestClass]
  public class ObjectExtTest {

    class Simple {
      public int M1 { get; set; }
      public int M2 { get; internal set; }
      internal int M3 { get; set; }
    }

    class ComplexNonNullableField {
      public int M1 { get; set; }
      public int M2 { get; internal set; }
      internal int M3 { get; set; }
      #pragma warning disable CS8618 // Non-nullable for testing purposes
      public Simple M4 { get; set; }
      #pragma warning restore CS8618 // Non-nullable for testing purposes
    }

    class ComplexNullableField {
      public int M1 { get; set; }
      public int M2 { get; internal set; }
      internal int M3 { get; set; }
      public Simple? M4 { get; set; }
    }

    class NotTheSameNonNullableField {
      #pragma warning disable CS8618 // Non-nullable for testing purposes
      public string M1 { get; set; }
      #pragma warning restore CS8618 // Non-nullable for testing purposes
      public int M2 { get; internal set; }
      internal int M3 { get; set; }
    }

    class NotTheSameNullableField {
      public string? M1 { get; set; }
      public int M2 { get; internal set; }
      internal int M3 { get; set; }
    }

    [TestMethod]
    public void CopyFrom_SimpleToSimpleClass_AllPublicPropertiesAreCopied() {

      // Arrange
      Simple source = new() { M1 = 1, M2 = 2, M3 = 3 };
      Simple target = new() { M1 = 0, M2 = 0, M3 = 0 };

      // Act
      target.CopyFrom(source);

      // Assert
      Assert.AreEqual(1, target.M1);
      Assert.AreEqual(0, target.M2);
      Assert.AreEqual(0, target.M3);

    }

    [TestMethod]
    public void CopyFrom_SimpleToNotTheSameClass_AllPublicPropertiesWithSameTypeAreCopied() {

      // Arrange
      Simple source = new() { M1 = 1, M2 = 2, M3 = 3 };
      NotTheSameNonNullableField target = new() { M1 = string.Empty, M2 = 0, M3 = 0 };

      // Act
      target.CopyFrom(source);

      // Assert
      Assert.AreEqual(string.Empty, target.M1);
      Assert.AreEqual(0, target.M2);
      Assert.AreEqual(0, target.M3);

    }

    [TestMethod]
    public void CopyFrom_SimpleToNotTheSameNullableClass_AllPublicPropertiesWithSameTypeAreCopied() {

      // Arrange
      Simple source = new() { M1 = 1, M2 = 2, M3 = 3 };
      NotTheSameNullableField target = new() { M1 = "initial", M2 = 0, M3 = 0 };

      // Act
      target.CopyFrom(source);

      // Assert
      Assert.AreEqual("initial", target.M1);
      Assert.AreEqual(0, target.M2);
      Assert.AreEqual(0, target.M3);
    }

    [TestMethod]
    public void CopyFrom_NotTheSameNonNullableToNullable_CopiesPublicStringProperty() {

      // Arrange
      NotTheSameNonNullableField source = new() { M1 = "hello", M2 = 2, M3 = 3 };
      NotTheSameNullableField target = new() { M1 = null, M2 = 0, M3 = 0 };

      // Act
      target.CopyFrom(source);

      // Assert
      Assert.AreEqual("hello", target.M1);
      Assert.AreEqual(0, target.M2);
      Assert.AreEqual(0, target.M3);
    }

    [TestMethod]
    public void CopyFrom_NotTheSameNullableToNonNullable_CopiesValueAndNull() {

      // Arrange
      NotTheSameNullableField sourceWithValue = new() { M1 = "world", M2 = 2, M3 = 3 };
      NotTheSameNullableField sourceWithNull = new() { M1 = null, M2 = 2, M3 = 3 };
      NotTheSameNonNullableField target = new() { M1 = "initial", M2 = 0, M3 = 0 };

      // Act & Assert (non-null)
      target.CopyFrom(sourceWithValue);
      Assert.AreEqual("world", target.M1);
      Assert.AreEqual(0, target.M2);
      Assert.AreEqual(0, target.M3);

      // Act & Assert (null)
      target.CopyFrom(sourceWithNull);
      Assert.IsNull(target.M1);
    }

    [TestMethod]
    public void CopyFrom_ComplexToComplexClass_AllPublicPropertiesAreCopied() {

      // Arrange
      Simple m4 = new() { M1 = 1, M2 = 2, M3 = 3 };
      ComplexNonNullableField source = new() { M1 = 1, M2 = 2, M3 = 3, M4 = m4 };
      ComplexNonNullableField target = new() { M1 = 0, M2 = 0, M3 = 0, M4 = new () { M1 = 0, M2 = 0, M3 = 0 } };

      // Act
      target.CopyFrom(source);

      // Assert
      Assert.AreEqual(1, target.M1);
      Assert.AreEqual(0, target.M2);
      Assert.AreEqual(0, target.M3);
      Assert.AreSame(m4, target.M4);
    }

    [TestMethod]
    public void CopyFrom_ComplexNullableToComplexNullable_CopiesValueAndNull() {

      // Arrange
      Simple m4 = new() { M1 = 1, M2 = 2, M3 = 3 };
      ComplexNullableField sourceWithValue = new() { M1 = 1, M2 = 2, M3 = 3, M4 = m4 };
      ComplexNullableField sourceWithNull = new() { M1 = 4, M2 = 5, M3 = 6, M4 = null };
      ComplexNullableField target = new() { M1 = 0, M2 = 0, M3 = 0, M4 = new() };

      // Act & Assert (non-null)
      target.CopyFrom(sourceWithValue);
      Assert.AreEqual(1, target.M1);
      Assert.AreEqual(0, target.M2);
      Assert.AreEqual(0, target.M3);
      Assert.AreSame(m4, target.M4);

      // Act & Assert (null)
      target.CopyFrom(sourceWithNull);
      Assert.AreEqual(4, target.M1);
      Assert.AreEqual(0, target.M2);
      Assert.AreEqual(0, target.M3);
      Assert.IsNull(target.M4);
    }

    [TestMethod]
    public void CopyFrom_ComplexNonNullableToComplexNullable_CopiesAllPublicProperties() {

      // Arrange
      Simple m4 = new() { M1 = 1, M2 = 2, M3 = 3 };
      ComplexNonNullableField source = new() { M1 = 1, M2 = 2, M3 = 3, M4 = m4 };
      ComplexNullableField target = new() { M1 = 0, M2 = 0, M3 = 0, M4 = null };

      // Act
      target.CopyFrom(source);

      // Assert
      Assert.AreEqual(1, target.M1);
      Assert.AreEqual(0, target.M2);
      Assert.AreEqual(0, target.M3);
      Assert.AreSame(m4, target.M4);
    }

    [TestMethod]
    public void CopyFrom_ComplexNullableToComplexNonNullable_CopiesValueAndNull() {

      // Arrange
      Simple m4 = new() { M1 = 1, M2 = 2, M3 = 3 };
      ComplexNullableField sourceWithValue = new() { M1 = 1, M2 = 2, M3 = 3, M4 = m4 };
      ComplexNullableField sourceWithNull = new() { M1 = 4, M2 = 5, M3 = 6, M4 = null };
      ComplexNonNullableField target = new() { M1 = 0, M2 = 0, M3 = 0, M4 = new() };

      // Act & Assert (non-null)
      target.CopyFrom(sourceWithValue);
      Assert.AreEqual(1, target.M1);
      Assert.AreEqual(0, target.M2);
      Assert.AreEqual(0, target.M3);
      Assert.AreSame(m4, target.M4);

      // Act & Assert (null)
      target.CopyFrom(sourceWithNull);
      Assert.AreEqual(4, target.M1);
      Assert.AreEqual(0, target.M2);
      Assert.AreEqual(0, target.M3);
      Assert.IsNull(target.M4);
    }

    [TestMethod]
    public void CopyFrom_NullArguments_ThrowsArgumentNullException() {
      Simple valid = new() { M1 = 1 };
      Simple? nullObj = null;

      Assert.Throws<System.ArgumentNullException>(() => nullObj!.CopyFrom(valid));
      Assert.Throws<System.ArgumentNullException>(() => valid.CopyFrom(nullObj!));
    }

  }
}
