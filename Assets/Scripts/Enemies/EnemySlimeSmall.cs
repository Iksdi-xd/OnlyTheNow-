namespace OnlyTheNow
{
    public sealed class EnemySlimeSmall : EnemySlimeBase
    {
        protected override int MaxHp => config.splitHp;
        protected override float MoveSpeed => config.splitSpeed;
        protected override int ContactDamage => config.splitDamage;
    }
}
