using UnityEngine;
using UnityEngine.UI;

namespace GrandPrix
{
    /// <summary>
    /// The race weekend hub: the real session order for a normal or a sprint weekend,
    /// what is finished, what is next, and the starting tyre.
    /// </summary>
    public class WeekendScreen : GameScreen
    {
        public ToyButton previous, next, garage, primary;
        public Text title, subtitle, roundText;
        public GameObject sprintBadge;
        public ToyIcon teamChip;
        public Text teamName;
        public RawImage carView;
        public RectTransform highlight;
        public RectTransform[] rows;
        public Text[] sessionNames, sessionValues;
        public ToyIcon[] checks;
        public ToyButton[] tyres;
        public Text tyreText;

        int round;
        TweenHandle slide;

        protected override void Setup()
        {
            previous.Clicked += () => Step(-1);
            next.Clicked += () => Step(1);
            garage.Clicked += () => Manager.Go(Manager.garage, true);
            primary.Clicked += Primary;
            for (int i = 0; i < tyres.Length; i++)
            {
                int compound = i;
                tyres[i].Clicked += () => PickTyre(compound);
            }
        }

        public override void Enter()
        {
            round = GameState.Round;
            Stage.Attach(carView);
            Stage.SetTeam(SeasonData.Teams[Mathf.Max(0, GameState.Team)], false);
            Refresh(false);
            RefreshTyres(false);
            // Sessions arrive top to bottom, in the order they happen.
            for (int i = 0; i < rows.Length; i++) SlideRow(i, -44, .1f + i * .05f);
        }

        void SlideRow(int i, float from, float delay)
        {
            var rt = rows[i];
            var group = rt.GetComponent<CanvasGroup>();
            Tween.Run(rt, .32f, EaseType.OutCubic, t =>
            {
                rt.anchoredPosition = new Vector2(Mathf.Lerp(from, 0, t), rt.anchoredPosition.y);
                group.alpha = t;
            }, null, delay);
        }

        void Step(int direction)
        {
            int target = round + direction;
            if (target < 0 || target >= SeasonData.Rounds.Count) return;
            round = target;
            GameState.Round = round;
            Refresh(false);
            // The list moves the way you are travelling through the season.
            for (int i = 0; i < rows.Length; i++) SlideRow(i, direction * 44, i * .03f);
        }

        void Refresh(bool animate)
        {
            var data = SeasonData.Rounds[round];
            var sessions = data.Sessions;
            int progress = GameState.Progress(round);
            title.text = data.name;
            subtitle.text = data.venue + "  ·  " + data.Dates;
            roundText.text = "Round " + (round + 1) + " of " + SeasonData.Rounds.Count;
            sprintBadge.SetActive(data.sprint);
            previous.SetLook(round > 0 ? ToyButton.Look.Secondary : ToyButton.Look.Disabled);
            next.SetLook(round < SeasonData.Rounds.Count - 1 ? ToyButton.Look.Secondary : ToyButton.Look.Disabled);

            var team = SeasonData.Teams[Mathf.Max(0, GameState.Team)];
            teamName.text = team.name;
            teamChip.color = team.body;
            teamChip.Second = team.trim;

            bool finished = progress >= sessions.Length;
            for (int i = 0; i < sessions.Length; i++)
            {
                bool done = i < progress, now = i == progress;
                sessionNames[i].text = sessions[i].name;
                sessionValues[i].text = done ? "P" + GameState.Result(round, i) : now ? "Next" : data.Day(i);
                sessionNames[i].color = sessionValues[i].color = now ? Palette.White : Palette.Ink;
                checks[i].gameObject.SetActive(done);
            }
            highlight.gameObject.SetActive(!finished);
            if (!finished)
            {
                float y = rows[progress].anchoredPosition.y + 4;
                slide?.Kill();
                if (animate)
                {
                    // One marker travels to the next session: same object, new place, so progress is obvious.
                    float from = highlight.anchoredPosition.y;
                    slide = Tween.Run(highlight, .35f, EaseType.InOutCubic, t => highlight.anchoredPosition = new Vector2(highlight.anchoredPosition.x, Mathf.Lerp(from, y, t)));
                }
                else highlight.anchoredPosition = new Vector2(highlight.anchoredPosition.x, y);
            }
            bool last = round == SeasonData.Rounds.Count - 1;
            primary.SetText(!finished ? sessions[progress].action : last ? "Season complete" : "Next: " + SeasonData.Rounds[round + 1].name);
            primary.SetLook(finished && last ? ToyButton.Look.Disabled : ToyButton.Look.Primary);
        }

        void PickTyre(int compound)
        {
            if (GameState.Tyre == compound) return;
            GameState.Tyre = compound;
            Stage.SetTyre(compound);
            RefreshTyres(true);
        }

        void RefreshTyres(bool animate)
        {
            for (int i = 0; i < tyres.Length; i++)
            {
                bool on = i == GameState.Tyre;
                tyres[i].SetLook(on ? ToyButton.Look.Selected : ToyButton.Look.Secondary);
                if (!animate || !on) continue;
                var icon = tyres[i].content;
                Tween.Run(icon, .3f, EaseType.OutBack, t => icon.localScale = Vector3.one * Mathf.LerpUnclamped(.8f, 1, t));
            }
            tyreText.text = "Starting tyre: " + Palette.TyreNames[GameState.Tyre];
        }

        void Primary()
        {
            if (Manager.Busy) return;
            var data = SeasonData.Rounds[round];
            int progress = GameState.Progress(round);
            if (progress >= data.Sessions.Length) { Step(1); return; }

            // Placeholder until the driving, qualifying and pit stop screens are built: a simulated result.
            int position = SimulatePosition();
            GameState.FinishSession(round, position);
            Refresh(true);
            var check = checks[progress].rectTransform;
            Tween.Run(check, .35f, EaseType.OutBack, t => check.localScale = Vector3.one * Mathf.LerpUnclamped(0, 1, t));
            Manager.Toast(data.Sessions[progress].name + ": P" + position + " (simulated for now)");
        }

        static int SimulatePosition()
        {
            int expected = SeasonData.Teams[Mathf.Max(0, GameState.Team)].finish2026 * 2 - 1;
            return Mathf.Clamp(expected + Random.Range(-2, 4), 1, 22);
        }

        public override void Back() => Manager.Go(Manager.garage, false);
    }
}
