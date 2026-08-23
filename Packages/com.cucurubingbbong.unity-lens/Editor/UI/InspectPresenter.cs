using System;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal sealed class InspectPresenter : IDisposable
    {
        private readonly ISelectionSource selectionSource;
        private readonly InspectService inspectService;
        private readonly IInspectView view;
        private bool isDisposed;

        internal InspectPresenter(
            ISelectionSource selectionSource,
            InspectService inspectService,
            IInspectView view)
        {
            this.selectionSource = selectionSource;
            this.inspectService = inspectService;
            this.view = view;
            selectionSource.Changed += OnSelectionChanged;
        }

        internal void Refresh()
        {
            if (isDisposed)
            {
                return;
            }

            var context = SelectionContextFactory.Create(selectionSource.Current);
            view.Render(inspectService.Inspect(context));
        }

        public void Dispose()
        {
            if (isDisposed)
            {
                return;
            }

            isDisposed = true;
            selectionSource.Changed -= OnSelectionChanged;
        }

        private void OnSelectionChanged()
        {
            Refresh();
        }
    }
}
