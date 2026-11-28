using UnityEditor;
using Players;

namespace Editor
{
    [CustomEditor(typeof(PlayerInfo))]
    public class PlayerInfoEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            var info = (PlayerInfo) target;

            info.ThePlayer = (Player) EditorGUILayout.ObjectField("ThePlayer", info.ThePlayer, typeof(Player), true);
            
            EditorUtility.SetDirty(target);
        }
    }
}
