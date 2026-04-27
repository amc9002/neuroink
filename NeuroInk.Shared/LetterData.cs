using NeuroInk.Shared.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroInk.Shared.Models
{
    public class LetterData
    {
        public string Symbol { get; set; } = ""; // "а", "б" і г.д.
        public List<StrokeData> Strokes { get; set; } = new();
    }
}
