// Free building for scenes without a guild (the build sandbox): always affordable, refunds go nowhere.
namespace WanderersGuild
{
    public sealed class UnlimitedBuildWallet : IBuildWallet
    {
        public long Gold => long.MaxValue / 4;
        public bool TrySpend(long amount) => true;
        public void Refund(long amount) { }
    }
}