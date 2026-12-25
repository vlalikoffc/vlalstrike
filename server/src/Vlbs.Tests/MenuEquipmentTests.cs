using System.Linq;
using Vlbs.Protocol;
using Vlbs.Server.Menu;
using Xunit;

namespace Vlbs.Tests
{
    public class MenuEquipmentTests
    {
        [Fact]
        public void Selections_ValidateOwnershipTypeAndSlot()
        {
            using MenuTestContext context = new MenuTestContext();
            StorageTestSupport.Execute(context.Database.Path, @"
INSERT INTO account_weapons (account_id, weapon_id, owned, selected_skin, last_skin)
VALUES ($id, 5, 1, 0, 0);
INSERT INTO account_weapon_skins (account_id, weapon_id, skin_id, firestat, acquired_at)
VALUES ($id, 5, 0, 0, 100), ($id, 5, 1, 0, 100);",
                command => command.Parameters.AddWithValue("$id", context.AccountId));
            int unownedSkin = context.Catalog.WeaponSkins
                .First(skin => skin.WeaponId == 5 && skin.SkinId != 0 && skin.SkinId != 1).SkinId;

            Assert.True(context.Send(VlbsMenuAction.SelectWeapon, 1, itemId: 5, slot: 3).Ok);
            Assert.Equal(5, context.Send(VlbsMenuAction.RefreshProfile, 2).Profile.SelectedRifle);
            Assert.Equal(VlbsErrorCode.BadState,
                context.Send(VlbsMenuAction.SelectWeapon, 3, itemId: 5, slot: 1).ErrorCode);
            Assert.Equal(VlbsErrorCode.BadState,
                context.Send(VlbsMenuAction.SelectWeapon, 4, itemId: 5, slot: 4).ErrorCode);
            Assert.Equal(VlbsErrorCode.NotOwned,
                context.Send(VlbsMenuAction.SelectWeapon, 5, itemId: 1, slot: 3).ErrorCode);
            Assert.Equal(VlbsErrorCode.ItemNotFound,
                context.Send(VlbsMenuAction.SelectWeapon, 6, itemId: 9999, slot: 3).ErrorCode);

            Assert.True(context.Send(VlbsMenuAction.SelectWeaponSkin, 7, itemId: 5, subItemId: 0).Ok);
            Assert.True(context.Send(VlbsMenuAction.SelectWeaponSkin, 8, itemId: 5, subItemId: 1).Ok);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            MenuWeapon weapon = state.Weapons.Single(entry => entry.Id == 5);
            Assert.Equal(1, weapon.SelectedSkin);
            Assert.Equal(0, weapon.LastSkin);
            Assert.Equal(VlbsErrorCode.NotOwned,
                context.Send(VlbsMenuAction.SelectWeaponSkin, 9, itemId: 5, subItemId: unownedSkin).ErrorCode);
            Assert.Equal(VlbsErrorCode.ItemNotFound,
                context.Send(VlbsMenuAction.SelectWeaponSkin, 10, itemId: 9999, subItemId: 0).ErrorCode);

            Assert.True(context.Send(VlbsMenuAction.SelectPlayerSkin, 11, itemId: 0, subItemId: 8).Ok);
            Assert.Equal(8, context.Send(VlbsMenuAction.RefreshProfile, 12).Profile.PlayerSkin.SelectHead);
            Assert.Equal(VlbsErrorCode.NotOwned,
                context.Send(VlbsMenuAction.SelectPlayerSkin, 13, itemId: 0, subItemId: 1).ErrorCode);
            Assert.Equal(VlbsErrorCode.BadState,
                context.Send(VlbsMenuAction.SelectPlayerSkin, 14, itemId: 3, subItemId: 0).ErrorCode);
            Assert.Equal(VlbsErrorCode.ItemNotFound,
                context.Send(VlbsMenuAction.SelectPlayerSkin, 15, itemId: 0, subItemId: 999).ErrorCode);
        }

