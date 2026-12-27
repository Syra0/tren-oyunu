using System.IO;
using NUnit.Framework;

namespace TrenOyunu.Tests
{
    public sealed class SoundFilesTests
    {
        private const int HeaderBytes = 44;

        [TestCase("Train"), TestCase("Chime"), TestCase("Horn"), TestCase("Coin"), TestCase("Right"), TestCase("Wrong")]
        [TestCase("Buy"), TestCase("Win"), TestCase("DayOver"), TestCase("Lose"), TestCase("StationMusic"), TestCase("Rewind")]
        public void EverySound_IsLoudEnoughAndHasNoClickAtItsEnds(string name)
        {
            byte[] file = File.ReadAllBytes($"Assets/_Project/Audio/{name}.wav");
            int samples = (file.Length - HeaderBytes) / 2;
            float peak = 0f, largestStep = 0f, last = Sample(file, samples - 1); // For a loop the end meets the start.
            for (int i = 0; i < samples; i++)
            {
                float now = Sample(file, i);
                peak = System.Math.Max(peak, System.Math.Abs(now));
                if (i == 0) Assert.That(System.Math.Abs(now - last), Is.LessThan(0.05f), "It would click where it repeats.");
                largestStep = System.Math.Max(largestStep, System.Math.Abs(now - last));
                last = now;
            }

            Assert.That(peak, Is.InRange(0.3f, 0.9f));
            Assert.That(largestStep, Is.LessThan(0.35f), "A sudden jump sounds like a crack.");
        }

        private static float Sample(byte[] file, int index) =>
            System.BitConverter.ToInt16(file, HeaderBytes + 2 * index) / (float)short.MaxValue;
    }
}
