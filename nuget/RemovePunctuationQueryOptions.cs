using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.RemovePunctuation
{
    /// <summary>
    /// Query options for the Remove Punctuation API
    /// </summary>
    public class RemovePunctuationQueryOptions
    {
        /// <summary>
        /// The text to remove punctuation from
        /// </summary>
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>
        /// What removed punctuation becomes: none (deleted, the default) or space, so well-known becomes well known instead of wellknown. Apostrophes inside words are always deleted (don't becomes dont)
        /// </summary>
        [JsonProperty("replacement")]
        public string Replacement { get; set; }

        /// <summary>
        /// Keep periods, commas and colons that sit between two digits, so 3.14, 1,000 and 5:30 survive; they are not counted as removed
        /// </summary>
        [JsonProperty("keepNumbers")]
        public bool? KeepNumbers { get; set; }
    }
}
