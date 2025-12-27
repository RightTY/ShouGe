using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DotnetCore.Models.Line.Bot
{
#pragma warning disable CS1591 // 遺漏公用可見類型或成員的 XML 註解
    public class Flexmessage
    {
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("altText")]
        public string altText { get; set; }
        [JsonProperty("contents")]
        public Carousel contents { get; set; }
    }
    public class Carousel
    {
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("contents")]
        public Bubble[] Contents { get; set; }
    }
    public class Bubble
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("body")]
        public FlexBody Body { get; set; }

        [JsonProperty("footer")]
        public FlexFooter Footer { get; set; }
    }

    public class FlexBody
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("layout")]
        public string Layout { get; set; }

        [JsonProperty("contents")]
        public Content[] Contents { get; set; }
    }
    public class FlexFooter
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("layout")]
        public string Layout { get; set; }

        [JsonProperty("spacing")]
        public string Spacing { get; set; }

        [JsonProperty("contents")]
        public Content[] Contents { get; set; }

        [JsonProperty("flex")]
        public long Flex { get; set; }
    }

    public class FlexAction
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("uri")]
        public Uri Uri { get; set; }
    }
    public class Content
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("weight")]
        public string Weight { get; set; }

        [JsonProperty("size")]
        public string Size { get; set; }

        [JsonProperty("style")]
        public string Style { get; set; }

        [JsonProperty("height")]
        public string Height { get; set; }

        [JsonProperty("action")]
        public FlexAction Action { get; set; }
    }
#pragma warning restore CS1591 // 遺漏公用可見類型或成員的 XML 註解
}
