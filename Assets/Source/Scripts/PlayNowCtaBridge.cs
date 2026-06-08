using System;
using System.Reflection;
using UnityEngine;

public class PlayNowCtaBridge : MonoBehaviour
{
    public void PlayNow()
    {
        if (TryCallLunaInstallFullGame())
            return;

        Debug.Log("PLAY NOW clicked. Connect Playworks CTA API here if the SDK method differs.");
    }

    private bool TryCallLunaInstallFullGame()
    {
        Type playableType = Type.GetType("Luna.Unity.Playable, Luna.Unity");

        if (playableType == null)
            playableType = Type.GetType("Luna.Unity.Playable");

        if (playableType == null)
            return false;

        MethodInfo method = playableType.GetMethod("InstallFullGame", BindingFlags.Public | BindingFlags.Static);

        if (method == null)
            return false;

        method.Invoke(null, null);
        return true;
    }
}
