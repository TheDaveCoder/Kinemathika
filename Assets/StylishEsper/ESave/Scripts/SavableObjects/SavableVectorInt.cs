//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using Newtonsoft.Json;
using UnityEngine;

namespace Esper.ESave.SavableObjects
{
    /// <summary>
    /// For ease of saving vectors ints.
    /// </summary>
    [System.Serializable]
    public class SavableVectorInt
    {
        public int x;
        public int y;
        public int z;
        public int w;

        /// <summary>
        /// Returns the savable vector as a Vector2Int.
        /// </summary>
        [JsonIgnore]
        public Vector2Int vector2IntValue
        {
            get
            {
                return new Vector2Int(x, y);
            }
        }

        /// <summary>
        /// Returns the savable vector as a Vector3Int.
        /// </summary>
        [JsonIgnore]
        public Vector3Int vector3IntValue
        {
            get
            {
                return new Vector3Int(x, y, z);
            }
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        public SavableVectorInt()
        {

        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="x">X value.</param>
        /// <param name="y">Y value.</param>
        /// <param name="z">Z value.</param>
        /// <param name="w">W value.</param>
        public SavableVectorInt(int x, int y, int z, int w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="v2">The Vector2Int.</param>
        public SavableVectorInt(Vector2Int v2)
        {
            x = v2.x;
            y = v2.y;
            z = 0;
            w = 0;
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="v3">The Vector3Int.</param>
        public SavableVectorInt(Vector3Int v3)
        {
            x = v3.x;
            y = v3.y;
            z = v3.z;
            w = 0;
        }

        public static implicit operator SavableVectorInt(Vector2Int v2)
        {
            return new SavableVectorInt(v2);
        }

        public static implicit operator SavableVectorInt(Vector3Int v3)
        {
            return new SavableVectorInt(v3);
        }

        public static implicit operator Vector2Int(SavableVectorInt v2)
        {
            return v2.vector2IntValue;
        }

        public static implicit operator Vector3(SavableVectorInt v3)
        {
            return v3.vector3IntValue;
        }
    }
}