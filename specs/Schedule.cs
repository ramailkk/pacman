namespace PacManGame
{
    public class Schedule
    {
        public int ModeTimer; // frames elapsed in current scatter/chase phase
        public int ModeTimerIndex;
        public ModeType GlobalMode; // Scatter or Chase (not Fright - that's separate)
        public int FrightTimer;
        public int[] FrightSchedule;
        public bool isBlue;
        public int CurrentLevel;
        public int[][] GlobalSchedule;
        const int Fps = Constants.Display.TargetFps;
        const int FlashHalfCycleFrames = Constants.Timers.FrightFlashFrames;

        public List<Ghost> Ghosts;

        public Schedule(List<Ghost> ghosts, int startingLevel)
        {
            CurrentLevel = startingLevel;
            isBlue = true;
            Ghosts = ghosts;
            Initialize();
            GlobalSchedule =
            [
                [7 * Fps, 20 * Fps, 7 * Fps, 20 * Fps, 5 * Fps, 20 * Fps, 5 * Fps], //Level 1
                [7 * Fps, 20 * Fps, 7 * Fps, 20 * Fps, 5 * Fps, 1033 * Fps, 1], //Level 2-4
                [5 * Fps, 20 * Fps, 5 * Fps, 20 * Fps, 5 * Fps, 1037 * Fps, 1], //Level 5+
            ];
            // csharpier-ignore
            FrightSchedule = [6 * Fps, 5 * Fps, 4 * Fps, 3 * Fps, 2 * Fps, 5 * Fps, 2 * Fps, 2 * Fps, 1 * Fps, 5 * Fps, 2 * Fps, 1 * Fps, 1 * Fps, 3 * Fps, 1 * Fps, 1 * Fps];
        }

        public void Initialize()
        {
            ModeTimer = 0;
            ModeTimerIndex = 0;
            GlobalMode = ModeType.Scatter;
            FrightTimer = 0;
            UpdateAllGhostMode(GlobalMode);
        }

        public void UpdateTimer(bool isFrozen)
        {
            if (isFrozen)
                return;
            if (FrightTimer > 0)
            {
                int flashCount = Levels.GetEntry(CurrentLevel, Levels.FlashCount);
                int flashWindowFrames = flashCount * FlashHalfCycleFrames * 2;

                if (FrightTimer <= flashWindowFrames)
                {
                    int framesIntoFlash = flashWindowFrames - FrightTimer;
                    isBlue = framesIntoFlash / FlashHalfCycleFrames % 2 == 0;
                }
                else
                {
                    isBlue = true;
                }

                FrightTimer--;
                if (FrightTimer == 0)
                    UpdateAllGhostMode(GlobalMode);
                return;
            }

            if (ModeTimerIndex == GlobalSchedule[0].Length)
                return;

            if (ModeTimer > GlobalSchedule[GetGlobalLevelIndex()][ModeTimerIndex])
            {
                ModeTimer = 0;
                ModeTimerIndex++;
                GlobalMode = GlobalMode.Equals(ModeType.Chase) ? ModeType.Scatter : ModeType.Chase;
                UpdateAllGhostMode(GlobalMode);
            }
            ModeTimer++;
        }

        public void InitiateFrightTimer()
        {
            isBlue = true;
            FrightTimer = FrightSchedule[GetFrightLevelIndex()];
        }

        public int GetGlobalLevelIndex()
        {
            return CurrentLevel == 1 ? 0
                : CurrentLevel >= Constants.Gameplay.FinalScheduleLevel ? 2
                : 1;
        }

        public int GetFrightLevelIndex()
        {
            return CurrentLevel >= Constants.Gameplay.MaxLevel
                ? FrightSchedule.Length - 1
                : CurrentLevel - 1;
        }

        public ModeType GetCurrentMode()
        {
            return FrightTimer == 0 ? GlobalMode : ModeType.Fright;
        }

        public void UpdateAllGhostMode(ModeType Mode)
        {
            foreach (var ghost in Ghosts)
            {
                if (!ghost.CurrentMode.Equals(ModeType.Dead))
                    ghost.UpdateMode(Mode);
            }
        }

        public bool IsFrightMode()
        {
            return FrightTimer > 0;
        }

        public void SetCurrentLevel(int Level)
        {
            CurrentLevel = Level;
        }
    }
}
