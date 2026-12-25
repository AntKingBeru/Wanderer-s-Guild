// Money maths for building: refunds are a share of what was paid, rounded half up.
using System;
using UnityEngine;

namespace WanderersGuild
{
    public static class BuildMoney
    {
        // NOTE: Math.Round with AwayFromZero — Mathf.RoundToInt rounds halves to even.
        public static long Refund(long paid, float share) =>
            paid <= 0 ? 0 : (long)Math.Round(paid * (double)Mathf.Clamp01(share), MidpointRounding.AwayFromZero);
    }
}