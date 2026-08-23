using NUnit.Framework;

namespace Cucurubingbbong.UnityLens.Editor.Tests
{
    public sealed class PackageAssemblyTests
    {
        [Test]
        public void Version_matches_package_manifest()
        {
            Assert.That(UnityLensPackage.Version, Is.EqualTo("1.0.0"));
        }
    }
}
