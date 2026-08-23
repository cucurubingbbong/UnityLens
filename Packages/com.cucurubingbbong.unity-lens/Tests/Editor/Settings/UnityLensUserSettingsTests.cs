using NUnit.Framework;
using UnityEditor;

namespace Cucurubingbbong.UnityLens.Editor.Tests
{
    public sealed class UnityLensUserSettingsTests
    {
        [SetUp]
        public void SetUp()
        {
            EditorPrefs.DeleteKey("Cucurubingbbong.UnityLens.LastDestination");
        }

        [TearDown]
        public void TearDown()
        {
            EditorPrefs.DeleteKey("Cucurubingbbong.UnityLens.LastDestination");
        }

        [Test]
        public void Last_destination_defaults_to_inspect()
        {
            Assert.That(new UnityLensUserSettings().LastDestination, Is.EqualTo("Inspect"));
        }

        [Test]
        public void Last_destination_round_trips_through_editor_prefs()
        {
            new UnityLensUserSettings().LastDestination = "References";

            Assert.That(new UnityLensUserSettings().LastDestination, Is.EqualTo("References"));
        }

        [Test]
        public void Empty_destination_falls_back_to_inspect()
        {
            new UnityLensUserSettings().LastDestination = string.Empty;

            Assert.That(new UnityLensUserSettings().LastDestination, Is.EqualTo("Inspect"));
        }
    }
}
