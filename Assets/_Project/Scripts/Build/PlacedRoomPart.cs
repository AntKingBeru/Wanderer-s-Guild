// One room part standing on a module edge: what it is, where, and what was paid for it (refunds are a share of that).
namespace WanderersGuild
{
    // NOTE: Immutable — layout copies (previews) share these objects safely.
    public sealed class PlacedRoomPart
    {
        public PlacedRoomPart(int id, RoomPartData data, ModuleEdge edge, long paid)
        {
            Id = id;
            Data = data;
            Edge = edge;
            Paid = paid < 0 ? 0 : paid;
        }

        public int Id { get; }
        public RoomPartData Data { get; }
        public ModuleEdge Edge { get; }

        // NOTE: Parts from the starting layout were free (0), so removing them returns nothing.
        public long Paid { get; }

        public bool HasOpening => Data && Data.HasOpening;
        public bool IsGuildEntrance => Data && Data.IsGuildEntrance;

        public override string ToString() => $"{(Data ? Data.Id : "?")} #{Id} {Edge}";
    }
}