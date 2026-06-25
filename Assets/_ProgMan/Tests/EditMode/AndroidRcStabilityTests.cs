using NUnit.Framework;
using ProgMan.UI;
using UnityEngine;

namespace ProgMan.Tests
{
    public sealed class AndroidRcStabilityTests
    {
        [Test]
        public void SafeAreaFitter_CalculatesPortraitCutoutAnchors()
        {
            Vector2 anchorMin;
            Vector2 anchorMax;

            SafeAreaFitter.CalculateAnchors(
                new Rect(0f, 80f, 1080f, 1760f),
                1080,
                1920,
                out anchorMin,
                out anchorMax);

            Assert.AreEqual(0f, anchorMin.x, 0.0001f);
            Assert.AreEqual(80f / 1920f, anchorMin.y, 0.0001f);
            Assert.AreEqual(1f, anchorMax.x, 0.0001f);
            Assert.AreEqual(1840f / 1920f, anchorMax.y, 0.0001f);
        }

        [Test]
        public void SafeAreaFitter_ClampsOutOfRangeSafeArea()
        {
            Vector2 anchorMin;
            Vector2 anchorMax;

            SafeAreaFitter.CalculateAnchors(
                new Rect(-80f, 24f, 1240f, 1900f),
                1080,
                1920,
                out anchorMin,
                out anchorMax);

            Assert.AreEqual(0f, anchorMin.x, 0.0001f);
            Assert.AreEqual(24f / 1920f, anchorMin.y, 0.0001f);
            Assert.AreEqual(1f, anchorMax.x, 0.0001f);
            Assert.AreEqual(1f, anchorMax.y, 0.0001f);
        }

        [Test]
        public void SafeAreaFitter_FallsBackToFullScreenForInvalidInput()
        {
            Vector2 anchorMin;
            Vector2 anchorMax;

            SafeAreaFitter.CalculateAnchors(
                new Rect(0f, 0f, 0f, 0f),
                0,
                0,
                out anchorMin,
                out anchorMax);

            Assert.AreEqual(Vector2.zero, anchorMin);
            Assert.AreEqual(Vector2.one, anchorMax);
        }

        [Test]
        public void MobileRuntimeBudget_ClassifiesFrameAndMemoryHealth()
        {
            Assert.AreEqual(
                MobileRuntimeHealth.Good,
                MobileRuntimeBudget.Evaluate(16.7f, 22f, 120f));
            Assert.AreEqual(
                MobileRuntimeHealth.Warning,
                MobileRuntimeBudget.Evaluate(16.7f, 40f, 120f));
            Assert.AreEqual(
                MobileRuntimeHealth.Warning,
                MobileRuntimeBudget.Evaluate(16.7f, 22f, 300f));
            Assert.AreEqual(
                MobileRuntimeHealth.Critical,
                MobileRuntimeBudget.Evaluate(55f, 60f, 120f));
            Assert.AreEqual(
                MobileRuntimeHealth.Critical,
                MobileRuntimeBudget.Evaluate(16.7f, 22f, 620f));
        }

        [Test]
        public void MobileRuntimeBudget_CreatesSnapshotWithReadableMessage()
        {
            MobileRuntimeSnapshot snapshot = MobileRuntimeBudget.CreateSnapshot(
                30,
                1f,
                41f,
                100f);

            Assert.AreEqual(30, snapshot.FrameCount);
            Assert.AreEqual(33.333f, snapshot.AverageFrameMs, 0.01f);
            Assert.AreEqual(41f, snapshot.WorstFrameMs, 0.0001f);
            Assert.AreEqual(MobileRuntimeHealth.Warning, snapshot.Health);
            StringAssert.Contains("near", snapshot.Message);
            StringAssert.Contains("FPS", MobileRuntimeBudget.FormatSnapshot(snapshot));
        }
    }
}
