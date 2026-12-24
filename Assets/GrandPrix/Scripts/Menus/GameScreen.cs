using UnityEngine;

namespace GrandPrix
{
    /// <summary>Base class for every menu screen.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class GameScreen : MonoBehaviour
    {
        protected ScreenManager Manager { get; private set; }
        protected CarStage Stage => Manager.stage;

        public CanvasGroup Group { get; private set; }
        public RectTransform Rect => (RectTransform)transform;

        public void Init(ScreenManager manager)
        {
            Manager = manager;
            Group = GetComponent<CanvasGroup>();
            Setup();
        }

        /// <summary>Runs once: hook up the buttons.</summary>
        protected abstract void Setup();

        /// <summary>Runs every time the screen is about to slide in.</summary>
        public abstract void Enter();

        /// <summary>Back arrow and Android back button.</summary>
        public abstract void Back();
    }
}
