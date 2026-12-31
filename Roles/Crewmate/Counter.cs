using AmongUs.GameOptions;

using TownOfHost.Modules;
using TownOfHost.Roles.Core;
using TownOfHost.Roles.Core.Interfaces;
using UnityEngine;
using static TownOfHost.Modules.SelfVoteManager;

namespace TownOfHost.Roles.Crewmate;



/// <summary>
/// Automatically cancels a sabotage while the Counter has a use available
/// and its cooldown has elapsed.
/// </summary>
public sealed class Counter : RoleBase
{
    public static readonly SimpleRoleInfo RoleInfo =
        SimpleRoleInfo.Create(
            typeof(Counter),
            player => new Counter(player),
            CustomRoles.Counter,
            () => RoleTypes.Crewmate,
            CustomRoleTypes.Crewmate,
            25500,
            SetupOptionItem,
            "cou",
            "#df9b00",
            (3, 6),
            from: From.TownOfHost_KExternal
        );

    private enum OptionName
    {
        CounterMaxUses,
        CounterCooldown
    }

    private static OptionItem OptionMaxUses;
    private static OptionItem OptionCooldown;

    private int usedCount;
    private float cooldownRemaining;

    public Counter(PlayerControl player) : base(RoleInfo, player)
    {
        usedCount = 0;
        cooldownRemaining = 0f;
    }

    private static void SetupOptionItem()
    {
        OptionMaxUses = IntegerOptionItem.Create(
            RoleInfo, 10, OptionName.CounterMaxUses, new(1, 10, 1), 2, false);

        OptionCooldown = FloatOptionItem.Create(
            RoleInfo, 11, OptionName.CounterCooldown, new(0f, 180f, 5f), 30f, false)
            .SetValueFormat(OptionFormat.Seconds);
    }

    public override void OnFixedUpdate(PlayerControl player)
    {
        if (player.PlayerId != Player.PlayerId || cooldownRemaining <= 0f) return;
        cooldownRemaining = Mathf.Max(0f, cooldownRemaining - Time.fixedDeltaTime);
    }

    public override bool OnSabotage(PlayerControl saboteur, SystemTypes systemType)
    {
        if (!Player.IsAlive() || usedCount >= OptionMaxUses.GetInt() || cooldownRemaining > 0f)
            return true;

        usedCount++;
        cooldownRemaining = OptionCooldown.GetFloat();
        Logger.Info(
            $"Canceled {systemType}; uses {usedCount}/{OptionMaxUses.GetInt()}, cooldown {cooldownRemaining:0}s.",
            "Counter");

        return false;
    }
}