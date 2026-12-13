using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// Автономный генератор assets\app.ico для NumLock Utility.
// Рисует синий keycap с цифрой "1" и жёлтым значком замка — не требует внешних файлов.
internal static class IconGen
{
    private static void Main(string[] args)
    {
        string outPath = args.Length > 0 ? args[0] : "app.ico";
        int[] sizes = { 16, 24, 32, 48, 64, 128, 256 };

        var pngs = new List<byte[]>();
        foreach (var size in sizes)
        {
            using (var bmp = DrawFrame(size))
            using (var ms = new MemoryStream())
            {
                bmp.Save(ms, ImageFormat.Png);
                pngs.Add(ms.ToArray());
            }
        }

        WriteIco(outPath, sizes, pngs);
        Console.WriteLine("Written: " + outPath);
    }

    private static Bitmap DrawFrame(int size)
    {
        var bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.Clear(Color.Transparent);

            float pad = size * 0.06f;
            var rect = new RectangleF(pad, pad, size - 2 * pad, size - 2 * pad);
            float radius = size * 0.22f;

            using (var path = RoundedRect(rect, radius))
            {
                using (var grad = new LinearGradientBrush(
                    rect, Color.FromArgb(255, 92, 150, 245), Color.FromArgb(255, 24, 82, 196),
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillPath(grad, path);
                }

                using (var pen = new Pen(Color.FromArgb(255, 15, 60, 150), Math.Max(1f, size * 0.02f)))
                {
                    g.DrawPath(pen, path);
                }
            }

            using (var font = new Font("Segoe UI", size * 0.5f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var textBrush = new SolidBrush(Color.White))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                var textRect = rect;
                textRect.Offset(0, -size * 0.03f);
                g.DrawString("1", font, textBrush, textRect, sf);
            }

            if (size >= 32)
            {
                DrawLockBadge(g, size);
            }
        }
        return bmp;
    }

    private static void DrawLockBadge(Graphics g, int size)
    {
        float badgeSize = size * 0.42f;
        float cx = size - badgeSize * 0.58f;
        float cy = size - badgeSize * 0.58f;

        var badgeRect = new RectangleF(cx - badgeSize / 2, cy - badgeSize / 2, badgeSize, badgeSize);
        using (var badgeBrush = new SolidBrush(Color.FromArgb(255, 255, 205, 60)))
        using (var badgePen = new Pen(Color.FromArgb(255, 150, 105, 10), Math.Max(1f, size * 0.015f)))
        {
            g.FillEllipse(badgeBrush, badgeRect);
            g.DrawEllipse(badgePen, badgeRect);
        }

        float bodyW = badgeSize * 0.5f;
        float bodyH = badgeSize * 0.38f;
        float bodyX = cx - bodyW / 2;
        float bodyY = cy - bodyH * 0.15f;

        using (var bodyPath = RoundedRect(new RectangleF(bodyX, bodyY, bodyW, bodyH), bodyH * 0.25f))
        using (var bodyBrush = new SolidBrush(Color.FromArgb(255, 60, 40, 5)))
        {
            g.FillPath(bodyBrush, bodyPath);
        }

        float shackleW = bodyW * 0.62f;
        float shackleH = bodyH * 0.9f;
        var shackleRect = new RectangleF(cx - shackleW / 2, bodyY - shackleH * 0.78f, shackleW, shackleH);
        using (var pen = new Pen(Color.FromArgb(255, 60, 40, 5), bodyH * 0.22f))
        {
            g.DrawArc(pen, shackleRect, 180, 180);
        }
    }

    private static GraphicsPath RoundedRect(RectangleF rect, float radius)
    {
        var path = new GraphicsPath();
        float d = radius * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static void WriteIco(string path, int[] sizes, List<byte[]> pngs)
    {
        using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
        using (var bw = new BinaryWriter(fs))
        {
            int count = sizes.Length;
            bw.Write((short)0); // reserved
            bw.Write((short)1); // type: 1 = icon
            bw.Write((short)count);

            int headerSize = 6 + 16 * count;
            int offset = headerSize;

            for (int i = 0; i < count; i++)
            {
                int size = sizes[i];
                byte wh = (byte)(size >= 256 ? 0 : size);
                bw.Write(wh);
                bw.Write(wh);
                bw.Write((byte)0);  // color count (0 = не палитра)
                bw.Write((byte)0);  // reserved
                bw.Write((short)1); // color planes
                bw.Write((short)32); // bits per pixel
                bw.Write(pngs[i].Length);
                bw.Write(offset);
                offset += pngs[i].Length;
            }

            for (int i = 0; i < count; i++)
            {
                bw.Write(pngs[i]);
            }
        }
    }
}
