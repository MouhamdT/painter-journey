namespace PainterJourney.Core
{
    /// <summary>
    /// Every sound effect and jingle of the game. SoundConfig gives each one its file, volume and
    /// random pitch. The assets store these as numbers, so add new ones only at the end.
    /// </summary>
    public enum Sound
    {
        Footstep,
        Jump,
        Land,
        BrushSwing,
        BrushHit,
        BlobWashed,
        Hurt,
        Fall,
        DuckNotices,
        DuckJumps,
        DuckDies,
        PotShoots,
        PotDies,
        BlobSplash,
        BossWarnsDash,
        BossWarnsShots,
        BossWarnsSlam,
        BossDash,
        BossShot,
        BossSlam,
        BossHurt,
        BossDefeated,
        DoorOpens,
        LightGrows,
        PaintingWipe,
        Continue,
        ButtonMove,
        ButtonPress,
        JingleLose,
        JingleWin,
    }

    /// <summary>How the music sounds in a scene.</summary>
    public enum MusicMood
    {
        /// <summary>The menu, the painting screen and the Ending.</summary>
        Quiet,

        /// <summary>Rooms 1 to 4.</summary>
        Normal,

        /// <summary>The boss room.</summary>
        Fast,
    }
}
