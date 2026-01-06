namespace UkeChordGenerator.Models;

public enum ChordQuality
{
    Major,
    Minor,
    Custom
}

public class Chord
{
    public string Name { get; set; }
    public ChordQuality Quality { get; set; }
    public int[] Frets { get; set; }

    public Chord(string name, ChordQuality quality, int[] frets)
    {
        Name = name;
        Quality = quality;
        Frets = frets;
    }
}
