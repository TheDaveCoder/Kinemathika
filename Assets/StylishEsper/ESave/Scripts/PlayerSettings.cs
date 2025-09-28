//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using Esper.ESave.Database;

namespace Esper.ESave
{
    /// <summary>
    /// Saved player settings class that allows saving and loading of settings data.
    /// </summary>
    public class PlayerSettings : SaveState
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        public PlayerSettings() : base(-1)
        {
            tableName = ESaveDatabase.settingsTableName;
            activeTableName = ESaveDatabase.settingsTableName;
        }
    }
}