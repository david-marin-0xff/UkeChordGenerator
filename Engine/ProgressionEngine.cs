using System;
using System.Collections.Generic;
using UkeChordGenerator.Models;

namespace UkeChordGenerator.Engine
{
    public static class ProgressionEngine
    {
        private static readonly Random Random = new();

        public static List<Chord> Generate(string key, ChordQuality quality, int count, string style, int wildness)
        {
            var pool = KeyFactory.ChordPool(key);
            var progression = new List<Chord>();
            string lastRoot = "";

            for (int i = 0; i < count; i++)
            {
                Chord selected;
                int attempts = 0;

                do
                {
                    selected = pool[Random.Next(pool.Count)];
                    attempts++;
                } while (selected.Name.StartsWith(lastRoot) && attempts < 10);

                lastRoot = selected.Name.Substring(0, 1);
                
                // Add wild chords more often when slider high
                if (wildness > 5 && Random.Next(10) < wildness)
                {
                    selected = UkuleleChordLibrary.Chords[Random.Next(UkuleleChordLibrary.Chords.Count)];
                }

                progression.Add(selected);
            }

            return progression;
        }
    }
}