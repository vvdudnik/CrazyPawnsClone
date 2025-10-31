using Toolbox.ToolData;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Editor
{
    [CustomEditor(typeof(CopyTransformTool))]
    public class TransformCopyToolEditor : UnityEditor.Editor
    {
        CopyTransformTool Target => (CopyTransformTool)target;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            if (GUILayout.Button("Copy"))
            {
                Copy();
            }
        }

        private void Copy()
        {
            var copyFrom = Target.transform.Find(Target.CopyFrom);
            var copyTo = Target.transform.Find(Target.CopyTo);
            Clone(copyFrom, copyTo);
            CopyChildLevel(copyFrom,copyTo);

        }

        private void CopyChildLevel(Transform source,Transform t)
        {
            foreach (Transform child in t)
            {
                var childName = child.name;
                var childSource = source.Find(childName);
                CopyChildLevel(childSource, child );
            }
            Clone(source, t);
        }
        private void Clone(Transform from, Transform to)
        {
            to.localPosition = from.localPosition;
            to.localEulerAngles = from.localEulerAngles;
            to.localScale = from.localScale;
        }
    }
}