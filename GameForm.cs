using System.Drawing.Drawing2D;

namespace FlappyBird;

internal sealed class GameForm : Form
{
    private readonly Flight flight = new();
    private readonly System.Windows.Forms.Timer clock = new() { Interval = 16 };
    private readonly Label status = new() { Left = 16, Top = 424, Width = 408, Height = 24 };
    private bool started;

    public GameForm()
    {
        Text = "Gökyüzü Geçidi";
        ClientSize = new(640, 462);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        DoubleBuffered = true;
        BackColor = Color.FromArgb(233, 245, 245);
        var restart = new Button { Text = "Yeni Oyun", Left = 503, Top = 413, Width = 120, Height = 35 };
        restart.Click += (_, _) =>
        {
            clock.Stop();
            flight.Reset();
            started = false;
            ActiveControl = null;
            RefreshState();
        };
        Controls.AddRange([restart, status]);
        clock.Tick += (_, _) =>
        {
            flight.Step();
            if (flight.Ended) clock.Stop();
            RefreshState();
        };
        RefreshState();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData is not (Keys.Space or Keys.Up))
            return base.ProcessCmdKey(ref msg, keyData);
        if (!flight.Ended)
        {
            started = true;
            flight.Flap();
            clock.Start();
            RefreshState();
        }
        return true;
    }

    private void RefreshState()
    {
        status.Text = flight.Ended ? $"Game Over  •  Skor {flight.Score}" :
            started ? $"Skor {flight.Score}  •  Boşluk / Yukarı Ok" : "Başlamak için Boşluk veya Yukarı Ok";
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var sky = new LinearGradientBrush(new Rectangle(0, 0, 640, 400),
            Color.FromArgb(30, 55, 88), Color.FromArgb(110, 197, 199), 90);
        using var gateBrush = new SolidBrush(Color.FromArgb(26, 74, 93));
        g.FillRectangle(sky, 0, 0, 640, 400);
        g.FillEllipse(Brushes.PaleGoldenrod, 458, 38, 68, 68);
        foreach (Gate gate in flight.Gates)
        {
            g.FillRectangle(gateBrush, gate.X, 0, Gate.Width, gate.GapTop);
            int bottom = gate.GapTop + Gate.Gap;
            g.FillRectangle(gateBrush, gate.X, bottom, Gate.Width, Flight.Ground - bottom);
        }
        g.FillRectangle(Brushes.DarkSlateGray, 0, Flight.Ground, 640, 38);
        g.FillEllipse(Brushes.Orange, Flight.BirdX, flight.Y, Flight.BirdSize, Flight.BirdSize);
        g.FillEllipse(Brushes.Gold, Flight.BirdX + 1, flight.Y + 12, 15, 10);
        g.FillEllipse(Brushes.White, Flight.BirdX + 16, flight.Y + 5, 7, 7);
        g.FillEllipse(Brushes.Black, Flight.BirdX + 19, flight.Y + 6, 3, 4);
        using var font = new Font("Segoe UI", 22, FontStyle.Bold);
        g.DrawString(flight.Ended ? "Game Over" : flight.Score.ToString(), font, Brushes.White, 16, 15);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) clock.Dispose();
        base.Dispose(disposing);
    }
}
