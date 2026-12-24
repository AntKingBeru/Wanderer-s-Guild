// Building money from the guild's wallet (construction costs and refunds).
namespace WanderersGuild
{
    public sealed class GuildBuildWallet : IBuildWallet
    {
        public long Gold => GuildManager.HasInstance ? GuildManager.Instance.Wallet.Gold : 0L;

        public bool TrySpend(long amount) =>
            amount <= 0 || (GuildManager.HasInstance && GuildManager.Instance.Wallet.TrySpend(amount, GoldReason.Construction));

        public void Refund(long amount)
        {
            if (amount > 0 && GuildManager.HasInstance)
                GuildManager.Instance.Wallet.Add(amount, GoldReason.Construction);
        }
    }
}