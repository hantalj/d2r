using D2R.Game.Common;
using NUnit.Framework;

namespace D2R.Game.Tests.Common
{
    public sealed class VectorConversionsTests
    {
        [Test]
        public void ToNumerics_CopiesComponents()
        {
            var unity = new UnityEngine.Vector3(1.5f, -2f, 3.25f);

            System.Numerics.Vector3 numerics = unity.ToNumerics();

            Assert.That(numerics, Is.EqualTo(new System.Numerics.Vector3(1.5f, -2f, 3.25f)));
        }

        [Test]
        public void ToUnity_CopiesComponents()
        {
            var numerics = new System.Numerics.Vector3(-4f, 0.5f, 7f);

            UnityEngine.Vector3 unity = numerics.ToUnity();

            Assert.That(unity, Is.EqualTo(new UnityEngine.Vector3(-4f, 0.5f, 7f)));
        }
    }
}
