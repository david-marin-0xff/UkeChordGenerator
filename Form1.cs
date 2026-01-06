using System;
using System.Drawing;
using System.Windows.Forms;
using UkeChordGenerator.Engine;
using UkeChordGenerator.Models;
using UkeChordGenerator.Rendering;

namespace UkeChordGenerator
{
    public partial class Form1 : Form
    {
        private ComboBox keyBox = null!;
        private ComboBox qualityBox = null!;
        private ComboBox styleBox = null!;
        private NumericUpDown chordCount = null!;
        private Button generateButton = null!;
        private FlowLayoutPanel chordPanel = null!;
        private TrackBar raritySlider = null!;
        private Label rarityLabel = null!;

        public Form1()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            Text = "Ukulele Chord Generator";
            Width = 900;
            Height = 500;

            keyBox = new ComboBox { Left = 10, Top = 10, Width = 80 };
            keyBox.Items.AddRange(KeyFactory.Keys);
            keyBox.SelectedIndex = 0;

            qualityBox = new ComboBox { Left = 100, Top = 10, Width = 80 };
            qualityBox.Items.AddRange(Enum.GetNames(typeof(ChordQuality)));
            qualityBox.SelectedIndex = 0;

            styleBox = new ComboBox { Left = 190, Top = 10, Width = 120 };
            styleBox.Items.AddRange(new[] { "Happy", "Sad", "Dreamy", "Mysterious", "Experimental" });
            styleBox.SelectedIndex = 0;

            chordCount = new NumericUpDown
            {
                Left = 320,
                Top = 10,
                Width = 50,
                Minimum = 3,
                Maximum = 6,
                Value = 4
            };

            rarityLabel = new Label
            {
                Text = "Rarity: Safe → Wild",
                Left = 380,
                Top = 10,
                Width = 120
            };

            raritySlider = new TrackBar
            {
                Left = 500,
                Top = 5,
                Width = 150,
                Minimum = 1,
                Maximum = 10,
                Value = 1,
                TickFrequency = 1,
                SmallChange = 1
            };

            generateButton = new Button
            {
                Left = 670,
                Top = 8,
                Width = 100,
                Text = "Generate"
            };
            generateButton.Click += Generate;

            chordPanel = new FlowLayoutPanel
            {
                Left = 10,
                Top = 50,
                Width = 860,
                Height = 400,
                AutoScroll = true,
                BackColor = Color.LightGray
            };

            Controls.AddRange(new Control[]
            {
                keyBox, qualityBox, styleBox, chordCount,
                rarityLabel, raritySlider, generateButton, chordPanel
            });
        }

        private void Generate(object? sender, EventArgs e)
        {
            chordPanel.Controls.Clear();

            string key = keyBox.SelectedItem!.ToString()!;
            var quality = (ChordQuality)Enum.Parse(typeof(ChordQuality), qualityBox.SelectedItem!.ToString()!);
            int count = (int)chordCount.Value;
            string style = styleBox.SelectedItem!.ToString()!;
            int wildness = raritySlider.Value;

            var progression = ProgressionEngine.Generate(key, quality, count, style, wildness);

            foreach (var chord in progression)
            {
                var diagram = new ChordDiagramControl
                {
                    Chord = chord,
                    Width = 150,
                    Height = 180,
                    Margin = new Padding(10),
                    BackColor = Color.White
                };
                chordPanel.Controls.Add(diagram);
            }
        }
    }
}
