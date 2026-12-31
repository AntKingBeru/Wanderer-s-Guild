// The daily schedule (pure): what an avatar should be doing at a minute of the day — sleep or leisure (supper and
// shopping come back with the tavern and the armory).
namespace WanderersGuild
{
    public static class AvatarSchedule
    {
        public static AvatarActivity Desired(int minuteOfDay, AvatarSettings settings) =>
            IsSleepTime(minuteOfDay, settings) ? AvatarActivity.Sleep : AvatarActivity.Leisure;

        // True during sleep hours (outside lodgers are away then).
        public static bool IsSleepTime(int minuteOfDay, AvatarSettings settings) =>
            InRange(minuteOfDay, settings.SleepStartHour * 60, settings.SleepEndHour * 60);

        // NOTE: [start, end) on a 24h circle — start > end wraps past midnight; start == end means never.
        private static bool InRange(int minute, int start, int end) =>
            start <= end ? minute >= start && minute < end : minute >= start || minute < end;
    }
}