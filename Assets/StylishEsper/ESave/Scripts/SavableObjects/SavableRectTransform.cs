//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using Newtonsoft.Json;
using UnityEngine;

namespace Esper.ESave.SavableObjects
{
    public class SavableRectTransform : SavableTransform
    {
        /// <summary>
        /// The anchored position as a savable vector.
        /// </summary>
        public SavableVector anchoredPosition;

        /// <summary>
        /// The 3D anchored position as a savable vector.
        /// </summary>
        public SavableVector anchoredPosition3D;

        /// <summary>
        /// The size delta as a savable vector.
        /// </summary>
        public SavableVector sizeDelta;

        /// <summary>
        /// The pivot as a savable vector.
        /// </summary>
        public SavableVector pivot;

        /// <summary>
        /// The anchor min as a savable vector.
        /// </summary>
        public SavableVector anchorMin;

        /// <summary>
        /// The anchor max as a savable vector.
        /// </summary>
        public SavableVector anchorMax;

        /// <summary>
        /// The offset min as a savable vector.
        /// </summary>
        public SavableVector offsetMin;

        /// <summary>
        /// The offset max as a savable vector.
        /// </summary>
        public SavableVector offsetMax;

        /// <summary>
        /// The position of the pivot of this RectTransform relative to the anchor reference point.
        /// </summary>
        [JsonIgnore]
        public Vector2 AnchoredPosition { get => anchoredPosition.vector2Value; }

        /// <summary>
        /// The 3D position of the pivot of this RectTransform relative to the anchor reference point.
        /// </summary>
        [JsonIgnore]
        public Vector3 AnchoredPosition3D { get => anchoredPosition3D.vector3Value; }

        /// <summary>
        /// The size of this RectTransform relative to the distances between the anchors.
        /// </summary>
        [JsonIgnore]
        public Vector2 SizeDelta { get => sizeDelta.vector2Value; }

        /// <summary>
        /// The normalized position in this RectTransform that it rotates around.
        /// </summary>
        [JsonIgnore]
        public Vector2 Pivot { get => pivot.vector2Value; }

        /// <summary>
        /// The normalized position in the parent RectTransform that the lower left corner is anchored to.
        /// </summary>
        [JsonIgnore]
        public Vector2 AnchorMin { get => anchorMin.vector2Value; }

        /// <summary>
        /// The normalized position in the parent RectTransform that the upper right corner is anchored to.
        /// </summary>
        [JsonIgnore]
        public Vector2 AnchorMax { get => anchorMax.vector2Value; }

        /// <summary>
        /// The offset of the lower left corner of the rectangle relative to the lower left anchor.
        /// </summary>
        [JsonIgnore]
        public Vector2 OffsetMin { get => offsetMin.vector2Value; }

        /// <summary>
        /// The offset of the upper right corner of the rectangle relative to the upper right anchor.
        /// </summary>
        [JsonIgnore]
        public Vector2 OffsetMax { get => offsetMax.vector2Value; }

        /// <summary>
        /// Default constructor.
        /// </summary>
        public SavableRectTransform()
        {

        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="rectTransform">The RectTransform.</param>
        public SavableRectTransform(RectTransform rectTransform) : base(rectTransform)
        {
            anchoredPosition = rectTransform.anchoredPosition.ToSavable();
            anchoredPosition3D = rectTransform.anchoredPosition3D.ToSavable();
            sizeDelta = rectTransform.sizeDelta.ToSavable();
            pivot = rectTransform.pivot.ToSavable();
            anchorMin = rectTransform.anchorMin.ToSavable();
            anchorMax = rectTransform.anchorMax.ToSavable();
            offsetMin = rectTransform.offsetMin.ToSavable();
            offsetMax = rectTransform.offsetMax.ToSavable();
        }

        public static implicit operator SavableRectTransform(RectTransform t)
        {
            return new SavableRectTransform(t);
        }
    }
}