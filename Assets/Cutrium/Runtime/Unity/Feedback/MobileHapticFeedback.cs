using System;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using UnityEngine;

namespace Cutrium.Unity.Feedback
{
    /// <summary>
    /// Routes presentation cues to native mobile haptics while remaining a
    /// safe no-op in the Editor and on unsupported platforms.
    /// </summary>
    public sealed class MobileHapticFeedback : IHapticFeedback
    {
        private bool _disabledAfterFailure;

        public void Play(HapticFeedbackCue cue)
        {
            if (_disabledAfterFailure)
            {
                return;
            }

            try
            {
                PlayPlatform(cue);
            }
            catch (Exception exception)
            {
                _disabledAfterFailure = true;
                Debug.LogWarning(
                    "Mobile haptics are unavailable and have been disabled " +
                    $"for this session: {exception.Message}");
            }
        }

        private static void PlayPlatform(HapticFeedbackCue cue)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            PlayAndroid(cue);
#elif UNITY_IOS && !UNITY_EDITOR
            Cutrium_PlayHaptic((int)cue);
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private const int AndroidPredefinedEffectApi = 29;
        private const int AndroidVibrationEffectApi = 26;
        private const int AndroidVibratorManagerApi = 31;

        private static void PlayAndroid(HapticFeedbackCue cue)
        {
            using var version = new AndroidJavaClass(
                "android.os.Build$VERSION");
            int sdkVersion = version.GetStatic<int>("SDK_INT");

            // This is the Android 7.1 fallback and also makes Unity add the
            // VIBRATE permission to the generated application manifest.
            if (sdkVersion < AndroidVibrationEffectApi)
            {
                Handheld.Vibrate();
                return;
            }

            using AndroidJavaObject vibrator = GetAndroidVibrator(sdkVersion);
            if (vibrator == null || !vibrator.Call<bool>("hasVibrator"))
            {
                return;
            }

            using var effectClass = new AndroidJavaClass(
                "android.os.VibrationEffect");
            using AndroidJavaObject effect =
                sdkVersion >= AndroidPredefinedEffectApi
                    ? CreatePredefinedEffect(effectClass, cue)
                    : CreateOneShotEffect(effectClass, cue);
            vibrator.Call("vibrate", effect);
        }

        private static AndroidJavaObject GetAndroidVibrator(int sdkVersion)
        {
            using var unityPlayer = new AndroidJavaClass(
                "com.unity3d.player.UnityPlayer");
            using AndroidJavaObject activity =
                unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            if (activity == null)
            {
                return null;
            }

            if (sdkVersion >= AndroidVibratorManagerApi)
            {
                using AndroidJavaObject manager =
                    activity.Call<AndroidJavaObject>(
                        "getSystemService",
                        "vibrator_manager");
                return manager?.Call<AndroidJavaObject>(
                    "getDefaultVibrator");
            }

            return activity.Call<AndroidJavaObject>(
                "getSystemService",
                "vibrator");
        }

        private static AndroidJavaObject CreatePredefinedEffect(
            AndroidJavaClass effectClass,
            HapticFeedbackCue cue)
        {
            string fieldName = cue switch
            {
                HapticFeedbackCue.BarrierBreak => "EFFECT_HEAVY_CLICK",
                HapticFeedbackCue.LargeCapture => "EFFECT_DOUBLE_CLICK",
                HapticFeedbackCue.LevelComplete => "EFFECT_DOUBLE_CLICK",
                HapticFeedbackCue.BarrierLock => "EFFECT_CLICK",
                HapticFeedbackCue.NearMiss => "EFFECT_TICK",
                HapticFeedbackCue.Ui => "EFFECT_TICK",
                _ => "EFFECT_TICK",
            };
            int effectId = effectClass.GetStatic<int>(fieldName);
            return effectClass.CallStatic<AndroidJavaObject>(
                "createPredefined",
                effectId);
        }

        private static AndroidJavaObject CreateOneShotEffect(
            AndroidJavaClass effectClass,
            HapticFeedbackCue cue)
        {
            (long durationMilliseconds, int amplitude) = cue switch
            {
                HapticFeedbackCue.BarrierLock => (28L, 150),
                HapticFeedbackCue.BarrierBreak => (45L, 230),
                HapticFeedbackCue.LargeCapture => (55L, 190),
                HapticFeedbackCue.NearMiss => (16L, 90),
                HapticFeedbackCue.LevelComplete => (70L, 210),
                HapticFeedbackCue.Ui => (12L, 70),
                _ => (12L, 70),
            };
            return effectClass.CallStatic<AndroidJavaObject>(
                "createOneShot",
                durationMilliseconds,
                amplitude);
        }
#endif

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void Cutrium_PlayHaptic(int cue);
#endif
    }
}
