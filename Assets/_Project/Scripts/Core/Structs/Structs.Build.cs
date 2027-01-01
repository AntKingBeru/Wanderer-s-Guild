// Structs for the Build system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Build
    // One module edge — a wall slot one wall model long: its start vertex (module coordinates) and the way it runs.
    public readonly struct ModuleEdge : IEquatable<ModuleEdge>
    {
        public ModuleEdge(Vector2Int vertex, EdgeAxis axis)
        {
            Vertex = vertex;
            Axis = axis;
        }

        public Vector2Int Vertex { get; }
        public EdgeAxis Axis { get; }

        // The vertex at the other end.
        public Vector2Int End => Vertex + (Axis == EdgeAxis.X ? Vector2Int.right : Vector2Int.up);

        public bool Equals(ModuleEdge other) => Vertex == other.Vertex && Axis == other.Axis;
        public override bool Equals(object obj) => obj is ModuleEdge other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Vertex.x, Vertex.y, (int)Axis);
        public static bool operator ==(ModuleEdge a, ModuleEdge b) => a.Equals(b);
        public static bool operator !=(ModuleEdge a, ModuleEdge b) => !a.Equals(b);
        public override string ToString() => $"{Axis}@{Vertex}";
    }

    // A part a layout change adds: what and where.
    public readonly struct RoomPartAddition
    {
        public RoomPartAddition(RoomPartData data, ModuleEdge edge)
        {
            Data = data;
            Edge = edge;
        }

        public RoomPartData Data { get; }
        public ModuleEdge Edge { get; }
    }

    // Whether a build action may happen, what it costs (negative = gold back) and, if not, why.
    public readonly struct BuildCheck
    {
        private BuildCheck(bool allowed, long netCost, string reason)
        {
            Allowed = allowed;
            NetCost = netCost;
            Reason = reason;
        }

        public bool Allowed { get; }

        // Gold the guild pays for it; negative when it gets gold back (removals).
        public long NetCost { get; }
        public string Reason { get; }

        public static BuildCheck Ok(long netCost) => new(true, netCost, string.Empty);
        public static BuildCheck No(string reason, long netCost = 0) => new(false, netCost, reason ?? string.Empty);
    }

    // What a room change validator sees: the rooms before and after a planned change, the change itself, and the layout
    // after it.
    public readonly struct RoomChange
    {
        public RoomChange(RoomMap before, RoomMap after, LayoutChange change, BuildingLayout layout)
        {
            Before = before;
            After = after;
            Change = change;
            Layout = layout;
        }

        public RoomMap Before { get; }
        public RoomMap After { get; }
        public LayoutChange Change { get; }

        // NOTE: The layout as it would be after the change — a preview copy, never change it.
        public BuildingLayout Layout { get; }
    }

    // The strip kept clear for the guild door: the module behind it (4 cells in) and every module from its outside straight
    // to the edge of the grounds. Walls and doors can't cross it; items (3d) can't stand in it.
    public readonly struct GuildDoorLane
    {
        public GuildDoorLane(ModuleEdge door, Vector2Int insideModule, Vector2Int outward, Vector2Int endModule,
            RectInt cells, Vector2Int insideCell, Vector2Int arrivalCell)
        {
            Door = door;
            InsideModule = insideModule;
            Outward = outward;
            EndModule = endModule;
            Cells = cells;
            InsideCell = insideCell;
            ArrivalCell = arrivalCell;
        }

        public ModuleEdge Door { get; }

        // The room's module right behind the guild door.
        public Vector2Int InsideModule { get; }

        // One module step from inside to outside (a unit vector).
        public Vector2Int Outward { get; }

        // The lane's last module, on the grounds' edge (InsideModule when the guild door stands on the edge itself).
        public Vector2Int EndModule { get; }

        // Every cell kept clear.
        public RectInt Cells { get; }

        // Just inside the guild door, midway along it.
        public Vector2Int InsideCell { get; }

        // On the grounds' edge in line with the guild door — where adventurers will appear (3f).
        public Vector2Int ArrivalCell { get; }

        public bool IsValid => Outward != Vector2Int.zero;

        public bool Contains(Vector2Int cell) => IsValid && Cells.Contains(cell);
    }

    // Everything a room part asset holds, written in one go (the Build Studio; the build self-test).
    public readonly struct RoomPartRecord
    {
        public RoomPartRecord(string id, string displayName, Sprite icon, long cost, GameObject prefab,
            int openingStart, int openingLength, bool isGuildEntrance)
        {
            Id = id;
            DisplayName = displayName;
            Icon = icon;
            Cost = cost;
            Prefab = prefab;
            OpeningStart = openingStart;
            OpeningLength = openingLength;
            IsGuildEntrance = isGuildEntrance;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public Sprite Icon { get; }
        public long Cost { get; }
        public GameObject Prefab { get; }
        public int OpeningStart { get; }
        public int OpeningLength { get; }
        public bool IsGuildEntrance { get; }
    }
    
    // A room part as stored in game.json (part by id)
    [Serializable]
    public struct SavedRoomPart
    {
        [SerializeField] private int id;
        [SerializeField] private string partId;
        [SerializeField] private Vector2Int vertex;
        [SerializeField] private EdgeAxis axis;
        [SerializeField] private long paid;

        public SavedRoomPart(int id, string partId, ModuleEdge edge, long paid)
        {
            this.id = id;
            this.partId = partId;
            vertex = edge.Vertex;
            axis = edge.Axis;
            this.paid = paid;
        }

        public int Id => id;
        public string PartId => partId;
        public ModuleEdge Edge => new(vertex, axis);
        public long Paid => paid;
    }
    
    // One module of a saved room, with the room's id — on load the room holding it gets that id back.
    [Serializable]
    public struct SavedRoomAnchor
    {
        [SerializeField] private int roomId;
        [SerializeField] private Vector2Int module;

        public SavedRoomAnchor(int roomId, Vector2Int module)
        {
            this.roomId = roomId;
            this.module = module;
        }

        public int RoomId => roomId;
        public Vector2Int Module => module;
    }

    // One room part of the starting layout (captured from the design scene).
    [Serializable]
    public struct LayoutPieceEntry
    {
        [SerializeField] private RoomPartData part;
        [SerializeField] private Vector2Int vertex;
        [SerializeField] private EdgeAxis axis;

        public LayoutPieceEntry(RoomPartData part, ModuleEdge edge)
        {
            this.part = part;
            vertex = edge.Vertex;
            axis = edge.Axis;
        }

        public RoomPartData Part => part;
        public ModuleEdge Edge => new(vertex, axis);
    }
    
    // One item of the starting layout (captured from the design scene). HostId (OnItem) = the host's 1-based place in the list.
    [Serializable]
    public struct LayoutItemEntry
    {
        [SerializeField] private PlaceableData item;
        [SerializeField] private ItemPlacement placement;

        public LayoutItemEntry(PlaceableData item, ItemPlacement placement)
        {
            this.item = item;
            this.placement = placement;
        }

        public PlaceableData Item => item;
        public ItemPlacement Placement => placement;
    }
    
    // One frame of pointer input for a build tool: where the pointer is (cell and UI-panel position) and the click edges.
    public readonly struct BuildToolInput
    {
        public BuildToolInput(bool hasPoint, Vector2 cell, Vector2 panelPosition, bool pressed, bool released)
        {
            HasPoint = hasPoint;
            Cell = cell;
            PanelPosition = panelPosition;
            Pressed = pressed;
            Released = released;
        }

        // False when the pointer is over the UI or off the floor — tools then hide their ghosts.
        public bool HasPoint { get; }

        // The pointer's floor point in (fractional) cell coordinates.
        public Vector2 Cell { get; }

        // The pointer in UI-panel pixels (for the cursor label).
        public Vector2 PanelPosition { get; }

        // World click went down / up this frame (only counted down when HasPoint; up always).
        public bool Pressed { get; }
        public bool Released { get; }
    }
    
        // Where a placed item stands: its surface, the min-corner cell of the cells it covers (after turning), how many quarter
    // turns clockwise it's turned, and — on another item — that item's id.
    [Serializable]
    public struct ItemPlacement
    {
        [SerializeField] private ItemSurface surface;
        [SerializeField] private Vector2Int origin;
        [SerializeField] private int rotation;
        [SerializeField] private int hostId;

        public ItemPlacement(ItemSurface surface, Vector2Int origin, int rotation, int hostId = 0)
        {
            this.surface = surface;
            this.origin = origin;
            this.rotation = ((rotation % 4) + 4) % 4;
            this.hostId = surface == ItemSurface.OnItem ? hostId : 0;
        }

        public ItemSurface Surface => surface;
        public Vector2Int Origin => origin;

        // 0–3 quarter turns clockwise (seen from above). The item's back (its wall side) faces −z at 0, −x at 1, +z at 2, +x at 3.
        public int Rotation => ((rotation % 4) + 4) % 4;

        // The item it stands on (OnItem only; 0 otherwise).
        public int HostId => hostId;

        public ItemPlacement MovedTo(Vector2Int newOrigin) => new(surface, newOrigin, rotation, hostId);
    }

    // One item change asked for: place a new item, or move / remove a placed one (by id).
    public readonly struct ItemRequest
    {
        private ItemRequest(ItemChangeKind kind, PlaceableData data, int itemId, ItemPlacement placement)
        {
            Kind = kind;
            Data = data;
            ItemId = itemId;
            Placement = placement;
        }

        public ItemChangeKind Kind { get; }

        // The item type (Place only).
        public PlaceableData Data { get; }

        // The placed item (Move / Remove only).
        public int ItemId { get; }

        // Where it goes (Place / Move only / RankUp only).
        public ItemPlacement Placement { get; }

        public static ItemRequest Place(PlaceableData data, ItemPlacement placement) => new(ItemChangeKind.Place, data, 0, placement);
        public static ItemRequest Move(int itemId, ItemPlacement placement) => new(ItemChangeKind.Move, null, itemId, placement);
        public static ItemRequest RankUp(int itemId) => new(ItemChangeKind.RankUp, null, itemId, default);
        public static ItemRequest Remove(int itemId) => new(ItemChangeKind.Remove, null, itemId, default);
    }

    // An item as stored in game.json (type by id).
    [Serializable]
    public struct SavedItem
    {
        [SerializeField] private int id;
        [SerializeField] private string itemId;
        [SerializeField] private ItemPlacement placement;
        [SerializeField] private long paid;
        [SerializeField] private GuildRank rank;

        public SavedItem(int id, string itemId, ItemPlacement placement, long paid, GuildRank rank)
        {
            this.id = id;
            this.itemId = itemId;
            this.placement = placement;
            this.paid = paid;
            this.rank = rank;
        }

        public int Id => id;
        public string ItemId => itemId;
        public ItemPlacement Placement => placement;
        public long Paid => paid;
        public GuildRank Rank => rank;
    }

    // Everything an item asset's shared fields hold, written in one go (the Build Studio; the item self-test).
    public readonly struct PlaceableRecord
    {
        public PlaceableRecord(string id, string displayName, Sprite icon, long cost, GuildRank unlockRank, GameObject prefab,
            PlaceableMount mount, Vector2Int footprint, bool walkable, float surfaceHeight)
        {
            Id = id;
            DisplayName = displayName;
            Icon = icon;
            Cost = cost;
            UnlockRank = unlockRank;
            Prefab = prefab;
            Mount = mount;
            Footprint = footprint;
            Walkable = walkable;
            SurfaceHeight = surfaceHeight;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public Sprite Icon { get; }
        public long Cost { get; }
        public GuildRank UnlockRank { get; }
        public GameObject Prefab { get; }
        public PlaceableMount Mount { get; }
        public Vector2Int Footprint { get; }
        public bool Walkable { get; }
        public float SurfaceHeight { get; }
    }
    
    // How a light item's light looks and behaves: color, full brightness, reach, flicker, and whether it shines only at night.
    [Serializable]
    public struct LightLook
    {
        public const float MinRange = 0.1f;
        public const float MaxFlicker = 0.5f;
        public const float MinFlickerSpeed = 0.1f;

        [SerializeField] private Color color;
        [SerializeField, Min(0f)] private float intensity;
        [SerializeField, Min(MinRange)] private float range;
        [SerializeField, Range(0f, MaxFlicker)] private float flicker;
        [SerializeField, Min(MinFlickerSpeed)] private float flickerSpeed;
        [SerializeField] private bool nightOnly;

        public LightLook(Color color, float intensity, float range, float flicker, float flickerSpeed, bool nightOnly)
        {
            this.color = color;
            this.intensity = Mathf.Max(0f, intensity);
            this.range = Mathf.Max(MinRange, range);
            this.flicker = Mathf.Clamp(flicker, 0f, MaxFlicker);
            this.flickerSpeed = Mathf.Max(MinFlickerSpeed, flickerSpeed);
            this.nightOnly = nightOnly;
        }

        // NOTE: What a new light item starts with: warm, steady, night only.
        public static LightLook Default => new(new Color(1f, 0.85f, 0.6f), 1f, 4f, 0f, 6f, true);

        public Color Color => color;
        public float Intensity => Mathf.Max(0f, intensity);
        public float Range => Mathf.Max(MinRange, range);

        // 0 = steady, about 0.15 = a candle.
        public float Flicker => Mathf.Clamp(flicker, 0f, MaxFlicker);
        public float FlickerSpeed => Mathf.Max(MinFlickerSpeed, flickerSpeed);

        // True: fades in as daylight drops and out at dawn. False: always on.
        public bool NightOnly => nightOnly;
    }
    #endregion
}
