//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using System;

namespace Esper.ESave.Database
{
    public struct DataResult
    {
        /// <summary>
        /// The data ID.
        /// </summary>
        public string id;

        /// <summary>
        /// The data type.
        /// </summary>
        public Type type;

        /// <summary>
        /// The value.
        /// </summary>
        public object value;

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <typeparam name="T">The value type.</typeparam>
        /// <returns>The value.</returns>
        public T GetValue<T>() => (T)value;
    }
}