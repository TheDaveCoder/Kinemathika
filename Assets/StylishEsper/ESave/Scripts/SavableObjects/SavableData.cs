//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

namespace Esper.ESave.SavableObjects
{
    /// <summary>
    /// Savable data object. Supports any type, but not all types can be saved.
    /// </summary>
    /// <typeparam name="T">The type.</typeparam>
    [System.Serializable]
    public class SavableData<T> : SavableObject
    {
        public T value;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="id">The ID.</param>
        /// <param name="value">The value.</param>
        public SavableData(string id, T value)
        {
            this.value = value;
        }
    }
}