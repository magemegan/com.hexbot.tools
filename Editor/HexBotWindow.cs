using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace HexBot.Editor
{
    public class HexBotWindow : EditorWindow
    {
        private NetworkDashboard dashboard;

        private double nextRefresh;

        [MenuItem("Window/HexBot Tools/Dashboard")]
        public static void ShowWindow()
        {
            HexBotWindow window =
                GetWindow<HexBotWindow>();

            window.titleContent =
                new GUIContent("HexBot Tools");
        }

        private void Update()
        {
            UpdateDashboard();
        }

        private void UpdateDashboard()
        {
            HexBotManager manager =
                Object.FindFirstObjectByType<HexBotManager>();

            if (dashboard != null)
            {
                dashboard.Refresh(manager);
            }
        }

        public void CreateGUI()
        {
            string packagePath =
                "Packages/com.HexBot.tools/Editor/";

            VisualTreeAsset layout =
                AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
                    packagePath + "HexBotWindow.uxml"
                );

            StyleSheet styles =
                AssetDatabase.LoadAssetAtPath<StyleSheet>(
                    packagePath + "HexBotWindow.uss"
                );

            if (layout == null || styles == null)
            {
                rootVisualElement.Add(
                    new Label("Could not load HexBot UI files.")
                );

                return;
            }

            layout.CloneTree(rootVisualElement);
            rootVisualElement.styleSheets.Add(styles);

            dashboard =
                new NetworkDashboard(rootVisualElement);

            EditorApplication.update += RefreshDashboard;
        }

        private void RefreshDashboard()
        {
            if (EditorApplication.timeSinceStartup < nextRefresh)
                return;

            nextRefresh =
                EditorApplication.timeSinceStartup + 1.0;

            HexBotManager manager =
                Object.FindFirstObjectByType<HexBotManager>();

            dashboard?.Refresh(manager);
        }

        private void OnDisable()
        {
            EditorApplication.update -= RefreshDashboard;
        }
    }
}
