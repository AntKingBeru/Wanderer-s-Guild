// Where building money comes from and goes back to (Strategy: the guild's wallet, or an unlimited one in a sandbox).
namespace WanderersGuild
{
    public interface IBuildWallet
    {
        long Gold { get; }

        // False (and nothing spent) when there isn't enough.
        bool TrySpend(long amount);

        void Refund(long amount);
    }
}