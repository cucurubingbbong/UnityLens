using System;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Cucurubingbbong.UnityLens.Editor.Tests
{
    public sealed class InspectPresenterTests
    {
        [Test]
        public void Refresh_renders_current_selection_snapshot()
        {
            var target = new GameObject("Player");
            var source = new FakeSelectionSource(target);
            var view = new RecordingInspectView();
            try
            {
                using (var presenter = new InspectPresenter(source, new InspectService(), view))
                {
                    presenter.Refresh();

                    Assert.That(view.LastSnapshot.Name, Is.EqualTo("Player"));
                    Assert.That(view.RenderCount, Is.EqualTo(1));
                }
            }
            finally
            {
                Object.DestroyImmediate(target);
            }
        }

        [Test]
        public void Selection_change_renders_new_snapshot()
        {
            var first = new GameObject("First");
            var second = new GameObject("Second");
            var source = new FakeSelectionSource(first);
            var view = new RecordingInspectView();
            try
            {
                using (var presenter = new InspectPresenter(source, new InspectService(), view))
                {
                    source.SetCurrent(second);

                    Assert.That(view.LastSnapshot.Name, Is.EqualTo("Second"));
                    Assert.That(view.RenderCount, Is.EqualTo(1));
                }
            }
            finally
            {
                Object.DestroyImmediate(first);
                Object.DestroyImmediate(second);
            }
        }

        [Test]
        public void Empty_selection_renders_empty_snapshot()
        {
            var source = new FakeSelectionSource(null);
            var view = new RecordingInspectView();

            using (var presenter = new InspectPresenter(source, new InspectService(), view))
            {
                presenter.Refresh();

                Assert.That(view.LastSnapshot, Is.SameAs(InspectSnapshot.Empty));
            }
        }

        [Test]
        public void Dispose_stops_selection_renders()
        {
            var target = new GameObject("Player");
            var source = new FakeSelectionSource(target);
            var view = new RecordingInspectView();
            try
            {
                var presenter = new InspectPresenter(source, new InspectService(), view);
                presenter.Dispose();

                source.SetCurrent(target);

                Assert.That(view.RenderCount, Is.EqualTo(0));
            }
            finally
            {
                Object.DestroyImmediate(target);
            }
        }

        private sealed class FakeSelectionSource : ISelectionSource
        {
            internal FakeSelectionSource(Object current)
            {
                Current = current;
            }

            public Object Current { get; private set; }

            public event Action Changed;

            internal void SetCurrent(Object current)
            {
                Current = current;
                Changed?.Invoke();
            }
        }

        private sealed class RecordingInspectView : IInspectView
        {
            internal InspectSnapshot LastSnapshot { get; private set; }

            internal int RenderCount { get; private set; }

            public void Render(InspectSnapshot snapshot)
            {
                LastSnapshot = snapshot;
                RenderCount++;
            }
        }
    }
}