        [Fact]
        public void Stickers_AttachReplaceConsumeAndRemove()
        {
            using MenuTestContext context = new MenuTestContext();
            StorageTestSupport.Execute(context.Database.Path, @"
INSERT INTO account_weapons (account_id, weapon_id, owned, selected_skin, last_skin)
VALUES ($id, 5, 1, 0, 0);
INSERT INTO account_weapon_skins (account_id, weapon_id, skin_id, firestat, acquired_at)
VALUES ($id, 5, 0, 0, 100);
INSERT INTO account_stickers (account_id, sticker_id, count) VALUES ($id, 0, 2), ($id, 1, 1);",
                command => command.Parameters.AddWithValue("$id", context.AccountId));

            Assert.True(context.Send(VlbsMenuAction.AttachSticker, 1, 5, 0, 3, 0).Ok);
            Assert.Equal(1, context.Inventory.LoadState(context.AccountId).Stickers.Single(s => s.Id == 0).Count);
            Assert.True(context.Send(VlbsMenuAction.AttachSticker, 2, 5, 0, 3, 1).Ok);
            VlbsMenuResponse profile = context.Send(VlbsMenuAction.RefreshProfile, 3);
            Assert.Single(profile.Profile.WeaponStickers);
            VlbsStickerSlot slot = profile.Profile.WeaponStickers[0].Slots.Single();
            Assert.Equal((3, 1), (slot.Slot, slot.StickerId));
            Assert.Equal(0, context.Inventory.LoadState(context.AccountId).Stickers.Single(s => s.Id == 1).Count);

            Assert.Equal(VlbsErrorCode.BadState,
                context.Send(VlbsMenuAction.AttachSticker, 4, 5, 0, 3, 1).ErrorCode);
            Assert.Equal(VlbsErrorCode.BadState,
                context.Send(VlbsMenuAction.AttachSticker, 5, 5, 0, 0, 0).ErrorCode);
            Assert.Equal(VlbsErrorCode.BadState,
                context.Send(VlbsMenuAction.AttachSticker, 6, 5, 0, 17, 0).ErrorCode);
            Assert.Equal(VlbsErrorCode.NotOwned,
                context.Send(VlbsMenuAction.AttachSticker, 7, 12, 0, 1, 0).ErrorCode);
            Assert.Equal(VlbsErrorCode.NotOwned,
                context.Send(VlbsMenuAction.AttachSticker, 8, 1, 0, 1, 0).ErrorCode);
            Assert.Equal(VlbsErrorCode.ItemNotFound,
                context.Send(VlbsMenuAction.AttachSticker, 9, 5, 0, 1, 999).ErrorCode);

            Assert.True(context.Send(VlbsMenuAction.RemoveSticker, 10, 5, 0, 3).Ok);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Empty(state.WeaponStickers);
            Assert.Equal(0, state.Stickers.Single(sticker => sticker.Id == 1).Count);
            Assert.Equal(VlbsErrorCode.BadState,
                context.Send(VlbsMenuAction.RemoveSticker, 11, 5, 0, 3).ErrorCode);
            Assert.Equal(VlbsErrorCode.NotOwned,
                context.Send(VlbsMenuAction.RemoveSticker, 12, 12, 0, 1).ErrorCode);
            Assert.Equal(VlbsErrorCode.BadState,
                context.Send(VlbsMenuAction.RemoveSticker, 13, 5, 0, 0).ErrorCode);
        }

        [Fact]
        public void Stickers_RejectKnifeAndSlotsAboveWeaponLimit()
        {
            using MenuTestContext context = new MenuTestContext();
            StorageTestSupport.Execute(context.Database.Path, @"
INSERT INTO account_weapons (account_id, weapon_id, owned, selected_skin, last_skin)
VALUES ($id, 5, 1, 0, 0), ($id, 31, 1, 0, 0);
INSERT INTO account_weapon_skins (account_id, weapon_id, skin_id, firestat, acquired_at)
VALUES ($id, 5, 0, 0, 100), ($id, 31, 0, 0, 100);
INSERT INTO account_stickers (account_id, sticker_id, count) VALUES ($id, 0, 3);",
                command => command.Parameters.AddWithValue("$id", context.AccountId));

            Assert.True(context.Send(VlbsMenuAction.AttachSticker, 1, 5, 0, 8, 0).Ok);
            Assert.Equal(VlbsErrorCode.BadState,
                context.Send(VlbsMenuAction.AttachSticker, 2, 5, 0, 9, 0).ErrorCode);
            Assert.Equal(VlbsErrorCode.BadState,
                context.Send(VlbsMenuAction.AttachSticker, 3, 31, 0, 1, 0).ErrorCode);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(2, state.Stickers.Single(sticker => sticker.Id == 0).Count);
            Assert.Single(state.WeaponStickers);
        }

        [Fact]
        public void Stickers_WithSharedSkinId_StayOnOwnWeapon()
        {
            using MenuTestContext context = new MenuTestContext();
            StorageTestSupport.Execute(context.Database.Path, @"
INSERT INTO account_weapons (account_id, weapon_id, owned, selected_skin, last_skin)
VALUES ($id, 1, 1, 0, 0), ($id, 2, 1, 0, 0);
INSERT INTO account_weapon_skins (account_id, weapon_id, skin_id, firestat, acquired_at)
VALUES ($id, 1, 3, 0, 100), ($id, 2, 3, 0, 100);
INSERT INTO account_stickers (account_id, sticker_id, count) VALUES ($id, 0, 2);",
                command => command.Parameters.AddWithValue("$id", context.AccountId));

            Assert.True(context.Send(VlbsMenuAction.AttachSticker, 1, 1, 3, 1, 0).Ok);
            Assert.True(context.Send(VlbsMenuAction.AttachSticker, 2, 2, 3, 2, 0).Ok);
            VlbsProfile profile = context.Send(VlbsMenuAction.RefreshProfile, 3).Profile;

            Assert.Equal(2, profile.WeaponStickers.Length);
            VlbsWeaponSticker rifle = profile.WeaponStickers.Single(layout => layout.WeaponId == 1);
            VlbsWeaponSticker pistol = profile.WeaponStickers.Single(layout => layout.WeaponId == 2);
            Assert.Equal(3, rifle.SkinId);
            Assert.Equal(3, pistol.SkinId);
            Assert.Equal((1, 0), (rifle.Slots.Single().Slot, rifle.Slots.Single().StickerId));
            Assert.Equal((2, 0), (pistol.Slots.Single().Slot, pistol.Slots.Single().StickerId));
        }
    }
}
