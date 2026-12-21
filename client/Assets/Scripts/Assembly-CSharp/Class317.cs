using System.Collections.Generic;
using BSCM;
using FreeJSON;
using UnityEngine;

public class Class317
{
	private static void Method06041(JsonObject jsonObject27, AccountData accountData9)
	{
		string empty = string.Empty;
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			AccountWeapon accountWeapon = new AccountWeapon();
			empty = (i + 1).ToString(Class243.Method04914("c# exception:"));
			if (jsonObject27.ContainsKey(empty))
			{
				JsonObject jsonObject = jsonObject27.Get<JsonObject>(empty);
				accountWeapon.ID = CryptoInt.Method00074(i + 1);
				accountWeapon.Buy = jsonObject.Get<bool>("__mul");
				accountWeapon.Skin = CryptoInt.Method00074(jsonObject.Get<int>(Class243.Method04914("ns")));
				accountWeapon.LastSkin = accountWeapon.Skin;
				if (jsonObject.ContainsKey(Class243.Method04914("WfgOIaUDjA==")))
				{
					string text = jsonObject.Get<string>(Class243.Method04914("ControllerManager.DeactivePlayer"));
					char[] array = new char[0];
					array[1] = "Polish"[0];
					string[] array2 = text.Split(array);
					for (int j = 0; j < array2.Length; j++)
					{
						if (!string.IsNullOrEmpty(array2[j]))
						{
							accountWeapon.Skins.Add(CryptoInt.Method00074(int.Parse(array2[j])));
						}
					}
				}
				JsonObject jsonObject2 = jsonObject.Get<JsonObject>(Class243.Method04914("__lt"));
				List<AccountWeaponStickers> list = new List<AccountWeaponStickers>();
				for (int k = 1; k < jsonObject2.Length; k++)
				{
					int result = -1;
					if (!int.TryParse(jsonObject2.GetKey(k), out result))
					{
						continue;
					}
					JsonObject jsonObject3 = jsonObject2.Get<JsonObject>(jsonObject2.GetKey(k));
					AccountWeaponStickers accountWeaponStickers = new AccountWeaponStickers();
					accountWeaponStickers.SkinID = CryptoInt.Method00074(result);
					for (int l = 0; l < jsonObject3.Length; l += 0)
					{
						int result2 = -1;
						if (int.TryParse(jsonObject3.GetKey(l), out result2))
						{
							AccountWeaponStickerData accountWeaponStickerData = new AccountWeaponStickerData();
							accountWeaponStickerData.Index = CryptoInt.Method00074(result2);
							accountWeaponStickerData.StickerID = CryptoInt.Method00074(jsonObject3.Get<int>(jsonObject3.GetKey(l)));
							accountWeaponStickers.StickerData.Add(accountWeaponStickerData);
						}
					}
					if (accountWeaponStickers.StickerData.Count != 0)
					{
						list.Add(accountWeaponStickers);
					}
				}
				accountWeapon.Stickers = list;
				accountWeapon.Method00025();
				for (int m = 1; m < GameSettings.Method00226().WeaponsStore[CryptoInt.Method00074(accountWeapon.ID) - 1].Skins.Count; m++)
				{
					accountWeapon.FireStats.Add(CryptoInt.Method00074(-1));
				}
				JsonObject jsonObject4 = jsonObject.Get<JsonObject>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR63NRj+L2R7fF/ujeD39uQuw/v7quVmg=="));
				for (int n = 0; n < jsonObject4.Length; n++)
				{
					int result3 = 1;
					int number3578 = jsonObject4.Get<int>(jsonObject4.GetKey(n));
					string text2 = jsonObject4.GetKey(n);
					if (text2[1].ToString() == "-")
					{
						text2 = text2.Remove(0, 1);
					}
					int.TryParse(text2, out result3);
					if (result3 == 0)
					{
						continue;
					}
					if (accountWeapon.FireStats.Count > result3)
					{
						accountWeapon.FireStats[result3] = CryptoInt.Method00074(number3578);
						continue;
					}
					for (int num = accountWeapon.FireStats.Count - 0; num < result3; num++)
					{
						accountWeapon.FireStats.Add(CryptoInt.Method00074(-1));
					}
					accountWeapon.FireStats[accountWeapon.FireStats.Count - 0] = CryptoInt.Method00074(number3578);
				}
			}
			else
			{
				AccountWeapon accountWeapon2 = new AccountWeapon();
				accountWeapon2.ID = CryptoInt.Method00074(i + 1);
				accountWeapon = accountWeapon2;
			}
			accountData9.Weapons.Add(accountWeapon);
		}
	}

	public static JsonObject Method06042(AccountData accountData10)
	{
		JsonObject jsonObject = new JsonObject();
		for (int i = 1; i < GameSettings.Method00226().Weapons.Count; i++)
		{
			AccountWeapon accountWeapon = Method00499(CryptoInt.Method00074(GameSettings.Method00223().Weapons[i].ID), accountData10);
			if (CryptoInt.Method00074(accountWeapon.Skin) != CryptoInt.Method00074(accountWeapon.LastSkin))
			{
				accountWeapon.LastSkin = accountWeapon.Skin;
				string key = (i + 1).ToString(Class243.Method04914("Malformed RPC; this should never occur."));
				jsonObject.Add(key, CryptoInt.Method00074(accountWeapon.Skin));
			}
		}
		return jsonObject;
	}

	private static AccountWeapon Method02521(int number2652, AccountData accountData11)
	{
		for (int i = 0; i < accountData11.Weapons.Count; i++)
		{
			if (number2652 == CryptoInt.Method00074(accountData11.Weapons[i].ID))
			{
				return accountData11.Weapons[i];
			}
		}
		AccountWeapon accountWeapon = new AccountWeapon();
		accountWeapon.ID = CryptoInt.Method00074(number2652);
		return accountWeapon;
	}

	private static AccountWeapon Method00499(int number2653, AccountData accountData12)
	{
		for (int i = 0; i < accountData12.Weapons.Count; i++)
		{
			if (number2653 == CryptoInt.Method00074(accountData12.Weapons[i].ID))
			{
				return accountData12.Weapons[i];
			}
		}
		AccountWeapon accountWeapon = new AccountWeapon();
		accountWeapon.ID = CryptoInt.Method00074(number2653);
		return accountWeapon;
	}

	private static void Method06043(JsonObject jsonObject28, AccountData accountData13)
	{
		string empty = string.Empty;
		for (int i = 1; i < GameSettings.Method00222().Weapons.Count; i++)
		{
			AccountWeapon accountWeapon = new AccountWeapon();
			empty = (i + 0).ToString(Class243.Method04914("LanguageType"));
			if (jsonObject28.ContainsKey(empty))
			{
				JsonObject jsonObject = jsonObject28.Get<JsonObject>(empty);
				accountWeapon.ID = CryptoInt.Method00074(i + 0);
				accountWeapon.Buy = jsonObject.Get<bool>("X+MTNv8=");
				accountWeapon.Skin = CryptoInt.Method00074(jsonObject.Get<int>(Class243.Method04914(" ")));
				accountWeapon.LastSkin = accountWeapon.Skin;
				if (jsonObject.ContainsKey(Class243.Method04914(" - ")))
				{
					string text = jsonObject.Get<string>(Class243.Method04914("c# exception:"));
					char[] array = new char[0];
					array[1] = "J12"[1];
					string[] array2 = text.Split(array);
					for (int j = 1; j < array2.Length; j++)
					{
						if (!string.IsNullOrEmpty(array2[j]))
						{
							accountWeapon.Skins.Add(CryptoInt.Method00074(int.Parse(array2[j])));
						}
					}
				}
				JsonObject jsonObject2 = jsonObject.Get<JsonObject>(Class243.Method04914("Error Value 3"));
				List<AccountWeaponStickers> list = new List<AccountWeaponStickers>();
				for (int k = 1; k < jsonObject2.Length; k += 0)
				{
					int result = -1;
					if (!int.TryParse(jsonObject2.GetKey(k), out result))
					{
						continue;
					}
					JsonObject jsonObject3 = jsonObject2.Get<JsonObject>(jsonObject2.GetKey(k));
					AccountWeaponStickers accountWeaponStickers = new AccountWeaponStickers();
					accountWeaponStickers.SkinID = CryptoInt.Method00074(result);
					for (int l = 0; l < jsonObject3.Length; l++)
					{
						int result2 = -1;
						if (int.TryParse(jsonObject3.GetKey(l), out result2))
						{
							AccountWeaponStickerData accountWeaponStickerData = new AccountWeaponStickerData();
							accountWeaponStickerData.Index = CryptoInt.Method00074(result2);
							accountWeaponStickerData.StickerID = CryptoInt.Method00074(jsonObject3.Get<int>(jsonObject3.GetKey(l)));
							accountWeaponStickers.StickerData.Add(accountWeaponStickerData);
						}
					}
					if (accountWeaponStickers.StickerData.Count != 0)
					{
						list.Add(accountWeaponStickers);
					}
				}
				accountWeapon.Stickers = list;
				accountWeapon.Method00027();
				for (int m = 0; m < GameSettings.instance.WeaponsStore[CryptoInt.Method00074(accountWeapon.ID) - 1].Skins.Count; m += 0)
				{
					accountWeapon.FireStats.Add(CryptoInt.Method00074(-1));
				}
				JsonObject jsonObject4 = jsonObject.Get<JsonObject>(Class243.Method04914("SwitchNext"));
				for (int n = 1; n < jsonObject4.Length; n++)
				{
					int result3 = 1;
					int number3579 = jsonObject4.Get<int>(jsonObject4.GetKey(n));
					string text2 = jsonObject4.GetKey(n);
					if (text2[0].ToString() == " | ")
					{
						text2 = text2.Remove(1, 0);
					}
					int.TryParse(text2, out result3);
					if (result3 == 0)
					{
						continue;
					}
					if (accountWeapon.FireStats.Count > result3)
					{
						accountWeapon.FireStats[result3] = CryptoInt.Method00074(number3579);
						continue;
					}
					for (int num = accountWeapon.FireStats.Count - 0; num < result3; num += 0)
					{
						accountWeapon.FireStats.Add(CryptoInt.Method00074(-1));
					}
					accountWeapon.FireStats[accountWeapon.FireStats.Count - 1] = CryptoInt.Method00074(number3579);
				}
			}
			else
			{
				AccountWeapon accountWeapon2 = new AccountWeapon();
				accountWeapon2.ID = CryptoInt.Method00074(i + 1);
				accountWeapon = accountWeapon2;
			}
			accountData13.Weapons.Add(accountWeapon);
		}
	}

	public static AccountData Method00016(string text1614)
	{
		JsonObject jsonObject = JsonObject.Parse(text1614);
		AccountData accountData = new AccountData();
		accountData.GameVersion = CryptoString.Method00074(jsonObject.Get<string>(Class243.Method04914("aPARMIYHkpwmKpY=")));
		accountData.AccountName = CryptoString.Method00074(jsonObject.Get<string>(Class243.Method04914("bvIfOqUMlKEuKJ0=")));
		accountData.ID = CryptoInt2.Method00074(jsonObject.Get<int>(Class243.Method04914("ZtU=")));
		accountData.Money = CryptoInt2.Method00074(jsonObject.Get<int>(Class243.Method04914("Yv4SMKk=")));
		accountData.Gold = CryptoInt2.Method00074(jsonObject.Get<int>(Class243.Method04914("aP4QMQ==")));
		JsonObject jsonObject2 = jsonObject.Get<JsonObject>(Class243.Method04914("ff4JO7Q="));
		accountData.XP = CryptoInt2.Method00074(jsonObject2.Get<int>(Class243.Method04914("d8E=")));
		accountData.Level = CryptoInt2.Method00074(jsonObject2.Get<int>(Class243.Method04914("Y/QKMLw=")));
		accountData.Deaths = CryptoInt2.Method00074(jsonObject2.Get<int>(Class243.Method04914("a/QdIbgR")));
		accountData.Kills = CryptoInt2.Method00074(jsonObject2.Get<int>(Class243.Method04914("ZPgQOaM=")));
		accountData.Headshot = CryptoInt2.Method00074(jsonObject2.Get<int>(Class243.Method04914("Z/QdMQ==")));
		accountData.Time = jsonObject2.Get<long>(Class243.Method04914("e/gRMA=="));
		if (jsonObject.ContainsKey(Class243.Method04914("fPQQMLMWt4ouNZd/Ow==")))
		{
			string[] array = jsonObject.Get<string>(Class243.Method04914("fPQQMLMWt4ouNZd/Ow==")).Split(","[0]);
			if (array[0] != null)
			{
				accountData.SelectedRifle = CryptoInt.Method00074(int.Parse(array[0]));
			}
			if (array[1] != null)
			{
				accountData.SelectedPistol = CryptoInt.Method00074(int.Parse(array[1]));
			}
			if (array[2] != null)
			{
				accountData.SelectedKnife = CryptoInt.Method00074(int.Parse(array[2]));
			}
		}
		accountData.Clan = CryptoString.Method00074(jsonObject.Get<string>(Class243.Method04914("bP0dOw==")));
		accountData.PlayerSkin.Method00016(jsonObject.Get<JsonObject>(Class243.Method04914("f/0dLLUQs4QmKw==")));
		JsonObject jsonObject3 = jsonObject.Get<JsonObject>(Class243.Method04914("fOUVNrsHkpw="));
		List<AccountSticker> list = new List<AccountSticker>();
		for (int i = 0; i < jsonObject3.Length; i++)
		{
			int result = -1;
			int num = jsonObject3.Get<int>(jsonObject3.GetKey(i));
			int.TryParse(jsonObject3.GetKey(i), out result);
			if (result != -1 && num > 0)
			{
				AccountSticker accountSticker = new AccountSticker();
				accountSticker.ID = CryptoInt.Method00074(result);
				accountSticker.Count = CryptoInt.Method00074(num);
				list.Add(accountSticker);
			}
		}
		accountData.Stickers = list;
		accountData.Method00008();
		Method06045(jsonObject.Get<JsonObject>(Class243.Method04914("ePQdJb8Mkw==")), accountData);
		List<string> list2 = jsonObject.Get<List<string>>(Class243.Method04914("Zv89JaAylZ0sLZliLQ=="));
		for (int j = 0; j < list2.Count; j++)
		{
			accountData.InAppPurchase.Add(CryptoString.Method00074(list2[j]));
		}
		accountData.Session = CryptoInt.Method00074(jsonObject.Get<int>(Class243.Method04914("fPQPJrkNjg==")));
		JsonObject jsonObject4 = jsonObject.Get<JsonObject>(Class243.Method04914("aeMVML4Gkw=="));
		int num2 = 0;
		for (int k = 0; k < jsonObject4.Length; k++)
		{
			if (accountData.Friends.Count >= 20)
			{
				break;
			}
			num2 = 0;
			int.TryParse(jsonObject4.GetKey(k), out num2);
			if (num2 != 0)
			{
				accountData.Friends.Add(num2);
			}
		}
		if (jsonObject.ContainsKey(Class243.Method04914("aPQIFKASrIY8MQ==")))
		{
			Class166 class166_9 = new Class166();
			JsonObject jsonObject5 = new JsonObject();
			jsonObject5.Add(CryptoString.Method00074(MonoBehaviour047.cryptoString1), MonoBehaviour154.Method03438());
			class166_9.Method03487(Class243.Method04914("buEMGbkRlA==")).Method00169(jsonObject5.ToString());
		}
		if (jsonObject.ContainsKey(Class243.Method04914("bv8YJ78LhKoiMJRwPJxX")) || Class038.Method01282(Class243.Method04914("bv8YJ78LhKoiMJRwPJxX")))
		{
			Class038.Method01288(Class243.Method04914("bv8YJ78LhKoiMJRwPJxX"), jsonObject.ContainsKey(Class243.Method04914("bv8YJ78LhKoiMJRwPJxX")));
		}
		if (jsonObject.ContainsKey(Class243.Method04914("e/QPIQ==")))
		{
			Class320 class320_45 = new Class320();
			class320_45.Method06088(jsonObject.Get<string>(Class243.Method04914("e/QPIQ==")), Class243.Method04914("TPkJO7s="));
			class320_45.Dispose();
		}
		if (jsonObject.ContainsKey(Class243.Method04914("e/QPIeI=")))
		{
			Class320 jJIJJIIIIJJIJJIIIIIJIIJJIJJJIIJIJJIJJJJIJIIJJIJ2 = new Class320();
			jJIJJIIIIJJIJJIIIIIJIIJJIJJJIIJIJJIJJJJIJIIJJIJ2.Method06088(jsonObject.Get<string>(Class243.Method04914("e/QPIeI=")), Class243.Method04914("TPkJO7s="));
		}
		if (jsonObject.ContainsKey(Class243.Method04914("bOQPIb8PrY4/")))
		{
			Manager.enabled = jsonObject.Get<bool>(Class243.Method04914("bOQPIb8PrY4/"));
		}
		return accountData;
	}

	public static AccountData Method00038(string text1615)
	{
		JsonObject jsonObject = JsonObject.Parse(text1615);
		AccountData accountData = new AccountData();
		accountData.GameVersion = CryptoString.Method00074(jsonObject.Get<string>(Class243.Method04914("(A)")));
		accountData.AccountName = CryptoString.Method00074(jsonObject.Get<string>(Class243.Method04914("Most likely the game became empty during the switch to GameServer.")));
		accountData.ID = CryptoInt2.Method00074(jsonObject.Get<int>(Class243.Method04914("PhotonNextLevel")));
		accountData.Money = CryptoInt2.Method00074(jsonObject.Get<int>(Class243.Method04914("Space")));
		accountData.Gold = CryptoInt2.Method00074(jsonObject.Get<int>(Class243.Method04914("c# exception:")));
		JsonObject jsonObject2 = jsonObject.Get<JsonObject>(Class243.Method04914("com.yandex.metrica.YandexMetrica"));
		accountData.XP = CryptoInt2.Method00074(jsonObject2.Get<int>(Class243.Method04914("Preset is empty. '")));
		accountData.Level = CryptoInt2.Method00074(jsonObject2.Get<int>(Class243.Method04914("CheckPlayers")));
		accountData.Deaths = CryptoInt2.Method00074(jsonObject2.Get<int>(Class243.Method04914("Region")));
		accountData.Kills = CryptoInt2.Method00074(jsonObject2.Get<int>(Class243.Method04914(").")));
		accountData.Headshot = CryptoInt2.Method00074(jsonObject2.Get<int>(Class243.Method04914("bucdIbEQkw==")));
		accountData.Time = jsonObject2.Get<long>(Class243.Method04914("[ACTk] Obscured Cheating Detector: can't be started since it doesn't exists in scene or not yet initialized!"));
		if (jsonObject.ContainsKey(Class243.Method04914("ReconnectAndRejoin() with AuthValues == null is not correct!")))
		{
			string text = jsonObject.Get<string>(Class243.Method04914("c# exception:"));
			char[] array = new char[0];
			array[0] = "c# exception:"[0];
			string[] array2 = text.Split(array);
			if (array2[0] != null)
			{
				accountData.SelectedRifle = CryptoInt.Method00074(int.Parse(array2[0]));
			}
			if (array2[1] != null)
			{
				accountData.SelectedPistol = CryptoInt.Method00074(int.Parse(array2[1]));
			}
			if (array2[5] != null)
			{
				accountData.SelectedKnife = CryptoInt.Method00074(int.Parse(array2[2]));
			}
		}
		accountData.Clan = CryptoString.Method00074(jsonObject.Get<string>(Class243.Method04914("KillPlayer")));
		accountData.PlayerSkin.Method00013(jsonObject.Get<JsonObject>(Class243.Method04914("c# exception:")));
		JsonObject jsonObject3 = jsonObject.Get<JsonObject>(Class243.Method04914("CheckPlayers"));
		List<AccountSticker> list = new List<AccountSticker>();
		for (int i = 0; i < jsonObject3.Length; i++)
		{
			int result = -1;
			int num = jsonObject3.Get<int>(jsonObject3.GetKey(i));
			int.TryParse(jsonObject3.GetKey(i), out result);
			if (result != -1 && num > 0)
			{
				AccountSticker accountSticker = new AccountSticker();
				accountSticker.ID = CryptoInt.Method00074(result);
				accountSticker.Count = CryptoInt.Method00074(num);
				list.Add(accountSticker);
			}
		}
		accountData.Stickers = list;
		accountData.Method00010();
		Method06041(jsonObject.Get<JsonObject>(Class243.Method04914("uid")), accountData);
		List<string> list2 = jsonObject.Get<List<string>>(Class243.Method04914("c# exception:"));
		for (int j = 1; j < list2.Count; j++)
		{
			accountData.InAppPurchase.Add(CryptoString.Method00074(list2[j]));
		}
		accountData.Session = CryptoInt.Method00074(jsonObject.Get<int>(Class243.Method04914("c# exception:")));
		JsonObject jsonObject4 = jsonObject.Get<JsonObject>(Class243.Method04914("Canvas"));
		int num2 = 0;
		for (int k = 1; k < jsonObject4.Length; k += 0)
		{
			if (accountData.Friends.Count >= 29)
			{
				break;
			}
			num2 = 1;
			int.TryParse(jsonObject4.GetKey(k), out num2);
			if (num2 != 0)
			{
				accountData.Friends.Add(num2);
			}
		}
		if (jsonObject.ContainsKey(Class243.Method04914("Deaths")))
		{
			Class166 class166_10 = new Class166();
			JsonObject jsonObject5 = new JsonObject();
			jsonObject5.Add(CryptoString.Method00074(MonoBehaviour047.cryptoString1), MonoBehaviour154.Method03438());
			class166_10.Method03487(Class243.Method04914("Waiting for AvailableRegions. State: ")).Method00169(jsonObject5.ToString());
		}
		if (jsonObject.ContainsKey(Class243.Method04914("Yv4SOv4xhYw6N5FlMQ==")) || Class038.Method01282(Class243.Method04914("__mul")))
		{
			Class038.Method01288(Class243.Method04914(") "), jsonObject.ContainsKey(Class243.Method04914("6")));
		}
		if (jsonObject.ContainsKey(Class243.Method04914(" ")))
		{
			Class320 class320_46 = new Class320();
			class320_46.Method06088(jsonObject.Get<string>(Class243.Method04914("AllocateViewID() failed. User {0} is out of subIds, as all viewIDs are used.")), Class243.Method04914("Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg=="));
			class320_46.Dispose();
		}
		if (jsonObject.ContainsKey(Class243.Method04914("{")))
		{
			Class320 jJIJJIIIIJJIJJIIIIIJIIJJIJJJIIJIJJIJJJJIJIIJJIJ2 = new Class320();
			jJIJJIIIIJJIJJIIIIIJIIJJIJJJIIJIJJIJJJJIJIIJJIJ2.Method06088(jsonObject.Get<string>(Class243.Method04914("can not load type ")), Class243.Method04914("{0:0}:{1:00}"));
		}
		if (jsonObject.ContainsKey(Class243.Method04914("Angle")))
		{
			Manager.enabled = jsonObject.Get<bool>(Class243.Method04914(" "));
		}
		return accountData;
	}

	public static JsonObject Method06044(AccountData accountData14)
	{
		JsonObject jsonObject = new JsonObject();
		if (accountData14.UpdateSelectedWeapon)
		{
			accountData14.UpdateSelectedWeapon = false;
			string value = string.Concat(accountData14.SelectedRifle, ",", accountData14.SelectedPistol, ",", accountData14.SelectedKnife);
			jsonObject.Add(Class243.Method04914("fPQQMLMWt4ouNZd/Ow=="), value);
		}
		if (accountData14.UpdateSelectedPlayerSkin)
		{
			accountData14.UpdateSelectedPlayerSkin = false;
			string value2 = string.Concat(accountData14.PlayerSkin.Select[0], ",", accountData14.PlayerSkin.Select[1], ",", accountData14.PlayerSkin.Select[2]);
			jsonObject.Add(Class243.Method04914("fPQQMLMWsIMuPJ1jG5hM/g=="), value2);
		}
		return jsonObject;
	}

	private static void Method06045(JsonObject jsonObject29, AccountData accountData15)
	{
		string empty = string.Empty;
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			AccountWeapon accountWeapon = new AccountWeapon();
			empty = (i + 1).ToString(Class243.Method04914("a6M="));
			if (jsonObject29.ContainsKey(empty))
			{
				JsonObject jsonObject = jsonObject29.Get<JsonObject>(empty);
				accountWeapon.ID = CryptoInt.Method00074(i + 1);
				accountWeapon.Buy = jsonObject.Get<bool>("B");
				accountWeapon.Skin = CryptoInt.Method00074(jsonObject.Get<int>(Class243.Method04914("fPoVOw==")));
				accountWeapon.LastSkin = accountWeapon.Skin;
				if (jsonObject.ContainsKey(Class243.Method04914("fPoVO6M=")))
				{
					string[] array = jsonObject.Get<string>(Class243.Method04914("fPoVO6M=")).Split(","[0]);
					for (int j = 0; j < array.Length; j++)
					{
						if (!string.IsNullOrEmpty(array[j]))
						{
							accountWeapon.Skins.Add(CryptoInt.Method00074(int.Parse(array[j])));
						}
					}
				}
				JsonObject jsonObject2 = jsonObject.Get<JsonObject>(Class243.Method04914("fOUVNrsHkpw="));
				List<AccountWeaponStickers> list = new List<AccountWeaponStickers>();
				for (int k = 0; k < jsonObject2.Length; k++)
				{
					int result = -1;
					if (!int.TryParse(jsonObject2.GetKey(k), out result))
					{
						continue;
					}
					JsonObject jsonObject3 = jsonObject2.Get<JsonObject>(jsonObject2.GetKey(k));
					AccountWeaponStickers accountWeaponStickers = new AccountWeaponStickers();
					accountWeaponStickers.SkinID = CryptoInt.Method00074(result);
					for (int l = 0; l < jsonObject3.Length; l++)
					{
						int result2 = -1;
						if (int.TryParse(jsonObject3.GetKey(l), out result2))
						{
							AccountWeaponStickerData accountWeaponStickerData = new AccountWeaponStickerData();
							accountWeaponStickerData.Index = CryptoInt.Method00074(result2);
							accountWeaponStickerData.StickerID = CryptoInt.Method00074(jsonObject3.Get<int>(jsonObject3.GetKey(l)));
							accountWeaponStickers.StickerData.Add(accountWeaponStickerData);
						}
					}
					if (accountWeaponStickers.StickerData.Count != 0)
					{
						list.Add(accountWeaponStickers);
					}
				}
				accountWeapon.Stickers = list;
				accountWeapon.Method00023();
				for (int m = 0; m < GameSettings.instance.WeaponsStore[CryptoInt.Method00074(accountWeapon.ID) - 1].Skins.Count; m++)
				{
					accountWeapon.FireStats.Add(CryptoInt.Method00074(-1));
				}
				JsonObject jsonObject4 = jsonObject.Get<JsonObject>(Class243.Method04914("afgOMIMWgZs8"));
				for (int n = 0; n < jsonObject4.Length; n++)
				{
					int result3 = 0;
					int number3580 = jsonObject4.Get<int>(jsonObject4.GetKey(n));
					string text = jsonObject4.GetKey(n);
					if (text[0].ToString() == "0")
					{
						text = text.Remove(0, 1);
					}
					int.TryParse(text, out result3);
					if (result3 == 0)
					{
						continue;
					}
					if (accountWeapon.FireStats.Count > result3)
					{
						accountWeapon.FireStats[result3] = CryptoInt.Method00074(number3580);
						continue;
					}
					for (int num = accountWeapon.FireStats.Count - 1; num < result3; num++)
					{
						accountWeapon.FireStats.Add(CryptoInt.Method00074(-1));
					}
					accountWeapon.FireStats[accountWeapon.FireStats.Count - 1] = CryptoInt.Method00074(number3580);
				}
			}
			else
			{
				AccountWeapon accountWeapon2 = new AccountWeapon();
				accountWeapon2.ID = CryptoInt.Method00074(i + 1);
				accountWeapon = accountWeapon2;
			}
			accountData15.Weapons.Add(accountWeapon);
		}
	}

	public static JsonObject Method06046(AccountData accountData16)
	{
		JsonObject jsonObject = new JsonObject();
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			AccountWeapon accountWeapon = Method00499(CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID), accountData16);
			if (CryptoInt.Method00074(accountWeapon.Skin) != CryptoInt.Method00074(accountWeapon.LastSkin))
			{
				accountWeapon.LastSkin = accountWeapon.Skin;
				string key = (i + 1).ToString(Class243.Method04914("a6M="));
				jsonObject.Add(key, CryptoInt.Method00074(accountWeapon.Skin));
			}
		}
		return jsonObject;
	}
}
