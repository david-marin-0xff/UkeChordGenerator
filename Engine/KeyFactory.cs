using System.Collections.Generic;
using UkeChordGenerator.Models;

namespace UkeChordGenerator.Engine
{
    public static class KeyFactory
    {
        public static readonly string[] Keys =
        {
            "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"
        };

        public static List<Chord> ChordPool(string key)
        {
            var chords = new List<Chord>();
            foreach (var chord in UkuleleChordLibrary.Chords)
            {
                if (chord.Name.StartsWith(key))
                    chords.Add(chord);
            }
            return chords;
        }
    }
}