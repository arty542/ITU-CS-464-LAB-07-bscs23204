using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GrandPrix
{
    /// <summary>
    /// Moves between screens. Going forward slides in from the right, going back slides in from the left,
    /// so the direction itself tells the player where they are in the flow.
    /// </summary>
    public class ScreenManager : MonoBehaviour
    {
        public GarageScreen garage;
        public WeekendScreen weekend;
        public CarStage stage;
        public CanvasGroup toast;
        public Text toastText;

        const float SlideTime = .4f;

        public GameScreen Current { get; private set; }
        public bool Busy { get; private set; }

        TweenHandle toastMotion;
        float toastUntil;

        void Awake()
        {
            foreach (var screen in new GameScreen[] { garage, weekend })
            {
                screen.gameObject.SetActive(true);
                screen.Init(this);
                screen.gameObject.SetActive(false);
            }
            toast.alpha = 0;
            toast.blocksRaycasts = false;
        }

        void Start()
        {
            stage.SetTyre(GameState.Tyre);
            // A season starts by signing for a team. After that the game opens on the race weekend.
            Open(GameState.HasTeam ? (GameScreen)weekend : garage);
        }

        void Open(GameScreen screen)
        {
            Current = screen;
            screen.gameObject.SetActive(true);
            screen.Enter();
            Tween.Run(screen, .35f, EaseType.OutCubic, t => screen.Group.alpha = t);
        }

        public void Go(GameScreen next, bool forward)
        {
            if (Busy || next == Current) return;
            Busy = true;
            var old = Current;
            Current = next;
            float width = ((RectTransform)transform).rect.width, side = forward ? 1 : -1;
            old.Group.blocksRaycasts = false;
            next.Group.blocksRaycasts = false;
            next.Group.alpha = 1;
            next.gameObject.SetActive(true);
            next.transform.SetSiblingIndex(toast.transform.GetSiblingIndex() - 1);
            next.Enter();
            Tween.Run(this, SlideTime, EaseType.OutCubic, t =>
            {
                next.Rect.anchoredPosition = new Vector2(side * width * (1 - t), 0);
                // The old screen leaves more slowly and fades, so the eye follows the new one.
                old.Rect.anchoredPosition = new Vector2(-side * width * .35f * t, 0);
                old.Group.alpha = 1 - t;
            }, () =>
            {
                old.gameObject.SetActive(false);
                old.Rect.anchoredPosition = Vector2.zero;
                old.Group.alpha = 1;
                next.Group.blocksRaycasts = true;
                old.Group.blocksRaycasts = true;
                Busy = false;
            });
        }

        public void Toast(string message)
        {
            toastText.text = message;
            toastUntil = Time.unscaledTime + 2.4f;
            toastMotion?.Kill();
            var rt = (RectTransform)toast.transform;
            float from = toast.alpha;
            toastMotion = Tween.Run(this, .28f, EaseType.OutBack, t =>
            {
                toast.alpha = Mathf.Lerp(from, 1, t);
                rt.localScale = Vector3.one * Mathf.LerpUnclamped(.85f, 1, t);
            }, () => toastMotion = null);
        }

        void Update()
        {
            if (toast.alpha > 0 && toastMotion == null && Time.unscaledTime > toastUntil) toast.alpha = Mathf.MoveTowards(toast.alpha, 0, Time.unscaledDeltaTime * 5);
            if (!Busy && Current && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Current.Back();
        }
    }
}
