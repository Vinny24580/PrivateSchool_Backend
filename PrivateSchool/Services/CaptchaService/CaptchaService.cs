using Microsoft.Extensions.Caching.Memory;
using SkiaSharp;

namespace PrivateSchool.Services.CaptchaService
{
   
    public class CaptchaService:ICaptchaService
    {
        private readonly IMemoryCache _cache;
        private const string CharSet = "123456789"; // no 0/O/1/l/I
        private static readonly Random Rng = new();

        public CaptchaService(IMemoryCache cache)
        {
            _cache = cache;
        }
        public (string CaptchaId, byte[] ImagePng) Generate()
        {
            var text = new string(Enumerable.Range(0, 5)
                .Select(_ => CharSet[Rng.Next(CharSet.Length)])
                .ToArray());

            var captchaId = Guid.NewGuid().ToString();

            // Store lowercase for case-insensitive comparison; 5 min TTL, single read on verify
            _cache.Set(captchaId, text.ToLowerInvariant(), TimeSpan.FromMinutes(5));

            var imageBytes = RenderCaptchaImage(text);
            return (captchaId, imageBytes);
        }

        public bool Verify(string captchaId, string userInput)
        {
            if (!_cache.TryGetValue(captchaId, out string? expected))
                return false;

            // Single-use regardless of outcome
            _cache.Remove(captchaId);

            return string.Equals(expected, userInput?.Trim().ToLowerInvariant(), StringComparison.Ordinal);
        }

        private static byte[] RenderCaptchaImage(string text)
        {
            const int width = 200;
            const int height = 70;

            using var surface = SKSurface.Create(new SKImageInfo(width, height));
            var canvas = surface.Canvas;
            canvas.Clear(new SKColor(245, 245, 245));

            using var noisePaint = new SKPaint { StrokeWidth = 1, IsAntialias = true };
            // Noise lines
            for (var i = 0; i < 6; i++)
            {
                noisePaint.Color = new SKColor(
                    (byte)Rng.Next(150, 220), (byte)Rng.Next(150, 220), (byte)Rng.Next(150, 220));
                canvas.DrawLine(
                    Rng.Next(width), Rng.Next(height),
                    Rng.Next(width), Rng.Next(height),
                    noisePaint);
            }

            // Noise dots
            for (var i = 0; i < 40; i++)
            {
                noisePaint.Color = new SKColor(
                    (byte)Rng.Next(180, 230), (byte)Rng.Next(180, 230), (byte)Rng.Next(180, 230));
                canvas.DrawCircle(Rng.Next(width), Rng.Next(height), 1.2f, noisePaint);
            }

            // Draw each character with random rotation/offset/color
            using var font = new SKFont(SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold), 32);
            using var textPaint = new SKPaint { IsAntialias = true };

            var x = 20f;
            foreach (var ch in text)
            {
                textPaint.Color = new SKColor(
                    (byte)Rng.Next(20, 120), (byte)Rng.Next(20, 120), (byte)Rng.Next(20, 120));

                canvas.Save();
                var angle = Rng.Next(-20, 20);
                var yBase = height / 2f + Rng.Next(-6, 6);
                canvas.Translate(x, yBase);
                canvas.RotateDegrees(angle);
                canvas.DrawText(ch.ToString(), 0, 0, SKTextAlign.Left, font, textPaint);
                canvas.Restore();

                x += 26;
            }

            using var image = surface.Snapshot();
            using var data = image.Encode(SKEncodedImageFormat.Png, 90);
            return data.ToArray();
        }
    }
}
