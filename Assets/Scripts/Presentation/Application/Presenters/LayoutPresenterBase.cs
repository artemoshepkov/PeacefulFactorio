using System;
using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;

namespace _Project.Scripts.Whisper_of_tea.Presentation.Presenters
{
    public abstract class LayoutPresenterBase<TView> : ILayoutPresenter, IInitializable, IDisposable
    where TView : ILayoutView
    {
        [Inject] protected TView layoutView;
        
        public virtual void Initialize() { }

        public virtual async UniTask ActivateAsync() => await layoutView.ShowAsync();

        public virtual void Dispose() { }
    }
}