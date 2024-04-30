using UnityEditor;
using UnityEngine.UI;

namespace Nobi.UiRoundedCorners.Editor {
    [CustomEditor(typeof(ImageWithIndependentRoundedCorners1))]
    public class ImageWithIndependentRoundedCornersInspector1 : UnityEditor.Editor {
        private ImageWithIndependentRoundedCorners1 script;

        private void OnEnable() {
            script = (ImageWithIndependentRoundedCorners1)target;
        }

        public override void OnInspectorGUI() {
            base.OnInspectorGUI();

            if (!script.TryGetComponent<MaskableGraphic>(out var _)) {
                EditorGUILayout.HelpBox("This script requires an MaskableGraphic (Image or RawImage) component on the same gameobject", MessageType.Warning);
            }
        }
    }
}
