using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace _Project.Scripts.Whisper_of_tea.Presentation.Presenters
{
    [RequireComponent(typeof(UIDocument))]
    public abstract class LayoutViewBase : MonoBehaviour, ILayoutView, IInitializable
    {
        protected UIDocument uiDocument;
        protected VisualElement root;

        public void Initialize()
        {
            uiDocument = GetComponent<UIDocument>();
            root = uiDocument.rootVisualElement;
            InitializeElements();
        }
        
        public virtual async UniTask ShowAsync()
        {
            Show();
            await UniTask.Yield();
        }

        protected abstract void InitializeElements();
        protected abstract void Show();

    }
}