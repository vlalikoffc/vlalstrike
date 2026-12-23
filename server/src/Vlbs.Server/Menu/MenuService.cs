using System;
using Vlbs.Protocol;
using Vlbs.Server.Catalog;
using Vlbs.Server.Storage;

namespace Vlbs.Server.Menu
{
    public sealed class MenuService
    {
        private readonly InventoryStore _inventory;
        private readonly AccountStore _accounts;
        private readonly CatalogData _catalog;
        private readonly CasePool _pools;
        private readonly IRandomSource _random;
        private readonly Func<DateTimeOffset> _clock;

        public MenuService(
            InventoryStore inventory,
            AccountStore accounts,
            CatalogData catalog,
            Func<DateTimeOffset> clock,
            IRandomSource random = null)
        {
            _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
            _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _pools = new CasePool(catalog);
            _random = random ?? new SecureRandomSource();
        }

        public VlbsMenuResponse Handle(long accountId, VlbsMenuRequest request, ulong sessionId = 0)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            if (!VlbsMenuActions.IsKnown(request.Action))
            {
                return BuildResponse(accountId, request, new MenuOutcome
                {
                    Ok = false,
                    ErrorCode = VlbsErrorCode.UnknownAction
                }, sessionId);
            }
            if (request.Action == (byte)VlbsMenuAction.RefreshProfile)
            {
                return BuildResponse(accountId, request, new MenuOutcome { Ok = true }, sessionId);
            }
            MenuOutcome outcome = _inventory.Execute(accountId, request.RequestId, request.Action,
                state => Dispatch(state, request));
            return BuildResponse(accountId, request, outcome, sessionId);
        }

        private MenuOutcome Dispatch(MenuState state, VlbsMenuRequest request)
        {
            long now = _clock().ToUnixTimeSeconds();
            switch ((VlbsMenuAction)request.Action)
            {
                case VlbsMenuAction.BuyWeapon:
                    return ShopRules.BuyWeapon(state, _catalog, request.ItemId);
                case VlbsMenuAction.BuyPlayerSkin:
                    return ShopRules.BuyPlayerSkin(state, _catalog, request.ItemId, request.SubItemId);
                case VlbsMenuAction.SelectWeapon:
                    return SelectionRules.SelectWeapon(state, _catalog, request.ItemId, request.Slot);
                case VlbsMenuAction.SelectWeaponSkin:
                    return SelectionRules.SelectWeaponSkin(state, _catalog, request.ItemId, request.SubItemId);
                case VlbsMenuAction.SelectPlayerSkin:
                    return SelectionRules.SelectPlayerSkin(state, _catalog, request.ItemId, request.SubItemId);
                case VlbsMenuAction.AttachSticker:
                    return StickerRules.AttachSticker(state, _catalog, request.ItemId,
                        request.SubItemId, request.Slot, request.Extra);
                case VlbsMenuAction.RemoveSticker:
                    return StickerRules.RemoveSticker(state, request.ItemId, request.SubItemId, request.Slot);
                case VlbsMenuAction.OpenCase:
                    return CaseRules.OpenCase(state, _catalog, _pools, _random,
                        request.Kind, request.ItemId, now);
                case VlbsMenuAction.ChangeName:
                    return ProfileRules.ChangeName(state, _catalog, request.Text, now);
                case VlbsMenuAction.RewardAd:
                    return RewardRules.RewardAd(state, _catalog, request.ItemId, now);
                default:
                    return new MenuOutcome { Ok = false, ErrorCode = VlbsErrorCode.UnknownAction };
            }
        }

        private VlbsMenuResponse BuildResponse(
            long accountId,
            VlbsMenuRequest request,
            MenuOutcome outcome,
            ulong sessionId)
        {
            Account account = _accounts.FindById(accountId);
            if (account == null)
            {
                throw new InvalidOperationException("Account " + accountId + " not found");
            }
            MenuState state = _inventory.LoadState(accountId);
            VlbsProfile profile = ProfileBuilder.Build(
                account,
                state,
                _accounts.GetClanTag(accountId),
                _accounts.GetFriendIds(accountId),
                sessionId);
            return new VlbsMenuResponse
            {
                RequestId = request.RequestId,
                Action = request.Action,
                Ok = outcome.Ok,
                ErrorCode = outcome.ErrorCode,
                Outcome = new VlbsMenuOutcome
                {
                    PrizeKind = outcome.PrizeKind,
                    WeaponId = outcome.WeaponId,
                    SkinId = outcome.SkinId,
                    StickerId = outcome.StickerId,
                    Firestat = outcome.Firestat,
                    GoldDelta = outcome.GoldDelta,
                    MoneyDelta = outcome.MoneyDelta
                },
                Profile = profile
            };
        }
    }
}
