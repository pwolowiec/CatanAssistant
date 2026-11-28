using UnityEditor;
using Utilities;

namespace Editor
{
	[CustomEditor(typeof(Progressor))]
	public class ProgressorEditor : UnityEditor.Editor
	{
		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();
			
			var progressor = (Progressor) target;

			progressor.TheValue = EditorGUILayout.Slider("Value", progressor.TheValue, 0.0f, 1.0f);
		}
	}
}
