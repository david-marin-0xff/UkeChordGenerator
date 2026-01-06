using System.Drawing;
using System.Windows.Forms;
using UkeChordGenerator.Models;

namespace UkeChordGenerator.Rendering;

public class ChordDiagramControl : Control
{
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Chord? Chord { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Chord == null) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        g.Clear(BackColor);

        int stringCount = 4;
        int fretCount = 4;

        int topMargin = 30;
        int leftMargin = 20;
        int width = Width - leftMargin * 2;
        int height = Height - topMargin - 20;

        int cellWidth = width / (stringCount - 1);
        int cellHeight = height / fretCount;

        Pen fretPen = new(Color.Black, 2);
        Pen stringPen = new(Color.Black, 1);

        // Draw frets
        for (int f = 0; f <= fretCount; f++)
        {
            int y = topMargin + f * cellHeight;
            g.DrawLine(fretPen, leftMargin, y, leftMargin + cellWidth * (stringCount - 1), y);
        }

        // Draw strings
        for (int s = 0; s < stringCount; s++)
        {
            int x = leftMargin + s * cellWidth;
            g.DrawLine(stringPen, x, topMargin, x, topMargin + fretCount * cellHeight);
        }

        // Draw finger positions
        if (Chord.Frets != null)
        {
            for (int s = 0; s < Chord.Frets.Length; s++)
            {
                int fret = Chord.Frets[s];
                if (fret > 0)
                {
                    int x = leftMargin + s * cellWidth;
                    int y = topMargin + (fret - 1) * cellHeight + cellHeight / 2;
                    g.FillEllipse(Brushes.Black, x - 7, y - 7, 14, 14);
                }
            }
        }

        // Draw chord name
        using Font font = new("Arial", 12, FontStyle.Bold);
        SizeF nameSize = g.MeasureString(Chord.Name, font);
        g.DrawString(Chord.Name, font, Brushes.Black, (Width - nameSize.Width) / 2, 5);
    }
}
