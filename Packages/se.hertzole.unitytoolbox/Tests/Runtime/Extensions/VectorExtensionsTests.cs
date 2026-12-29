using System.Collections;
using NUnit.Framework;
using UnityEngine;

namespace Hertzole.UnityToolbox.Tests
{
    public class VectorExtensionsTests
    {
        public static IEnumerable ToInt_Vector2Cases()
        {
            yield return new TestCaseData(new Vector2(1, 2f)).Returns(new Vector2Int(1, 2));
            yield return new TestCaseData(new Vector2(1.5f, 2.5f)).Returns(new Vector2Int(2, 2));
            yield return new TestCaseData(new Vector2(1.1f, 2.51f)).Returns(new Vector2Int(1, 3));
        }

        public static IEnumerable FloorToInt_Vector2Cases()
        {
            yield return new TestCaseData(new Vector2(1.9f, 2.51f)).Returns(new Vector2Int(1, 2));
            yield return new TestCaseData(new Vector2(1.5f, 2.5f)).Returns(new Vector2Int(1, 2));
            yield return new TestCaseData(new Vector2(1, 2f)).Returns(new Vector2Int(1, 2));
        }

        public static IEnumerable CecilToInt_Vector2Cases()
        {
            yield return new TestCaseData(new Vector2(1.1f, 2.9f)).Returns(new Vector2Int(2, 3));
            yield return new TestCaseData(new Vector2(1.5f, 2.5f)).Returns(new Vector2Int(2, 3));
            yield return new TestCaseData(new Vector2(1, 2f)).Returns(new Vector2Int(1, 2));
        }

        public static IEnumerable ToInt_Vector3Cases()
        {
            yield return new TestCaseData(new Vector3(1.1f, 2.51f, 3.9f)).Returns(new Vector3Int(1, 3, 4));
            yield return new TestCaseData(new Vector3(1.5f, 2.5f, 3.5f)).Returns(new Vector3Int(2, 2, 4));
            yield return new TestCaseData(new Vector3(1, 2f, 3f)).Returns(new Vector3Int(1, 2, 3));
        }

        public static IEnumerable FloorToInt_Vector3Cases()
        {
            yield return new TestCaseData(new Vector3(1.1f, 2.51f, 3.9f)).Returns(new Vector3Int(1, 2, 3));
            yield return new TestCaseData(new Vector3(1.5f, 2.5f, 3.5f)).Returns(new Vector3Int(1, 2, 3));
            yield return new TestCaseData(new Vector3(1, 2f, 3f)).Returns(new Vector3Int(1, 2, 3));
        }

        public static IEnumerable CecilToInt_Vector3Cases()
        {
            yield return new TestCaseData(new Vector3(1.1f, 2.9f, 3.9f)).Returns(new Vector3Int(2, 3, 4));
            yield return new TestCaseData(new Vector3(1.5f, 2.5f, 3.5f)).Returns(new Vector3Int(2, 3, 4));
            yield return new TestCaseData(new Vector3(1, 2f, 3f)).Returns(new Vector3Int(1, 2, 3));
        }

        public static IEnumerable Floor_Vector2Cases()
        {
            yield return new TestCaseData(new Vector2(1.9f, 2.51f)).Returns(new Vector2(1, 2));
            yield return new TestCaseData(new Vector2(-1.1f, -2.9f)).Returns(new Vector2(-2, -3));
        }

        public static IEnumerable Round_Vector2Cases()
        {
            yield return new TestCaseData(new Vector2(1.4f, 2.6f)).Returns(new Vector2(1, 3));
            yield return new TestCaseData(new Vector2(-1.4f, -2.6f)).Returns(new Vector2(-1, -3));
        }

        public static IEnumerable RoundToInt_Vector2Cases()
        {
            yield return new TestCaseData(new Vector2(1.4f, 2.6f)).Returns(new Vector2Int(1, 3));
            yield return new TestCaseData(new Vector2(1.5f, 2.5f)).Returns(new Vector2Int(2, 2));
        }

        public static IEnumerable Floor_Vector3Cases()
        {
            yield return new TestCaseData(new Vector3(1.9f, 2.51f, 3.9f)).Returns(new Vector3(1, 2, 3));
            yield return new TestCaseData(new Vector3(-1.1f, -2.9f, -3.5f)).Returns(new Vector3(-2, -3, -4));
        }

        public static IEnumerable Round_Vector3Cases()
        {
            yield return new TestCaseData(new Vector3(1.4f, 2.6f, 3.5f)).Returns(new Vector3(1, 3, 4));
            yield return new TestCaseData(new Vector3(-1.4f, -2.6f, -3.5f)).Returns(new Vector3(-1, -3, -4));
        }

        public static IEnumerable RoundToInt_Vector3Cases()
        {
            yield return new TestCaseData(new Vector3(1.4f, 2.6f, 3.9f)).Returns(new Vector3Int(1, 3, 4));
            yield return new TestCaseData(new Vector3(1.5f, 2.5f, 3.5f)).Returns(new Vector3Int(2, 2, 4));
        }

        public static IEnumerable Floor_Vector4Cases()
        {
            yield return new TestCaseData(new Vector4(1.9f, 2.51f, 3.9f, 4.1f)).Returns(new Vector4(1, 2, 3, 4));
            yield return new TestCaseData(new Vector4(-1.1f, -2.9f, -3.5f, -4.9f)).Returns(new Vector4(-2, -3, -4, -5));
        }

