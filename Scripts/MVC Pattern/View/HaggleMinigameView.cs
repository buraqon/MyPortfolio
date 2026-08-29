using System;
using System.Collections;
using HippoLib.Runtime.Util;
using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace HippoLib.MVC
{
    [RequireComponent(typeof(UIDocument))]
    public class HaggleMinigameView : MonoBehaviour
    {
        private ShopModel _shopModel;
        private ShopController _controller;
        private HaggleMinigameModel _model = new();
        private Action<HaggleMinigameResult> _onCompleted;
        private bool _isBound;
        private bool _isWaitingForExit;

        private VisualElement _overlay;
        private VisualElement _track;
        private VisualElement _zoneFailLeft;
        private VisualElement _zoneFairLeft;
        private VisualElement _zonePerfect;
        private VisualElement _zoneFairRight;
        private VisualElement _zoneFailRight;
        private VisualElement _needle;
        private Label _subtitleLabel;
        private Label _resultLabel;
        private Button _lockPitchButton;

        [Inject]
        public void Construct(ShopModel model, ShopController controller)
        {
            _shopModel = model;
            _controller = controller;
        }

        private void Start()
        {
            BindUI();
        }

        public void BindUI()
        {
            if (_isBound) return;

            var doc = GetComponent<UIDocument>();
            if (doc == null || doc.rootVisualElement == null) return;

            if (_shopModel != null)
            {
                _shopModel.OnHaggleStarted += StartMinigameFromModel;
            }

            VisualElement root = doc.rootVisualElement;
            _overlay = root.Q<VisualElement>("haggle-minigame-overlay");
            _track = root.Q<VisualElement>("minigame-track");
            _zoneFailLeft = root.Q<VisualElement>("zone-fail-left");
            _zoneFairLeft = root.Q<VisualElement>("zone-fair-left");
            _zonePerfect = root.Q<VisualElement>("zone-perfect");
            _zoneFairRight = root.Q<VisualElement>("zone-fair-right");
            _zoneFailRight = root.Q<VisualElement>("zone-fail-right");
            _needle = root.Q<VisualElement>("minigame-needle");
            _subtitleLabel = root.Q<Label>("minigame-subtitle");
            _resultLabel = root.Q<Label>("minigame-result-label");
            _lockPitchButton = root.Q<Button>("btn-lock-pitch");

            if (_lockPitchButton != null)
            {
                _lockPitchButton.clicked += LockInPitch;
            }

            _isBound = true;
        }

        private void Update()
        {
            if (_model == null || !_model.IsRunning) return;

            _model.Tick(Time.deltaTime);

            if (_needle != null)
            {
                _needle.style.left = new Length(_model.Position * 100f, LengthUnit.Percent);
            }

            if (InputWrapper.GetKeyDown(KeyCode.Space) && !_isWaitingForExit)
            {
                LockInPitch();
            }
        }

        private void OnDestroy()
        {
            if (_shopModel != null)
            {
                _shopModel.OnHaggleStarted -= StartMinigameFromModel;
            }
        }

        private void StartMinigameFromModel(CustomerMood mood, int attemptIndex)
        {
            StartMinigame(mood, attemptIndex, null);
        }

        public void StartMinigame(CustomerMood mood, int attemptIndex, Action<HaggleMinigameResult> onCompleted)
        {
            BindUI();

            _onCompleted = onCompleted;
            _isWaitingForExit = false;
            _model.Configure(mood, attemptIndex);

            ApplyZoneLayout();

            if (_subtitleLabel != null)
            {
                string attemptText = attemptIndex > 0 ? $" (Haggle #{attemptIndex + 1} - Difficulty UP 🔥)" : "";
                _subtitleLabel.text = mood switch
                {
                    CustomerMood.Friendly => $"Friendly customer! Large sweet spot.{attemptText}",
                    CustomerMood.Neutral => $"Neutral customer. Standard timing.{attemptText}",
                    CustomerMood.Impatient => $"⚠️ Impatient customer! Fast & small sweet spot!{attemptText}",
                    _ => $"Stop the needle in the green zone to raise the price!{attemptText}"
                };
            }

            ResetResultLabel();

            if (_overlay != null)
            {
                _overlay.RemoveFromClassList("hidden");
            }
        }

        private void LockInPitch()
        {
            if (_isWaitingForExit || !_model.IsRunning) return;

            _isWaitingForExit = true;
            HaggleMinigameResult result = _model.LockIn();

            ShowResultFeedback(result);
            StartCoroutine(FinishAfterDelay(result, 1.1f));
        }

        private void ShowResultFeedback(HaggleMinigameResult result)
        {
            if (_resultLabel == null) return;

            _resultLabel.RemoveFromClassList("result-perfect");
            _resultLabel.RemoveFromClassList("result-fair");
            _resultLabel.RemoveFromClassList("result-fail");

            switch (result)
            {
                case HaggleMinigameResult.Perfect:
                    _resultLabel.text = "🌟 PERFECT PITCH! Customer accepted top price!";
                    _resultLabel.AddToClassList("result-perfect");
                    break;
                case HaggleMinigameResult.Fair:
                    _resultLabel.text = "👍 GOOD PITCH! Price raised successfully.";
                    _resultLabel.AddToClassList("result-fair");
                    break;
                case HaggleMinigameResult.Fail:
                    _resultLabel.text = "❌ MISSED! Customer lost patience.";
                    _resultLabel.AddToClassList("result-fail");
                    break;
            }
        }

        private void ResetResultLabel()
        {
            if (_resultLabel == null) return;
            _resultLabel.RemoveFromClassList("result-perfect");
            _resultLabel.RemoveFromClassList("result-fair");
            _resultLabel.RemoveFromClassList("result-fail");
            _resultLabel.text = "Press Space / Click to Lock In!";
        }

        private IEnumerator FinishAfterDelay(HaggleMinigameResult result, float delay)
        {
            yield return new WaitForSeconds(delay);

            if (_overlay != null)
            {
                _overlay.AddToClassList("hidden");
            }

            _isWaitingForExit = false;
            _onCompleted?.Invoke(result);

            if (_controller != null)
            {
                _controller.OnHagglePitchLocked(result);
            }
        }

        private void ApplyZoneLayout()
        {
            float perfectWidth = _model.PerfectHalfWidth * 2f * 100f;
            float fairSideWidth = (_model.FairHalfWidth - _model.PerfectHalfWidth) * 100f;
            float failSideWidth = (0.5f - _model.FairHalfWidth) * 100f;

            if (_zoneFailLeft != null) _zoneFailLeft.style.width = new Length(failSideWidth, LengthUnit.Percent);
            if (_zoneFairLeft != null) _zoneFairLeft.style.width = new Length(fairSideWidth, LengthUnit.Percent);
            if (_zonePerfect != null) _zonePerfect.style.width = new Length(perfectWidth, LengthUnit.Percent);
            if (_zoneFairRight != null) _zoneFairRight.style.width = new Length(fairSideWidth, LengthUnit.Percent);
            if (_zoneFailRight != null) _zoneFailRight.style.width = new Length(failSideWidth, LengthUnit.Percent);
        }
    }
}
