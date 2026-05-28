using BepInEx;
using HarmonyLib;

[BepInPlugin("flower.oc2.solospeed", "OC2SoloSpeed", "1.0.0")]
public class OC2SoloSpeedPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        Harmony.CreateAndPatchAll(typeof(OC2SoloSpeedPlugin).Assembly);
        Logger.LogInfo("OC2SoloSpeed loaded.");
    }
}

[HarmonyPatch(typeof(ServerWashable), "StartWashing")]
public static class FasterSoloWashingPatch
{
    static void Prefix(ref float _rate)
    {
        try
        {
            int playerCount =
                GameUtils.GetGameSession()
                .LevelSettings
                .SceneDirectoryVarientEntry
                .PlayerCount;

            if (playerCount == 1)
            {
                _rate *= 2f;
            }
        }
        catch
        {
        }
    }
}

[HarmonyPatch(typeof(WorkableItem), "GetChopTimeMultiplier")]
public static class FasterSoloChoppingPatch
{
    static void Postfix(int _playerCount, ref int __result)
    {
        if (_playerCount == 1)
        {
            __result = 1;
        }
    }
}