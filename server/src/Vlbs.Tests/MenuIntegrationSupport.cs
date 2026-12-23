using Vlbs.Protocol;

namespace Vlbs.Tests
{
    internal static class MenuIntegrationSupport
    {
        public static TestClient Connect(int port)
        {
            TestClient client = new TestClient();
            client.Start();
            client.Handshake(port);
            return client;
        }

        public static VlbsAuthResult Register(TestClient client, string login, string displayName)
        {
            return client.Authenticate(VlbsPacketType.AuthRegister, new VlbsAuthRegister
            {
                Login = login,
                Password = "secret1",
                DisplayName = displayName
            });
        }

        public static VlbsAuthResult Login(TestClient client, string login)
        {
            return client.Authenticate(VlbsPacketType.AuthLogin, new VlbsAuthLogin
            {
                Login = login,
                Password = "secret1"
            });
        }

        public static VlbsMenuRequest Request(
            VlbsMenuAction action,
            ulong requestId,
            int itemId = 0,
            int subItemId = 0,
            int slot = 0,
            int extra = 0,
            byte kind = 0,
            string text = "")
        {
            return new VlbsMenuRequest
            {
                RequestId = requestId,
                Action = (byte)action,
                ItemId = itemId,
                SubItemId = subItemId,
                Slot = slot,
                Extra = extra,
                Kind = kind,
                Text = text
            };
        }

        public static VlbsMenuResponse SendMenu(TestClient client, VlbsMenuRequest request)
        {
            client.Send(VlbsPacketType.MenuRequest, request, client.SessionId);
            return client.Expect(VlbsPacketType.MenuResponse).As<VlbsMenuResponse>();
        }

        public static VlbsWeaponState FindWeapon(VlbsProfile profile, int weaponId)
        {
            foreach (VlbsWeaponState weapon in profile.Weapons)
            {
                if (weapon.Id == weaponId)
                {
                    return weapon;
                }
            }
            return null;
        }

        public static bool IsOwned(VlbsProfile profile, int weaponId)
        {
            VlbsWeaponState weapon = FindWeapon(profile, weaponId);
            return weapon != null && weapon.Owned;
        }

    }
}