        public static IEnumerable Ceil_Vector4Cases()
        {
            yield return new TestCaseData(new Vector4(1.1f, 2.9f, 3.1f, 4.9f)).Returns(new Vector4(2, 3, 4, 5));
            yield return new TestCaseData(new Vector4(-1.1f, -2.9f, -3.5f, -4.1f)).Returns(new Vector4(-1, -2, -3, -4));
        }

        public static IEnumerable Round_Vector4Cases()
        {
            yield return new TestCaseData(new Vector4(1.4f, 2.6f, 3.5f, 4.4f)).Returns(new Vector4(1, 3, 4, 4));
            yield return new TestCaseData(new Vector4(-1.4f, -2.6f, -3.5f, -4.4f)).Returns(new Vector4(-1, -3, -4, -4));
        }

        [Test]
        [TestCaseSource(nameof(ToInt_Vector2Cases))]
        public Vector2Int ToInt_Vector2(Vector2 value)
        {
            return value.ToInt();
        }

        [Test]
        [TestCaseSource(nameof(FloorToInt_Vector2Cases))]
        public Vector2Int FloorToInt_Vector2(Vector2 value)
        {
            return value.FloorToInt();
        }

        [Test]
        [TestCaseSource(nameof(CecilToInt_Vector2Cases))]
        public Vector2Int CeilToInt_Vector2(Vector2 value)
        {
            return value.CeilToInt();
        }

        [Test]
        [TestCaseSource(nameof(ToInt_Vector3Cases))]
        public Vector3Int ToInt_Vector3(Vector3 value)
        {
            return value.ToInt();
        }

        [Test]
        [TestCaseSource(nameof(FloorToInt_Vector3Cases))]
        public Vector3Int FloorToInt_Vector3(Vector3 value)
        {
            return value.FloorToInt();
        }

        [Test]
        [TestCaseSource(nameof(CecilToInt_Vector3Cases))]
        public Vector3Int CeilToInt_Vector3(Vector3 value)
        {
            return value.CeilToInt();
        }

        [Test]
        [TestCaseSource(nameof(Floor_Vector2Cases))]
        public Vector2 Floor_Vector2(Vector2 value)
        {
            return value.Floor();
        }

        [Test]
        [TestCaseSource(nameof(Round_Vector2Cases))]
        public Vector2 Round_Vector2(Vector2 value)
        {
            return value.Round();
        }

        [Test]
        [TestCaseSource(nameof(RoundToInt_Vector2Cases))]
        public Vector2Int RoundToInt_Vector2(Vector2 value)
        {
            return value.RoundToInt();
        }

        [Test]
        [TestCaseSource(nameof(Floor_Vector3Cases))]
        public Vector3 Floor_Vector3(Vector3 value)
        {
            return value.Floor();
        }

        [Test]
        [TestCaseSource(nameof(Round_Vector3Cases))]
        public Vector3 Round_Vector3(Vector3 value)
        {
            return value.Round();
        }

        [Test]
        [TestCaseSource(nameof(RoundToInt_Vector3Cases))]
        public Vector3Int RoundToInt_Vector3(Vector3 value)
        {
            return value.RoundToInt();
        }

        [Test]
        [TestCaseSource(nameof(Floor_Vector4Cases))]
        public Vector4 Floor_Vector4(Vector4 value)
        {
            return value.Floor();
        }

        [Test]
        [TestCaseSource(nameof(Ceil_Vector4Cases))]
        public Vector4 Ceil_Vector4(Vector4 value)
        {
            return value.Ceil();
        }

        [Test]
        [TestCaseSource(nameof(Round_Vector4Cases))]
        public Vector4 Round_Vector4(Vector4 value)
        {
            return value.Round();
        }

        [Test]
        public void IsNaN_Vector2()
        {
            Assert.IsFalse(new Vector2(1, 2).IsNaN());
            Assert.IsTrue(new Vector2(float.NaN, 2).IsNaN());
            Assert.IsTrue(new Vector2(1, float.NaN).IsNaN());
        }

        [Test]
        public void IsNaN_Vector3()
        {
            Assert.IsFalse(new Vector3(1, 2, 3).IsNaN());
            Assert.IsTrue(new Vector3(float.NaN, 2, 3).IsNaN());
            Assert.IsTrue(new Vector3(1, float.NaN, 3).IsNaN());
            Assert.IsTrue(new Vector3(1, 2, float.NaN).IsNaN());
        }

        [Test]
        public void IsNaN_Vector4()
        {
            Assert.IsFalse(new Vector4(1, 2, 3, 4).IsNaN());
            Assert.IsTrue(new Vector4(float.NaN, 2, 3, 4).IsNaN());
            Assert.IsTrue(new Vector4(1, float.NaN, 3, 4).IsNaN());
            Assert.IsTrue(new Vector4(1, 2, float.NaN, 4).IsNaN());
            Assert.IsTrue(new Vector4(1, 2, 3, float.NaN).IsNaN());
        }

        [Test]
        public void IsNaN_Quaternion()
        {
            Assert.IsFalse(new Quaternion(1, 2, 3, 4).IsNaN());
            Assert.IsTrue(new Quaternion(float.NaN, 2, 3, 4).IsNaN());
            Assert.IsTrue(new Quaternion(1, float.NaN, 3, 4).IsNaN());
            Assert.IsTrue(new Quaternion(1, 2, float.NaN, 4).IsNaN());
            Assert.IsTrue(new Quaternion(1, 2, 3, float.NaN).IsNaN());
        }
    }
}