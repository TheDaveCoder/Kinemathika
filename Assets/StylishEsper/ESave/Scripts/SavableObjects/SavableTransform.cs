//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using Newtonsoft.Json;
using UnityEngine;

namespace Esper.ESave.SavableObjects
{
    /// <summary>
    /// Savable transform object.
    /// </summary>
    [System.Serializable]
    public class SavableTransform : SavableObject
    {
        /// <summary>
        /// The world space position as a savable vector.
        /// </summary>
        public SavableVector position;

        /// <summary>
        /// The local position as a savable vector.
        /// </summary>
        public SavableVector localPosition;

        /// <summary>
        /// The rotation as a savable vector.
        /// </summary>
        public SavableVector rotation;

        /// <summary>
        /// The local rotation as a savable vector.
        /// </summary>
        public SavableVector localRotation;

        /// <summary>
        /// The local scale as a savable vector.
        /// </summary>
        public SavableVector localScale;

        /// <summary>
        /// The world space position of the transform.
        /// </summary>
        [JsonIgnore]
        public Vector3 Position { get => position.vector3Value; }

        /// <summary>
        /// The position of the transform relative to the parent transform.
        /// </summary>
        [JsonIgnore]
        public Vector3 LocalPosition { get => localPosition.vector3Value; }

        /// <summary>
        /// A Quaternion that stores the rotation of the transform in world space.
        /// </summary>
        [JsonIgnore]
        public Quaternion Rotation { get => rotation.quaternionValue; }

        /// <summary>
        /// The rotation of the transform relative to the rotation of its parent.
        /// </summary>
        [JsonIgnore]
        public Quaternion LocalRotation { get => localRotation.quaternionValue; }

        /// <summary>
        /// The scale of the transform relative to its parent.
        /// </summary>
        [JsonIgnore]
        public Vector3 LocalScale { get => localScale.vector3Value; }

        /// <summary>
        /// Default constructor.
        /// </summary>
        public SavableTransform()
        {
            
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="transform">The transform.</param>
        public SavableTransform(Transform transform) 
        {
            position = transform.position.ToSavable();
            localPosition = transform.localPosition.ToSavable();
            rotation = transform.rotation.ToSavable();
            localRotation = transform.localRotation.ToSavable();
            localScale = transform.localScale.ToSavable();
        }

        public static implicit operator SavableTransform(Transform t)
        {
            return new SavableTransform(t);
        }
    }
}