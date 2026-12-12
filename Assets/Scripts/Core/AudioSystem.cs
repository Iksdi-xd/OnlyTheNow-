using UnityEngine;

namespace OnlyTheNow
{
    internal enum SfxId
    {
        Shot, ReloadStart, ReloadEnd, PlayerHit, EnemyHit, EnemyDeath,
        ParrySuccess, ParryFail, LevelUp, CardPick, DoorOpen, Victory, Defeat
    }

    [RequireComponent(typeof(AudioSource))]
    public sealed class AudioSystem : MonoBehaviour
    {
        [SerializeField] private FeelConfig feel;
        [SerializeField] private Weapon weapon;
        [SerializeField] private RoomController room;
        [SerializeField] private RunStats runStats;
        [SerializeField] private XpSystem xp;
        [SerializeField] private RunController run;

        [Header("Клипы SFX")]
        [SerializeField] private AudioClip shot;
        [SerializeField] private AudioClip reloadStart;
        [SerializeField] private AudioClip reloadEnd;
        [SerializeField] private AudioClip playerHit;
        [SerializeField] private AudioClip enemyHit;
        [SerializeField] private AudioClip enemyDeath;
        [SerializeField] private AudioClip parrySuccess;
        [SerializeField] private AudioClip parryFail;
        [SerializeField] private AudioClip levelUp;
        [SerializeField] private AudioClip cardPick;
        [SerializeField] private AudioClip doorOpen;
        [SerializeField] private AudioClip victory;
        [SerializeField] private AudioClip defeat;

        private AudioSource source;
        private long previousLevel;

        private void Awake() => source = GetComponent<AudioSource>();

        private void OnEnable()
        {
            previousLevel = xp.Level;
            weapon.SoundPlayed += Play;
            room.EnemyHit += OnEnemyHit;
            room.DoorOpened += OnDoorOpened;
            runStats.KillsChanged += OnEnemyKilled;
            xp.ProgressChanged += OnProgressChanged;
            run.CardPicked += OnCardPicked;
            run.OutcomeShown += OnOutcomeShown;
        }

        private void OnDisable()
        {
            weapon.SoundPlayed -= Play;
            room.EnemyHit -= OnEnemyHit;
            room.DoorOpened -= OnDoorOpened;
            runStats.KillsChanged -= OnEnemyKilled;
            xp.ProgressChanged -= OnProgressChanged;
            run.CardPicked -= OnCardPicked;
            run.OutcomeShown -= OnOutcomeShown;
        }

        internal void Play(SfxId id)
        {
            (AudioClip clip, float volume) = id switch
            {
                SfxId.Shot => (shot, feel.shotVolume),
                SfxId.ReloadStart => (reloadStart, feel.reloadVolume),
                SfxId.ReloadEnd => (reloadEnd, feel.reloadVolume),
                SfxId.PlayerHit => (playerHit, feel.hitVolume),
                SfxId.EnemyHit => (enemyHit, feel.enemyHitVolume),
                SfxId.EnemyDeath => (enemyDeath, feel.deathVolume),
                SfxId.ParrySuccess => (parrySuccess, feel.parrySuccessVolume),
                SfxId.ParryFail => (parryFail, feel.parryFailVolume),
                SfxId.LevelUp => (levelUp, feel.levelUpVolume),
                SfxId.CardPick => (cardPick, feel.cardPickVolume),
                SfxId.DoorOpen => (doorOpen, feel.doorVolume),
                SfxId.Victory => (victory, feel.winVolume),
                SfxId.Defeat => (defeat, feel.loseVolume),
                _ => (null, 0f)
            };

            float gain = volume * feel.sfxVolume;
            if (clip != null && gain > 0f)
                source.PlayOneShot(clip, gain);
        }

        private void OnEnemyHit() => Play(SfxId.EnemyHit);
        private void OnEnemyKilled(int _) => Play(SfxId.EnemyDeath);
        private void OnDoorOpened() => Play(SfxId.DoorOpen);
        private void OnCardPicked() => Play(SfxId.CardPick);
        private void OnOutcomeShown(bool won) => Play(won ? SfxId.Victory : SfxId.Defeat);

        private void OnProgressChanged()
        {
            if (xp.Level > previousLevel)
                Play(SfxId.LevelUp);

            previousLevel = xp.Level;
        }
    }
}
