using Cutrium.Unity.Bootstrap;
using NUnit.Framework;

namespace Cutrium.Gameplay.EditModeTests
{
    public sealed class MobileFrameRatePolicyTests
    {
        [TestCase(60d, 60)]
        [TestCase(59.94d, 60)]
        [TestCase(90d, 90)]
        [TestCase(119.88d, 120)]
        [TestCase(144d, 144)]
        public void CalculateTargetFrameRate_RoundsActiveRefreshRateToNearestFps(
            double refreshRate,
            int expectedTargetFrameRate)
        {
            int targetFrameRate = MobileFrameRatePolicy.CalculateTargetFrameRate(
                refreshRate);

            Assert.That(targetFrameRate, Is.EqualTo(expectedTargetFrameRate));
        }

        [Test]
        public void CalculateTargetFrameRate_SelectsHighestSupportedRefreshRate()
        {
            int targetFrameRate = MobileFrameRatePolicy.CalculateTargetFrameRate(
                60d,
                60d,
                90d,
                120d);

            Assert.That(targetFrameRate, Is.EqualTo(120));
        }

        [Test]
        public void CalculateTargetFrameRate_IgnoresInvalidSupportedRefreshRates()
        {
            int targetFrameRate = MobileFrameRatePolicy.CalculateTargetFrameRate(
                90d,
                double.NaN,
                double.PositiveInfinity,
                -1d);

            Assert.That(targetFrameRate, Is.EqualTo(90));
        }

        [Test]
        public void CalculateTargetFrameRate_InvalidActiveRateUsesSupportedRate()
        {
            int targetFrameRate = MobileFrameRatePolicy.CalculateTargetFrameRate(
                0d,
                60d,
                120d);

            Assert.That(targetFrameRate, Is.EqualTo(120));
        }

        [TestCase(0d)]
        [TestCase(-1d)]
        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        public void CalculateTargetFrameRate_InvalidRefreshRateFallsBackToSixty(
            double refreshRate)
        {
            int targetFrameRate = MobileFrameRatePolicy.CalculateTargetFrameRate(
                refreshRate);

            Assert.That(
                targetFrameRate,
                Is.EqualTo(MobileFrameRatePolicy.FallbackTargetFrameRate));
        }
    }
}
