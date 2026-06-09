using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace MonkeyFinder.Model
{
    public class Monkey
    {
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public int Population { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    //this is outside of Monkey class, but in the same file, and it is used for JSON serialization of List<Monkey>
    [JsonSerializable(typeof(List<Monkey>))]

    internal sealed partial class MonkeyContext : JsonSerializerContext
    {

    }
}
