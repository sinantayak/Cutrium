using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Cutrium.Unity.Bootstrap
{
    public static class MobileFrameRatePolicy
    {
        public const int FallbackTargetFrameRate = 60;

        public static bool IsSupportedPlatform =>
            Application.platform == RuntimePlatform.Android
            || Application.platform == RuntimePlatform.IPhonePlayer;

        public static int CalculateTargetFrameRate(
            double activeRefreshRate,
            params double[] supportedRefreshRates)
        {
            double highestRefreshRate = IsValidRefreshRate(activeRefreshRate)
                ? activeRefreshRate
                : 0d;

            if (supportedRefreshRates != null)
            {
                for (int index = 0; index < supportedRefreshRates.Length; index++)
                {
                    double candidate = supportedRefreshRates[index];
                    if (IsValidRefreshRate(candidate)
                        && candidate > highestRefreshRate)
                    {
                        highestRefreshRate = candidate;
                    }
                }
            }

            if (!IsValidRefreshRate(highestRefreshRate))
            {
                return FallbackTargetFrameRate;
            }

            return Math.Max(
                1,
                (int)Math.Round(highestRefreshRate, MidpointRounding.AwayFromZero));
        }

        public static void ApplyHighestSupportedRefreshRate()
        {
            if (!IsSupportedPlatform)
            {
                return;
            }

            Resolution[] supportedResolutions = Screen.resolutions;
            var supportedRefreshRates = new double[supportedResolutions.Length];
            for (int index = 0; index < supportedResolutions.Length; index++)
            {
                supportedRefreshRates[index] =
                    supportedResolutions[index].refreshRateRatio.value;
            }

            int targetFrameRate = CalculateTargetFrameRate(
                Screen.currentResolution.refreshRateRatio.value,
                supportedRefreshRates);

            OnDemandRendering.renderFrameInterval = 1;

            if (Application.targetFrameRate == targetFrameRate)
            {
                return;
            }

            Application.targetFrameRate = targetFrameRate;

#if DEVELOPMENT_BUILD
            Debug.Log($"Mobile frame-rate target set to {targetFrameRate} FPS.");
#endif
        }

        private static bool IsValidRefreshRate(double refreshRate)
        {
            return !double.IsNaN(refreshRate)
                && !double.IsInfinity(refreshRate)
                && refreshRate >= 1d
                && refreshRate <= int.MaxValue;
        }
    }
}
