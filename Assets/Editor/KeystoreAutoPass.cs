using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class KeystoreAutoPass
{
    static KeystoreAutoPass()
    {
        EditorApplication.delayCall += ApplyPasswords;
    }

    private static void ApplyPasswords()
    {
        string ksPass = System.Environment.GetEnvironmentVariable("SPACE_KEYSTORE_PASS", System.EnvironmentVariableTarget.User);
        string keyPass = System.Environment.GetEnvironmentVariable("SPACE_KEY_PASS", System.EnvironmentVariableTarget.User);

        if (string.IsNullOrEmpty(ksPass) || string.IsNullOrEmpty(keyPass))
        {
            Debug.LogWarning("[KeystoreAutoPass] Переменные окружения User не найдены. Пробуем Machine...");
            ksPass = System.Environment.GetEnvironmentVariable("SPACE_KEYSTORE_PASS", System.EnvironmentVariableTarget.Machine);
            keyPass = System.Environment.GetEnvironmentVariable("SPACE_KEY_PASS", System.EnvironmentVariableTarget.Machine);
        }

        if (string.IsNullOrEmpty(ksPass) || string.IsNullOrEmpty(keyPass))
        {
            Debug.LogWarning("[KeystoreAutoPass] Пароли не найдены ни в User, ни в Machine. Пароли не применены.");
            return;
        }

        PlayerSettings.Android.keystorePass = ksPass;
        PlayerSettings.Android.keyaliasPass = keyPass;
        Debug.Log("[KeystoreAutoPass] Пароли Keystore применены.");
    }
}