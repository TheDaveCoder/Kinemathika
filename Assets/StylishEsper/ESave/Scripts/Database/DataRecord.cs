//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using SQLite;

namespace Esper.ESave.Database
{
    /// <summary>
    /// Represents a single saved data record.
    /// </summary>
    public class DataRecord
    {
        /// <summary>
        /// The data ID.
        /// </summary>
        [Column("id")]
        public string id { get; set; }

        /// <summary>
        /// The IV used to encrypt and decrypt the data.
        /// </summary>
        [Column("iv")]
        public byte[] iv { get; set; }

        /// <summary>
        /// The data.
        /// </summary>
        [Column("data")]
        public byte[] data { get; set; }
    }
}