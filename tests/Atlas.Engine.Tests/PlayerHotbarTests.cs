using Atlas.XUnit;
using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace Atlas.Engine.Tests;

/// <summary>Exercises slot selection over the connection, including a server-side veto.
/// Swapping two stacks would change the held item without exercising either event.</summary>
[Trait("Category", "E2E")]
[AtlasWorld(Seed = 737373)]
public class PlayerHotbarTests : AtlasScenarioBase
{
    [AtlasScenario]
    public async Task SelectHotbarSlot_Should_ChangeHandsThroughTheServer_WithoutMovingStacks()
    {
        ITestPlayer player = await World.JoinPlayer("Hotbar1");
        IPlayerInventoryManager inventory = player.Player.InventoryManager;
        Assert.True(await player.SelectHotbarSlot(0));
        await player.GiveItem("game:flint", 2);
        ItemSlot original = inventory.ActiveHotbarSlot!;
        ItemStack stack = original.Itemstack!;
        var changes = new List<(IServerPlayer Player, int From, int To)>();
        void Record(IServerPlayer sender, ActiveSlotChangeEventArgs args)
            => changes.Add((sender, args.FromSlot, args.ToSlot));

        World.Api.Event.AfterActiveSlotChanged += Record;
        try
        {
            Assert.True(await player.SelectHotbarSlot(9));
            Assert.Equal((player.Player, 0, 9), Assert.Single(changes));
            Assert.Same(inventory.GetHotbarInventory()![9], inventory.ActiveHotbarSlot);
            Assert.Same(stack, original.Itemstack);

            Assert.True(await player.SelectHotbarSlot(9));
            Assert.True(await player.SelectHotbarSlot(0));
            Assert.Equal(2, changes.Count);
            Assert.Equal((player.Player, 9, 0), changes[1]);
            Assert.Same(stack, inventory.ActiveHotbarSlot!.Itemstack);
        }
        finally
        {
            World.Api.Event.AfterActiveSlotChanged -= Record;
        }
    }

    [AtlasScenario]
    public async Task SelectHotbarSlot_Should_ReturnFalse_When_TheServerVetoesTheChange()
    {
        ITestPlayer player = await World.JoinPlayer("Hotbar2");
        int original = player.Player.InventoryManager.ActiveHotbarSlotNumber;
        int target = original == 2 ? 3 : 2;
        var attempts = new List<(IServerPlayer Player, int From, int To)>();
        EnumHandling Veto(IServerPlayer sender, ActiveSlotChangeEventArgs args)
        {
            attempts.Add((sender, args.FromSlot, args.ToSlot));
            return EnumHandling.PreventDefault;
        }

        World.Api.Event.BeforeActiveSlotChanged += Veto;
        try
        {
            Assert.False(await player.SelectHotbarSlot(target));
            Assert.Equal((player.Player, original, target), Assert.Single(attempts));
            Assert.Equal(original, player.Player.InventoryManager.ActiveHotbarSlotNumber);
        }
        finally
        {
            World.Api.Event.BeforeActiveSlotChanged -= Veto;
        }

        Assert.True(await player.SelectHotbarSlot(target));
    }

    [AtlasScenario]
    public async Task SelectHotbarSlot_Should_RejectIndicesOutsideTheNumberedSlots()
    {
        ITestPlayer player = await World.JoinPlayer("Hotbar3");
        int original = player.Player.InventoryManager.ActiveHotbarSlotNumber;
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => player.SelectHotbarSlot(-1));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => player.SelectHotbarSlot(10));
        Assert.Equal(original, player.Player.InventoryManager.ActiveHotbarSlotNumber);
    }
}
