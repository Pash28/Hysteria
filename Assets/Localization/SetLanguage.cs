using UnityEngine;
using UnityEngine.Localization.Settings;
using System.Collections;

public class LanguageButtons : MonoBehaviour
{
    public void SetEnglish()
    {
        StartCoroutine(SetLocaleByName("en"));
    }

    public void SetUkrainian()
    {
        StartCoroutine(SetLocaleByName("uk"));
    }

    public void SetRussian()
    {
        StartCoroutine(SetLocaleByName("ru"));
    }

    IEnumerator SetLocaleByName(string localeCode)
    {
        yield return LocalizationSettings.InitializationOperation;

        foreach (var locale in LocalizationSettings.AvailableLocales.Locales)
        {
            if (locale.Identifier.Code == localeCode)
            {
                LocalizationSettings.SelectedLocale = locale;
                yield break;
            }
        }

        Debug.LogError("Locale not found: " + localeCode);
    }
}