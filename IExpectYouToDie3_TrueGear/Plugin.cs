using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using SG.Assets.Code.IEYTD.Analytics;
using SG.Assets.Code.IEYTD.Haptics;
using SG.Assets.Code.IEYTD.InputManagement;
using SG.Assets.Code.IEYTD.Interactables;
using SG.Assets.Code.IEYTD.Platform.InputManagement;
using SG.Assets.Code.IEYTD.PlayerManagement;
using SG.Assets.Code.IEYTD.PlayerManagement.EquipmentManagement;
using SG.Assets.Code.IEYTD.Utility;
using SG.Assets.Code.IEYTD.WorldAttributes;
using SG.Assets.Code.IEYTD.WorldAttributes.Liquids;
using SG.Quantum.UI;
using UnityEngine;
using UnityEngine.Events;
using MyTrueGear;

namespace IExpectYouToDie3_TrueGear;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BasePlugin
{
    internal static new ManualLogSource Log;
    private static TrueGearMod _TrueGear;


    static Vector3 lastPos;
    private static bool isPress = false;
    private static string leftHandItem = null;
    private static string rightHandItem = null;
    private static float leftTelekinesisTime = 0;
    private static float rightTelekinesisTime = 0;

    public override void Load()
    {
        // Plugin startup logic
        Log = base.Log;

        Harmony.CreateAndPatchAll(typeof(Plugin));
        _TrueGear = new TrueGearMod();

        Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(VRHandInput), "FreezePerformed")]
    private static void VRHandInput_FreezePerformed_Postfix(VRHandInput __instance)
    {
        Log.LogInfo("---------------------------------------------");
        if (__instance.HandIndex == 0)
        {
            Log.LogInfo("LeftHandFreezeItem");
            _TrueGear.Play("LeftHandFreezeItem");
        }
        else if (__instance.HandIndex == 1)
        {
            Log.LogInfo("RightHandFreezeItem");
            _TrueGear.Play("RightHandFreezeItem");
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(VRHandInput), "RequestHaptics")]
    private static void VRHandInput_RequestHaptics_Postfix(VRHandInput __instance, HapticsData data)
    {
        Log.LogInfo("---------------------------------------------");
        if (data.Duration == 0.001f)
        {
            if (__instance.HandIndex == 0)
            {
                Log.LogInfo("LeftHandHaptic");
                _TrueGear.Play("LeftHandHaptic");
            }
            else if (__instance.HandIndex == 1)
            {
                Log.LogInfo("RightHandHaptic");
                _TrueGear.Play("RightHandHaptic");
            }
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Interactable), "OnInteract")]
    private static void Interactable_OnInteract_Postfix(Interactable __instance)
    {
        Log.LogInfo("---------------------------------------------");
        if (__instance.heldHand.HandIndex == 0)
        {
            Log.LogInfo("LeftHandGrabItem");
            _TrueGear.Play("LeftHandGrabItem");
            leftHandItem = __instance.name;
        }
        else if (__instance.heldHand.HandIndex == 1)
        {
            Log.LogInfo("RightHandGrabItem");
            _TrueGear.Play("RightHandGrabItem");
            rightHandItem = __instance.name;
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Interactable), "OnRelease")]
    private static void Interactable_OnRelease_Postfix(Interactable __instance, VRHandInput hand)
    {
        Log.LogInfo("---------------------------------------------");
        if (__instance.heldHand.HandIndex == 0)
        {
            Log.LogInfo("LeftHandRelease");
            leftHandItem = null;
        }
        else if (__instance.heldHand.HandIndex == 1)
        {
            Log.LogInfo("RightHandRelease");
            rightHandItem = null;
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Interactable), "OnUse")]
    private static void Interactable_OnUse_Postfix(Interactable __instance)
    {
        if (__instance.heldHand == null)
        {
            return;
        }
        Log.LogInfo("---------------------------------------------");
        if (__instance.heldHand.HandIndex == 0)
        {
            Log.LogInfo("LeftHandUseItem");
            _TrueGear.Play("LeftHandUseItem");
        }
        else if (__instance.heldHand.HandIndex == 1)
        {
            Log.LogInfo("RightHandUseItem");
            _TrueGear.Play("RightHandUseItem");
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Player), "AddDamage")]
    private static void Player_AddDamage_Postfix(Player __instance, DamageData damageData)
    {
        Log.LogInfo("---------------------------------------------");
        if (damageData.name.Contains("Gas"))
        {
            Log.LogInfo("StartCough");
            _TrueGear.StartCough();
        }
        Log.LogInfo("DefaultDamage");
        _TrueGear.Play("DefaultDamage");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Player), "RemoveDamage")]
    private static void Player_RemoveDamage_Postfix(Player __instance, DamageData damageData)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("RemoveDamage");
        _TrueGear.StopCough();
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Player), "Kill")]
    private static void Player_Kill_Postfix(Player __instance)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("PlayerDeath");
        _TrueGear.Play("PlayerDeath");
        _TrueGear.StopShake();
        _TrueGear.StopCough();
        _TrueGear.Unpause();
    }

    [HarmonyPostfix, HarmonyPatch(typeof(PickUp), "OnTelekinesisInteractionUpdate")]
    private static void PickUp_OnTelekinesisInteractionUpdate_Postfix(PickUp __instance)
    {
        Vector3 cur = __instance._targetPickUpPosition;
        float hover = __instance._hoverDisplacement.magnitude; // 悬浮幅度
        float delta = (cur - lastPos).magnitude;               // 总位移

        float intentionalMove = delta - hover; // 去掉悬浮本底噪声

        if (intentionalMove > 0.02f)
        {
            Log.LogInfo("---------------------------------------------");
            if (__instance.heldHand.HandIndex == 0)
            {
                if (Time.time - leftTelekinesisTime < 0.08f)
                {
                    return;
                }
                leftTelekinesisTime = Time.time;
                Log.LogInfo("LeftHandTelekinesisMove");
                _TrueGear.Play("LeftHandTelekinesisMove");
            }
            else if (__instance.heldHand.HandIndex == 1)
            {
                if (Time.time - rightTelekinesisTime < 0.08f)
                {
                    return;
                }
                rightTelekinesisTime = Time.time;
                Log.LogInfo("RightHandTelekinesisMove");
                _TrueGear.Play("RightHandTelekinesisMove");
            }
        }
        lastPos = cur;
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Button), "OnInteract")]
    private static void Button_OnInteract_Postfix(Button __instance, VRHandInput hand)
    {
        if (isPress)
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("ButtonOnInteract");
            if (hand.HandIndex == 0)
            {
                Log.LogInfo("LeftHandPressButton");
                _TrueGear.Play("LeftHandPressButton");
            }
            else if (hand.HandIndex == 1)
            {
                Log.LogInfo("RightHandPressButton");
                _TrueGear.Play("RightHandPressButton");
            }
        }
        isPress = false;
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Button), "PressButton")]
    private static void Button_PressButton_Postfix(Button __instance)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("PressButton");
        isPress = true;
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Edible), "Eat")]
    private static void Edible_Eat_Postfix(Edible __instance)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("Eating");
        _TrueGear.Play("Eating");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(GamePauser), "Pause")]
    private static void GamePauser_Pause_Postfix(GamePauser __instance, GamePauseRequestor pauseRequest)
    {
        Log.LogInfo("---------------------------------------------");
        if (__instance.IsPaused)
        {
            Log.LogInfo("Pause");
            _TrueGear.Pause();
        }
        else
        {
            Log.LogInfo("Unpause");
            _TrueGear.Unpause();
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(LevelStats), "RecordQuit")]
    private static void LevelStats_RecordQuit_Postfix(LevelStats __instance)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("RecordQuit");
        _TrueGear.StopShake();
        _TrueGear.StopCough();
        _TrueGear.Unpause();
    }

    private static float drinkTime = 0;
    [HarmonyPostfix, HarmonyPatch(typeof(LiquidSource), "UpdatePouring")]
    private static void LiquidSource_UpdatePouring_Postfix(LiquidSource __instance)
    {
        if (!__instance.IsDrinking)
        {
            return;
        }
        if (Time.time - drinkTime < 0.5f)
        {
            return;
        }
        drinkTime = Time.time;
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("Drinking");
        _TrueGear.Play("Drinking");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(BaseSocket), "ConnectToSocket")]
    private static void BaseSocket_ConnectToSocket_Postfix(BaseSocket __instance)
    {
        Log.LogInfo("---------------------------------------------");
        if (__instance.name == "HeadSocket")
        {
            Log.LogInfo("InertToHeadSocket");
            _TrueGear.Play("InertToHeadSocket");
        }
        else if (__instance.name == "MouthSocket")
        {
            Log.LogInfo("InertToMouthSocket");
            _TrueGear.Play("InertToMouthSocket");
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(BaseSocket), "DisconnectFromSocket")]
    private static void BaseSocket_DisconnectFromSocket_Postfix(BaseSocket __instance)
    {
        Log.LogInfo("---------------------------------------------");
        if (__instance.name == "HeadSocket")
        {
            Log.LogInfo("TakeFromHeadSocket");
            _TrueGear.Play("TakeFromHeadSocket");
        }
        else if (__instance.name == "MouthSocket")
        {
            Log.LogInfo("TakeFromMouthSocket");
            _TrueGear.Play("TakeFromMouthSocket");
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(TransformShaker), "Shake")]
    private static void TransformShaker_Shake_Postfix(TransformShaker __instance, TransformShakerData data)
    {
        if (data._ShakeDuration < 1f)
        {
            return;
        }
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("Shake");
        _TrueGear.StartShake((int)data._ShakeDuration * 1000);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(RetractableGrappler), "LaunchForward")]
    private static void RetractableGrappler_LaunchForward_Postfix(RetractableGrappler __instance)
    {
        Log.LogInfo("---------------------------------------------");
        if (leftHandItem == "MotionTransform")
        {
            Log.LogInfo("LeftHandGrapplerLaunch");
            _TrueGear.Play("LeftHandGrapplerLaunch");
        }
        else if(rightHandItem == "MotionTransform")
        {
            Log.LogInfo("RightHandGrapplerLaunch");
            _TrueGear.Play("RightHandGrapplerLaunch");
        }
    }


}
