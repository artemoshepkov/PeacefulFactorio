using _Project.Scripts.Whisper_of_tea.Presentation.Presenters;
using UniRx;
using UnityEngine.UIElements;

namespace _Project.Scripts.Whisper_of_tea.Presentation.Views
{
    public class ResourcesView : LayoutViewBase
    {
        private Label _resourcesAmountLabel;
        private Button _increaseResourcesButton;
        private Button _spendResourcesButton;
        
        public Subject<Unit> OnIncreaseResourcesButtonClicked = new();
        public Subject<Unit> OnSpendResourcesButtonClicked = new();

        private void OnDestroy() => OnIncreaseResourcesButtonClicked.Dispose();

        public void UpdateLabel(int amount) => _resourcesAmountLabel.text = amount.ToString();

        protected override void InitializeElements()
        {
            _resourcesAmountLabel = root.Q<Label>("resourcesAmountLabel");
            _increaseResourcesButton = root.Q<Button>("increaseResourcesButton");
            _spendResourcesButton = root.Q<Button>("spendResourcesButton");
            
            _increaseResourcesButton.clicked += () => OnIncreaseResourcesButtonClicked.OnNext(Unit.Default);
            _spendResourcesButton.clicked += () => OnSpendResourcesButtonClicked.OnNext(Unit.Default);
        }

        protected override void Show() => UpdateLabel(0);
    }
}