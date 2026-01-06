using System.Collections.Generic;
using UkeChordGenerator.Models;

namespace UkeChordGenerator.Engine
{
    public static class UkuleleChordLibrary
    {
        public static readonly List<Chord> Chords = new()
        {
            new Chord("C", ChordQuality.Major, new[] {0, 0, 0, 3}),
            new Chord("D", ChordQuality.Major, new[] {2, 2, 2, 0}),
            new Chord("E", ChordQuality.Minor, new[] {4, 0, 0, 0}),
            new Chord("F", ChordQuality.Major, new[] {2, 0, 1, 0}),
            new Chord("G", ChordQuality.Major, new[] {0, 2, 3, 2}),
            new Chord("A", ChordQuality.Minor, new[] {2, 0, 0, 0}),
            new Chord("Am", ChordQuality.Minor, new[] {2, 0, 0, 0}),
            new Chord("Em", ChordQuality.Minor, new[] {0, 4, 3, 2}),
            new Chord("Weird1", ChordQuality.Custom, new[] {3, 2, 0, 3}),
            new Chord("Weird2", ChordQuality.Custom, new[] {2, 1, 0, 2}),
            new Chord("Weird3", ChordQuality.Custom, new[] {3, 3, 1, 2}),
            new Chord("Weird4", ChordQuality.Custom, new[] {1, 3, 2, 0})
        };
    }
}