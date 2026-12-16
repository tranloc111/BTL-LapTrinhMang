using System.Drawing.Drawing2D;

namespace GiamSatTuXa.QuanTri.GiaoDien;

/// <summary>
/// Bộ icon vector vẽ bằng GDI+ để không phụ thuộc font icon hay gói ngoài.
/// </summary>
public static class BieuTuong
{
    public static void Ve(Graphics g, string khoa, Rectangle r, Color mau, float net = 1.7F)
    {
        // GDI+ ném ArgumentException khi vẽ ellipse/arc với khung rỗng (lúc resize/dispose).
        if (r.Width <= 0 || r.Height <= 0)
        {
            return;
        }

        SmoothingMode cheDoCu = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float doDay = Math.Max(1.2F, net);
        using var but = new Pen(mau, doDay)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        using var co = new SolidBrush(mau);

        float x = r.X;
        float y = r.Y;
        float w = r.Width;
        float h = r.Height;
        float cx = x + w / 2F;
        float cy = y + h / 2F;

        switch (khoa)
        {
            case "toan-man-hinh":
            {
                float doan = w * 0.3F;
                g.DrawLines(but, new[] { new PointF(x, y + doan), new PointF(x, y), new PointF(x + doan, y) });
                g.DrawLines(but, new[] { new PointF(x + w - doan, y), new PointF(x + w, y), new PointF(x + w, y + doan) });
                g.DrawLines(but, new[] { new PointF(x, y + h - doan), new PointF(x, y + h), new PointF(x + doan, y + h) });
                g.DrawLines(but, new[] { new PointF(x + w - doan, y + h), new PointF(x + w, y + h), new PointF(x + w, y + h - doan) });
                break;
            }

            case "lam-moi":
            {
                g.DrawArc(but, x + w * 0.08F, y + h * 0.08F, w * 0.84F, h * 0.84F, 35, 290);
                g.DrawLines(but, new[] { new PointF(x + w * 0.62F, y + h * 0.08F), new PointF(x + w * 0.9F, y + h * 0.08F), new PointF(x + w * 0.9F, y + h * 0.36F) });
                break;
            }

            case "tam-dung":
                g.FillRectangle(co, x + w * 0.18F, y + h * 0.08F, w * 0.22F, h * 0.84F);
                g.FillRectangle(co, x + w * 0.6F, y + h * 0.08F, w * 0.22F, h * 0.84F);
                break;

            case "dung":
                g.FillRectangle(co, x + w * 0.12F, y + h * 0.12F, w * 0.76F, h * 0.76F);
                break;

            case "tiep-tuc":
                g.FillPolygon(co, new[] { new PointF(x + w * 0.2F, y), new PointF(x + w, cy), new PointF(x + w * 0.2F, y + h) });
                break;

            case "tongquan":
            {
                float canh = w * 0.42F;
                g.FillRectangle(co, x, y, canh, canh);
                g.FillRectangle(co, x + w - canh, y, canh, canh);
                g.FillRectangle(co, x, y + h - canh, canh, canh);
                g.FillRectangle(co, x + w - canh, y + h - canh, canh, canh);
                break;
            }

            case "thietbi":
            {
                var manHinh = new RectangleF(x, y, w, h * 0.62F);
                using GraphicsPath duong = UiTheme.DuongBoGoc(manHinh, w * 0.12F);
                g.DrawPath(but, duong);
                g.DrawLine(but, cx, manHinh.Bottom, cx, y + h * 0.86F);
                g.DrawLine(but, x + w * 0.24F, y + h * 0.88F, x + w * 0.76F, y + h * 0.88F);
                break;
            }

            case "ghepnoi":
            {
                float duongKinh = w * 0.34F;
                g.DrawEllipse(but, x, cy - duongKinh / 2F, duongKinh, duongKinh);
                g.DrawEllipse(but, x + w - duongKinh, cy - duongKinh / 2F, duongKinh, duongKinh);
                g.DrawLine(but, x + duongKinh, cy, x + w - duongKinh, cy);
                break;
            }

            case "phan-cung":
            {
                var chip = new RectangleF(x + w * 0.24F, y + h * 0.24F, w * 0.52F, h * 0.52F);
                using GraphicsPath duong = UiTheme.DuongBoGoc(chip, w * 0.08F);
                g.DrawPath(but, duong);
                for (int i = 0; i < 3; i++)
                {
                    float toaDo = x + w * (0.32F + i * 0.18F);
                    g.DrawLine(but, toaDo, y, toaDo, chip.Top);
                    g.DrawLine(but, toaDo, chip.Bottom, toaDo, y + h);
                }

                break;
            }

            case "tainguyen":
            {
                float rong = w * 0.18F;
                g.FillRectangle(co, x + w * 0.08F, y + h * 0.52F, rong, h * 0.4F);
                g.FillRectangle(co, x + w * 0.41F, y + h * 0.24F, rong, h * 0.68F);
                g.FillRectangle(co, x + w * 0.74F, y + h * 0.38F, rong, h * 0.54F);
                break;
            }

            case "man-hinh":
            {
                var manHinh = new RectangleF(x, y, w, h * 0.62F);
                using GraphicsPath duong = UiTheme.DuongBoGoc(manHinh, w * 0.1F);
                g.DrawPath(but, duong);
                g.DrawLine(but, cx, manHinh.Bottom, cx, y + h * 0.84F);
                g.DrawLine(but, x + w * 0.24F, y + h * 0.86F, x + w * 0.76F, y + h * 0.86F);
                g.DrawLines(but, new[]
                {
                    new PointF(x + w * 0.16F, y + h * 0.36F),
                    new PointF(x + w * 0.34F, y + h * 0.36F),
                    new PointF(x + w * 0.45F, y + h * 0.18F),
                    new PointF(x + w * 0.58F, y + h * 0.48F),
                    new PointF(x + w * 0.7F, y + h * 0.36F),
                    new PointF(x + w * 0.84F, y + h * 0.36F)
                });
                break;
            }

            case "tiendo":
            {
                var diem = new[]
                {
                    new PointF(x + w * 0.05F, y + h * 0.72F),
                    new PointF(x + w * 0.3F, y + h * 0.44F),
                    new PointF(x + w * 0.56F, y + h * 0.62F),
                    new PointF(x + w * 0.95F, y + h * 0.2F)
                };
                g.DrawLines(but, diem);
                foreach (PointF d in diem)
                {
                    g.FillEllipse(co, d.X - doDay, d.Y - doDay, doDay * 2F, doDay * 2F);
                }

                break;
            }

            case "nguoidung":
            {
                float duongKinh = w * 0.36F;
                g.DrawEllipse(but, cx - duongKinh / 2F, y + h * 0.06F, duongKinh, duongKinh);
                g.DrawArc(but, x + w * 0.1F, y + h * 0.5F, w * 0.8F, h * 0.62F, 180, 180);
                break;
            }

            case "nhaplieu":
            {
                var banPhim = new RectangleF(x, y + h * 0.28F, w, h * 0.44F);
                using GraphicsPath duong = UiTheme.DuongBoGoc(banPhim, w * 0.1F);
                g.DrawPath(but, duong);
                for (int i = 0; i < 3; i++)
                {
                    g.FillEllipse(co, x + w * (0.22F + i * 0.28F) - 1.4F, cy - 1.4F, 2.8F, 2.8F);
                }

                break;
            }

            case "canhbao":
            {
                using var duong = new GraphicsPath();
                duong.AddPolygon(new[]
                {
                    new PointF(cx, y),
                    new PointF(x + w, y + h),
                    new PointF(x, y + h)
                });
                g.DrawPath(but, duong);
                g.DrawLine(but, cx, y + h * 0.38F, cx, y + h * 0.64F);
                g.FillEllipse(co, cx - 1.8F, y + h * 0.73F, 3.6F, 3.6F);
                break;
            }

            case "tich":
            {
                float banKinh = Math.Min(w, h) * 0.46F;
                g.DrawEllipse(but, cx - banKinh, cy - banKinh, banKinh * 2F, banKinh * 2F);
                g.DrawLines(but, new[]
                {
                    new PointF(cx - banKinh * 0.52F, cy + banKinh * 0.02F),
                    new PointF(cx - banKinh * 0.12F, cy + banKinh * 0.4F),
                    new PointF(cx + banKinh * 0.56F, cy - banKinh * 0.36F)
                });
                break;
            }

            case "baocao":
            {
                using var duong = new GraphicsPath();
                duong.AddLines(new[]
                {
                    new PointF(x + w * 0.15F, y),
                    new PointF(x + w * 0.62F, y),
                    new PointF(x + w * 0.85F, y + h * 0.25F),
                    new PointF(x + w * 0.85F, y + h),
                    new PointF(x + w * 0.15F, y + h)
                });
                duong.CloseFigure();
                g.DrawPath(but, duong);
                g.DrawLine(but, x + w * 0.62F, y, x + w * 0.62F, y + h * 0.25F);
                g.DrawLine(but, x + w * 0.62F, y + h * 0.25F, x + w * 0.85F, y + h * 0.25F);
                g.DrawLine(but, x + w * 0.3F, y + h * 0.52F, x + w * 0.7F, y + h * 0.52F);
                g.DrawLine(but, x + w * 0.3F, y + h * 0.7F, x + w * 0.7F, y + h * 0.7F);
                break;
            }

            case "caidat":
            {
                float banKinh = w * 0.28F;
                g.DrawEllipse(but, cx - banKinh, cy - banKinh, banKinh * 2F, banKinh * 2F);
                g.DrawEllipse(but, cx - banKinh * 0.4F, cy - banKinh * 0.4F, banKinh * 0.8F, banKinh * 0.8F);
                for (int i = 0; i < 8; i++)
                {
                    double goc = i * Math.PI / 4D;
                    float x1 = cx + (float)Math.Cos(goc) * banKinh * 1.1F;
                    float y1 = cy + (float)Math.Sin(goc) * banKinh * 1.1F;
                    float x2 = cx + (float)Math.Cos(goc) * banKinh * 1.5F;
                    float y2 = cy + (float)Math.Sin(goc) * banKinh * 1.5F;
                    g.DrawLine(but, x1, y1, x2, y2);
                }

                break;
            }

            case "nhatky":
            {
                for (int i = 0; i < 3; i++)
                {
                    float toaDoY = y + h * (0.22F + i * 0.28F);
                    g.FillEllipse(co, x, toaDoY - 1.5F, 3F, 3F);
                    g.DrawLine(but, x + w * 0.16F, toaDoY, x + w, toaDoY);
                }

                break;
            }

            case "maychu":
            {
                var tren = new RectangleF(x, y + h * 0.08F, w, h * 0.36F);
                var duoi = new RectangleF(x, y + h * 0.56F, w, h * 0.36F);
                using (GraphicsPath duongTren = UiTheme.DuongBoGoc(tren, w * 0.08F))
                using (GraphicsPath duongDuoi = UiTheme.DuongBoGoc(duoi, w * 0.08F))
                {
                    g.DrawPath(but, duongTren);
                    g.DrawPath(but, duongDuoi);
                }

                g.FillEllipse(co, x + w * 0.14F - 1.6F, tren.Y + tren.Height / 2F - 1.6F, 3.2F, 3.2F);
                g.FillEllipse(co, x + w * 0.14F - 1.6F, duoi.Y + duoi.Height / 2F - 1.6F, 3.2F, 3.2F);
                break;
            }

            case "chuong":
            {
                var vongCung = new RectangleF(x + w * 0.24F, y + h * 0.1F, w * 0.52F, h * 0.52F);
                g.DrawArc(but, vongCung, 180, 180);
                g.DrawLine(but, x + w * 0.24F, y + h * 0.36F, x + w * 0.24F, y + h * 0.74F);
                g.DrawLine(but, x + w * 0.76F, y + h * 0.36F, x + w * 0.76F, y + h * 0.74F);
                g.DrawLine(but, x + w * 0.12F, y + h * 0.74F, x + w * 0.88F, y + h * 0.74F);
                g.FillEllipse(co, cx - 2.4F, y + h * 0.8F, 4.8F, 4.8F);
                break;
            }

            case "timkiem":
            {
                float duongKinh = w * 0.64F;
                g.DrawEllipse(but, x, y, duongKinh, duongKinh);
                g.DrawLine(but, x + duongKinh * 0.82F, y + duongKinh * 0.82F, x + w, y + h);
                break;
            }

            case "mat":
            case "an":
            {
                using var duong = new GraphicsPath();
                duong.AddBezier(
                    new PointF(x, cy),
                    new PointF(x + w * 0.25F, y + h * 0.14F),
                    new PointF(x + w * 0.75F, y + h * 0.14F),
                    new PointF(x + w, cy));
                duong.AddBezier(
                    new PointF(x + w, cy),
                    new PointF(x + w * 0.75F, y + h * 0.86F),
                    new PointF(x + w * 0.25F, y + h * 0.86F),
                    new PointF(x, cy));
                g.DrawPath(but, duong);
                g.FillEllipse(co, cx - w * 0.16F, cy - w * 0.16F, w * 0.32F, w * 0.32F);
                if (khoa == "an")
                {
                    g.DrawLine(but, x + w * 0.1F, y + h * 0.9F, x + w * 0.9F, y + h * 0.1F);
                }

                break;
            }

            case "khoa":
            {
                var thanKhoa = new RectangleF(x + w * 0.16F, y + h * 0.44F, w * 0.68F, h * 0.5F);
                using GraphicsPath duong = UiTheme.DuongBoGoc(thanKhoa, w * 0.1F);
                g.DrawPath(but, duong);
                g.DrawArc(but, x + w * 0.3F, y + h * 0.06F, w * 0.4F, h * 0.5F, 180, 180);
                g.FillEllipse(co, cx - 1.8F, y + h * 0.62F, 3.6F, 3.6F);
                break;
            }

            case "dangxuat":
            {
                g.DrawRectangle(but, x, y + h * 0.08F, w * 0.52F, h * 0.84F);
                g.DrawLine(but, x + w * 0.3F, cy, x + w, cy);
                g.DrawLines(but, new[]
                {
                    new PointF(x + w * 0.78F, cy - h * 0.16F),
                    new PointF(x + w, cy),
                    new PointF(x + w * 0.78F, cy + h * 0.16F)
                });
                break;
            }

            default:
                g.DrawEllipse(but, x + w * 0.15F, y + h * 0.15F, w * 0.7F, h * 0.7F);
                break;
        }

        g.SmoothingMode = cheDoCu;
    }
}
