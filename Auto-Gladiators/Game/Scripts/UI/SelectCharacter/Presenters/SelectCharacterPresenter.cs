using System;
using System.Threading;
using Auto_Gladiators.Game.Scripts.Characters;
using Auto_Gladiators.Game.Scripts.MatchStateMachines;
using Cysharp.Threading.Tasks;
using Modules.AssetProviders;
using Modules.UI;
using UniRx;
using UnityEngine;
using ILogger = Modules.Loggers.ILogger;

namespace Auto_Gladiators.Game.Scripts.UI.SelectCharacter
{
    [PresenterWindowSettings(EAssetKey.UI_SelectCharacterView, ERoot.Hud)]
    public class SelectCharacterPresenter : UIPresenter<SelectCharacterView>, IUIWindowPresenter
    {
        private readonly IAssetProvider _assetProvider;
        private readonly CharacterSettings _characterSettings;
        private readonly ISpriteProvider _spriteProvider;
        private readonly ILogger _logger;
        private CompositeDisposable _disposable;
        private CompositeDisposable _selectedButtonDisposable;
        private ECharacter _lastCharacterClicked;

        public ECharacter SelectedCharacter { get; private set; } = ECharacter.None;
        
        public SelectCharacterPresenter(IAssetProvider assetProvider, CharacterSettings characterSettings,
            ISpriteProvider spriteProvider, ILogger logger)
        {
            _assetProvider = assetProvider;
            _characterSettings = characterSettings;
            _spriteProvider = spriteProvider;
            _logger = logger;
        }

        public override async UniTask ShowAsync<TModel>(TModel model, CancellationToken token = default)
        {
            _disposable = new();
            _selectedButtonDisposable = new();
            _disposable.Add(_selectedButtonDisposable);
            var configurationMsg = GetData<TModel, MatchConfigurationMsg>(model);
            
            var provider = await _assetProvider.GetPrefabProviderAsync<CharacterCardView>(EAssetKey.UI_CharacterSelectCardView);
            
            foreach (var character in configurationMsg.MatchCharacters)
            {
                var view = await provider.InstantiateAsync(View.GridTransform);
                view.SetIcon(await _spriteProvider.ProvideSpriteAsync(_characterSettings.CharactersIcons[character]));
                view.OnCharacterClick.Subscribe(_ => HandleCharacterClick(character)).AddTo(_disposable);
            }

            View.OnApplySelectClicked.Subscribe(HandleApplyClicked).AddTo(_selectedButtonDisposable);
            DoTimer(configurationMsg.EndSelect).Forget();
            await View.ShowAsync(token);
        }

        private void HandleApplyClicked(Unit _)
        {
            SelectedCharacter = _lastCharacterClicked;
            View.SetButtonSelectButtonInteractable(false);
            _selectedButtonDisposable?.Dispose();
        }

        private async UniTask DoTimer(DateTime endTime)
        {
            var timer = (endTime - DateTime.Now).TotalSeconds;
            
            while (timer > 0f)
            {
                View.SetTimer($"Timer: {timer:F0}");
                timer -= Time.deltaTime;
                await UniTask.NextFrame(PlayerLoopTiming.FixedUpdate);
            }
        }

        private async void HandleCharacterClick(ECharacter character)
        {
            try
            {
                View.SetSelectedIcon(await _spriteProvider.ProvideSpriteAsync(_characterSettings.CharactersIcons[character]));
                _lastCharacterClicked = character;
                View.SetButtonSelectButtonInteractable(true);
            }
            catch (Exception e)
            {
                _logger.LogException(e);
            }
        }

        public override async UniTask HideAsync(CancellationToken token = default)
        {
            _disposable?.Dispose();
            await View.HideAsync(token);
        }
    }
}