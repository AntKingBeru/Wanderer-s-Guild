// Applicants' avatars: they walk in and wait in the Guild Hall (a waiting spot, or standing inside), leave at bedtime and
// come back at dawn, walk out when declined, or they give up, and join the members' avatars when accepted.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Observer of the applicant, room, item and hour events. The avatars live in AvatarManager's guest list (one source
    // of truth). Order 10: after AvatarManager and RecruitmentManager (applicants restored in its Start). On the
    // AvatarManager object. Before there's a Guild Hall they wait in the room behind the guild door (WaitingRoomFinder).
    [DefaultExecutionOrder(10)]
    public class ApplicantAvatars : MonoBehaviour
    {
        private const string GuestRole = "Applicant";

        private readonly ArrivalQueue _arrivals = new();
        private readonly HashSet<int> _lostSpots = new();
        private AvatarSettings _settings;
        private int _waitingRoomId = -1;
        private bool _isReady;
        private bool _bringPending;
        private bool _recheckRoom;
        private bool _resendAll;

        private static AvatarManager Avatars => AvatarManager.Instance;
        private static RecruitmentManager Recruitment => RecruitmentManager.Instance;

        private void Awake() => _settings = GameConfig.Instance.Avatars;

        private void OnEnable()
        {
            GameEventsRelay.OnApplicantArrived.AddListener(OnApplicantArrived);
            GameEventsRelay.OnApplicantLeft.AddListener(OnApplicantLeft);
            GameEventsRelay.OnHourStarted.AddListener(OnHourStarted);
            GameEventsRelay.OnNavigationRebuilt.AddListener(OnPlacesChanged);
            GameEventsRelay.OnItemPlaced.AddListener(OnItemChanged);
            GameEventsRelay.OnItemMoved.AddListener(OnItemChanged);
            GameEventsRelay.OnItemRemoved.AddListener(OnItemChanged);
            GameEventsRelay.OnActivitySpotLost.AddListener(OnSpotLost);
        }

        private void OnDisable()
        {
            GameEventsRelay.OnApplicantArrived.RemoveListener(OnApplicantArrived);
            GameEventsRelay.OnApplicantLeft.RemoveListener(OnApplicantLeft);
            GameEventsRelay.OnHourStarted.RemoveListener(OnHourStarted);
            GameEventsRelay.OnNavigationRebuilt.RemoveListener(OnPlacesChanged);
            GameEventsRelay.OnItemPlaced.RemoveListener(OnItemChanged);
            GameEventsRelay.OnItemMoved.RemoveListener(OnItemChanged);
            GameEventsRelay.OnItemRemoved.RemoveListener(OnItemChanged);
            GameEventsRelay.OnActivitySpotLost.RemoveListener(OnSpotLost);
        }

        private void Start()
        {
            _isReady = AvatarManager.HasInstance && RecruitmentManager.HasInstance && GuildNavigationHost.HasInstance;
            if (!_isReady)
            {
                Debug.LogWarning("[ApplicantAvatars] Needs AvatarManager, RecruitmentManager and GuildNavigationHost in the scene.", this);
                return;
            }
            _bringPending = true;
        }

        // NOTE: Room and item changes are looked at here, after AvatarManager has handled them (listener order isn't
        // guaranteed): applicants move when the rooms changed (AvatarManager stops every guest then), when the waiting room
        // itself changed, or when their own spot went away.
        private void Update()
        {
            if (!_isReady || (_bringPending && !TryBringWaiting()))
                return;

            if (_recheckRoom)
            {
                _recheckRoom = false;
                var room = FindWaitingRoom();
                _resendAll |= room != _waitingRoomId;
                _waitingRoomId = room;
            }
            if (_resendAll)
            {
                _resendAll = false;
                _lostSpots.Clear();
                ResendAll();
            }
            else if (_lostSpots.Count > 0)
            {
                foreach (var id in _lostSpots)
                    if (Avatars.Guests.TryGet(id, out var avatar) && !avatar.IsLeaving)
                        SendToWaitingRoom(avatar);
                _lostSpots.Clear();
            }

            TickArrivals(Time.deltaTime);
        }

        // NOTE: A loaded game's waiting applicants appear inside the waiting room (as members appear where they were), not at
        // the door — once the navigation grid exists (built on the build system's first room change). False = not yet.
        private bool TryBringWaiting()
        {
            if (GuildNavigationHost.Instance.NavGrid.Version <= 0)
                return false;

            _bringPending = false;
            _recheckRoom = false;
            _resendAll = false;
            _waitingRoomId = FindWaitingRoom();
            if (!IsOpenNow())
                return true;

            foreach (var applicant in Recruitment.Applicants)
            {
                Vector2Int? at = null;
                if (Avatars.Navigator.TryRandomFreeCellIn(_waitingRoomId, out var cell))
                    at = cell;
                Bring(applicant, at);
            }
            return true;
        }

        // NOTE: One at a time through the entrance (the members' arrival gap); skipped if they left, or it's closing time.
        private void TickArrivals(float deltaTime)
        {
            var gap = GameConfig.Instance.Processions.ArrivalGapSeconds;
            while (_arrivals.TryNext(deltaTime, gap, out var id))
            {
                deltaTime = 0f;
                var applicant = Recruitment.Find(id);
                if (applicant != null && IsOpenNow())
                    Bring(applicant, null);
            }
        }

        // NOTE: Spawns them (at = null → the entrance) — or turns them around if they're still walking out — then sends them
        // to the waiting room.
        private void Bring(Applicant applicant, Vector2Int? at)
        {
            var guests = Avatars.Guests;
            if (guests.TryGet(applicant.Id, out var avatar))
            {
                if (!avatar.IsLeaving)
                    return;
                avatar.IsLeaving = false;
            }
            else
            {
                avatar = guests.Spawn(applicant.Adventurer, at);
                if (!avatar)
                    return;
                SetRole(avatar, true);
            }

            SendToWaitingRoom(avatar);
        }

        // NOTE: A waiting spot in the room (sitting — only applicants use them), else a free cell inside (standing); nowhere
        // to wait, or nothing reachable → they stand where they are (the next room change tries again).
        private void SendToWaitingRoom(AdventurerAvatar avatar)
        {
            ActivitySpotRegistry.Release(avatar.AdventurerId);
            if (_waitingRoomId < 0)
            {
                avatar.Stop();
                return;
            }

            if (Avatars.TryGoToSpot(avatar, SpotKind.Waiting, _waitingRoomId))
                return;
            if (Avatars.Navigator.TryRandomFreeCellIn(_waitingRoomId, out var cell) && Avatars.TryWalkTo(avatar, cell, null))
                return;
            avatar.Stop();
        }

        private void ResendAll()
        {
            foreach (var applicant in Recruitment.Applicants)
            {
                if (Avatars.Guests.TryGet(applicant.Id, out var avatar) && !avatar.IsLeaving)
                    SendToWaitingRoom(avatar);
            }
        }

        private void OnApplicantArrived(Applicant applicant)
        {
            if (_isReady && IsOpenNow())
                _arrivals.Enqueue(applicant.Id);
        }

        // NOTE: Accepted → their avatar joins the members' avatars where it stands (AvatarManager.AdoptGuest); declined or
        // expired → they walk out.
        private void OnApplicantLeft(Applicant applicant, ApplicantEndReason reason)
        {
            _arrivals.Remove(applicant.Id);
            _lostSpots.Remove(applicant.Id);
            if (!_isReady || !Avatars.Guests.TryGet(applicant.Id, out var avatar))
                return;

            if (reason == ApplicantEndReason.Accepted)
            {
                SetRole(avatar, false);
                Avatars.AdoptGuest(applicant.Id);
            }
            else if (!avatar.IsLeaving)
                Avatars.Guests.WalkOut(avatar);
        }

        // NOTE: Waiting hours = the guild door stands, and it's not sleep time. Opening: absent applicants queue at the door,
        // leavers turn around. Closing: everyone walks out (queued arrivals are dropped).
        private void OnHourStarted(GameDateTime _)
        {
            if (!_isReady)
                return;

            var open = IsOpenNow();
            foreach (var applicant in Recruitment.Applicants)
            {
                var hasAvatar = Avatars.Guests.TryGet(applicant.Id, out var avatar);
                if (open)
                {
                    if (!hasAvatar)
                        _arrivals.Enqueue(applicant.Id);
                    else if (avatar.IsLeaving)
                        Bring(applicant, null);
                }
                else
                {
                    _arrivals.Remove(applicant.Id);
                    if (hasAvatar && !avatar.IsLeaving)
                        Avatars.Guests.WalkOut(avatar);
                }
            }
        }

        // NOTE: Rooms changed (a hall built, joined or cut off) — and AvatarManager has just stopped every guest, so they're
        // all sent on again, to the same room or a new one.
        private void OnPlacesChanged()
        {
            _recheckRoom = true;
            _resendAll = true;
        }

        // NOTE: A Reception Desk or Quest Board placed, moved or removed can make (or unmake) a Guild Hall.
        private void OnItemChanged(PlacedItem item)
        {
            if (item.Data is RoomStationData)
                _recheckRoom = true;
        }

        // NOTE: Only marks — runs from inside a model's OnDisable. Members are AvatarManager's.
        private void OnSpotLost(int adventurerId)
        {
            if (_isReady && Avatars.Guests.TryGet(adventurerId, out _))
                _lostSpots.Add(adventurerId);
        }

        private bool IsOpenNow()
        {
            if (!Recruitment.AcceptsApplicants)
                return false;
            var minuteOfDay = (int)(RequestManager.NowMinutes % GameCalendar.MinutesPerDay);
            return !AvatarSchedule.IsSleepTime(minuteOfDay, _settings);
        }

        private static int FindWaitingRoom()
        {
            if (!BuildManager.HasInstance || !ItemManager.HasInstance)
                return -1;
            var room = WaitingRoomFinder.Find(BuildManager.Instance.Rooms, ItemManager.Instance.RoomTypeOf);
            return room?.Id ?? -1;
        }

        // NOTE: An applicant is labeled as one and opens Recruits when clicked; a member is back to their name and card.
        private static void SetRole(AdventurerAvatar avatar, bool isApplicant)
        {
            var interactable = avatar.GetComponent<AvatarInteractable>();
            if (interactable)
                interactable.SetGuest(isApplicant ? GuestRole : null, isApplicant ? MenuPanelId.Recruits : null);
        }
    }
}