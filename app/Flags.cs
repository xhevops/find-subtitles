using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace FindSubtitles
{
    static class Flags
    {
        static readonly Color Red = Color.FromArgb(206, 17, 38);
        static readonly Color Blue = Color.FromArgb(0, 56, 147);
        static readonly Color Green = Color.FromArgb(0, 140, 69);
        static readonly Color Yellow = Color.FromArgb(255, 206, 0);
        static readonly Color White = Color.White;
        static readonly Color Black = Color.Black;

        public static void Draw(Graphics graphics, string code, Rectangle box)
        {
            var state = graphics.Save();
            graphics.SetClip(box);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            if (!Striped(graphics, code, box) && !Crossed(graphics, code, box)) Special(graphics, code, box);
            graphics.Restore(state);
            graphics.DrawRectangle(Pens.Gray, box.X, box.Y, box.Width - 1, box.Height - 1);
        }

        static bool Striped(Graphics graphics, string code, Rectangle box)
        {
            if (code == "de") Rows(graphics, box, Black, Color.FromArgb(221, 0, 0), Yellow);
            else if (code == "nl") Rows(graphics, box, Red, White, Blue);
            else if (code == "ru") Rows(graphics, box, White, Blue, Red);
            else if (code == "pl") Rows(graphics, box, White, Red);
            else if (code == "id") Rows(graphics, box, Red, White);
            else if (code == "uk") Rows(graphics, box, Color.FromArgb(0, 87, 183), Color.FromArgb(255, 215, 0));
            else if (code == "hu") Rows(graphics, box, Red, White, Green);
            else if (code == "bg") Rows(graphics, box, White, Green, Red);
            else if (code == "lt") Rows(graphics, box, Yellow, Green, Red);
            else if (code == "et") Rows(graphics, box, Color.FromArgb(0, 114, 206), Black, White);
            else if (code == "sr") Rows(graphics, box, Red, Blue, White);
            else if (code == "lv") Rows(graphics, box, Color.FromArgb(158, 48, 57), White, Color.FromArgb(158, 48, 57));
            else if (code == "ca") Rows(graphics, box, Yellow, Red, Yellow, Red, Yellow, Red, Yellow, Red, Yellow);
            else if (code == "fa") Rows(graphics, box, Color.FromArgb(35, 159, 64), White, Color.FromArgb(218, 0, 0));
            else if (code == "fr") Columns(graphics, box, Blue, White, Red);
            else if (code == "it") Columns(graphics, box, Green, White, Red);
            else if (code == "ro") Columns(graphics, box, Blue, Yellow, Red);
            else return false;
            return true;
        }

        static bool Crossed(Graphics graphics, string code, Rectangle box)
        {
            if (code == "sv") Nordic(graphics, box, Color.FromArgb(0, 106, 167), Yellow, Yellow);
            else if (code == "da") Nordic(graphics, box, Red, White, White);
            else if (code == "fi") Nordic(graphics, box, White, Blue, Blue);
            else if (code == "no") Nordic(graphics, box, Red, White, Blue);
            else if (code == "is") Nordic(graphics, box, Blue, White, Red);
            else return false;
            return true;
        }

        static void Special(Graphics graphics, string code, Rectangle box)
        {
            if (code == "es") Spain(graphics, box);
            else if (code == "pt") Brazil(graphics, box);
            else if (code == "el") Greece(graphics, box);
            else if (code == "cs") Czechia(graphics, box);
            else if (code == "sk") Shielded(graphics, box, Red);
            else if (code == "sl") Shielded(graphics, box, Blue);
            else if (code == "hr") Croatia(graphics, box);
            else if (code == "bs") Bosnia(graphics, box);
            else if (code == "mk") NorthMacedonia(graphics, box);
            else if (code == "sq") Albania(graphics, box);
            else if (code == "tr") Turkey(graphics, box);
            else if (code == "zh") China(graphics, box);
            else if (code == "ja") Disc(graphics, box, White, Color.FromArgb(188, 0, 45), 0.5f);
            else if (code == "bn") Disc(graphics, box, Color.FromArgb(0, 106, 78), Color.FromArgb(244, 42, 65), 0.45f);
            else if (code == "hi") India(graphics, box);
            else if (code == "ar") SaudiArabia(graphics, box);
            else if (code == "ur") Pakistan(graphics, box);
            else UnitedKingdom(graphics, box);
        }

        static void Fill(Graphics graphics, Color color, float x, float y, float wide, float high)
        {
            using (var brush = new SolidBrush(color))
            {
                graphics.FillRectangle(brush, x, y, wide, high);
            }
        }

        static void Circle(Graphics graphics, Color color, float middleX, float middleY, float radius)
        {
            using (var brush = new SolidBrush(color))
            {
                graphics.FillEllipse(brush, middleX - radius, middleY - radius, radius * 2, radius * 2);
            }
        }

        static void Shape(Graphics graphics, Color color, params PointF[] corners)
        {
            using (var brush = new SolidBrush(color))
            {
                graphics.FillPolygon(brush, corners);
            }
        }

        static void Star(Graphics graphics, Color color, float middleX, float middleY, float radius)
        {
            var corners = new PointF[10];
            for (var index = 0; index < corners.Length; index++)
            {
                var angle = Math.PI * index / 5 - Math.PI / 2;
                var reach = index % 2 == 0 ? radius : radius * 0.4f;
                var x = middleX + (float)Math.Cos(angle) * reach;
                var y = middleY + (float)Math.Sin(angle) * reach;
                corners[index] = new PointF(x, y);
            }
            Shape(graphics, color, corners);
        }

        static void Rows(Graphics graphics, Rectangle box, params Color[] colors)
        {
            var stripe = (float)box.Height / colors.Length;
            for (var index = 0; index < colors.Length; index++)
            {
                Fill(graphics, colors[index], box.X, box.Y + index * stripe, box.Width, stripe + 1);
            }
        }

        static void Columns(Graphics graphics, Rectangle box, params Color[] colors)
        {
            var stripe = (float)box.Width / colors.Length;
            for (var index = 0; index < colors.Length; index++)
            {
                Fill(graphics, colors[index], box.X + index * stripe, box.Y, stripe + 1, box.Height);
            }
        }

        static void Nordic(Graphics graphics, Rectangle box, Color field, Color cross, Color inner)
        {
            var thick = box.Height / 3.5f;
            var thin = thick / 2;
            var middleX = box.X + box.Width * 0.36f;
            var middleY = box.Y + box.Height / 2f;
            Fill(graphics, field, box.X, box.Y, box.Width, box.Height);
            Fill(graphics, cross, middleX - thick / 2, box.Y, thick, box.Height);
            Fill(graphics, cross, box.X, middleY - thick / 2, box.Width, thick);
            Fill(graphics, inner, middleX - thin / 2, box.Y, thin, box.Height);
            Fill(graphics, inner, box.X, middleY - thin / 2, box.Width, thin);
        }

        static void Disc(Graphics graphics, Rectangle box, Color field, Color disc, float place)
        {
            Fill(graphics, field, box.X, box.Y, box.Width, box.Height);
            Circle(graphics, disc, box.X + box.Width * place, box.Y + box.Height / 2f, box.Height * 0.3f);
        }

        static void Spain(Graphics graphics, Rectangle box)
        {
            var quarter = box.Height / 4f;
            Fill(graphics, Color.FromArgb(198, 11, 30), box.X, box.Y, box.Width, box.Height);
            Fill(graphics, Color.FromArgb(255, 196, 0), box.X, box.Y + quarter, box.Width, quarter * 2);
        }

        static void Brazil(Graphics graphics, Rectangle box)
        {
            var middleX = box.X + box.Width / 2f;
            var middleY = box.Y + box.Height / 2f;
            var left = new PointF(box.X + 2, middleY);
            var right = new PointF(box.Right - 2, middleY);
            Fill(graphics, Color.FromArgb(0, 156, 59), box.X, box.Y, box.Width, box.Height);
            Shape(graphics, Yellow, left, new PointF(middleX, box.Y + 1), right, new PointF(middleX, box.Bottom - 1));
            Circle(graphics, Color.FromArgb(0, 39, 118), middleX, middleY, box.Height * 0.25f);
        }

        static void Greece(Graphics graphics, Rectangle box)
        {
            var blue = Color.FromArgb(13, 94, 175);
            var side = box.Height * 5 / 9f;
            var bar = side / 5;
            Rows(graphics, box, blue, White, blue, White, blue, White, blue, White, blue);
            Fill(graphics, blue, box.X, box.Y, side, side);
            Fill(graphics, White, box.X + side / 2 - bar / 2, box.Y, bar, side);
            Fill(graphics, White, box.X, box.Y + side / 2 - bar / 2, side, bar);
        }

        static void Czechia(Graphics graphics, Rectangle box)
        {
            var tip = new PointF(box.X + box.Width / 2f, box.Y + box.Height / 2f);
            Rows(graphics, box, White, Color.FromArgb(215, 20, 26));
            Shape(graphics, Color.FromArgb(17, 69, 126), new PointF(box.X, box.Y), tip, new PointF(box.X, box.Bottom));
        }

        static void Shielded(Graphics graphics, Rectangle box, Color shield)
        {
            var middleX = box.X + box.Width * 0.3f;
            var middleY = box.Y + box.Height / 2f;
            Rows(graphics, box, White, Blue, Red);
            Circle(graphics, White, middleX, middleY, box.Height * 0.32f);
            Circle(graphics, shield, middleX, middleY, box.Height * 0.22f);
        }

        static void Croatia(Graphics graphics, Rectangle box)
        {
            var cell = box.Height / 5f;
            var left = box.X + box.Width / 2f - cell * 1.5f;
            var top = box.Y + box.Height / 2f - cell * 1.5f;
            Rows(graphics, box, Red, White, Blue);
            for (var index = 0; index < 9; index++)
            {
                var color = index % 2 == 0 ? Red : White;
                Fill(graphics, color, left + index % 3 * cell, top + index / 3 * cell, cell, cell);
            }
        }

        static void Bosnia(Graphics graphics, Rectangle box)
        {
            var left = new PointF(box.X + box.Width * 0.3f, box.Y);
            var right = new PointF(box.X + box.Width * 0.8f, box.Y);
            Fill(graphics, Color.FromArgb(0, 35, 149), box.X, box.Y, box.Width, box.Height);
            Shape(graphics, Yellow, left, right, new PointF(right.X, box.Bottom));
        }

        static void NorthMacedonia(Graphics graphics, Rectangle box)
        {
            var red = Color.FromArgb(206, 32, 40);
            var middleX = box.X + box.Width / 2f;
            var middleY = box.Y + box.Height / 2f;
            Fill(graphics, red, box.X, box.Y, box.Width, box.Height);
            Diagonals(graphics, box, Yellow, box.Height / 6f);
            Cross(graphics, box, middleX, middleY, Yellow, box.Height / 6f);
            Circle(graphics, red, middleX, middleY, box.Height * 0.3f);
            Circle(graphics, Yellow, middleX, middleY, box.Height * 0.22f);
        }

        static void Albania(Graphics graphics, Rectangle box)
        {
            var middleX = box.X + box.Width / 2f;
            var middleY = box.Y + box.Height / 2f;
            var reach = box.Height * 0.38f;
            var top = new PointF(middleX, middleY - reach);
            var right = new PointF(middleX + reach, middleY);
            var bottom = new PointF(middleX, middleY + reach);
            var left = new PointF(middleX - reach, middleY);
            Fill(graphics, Color.FromArgb(228, 30, 32), box.X, box.Y, box.Width, box.Height);
            Shape(graphics, Black, top, right, bottom, left);
            Circle(graphics, Black, middleX - reach * 0.5f, middleY - reach * 0.7f, reach * 0.3f);
            Circle(graphics, Black, middleX + reach * 0.5f, middleY - reach * 0.7f, reach * 0.3f);
        }

        static void Turkey(Graphics graphics, Rectangle box)
        {
            var red = Color.FromArgb(227, 10, 23);
            var middleX = box.X + box.Width * 0.4f;
            var middleY = box.Y + box.Height / 2f;
            var radius = box.Height * 0.3f;
            Fill(graphics, red, box.X, box.Y, box.Width, box.Height);
            Circle(graphics, White, middleX, middleY, radius);
            Circle(graphics, red, middleX + radius * 0.3f, middleY, radius * 0.8f);
            Star(graphics, White, middleX + radius * 1.25f, middleY, radius * 0.45f);
        }

        static void SaudiArabia(Graphics graphics, Rectangle box)
        {
            var green = Color.FromArgb(0, 108, 53);
            var left = box.X + box.Width * 0.25f;
            var wide = box.Width * 0.5f;
            var middleY = box.Y + box.Height / 2f;
            Fill(graphics, green, box.X, box.Y, box.Width, box.Height);
            using (var pen = new Pen(White, 1))
            {
                graphics.DrawLine(pen, left, middleY - 2.5f, left + wide, middleY - 2.5f);
                graphics.DrawLine(pen, left + 1, middleY - 0.5f, left + wide - 1, middleY - 0.5f);
                graphics.DrawLine(pen, left, middleY + 2.5f, left + wide, middleY + 2.5f);
                graphics.DrawLine(pen, left + wide - 2, middleY + 1.5f, left + wide - 2, middleY + 3.5f);
            }
        }

        static void Pakistan(Graphics graphics, Rectangle box)
        {
            var green = Color.FromArgb(1, 65, 28);
            var band = box.Width / 4f;
            var middleX = box.X + band + (box.Width - band) * 0.5f;
            var middleY = box.Y + box.Height / 2f;
            var radius = box.Height * 0.3f;
            Fill(graphics, White, box.X, box.Y, band, box.Height);
            Fill(graphics, green, box.X + band, box.Y, box.Width - band, box.Height);
            Circle(graphics, White, middleX, middleY, radius);
            Circle(graphics, green, middleX + radius * 0.25f, middleY - radius * 0.25f, radius * 0.85f);
            Star(graphics, White, middleX + radius * 0.45f, middleY - radius * 0.45f, radius * 0.4f);
        }

        static void China(Graphics graphics, Rectangle box)
        {
            var yellow = Color.FromArgb(255, 222, 0);
            var radius = box.Height * 0.28f;
            Fill(graphics, Color.FromArgb(222, 41, 16), box.X, box.Y, box.Width, box.Height);
            Star(graphics, yellow, box.X + box.Width * 0.25f, box.Y + box.Height * 0.35f, radius);
            Circle(graphics, yellow, box.X + box.Width * 0.5f, box.Y + box.Height * 0.2f, 1);
            Circle(graphics, yellow, box.X + box.Width * 0.58f, box.Y + box.Height * 0.4f, 1);
            Circle(graphics, yellow, box.X + box.Width * 0.5f, box.Y + box.Height * 0.62f, 1);
        }

        static void India(Graphics graphics, Rectangle box)
        {
            var middleX = box.X + box.Width / 2f;
            var middleY = box.Y + box.Height / 2f;
            Rows(graphics, box, Color.FromArgb(255, 153, 51), White, Color.FromArgb(19, 136, 8));
            Circle(graphics, Color.FromArgb(0, 0, 128), middleX, middleY, box.Height / 7f);
        }

        static void UnitedKingdom(Graphics graphics, Rectangle box)
        {
            var red = Color.FromArgb(200, 16, 46);
            var middleX = box.X + box.Width / 2f;
            var middleY = box.Y + box.Height / 2f;
            Fill(graphics, Color.FromArgb(1, 33, 105), box.X, box.Y, box.Width, box.Height);
            Diagonals(graphics, box, White, box.Height / 5f);
            Diagonals(graphics, box, red, box.Height / 12f);
            Cross(graphics, box, middleX, middleY, White, box.Height / 3f);
            Cross(graphics, box, middleX, middleY, red, box.Height / 5f);
        }

        static void Diagonals(Graphics graphics, Rectangle box, Color color, float width)
        {
            using (var pen = new Pen(color, width))
            {
                graphics.DrawLine(pen, box.Left, box.Top, box.Right, box.Bottom);
                graphics.DrawLine(pen, box.Left, box.Bottom, box.Right, box.Top);
            }
        }

        static void Cross(Graphics graphics, Rectangle box, float middleX, float middleY, Color color, float width)
        {
            using (var pen = new Pen(color, width))
            {
                graphics.DrawLine(pen, middleX, box.Top, middleX, box.Bottom);
                graphics.DrawLine(pen, box.Left, middleY, box.Right, middleY);
            }
        }
    }
}
