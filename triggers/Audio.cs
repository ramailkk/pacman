using Raylib_cs;

namespace PacManGame
{
    public enum SfxType
    {
        EatDot0,
        EatDot1,
        Death0,
        Death1,
        EatGhost,
        EatFruit,
        ExtraLife,
        Start,
    }

    public enum MusicType
    {
        Siren0,
        Siren1,
        Siren2,
        Siren3,
        Siren4,
        Fright,
        Eyes,
    }

    public static class Audio
    {
        static readonly Dictionary<SfxType, Sound> sounds = new();
        static readonly Dictionary<MusicType, Music> music = new();
        static bool DotToggle;
        static Sound? currentSound;
        static SfxType? currentSoundType;
        static Music? currentSiren;
        static bool isSirenPlaying;
        static MusicType currentSirenType;

        static string SoundPath(string name) =>
            $"{Constants.Paths.SoundsDirectory}/{name}{Constants.Paths.SoundExtension}";

        public static void Initialize()
        {
            Raylib.InitAudioDevice();

            // Load sound effects
            sounds[SfxType.EatDot0] = Raylib.LoadSound(SoundPath("eat_dot_0"));
            sounds[SfxType.EatDot1] = Raylib.LoadSound(SoundPath("eat_dot_1"));
            sounds[SfxType.EatGhost] = Raylib.LoadSound(SoundPath("eat_ghost"));
            sounds[SfxType.EatFruit] = Raylib.LoadSound(SoundPath("eat_fruit"));
            sounds[SfxType.ExtraLife] = Raylib.LoadSound(SoundPath("extend"));
            sounds[SfxType.Death0] = Raylib.LoadSound(SoundPath("death_0"));
            sounds[SfxType.Death1] = Raylib.LoadSound(SoundPath("death_1"));
            sounds[SfxType.Start] = Raylib.LoadSound(SoundPath("start"));

            // Load music streams (sirens)
            music[MusicType.Siren0] = Raylib.LoadMusicStream(SoundPath("siren0_full"));
            music[MusicType.Siren1] = Raylib.LoadMusicStream(SoundPath("siren1"));
            music[MusicType.Siren2] = Raylib.LoadMusicStream(SoundPath("siren2_full"));
            music[MusicType.Siren3] = Raylib.LoadMusicStream(SoundPath("siren3_full"));
            music[MusicType.Siren4] = Raylib.LoadMusicStream(SoundPath("siren4_full"));
            music[MusicType.Fright] = Raylib.LoadMusicStream(SoundPath("fright_full"));
            music[MusicType.Eyes] = Raylib.LoadMusicStream(SoundPath("eyes_full"));
        }

        public static void UpdateSiren()
        {
            if (isSirenPlaying && currentSiren.HasValue)
                Raylib.UpdateMusicStream(currentSiren.Value);
        }

        public static void PlaySiren(MusicType type)
        {
            if (isSirenPlaying && currentSiren.HasValue && currentSirenType == type)
                return;

            if (isSirenPlaying && currentSiren.HasValue)
            {
                Raylib.StopMusicStream(currentSiren.Value);
                isSirenPlaying = false;
            }
            // Play the new siren
            currentSiren = music[type];
            currentSirenType = type;
            Raylib.PlayMusicStream(currentSiren.Value);
            isSirenPlaying = true;
        }

        public static void StopSiren()
        {
            if (isSirenPlaying && currentSiren.HasValue)
            {
                Raylib.StopMusicStream(currentSiren.Value);
                isSirenPlaying = false;
            }
        }

        public static void Play(SfxType type)
        {
            if (currentSound.HasValue && Raylib.IsSoundPlaying(currentSound.Value))
            { // allow extra point sound to not conflict other points
                if (currentSoundType == SfxType.ExtraLife && type != SfxType.ExtraLife)
                    return;
                Raylib.StopSound(currentSound.Value);
            }

            Sound next = sounds[type];
            Raylib.PlaySound(next);
            currentSound = next;
            currentSoundType = type;
        }

        public static void PlayWaka()
        {
            Play(DotToggle ? SfxType.EatDot0 : SfxType.EatDot1);
            DotToggle = !DotToggle;
        }

        public static void Shutdown()
        {
            // Unload sound effects
            foreach (var s in sounds.Values)
                Raylib.UnloadSound(s);

            // Unload music streams
            foreach (var m in music.Values)
                Raylib.UnloadMusicStream(m);

            Raylib.CloseAudioDevice();
        }
    }
}
