using System;
using UnityEngine;

[Serializable]
public class mClanCreate
{
    public GameObject panel;
    public MonoBehaviour180 tag;
    public MonoBehaviour180 name;

    private bool submitting;

    public void Prepare()
    {
        submitting = false;
        ClanPanelUi.ConfigureInput(tag, "ClanTag", Class360.MaxTagLength, false);
        ClanPanelUi.ConfigureInput(name, "Name", Class360.MaxNameLength, false);
    }

    public void OnSubmit(Action<string, string> onSubmit)
    {
        if (submitting || onSubmit == null)
        {
            return;
        }
        if (panel != null && !panel.activeInHierarchy)
        {
            return;
        }
        string tagValue;
        if (!Class360.TryValidateTag(ReadInput(tag), out tagValue))
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("social_error_invalid_tag"));
            return;
        }
        string nameValue;
        if (!Class360.TryValidateName(ReadInput(name), out nameValue))
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("menu_error_invalid_name"));
            return;
        }
        if (tag != null)
        {
            tag.Method00577(tagValue);
        }
        if (name != null)
        {
            name.Method00577(nameValue);
        }
        submitting = true;
        MonoBehaviour003.Method00336(true, VlbsLocalization.Get("Please wait"));
        onSubmit(tagValue, nameValue);
    }

    public void Finish()
    {
        submitting = false;
        MonoBehaviour003.Method00336(false);
    }

    public void ClearInputs()
    {
        if (tag != null)
        {
            tag.Method00577(string.Empty);
        }
        if (name != null)
        {
            name.Method00577(string.Empty);
        }
    }

    private static string ReadInput(MonoBehaviour180 input)
    {
        return input == null ? string.Empty : input.Method00578();
    }
}
