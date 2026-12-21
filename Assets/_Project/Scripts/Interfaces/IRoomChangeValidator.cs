// One rule a layout change must pass (Chain of Responsibility — RoomChangeEvaluator asks each in turn; first refusal wins).
namespace WanderersGuild
{
    public interface IRoomChangeValidator
    {
        // Null or empty = allowed; otherwise the reason shown to the player.
        string Check(in RoomChange change);
    }
}