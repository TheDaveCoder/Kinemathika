//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using System;

namespace Esper.ESave.SavableObjects
{
    /// <summary>
    /// Base savable object class.
    /// </summary>
    [Serializable]
    public class SavableObject
    {
        /// <summary>
        /// Gets the saved value.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <returns>The saved value of type T.</returns>
        public T GetValue<T>()
        {
            return ((SavableData<T>)this).value;
        }

        /// <summary>
        /// Sets the value.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="value">The value.</param>
        public void SetValue<T>(T value)
        {
            ((SavableData<T>)this).value = value;
        }
    }
}