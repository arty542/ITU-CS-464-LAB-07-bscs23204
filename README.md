# Apex: Toy Grand Prix 2026

CS 464 Lab 07, roll number bscs23204. A complete mobile menu system in Unity with 10 connected screens, built around one idea: a full Formula 1 season with toy cars.

You sign for a team, open the 2026 calendar, and play a race weekend the way it really runs: practice, qualifying with knockouts, sprint races, a pit stop and the Grand Prix. A short driving section links the menus together.

**Demo video (92 seconds, all 10 screens and their transitions):** [Documentation/apex-demo.mp4](Documentation/apex-demo.mp4)

## Contents

1. [Setup and run](#setup-and-run)
2. [Screen flow](#screen-flow)
3. [Shared design rules](#shared-design-rules)
4. [The 10 screens](#the-10-screens): [Title](#1-title), [Garage](#2-garage), [Paddock](#3-paddock), [Season](#4-season), [Race weekend](#5-race-weekend), [Pause](#6-pause), [Settings](#7-settings), [Qualifying](#8-qualifying), [Pit stop](#9-pit-stop), [Results](#10-results)
5. [The race view](#the-race-view)
6. [Greyscale check](#greyscale-check)
7. [How it was built](#how-it-was-built)
8. [Credits and references](#credits-and-references)

## Setup and run

- **Unity version:** 6000.3.24f1, Universal Render Pipeline.
- Git must be installed and the computer must be online the first time, because one editor package is downloaded from GitHub.

1. Clone or download this repository.
2. In Unity Hub choose **Add project from disk**, select the folder and open it with Unity 6000.3.24f1. The first import takes a few minutes.
3. Open `Assets/Scenes/GrandPrix.unity`.
4. Set the Game view to a landscape size such as 1920 x 1080, then press **Play**.

| Action | Touch or mouse | Keyboard |
| --- | --- | --- |
| Press buttons | Tap | |
| Steer | Hold the two arrow buttons | Left and right arrows, or A and D |
| Turn the car in menus | Swipe the car | |
| Back or Pause | On-screen button | Escape (Back on Android) |

The car accelerates by itself. In qualifying you can press **Skip lap** if you only want to look at the menus.

## Screen flow

```mermaid
flowchart LR
    Title -->|first time| Garage
    Title -->|later| Paddock
    Title <--> Settings
    Garage <--> Paddock
    Paddock <--> Season
    Paddock <--> Settings
    Season --> Weekend[Race weekend]
    Paddock <--> Weekend
    Weekend <--> Garage
    Weekend <--> Qualifying
    Weekend --> Race([Race view])
    Qualifying <--> Race
    Race <--> Pause
    Pause <--> Settings
    Pause --> Weekend
    Race <--> Pit[Pit stop]
    Race --> Results
    Results --> Weekend
    Results --> Season
```

Every screen has a way forward and a way back. The one exception is on purpose: you cannot walk out in the middle of a pit stop. You finish the stop, and the same button takes you back to the race.

## Shared design rules

### Palette: "Kerb stripe"

The colours come from a race kerb and a wooden toy box. Each colour has one job, so a colour always means the same thing.

| Colour | Hex | Job | Lightness in greyscale |
| --- | --- | --- | --- |
| Cream | `#FBE9CB` | Background | 92% |
| White | `#FFFFFF` | Panels, secondary buttons | 100% |
| Ink | `#2A1E1A` | Text and outlines | 13% |
| Crimson | `#BF1B36` | The one main action on a screen | 31% |
| Teal | `#064A49` | Selected, current, you | 21% |
| Tan | `#D9B98A` | The thick side of white buttons | 74% |
| Sand | `#E8D5B4` | Disabled, empty, knocked out | 84% |

Contrast ratios: ink on cream 13.6, ink on white 16.2, white on crimson 6.1, white on teal 10.1, text on sand 5.8. All are above 4.5, the WCAG AA level for normal text.

Crimson and teal are close in greyscale (contrast 1.6 between them), so they never tell states apart by colour alone. Selected items also get a tick, a raised position, a word such as "Next", or their place in a group.

Tyre colours (red, yellow, white) follow real Formula 1 and always come with the letter S, M or H.

### Type

- **Barlow Condensed Bold** for titles, buttons and numbers. It looks like the lettering on race cars and fits long names in small spaces.
- **Barlow Regular** for supporting text.
- Titles are about 88 units, main buttons 48 to 76, and the smallest text is 26, on a 1600 x 900 reference size.

### Buttons look pressable

Every button has a dark outline and a thick coloured side, like a toy block. Pressing it pushes the block down onto its side. Disabled buttons lose the side and lie flat, so they stop looking pressable. Every button is at least 104 units in both directions.

### Layout on different phones

- The Canvas Scaler uses 1600 x 900 with **Expand**, so nothing is cut off on wide phones or tablets.
- Each element is anchored to the corner or edge it belongs to. Title and Back are top left, and the main button is usually bottom right.
- A safe area script keeps controls away from notches.
- Checked at 16:9, 20:9 and 4:3.

### Motion

| Where | Tween | Ease | Why |
| --- | --- | --- | --- |
| Forward to a menu | New screen slides in from the right, 0.40 s | OutCubic | Quick answer to the tap, soft arrival |
| Back to a menu | New screen slides in from the left, 0.40 s | OutCubic | Opposite direction means going back |
| Menus to track and back | A race kerb wipes across: closes 0.32 s, opens 0.32 s | OutCubic, then InQuad | Marks the bigger change between menu and race; opens like a car pulling away |
| Pause | Card drops in 0.42 s, leaves 0.25 s | OutBack in, InQuad out | Lies on top of the race, and gets out of the way faster than it came |
| Button press | Down 0.07 s, up 0.22 s | OutQuad, then OutBack | Down must feel instant; the small bounce up feels like a toy |
| Short message | Pops in 0.28 s | OutBack | Gets noticed without covering the screen |

**Reduced motion** in Settings turns all of these off: every tween jumps straight to its end.

---

## The 10 screens

The screens are in the order of the demo video. Blue boxes and arrows are notes added for this document.

### 1. Title

**Purpose:** say what the game is and start or continue the season.

![Title, annotated](Documentation/Screens/01-title-annotated.png)

**Principles and techniques**
- Hierarchy by size: logo, tagline, main button, then the small notice.
- Only one crimson button. Settings has the same shape in white, so it is clearly the second choice.
- The car shows the team you signed for. It is a real 3D model that you can turn, not a picture.
- The button text changes from "Start season" to "Continue season" once you have a save.

**Tweens**
- Logo scales in, 0.5 s, **OutBack**: the overshoot gives the name weight.
- Tagline fades in 0.3 s later, **OutCubic**, so the two are read in order.
- Car drops onto the stand, 0.6 s, **OutBounce**: it lands like a toy being put down.

**Greyscale check:** no change needed. The crimson button (31%) stands out clearly from the cream background (92%), and the white button is held by its outline.

![Title, greyscale](Documentation/Screens/01-title-greyscale.png)

### 2. Garage

**Purpose:** choose a team at the start of the season, or switch between race weekends.

![Garage, annotated](Documentation/Screens/02-garage-annotated.png)

**Principles and techniques**
- Grouping: six equal cards with equal gaps read as one set of choices.
- Each card shows the team's two colours next to its name, so it works for people who do not see the colours.
- Bars and numbers together: bars are quick to compare, numbers are exact.
- You cannot switch team in the middle of a weekend. The button then says "Locked" with a padlock, and the text beside it says why.

**Tweens**
- Cards rise one after another, 0.38 s, **OutBack**, left to right in reading order.
- The chosen card lifts, 0.25 s, **OutBack**, the same feeling as picking up a toy.
- Bars move from the old team's values to the new ones, 0.5 s, **OutCubic**, so you see the difference and not just the result.
- The new car drops in, 0.6 s, **OutBounce**.

**Greyscale check:** no change needed. The chosen card is dark, raised and has a tick, and the locked button has a padlock and a word.

![Garage, greyscale](Documentation/Screens/02-garage-greyscale.png)

### 3. Paddock

**Purpose:** the main menu. It answers "what do I do next?"

![Paddock, annotated](Documentation/Screens/03-paddock-annotated.png)

**Principles and techniques**
- The biggest block on the screen is always the next thing to do in the season.
- Size shows importance: next race, then Season and Garage, then Settings.
- Each menu button has an icon and a word.
- The small championship table always includes you, even if you are far down.

**Tweens**
- The next race card arrives last, 0.45 s, **OutBack**. The late start and the small overshoot pull your eye to it.

**Greyscale check:** no change needed. The next race card is the only large dark area on the screen.

![Paddock, greyscale](Documentation/Screens/03-paddock-greyscale.png)

### 4. Season

**Purpose:** see the whole calendar. 2025 has the real winners, 2026 is the season you play, 2027 is marked as coming soon.

![Season, annotated](Documentation/Screens/04-season-annotated.png)

**Principles and techniques**
- Consistency: every round uses the same card, so 23 rounds are easy to scan.
- Four states that do not depend on colour: finished (tick and result), current (dark card and "Up next" or "In progress"), open (date), and coming soon (flat sand card).
- Sprint weekends have a label with the word "Sprint".
- The last row is cut off at the bottom, which shows that the list scrolls.

**Tweens**
- Changing year slides the cards 0.3 s, **OutCubic**. Later years come from the right and earlier years from the left, like a timeline.

**Greyscale check:** no change needed. The 2027 cards are darker than the background, have no thick side and use lighter text, so they still look unavailable.

![Season, greyscale](Documentation/Screens/04-season-greyscale.png)

### 5. Race weekend

**Purpose:** show the five sessions of one round, choose the starting tyre and start the next session.

![Race weekend, annotated](Documentation/Screens/05-race-weekend-annotated.png)

**Principles and techniques**
- The list runs top to bottom in the order the sessions happen.
- Normal weekends show three practice sessions. Sprint weekends show one practice, sprint qualifying and the sprint race, as in the real rules.
- The main button names the next session, so you know what will start.
- Tyres show a letter, a colour and a label in words above them.

**Tweens**
- Rows slide in one after another, 0.32 s each, **OutCubic**, in the order of the weekend.
- When a session is finished, the teal marker slides down to the next row, 0.45 s, **InOutCubic**. A soft start and stop lets you follow it, so you see progress happen.
- The tick pops in, 0.35 s, **OutBack**, as a small reward.

**Greyscale check:** no change needed. The next session has the dark marker and the word "Next"; finished sessions have a tick and a position.

![Race weekend, greyscale](Documentation/Screens/05-race-weekend-greyscale.png)

### 6. Pause

**Purpose:** stop the race and choose to resume, restart, change settings or leave.

![Pause, annotated](Documentation/Screens/06-pause-annotated.png)

**Principles and techniques**
- The race stays visible behind a dark layer, so you know it is waiting for you.
- Resume is the largest button and the only crimson one. Leave is the farthest from it, to avoid mistakes.
- Restart and Settings are the same size because neither is more important.
- The line under the title tells you which session and lap you are in.

**Tweens**
- The card drops in, 0.42 s, **OutBack**: it lands on top of the race.
- It leaves in 0.25 s, **InQuad**: when you press Resume you want to drive, not watch a menu.

**Greyscale check:** no change needed. The dark layer keeps the background clearly darker than the card.

![Pause, greyscale](Documentation/Screens/06-pause-greyscale.png)

### 7. Settings

**Purpose:** sound, comfort options, restarting the season, and the credits.

![Settings, annotated](Documentation/Screens/07-settings-annotated.png)

**Principles and techniques**
- Two groups: things you can change on the left, things to read on the right.
- Sliders show their value as a number. The touch area is 104 units high, much taller than the visible bar.
- A switch that is on has a tick, the word "On" and a dark fill.
- Restarting the season needs two taps, because it cannot be undone. The button is hidden when you come from Pause.
- Settings returns you to the screen you came from.

**Tweens**
- Switches pop, 0.25 s, **OutBack**, to confirm the tap.
- The sliders have no tween. They follow the finger directly, because any delay would feel slow.

**Greyscale check:** no change needed. On and Off differ in fill, tick and word.

![Settings, greyscale](Documentation/Screens/07-settings-greyscale.png)

### 8. Qualifying

**Purpose:** show the knockout. The slowest six are out after Q1, six more after Q2, and the last ten fight for pole. On sprint weekends the parts are called SQ1, SQ2 and SQ3.

![Qualifying, annotated](Documentation/Screens/08-qualifying-annotated.png)

**Principles and techniques**
- 22 cars fit in two columns of 11, so nothing needs to scroll while it moves.
- Positions, names and times line up in columns, so they can be compared quickly.
- Your row is the only teal one.
- The red line shows the limit before you drive, and the text says it in words: "You need P16 or better".

**Tweens**
- Rows move to their new places, 0.45 s, **InOutCubic**. A soft start and end makes 22 moving rows readable.
- Your row takes 0.7 s, so your eye can follow it through the others.
- The red line moves to the new limit, 0.4 s, **InOutCubic**.

**Greyscale check:** no change needed. Knocked-out rows are sand with lighter text, your row is dark, and the line still separates the two groups.

![Qualifying, greyscale](Documentation/Screens/08-qualifying-greyscale.png)

### 9. Pit stop

**Purpose:** a short timing game during the Grand Prix. Choose a new tyre, then stop the marker in the middle for a fast stop.

![Pit stop, annotated](Documentation/Screens/09-pit-stop-annotated.png)

**Principles and techniques**
- The tyre you came in on is locked, because the real rules ask for two different tyres in a dry race. It has a padlock, and the line at the top explains it.
- One instruction at a time: the hint above the bar changes after the stop.
- Stop is the largest button in the game, because this tap is about timing and not about aim.
- A team with a better pit crew gets a wider target, so the numbers in the Garage matter.

**Tweens**
- The marker moves at a constant speed, **Linear**. This is the one place where easing would be wrong: you have to predict where it will be.
- The time counts up, 0.45 s, **OutCubic**, and pops with **OutBack**, like the board over a real pit box.

**Greyscale check: changed.** The marker was crimson (31%) on a green zone (49%), and in greyscale the two almost merged. The instruction also said "in the green", which only works if you see green. The marker is now ink (13%), and the text says "in the middle".

| Before | After |
| --- | --- |
| ![Pit stop before the change, greyscale](Documentation/Screens/09-pit-stop-before-greyscale.png) | ![Pit stop, greyscale](Documentation/Screens/09-pit-stop-greyscale.png) |

### 10. Results

**Purpose:** show where you finished and what it did for your season.

![Results, annotated](Documentation/Screens/10-results-annotated.png)

**Principles and techniques**
- Reads in order: headline, podium, points, championship.
- The podium shows the place twice, by height and by number.
- The championship table shows you and the drivers around you, because those are the ones you are racing.
- Continue goes back to the weekend, Season goes to the calendar.

**Tweens**
- Podium blocks grow in the order 3, 2, 1, 0.55 s each, **OutBounce**. That is the order a podium is announced, and the bounce makes the blocks feel heavy.
- Points count up from zero, 0.8 s, **OutCubic**: fast at first, then slow, so you can read the final number.
- Table rows slide in, 0.3 s, **OutCubic**.

**Greyscale check:** no change needed. Your row is the only dark one, and the podium does not depend on colour.

![Results, greyscale](Documentation/Screens/10-results-greyscale.png)

---

## The race view

The drive is the link between the menus and is not counted as one of the 10 screens. Practice and qualifying are one lap, a sprint is two laps, and a Grand Prix is three laps with one pit stop.

![Race view](Documentation/Screens/race-view-colour.png)

Lap and position are top left, map and Pause top right, steering bottom left, tyres and Pit stop bottom right. The session name used to be plain dark text over the scenery. It was hard to read in front of the dark start gantry, so it now sits on a white label. When your position changes, the number jumps (**OutBack**, 0.3 s).

## Greyscale check

Each screen was captured in Play mode at 1920 x 1080. The greyscale copy is made from the same picture with luminance weights (0.299 red, 0.587 green, 0.114 blue).

| Screen | Result |
| --- | --- |
| Pit stop | **Changed:** marker from crimson to ink, "in the green" to "in the middle" |
| Race view | **Changed:** session name moved onto a white label |
| All other screens | No change needed; states already use a tick, word, padlock, height or outline as well as colour |

Colour originals and greyscale copies are in [Documentation/Screens](Documentation/Screens).

## How it was built

- All screens are normal Unity UI objects in `Assets/Scenes/GrandPrix.unity`, with shared prefabs in `Assets/GrandPrix/Prefabs`. No script creates the layouts when the game runs. Only repeated rows and round cards are copied from prefabs, because their number changes.
- **No AI image generator was used.** Panels, buttons and icons are drawn as shapes in code. The toy car is a 3D model made by a script in `Assets/GrandPrix/Scripts/Editor`. The circuits and all sounds are also made in code.
- In the demo video the buttons are pressed by a script and the car is steered by a test autopilot. Some sessions and most of each lap are cut out to keep it short.

| Folder | Contents |
| --- | --- |
| `Assets/GrandPrix/Scripts/Core` | Season data, saved progress, tweens, palette, sound |
| `Assets/GrandPrix/Scripts/UI` | Toy panels, buttons, icons, safe area |
| `Assets/GrandPrix/Scripts/Menus` | One script per screen, and the screen manager |
| `Assets/GrandPrix/Scripts/Race` | Circuits, cars and map |
| `Documentation` | Screenshots and demo video |

## Credits and references

**Fonts:** Barlow and Barlow Condensed by Jeremy Tribby, [github.com/jpt/barlow](https://github.com/jpt/barlow), SIL Open Font License 1.1. Licence files are in `Assets/APEX/Fonts`.

**Season data**
- 2026 calendar, teams and sprint weekends: formula1.com and formulaonehistory.com
- 2026 standings: crash.net
- 2025 race winners: Wikipedia
- 2027 calendar: PlanetF1. Rounds that were not confirmed are marked in the game.

**Invented for this game:** team strengths, rival results, lap times and circuit shapes. Rivals are named by team and number, not after real drivers.

**Visual references:** real Formula 1 weekends (kerbs, tyre colours, timing boards, pit boards) and wooden toy cars. No logos or official artwork are used.