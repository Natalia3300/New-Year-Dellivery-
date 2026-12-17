#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

namespace BlueprintParadox.EventIcons.WelcomeWindow
{
    public class WelcomeWindow : EditorWindow
    {
        private const string HideKey = "BlueprintParadox.EventIcons.WelcomeWindow.Hidden";
        private const string VersionKey = "BlueprintParadox.EventIcons.WelcomeWindow.LastVersion";
        private const string SettingsPath = "Assets/FREE Holiday & Event Icons/EventIconsWelcomeWindow/Scriptables/EventIcons_WelcomeWindowSettings.asset";

        private static WelcomeWindowSettings settings;
        private Vector2 rightScroll;

        private Dictionary<AssetInfo, int> previewIndices = new();
        private double lastPreviewTime;
        private bool updateRegistered;

        private const double PreviewInterval = 2.0f;
        private const float CardWidth = 370f;
        private const float CardHeight = 320f;

        private static GUIStyle starStyle;
        private GUIStyle StarStyle
        {
            get
            {
                if (starStyle == null)
                {
                    starStyle = new GUIStyle(EditorStyles.label)
                    {
                        fontSize = 15,
                        alignment = TextAnchor.MiddleLeft,
                        normal = { textColor = Color.yellow }
                    };
                }
                return starStyle;
            }
        }
        private static GUIStyle headerStyle;
        private GUIStyle HeaderStyle
        {
            get
            {
                if (headerStyle == null)
                {
                    headerStyle = new GUIStyle(EditorStyles.label)
                    {
                        fontSize = 30,
                        fontStyle = FontStyle.Bold,
                        alignment = TextAnchor.MiddleLeft,
                        richText = true,
                        normal = { textColor = Color.white },
                    };
                }

                return headerStyle;
            }
        }

        [MenuItem("Tools/Blueprint Paradox/EventIcons/Support")]
        public static void OpenFromMenu()
        {
            ShowWindow();
        }

        public static void ShowWindow()
        {
            var w = GetWindow<WelcomeWindow>("EventIcons – Welcome");
            w.minSize = new Vector2(1070, 520);
            w.maxSize = new Vector2(1070, 520);
            w.Show();
        }

        private void OnEnable()
        {
            settings = LoadSettingsStatic();
            lastPreviewTime = EditorApplication.timeSinceStartup;

            if (!updateRegistered)
            {
                EditorApplication.update += UpdatePreviews;
                updateRegistered = true;
            }
        }

        private void OnDisable()
        {
            if (updateRegistered)
            {
                EditorApplication.update -= UpdatePreviews;
                updateRegistered = false;
            }
        }

        private void OnGUI()
        {
            if (settings == null)
            {
                EditorGUILayout.HelpBox("WelcomeWindowSettings not found.", MessageType.Error);
                return;
            }

            EditorGUILayout.BeginHorizontal();
            DrawLeft();
            DrawRight();
            EditorGUILayout.EndHorizontal();
        }

        // ---------------- LEFT ----------------

        private void DrawLeft()
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(360));
            GUILayout.Space(10);

            #region asset icon 
            if (settings.AssetIcon)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(settings.AssetIcon.texture, GUILayout.Width(settings.IconSize.x), GUILayout.Height(settings.IconSize.y));
                GUILayout.Label(settings.HeaderText.Replace("[AssetName]", settings.AssetName), HeaderStyle);
                GUILayout.EndHorizontal();
                //GUILayout.FlexibleSpace(); // Push everything to the center vertically
            }
            #endregion

            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(2));
            GUILayout.Space(10);

            #region feedback 
            GUILayout.Label(settings.FeedbackText.Replace("[AssetName]", settings.AssetName), new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                wordWrap = true,
                alignment = TextAnchor.UpperCenter,
                richText = true,
            }, GUILayout.MaxWidth(400));

            GUILayout.Space(10);
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            GUILayout.BeginVertical();
            if (GUILayout.Button("Please Leave a Review", GUILayout.Width(200), GUILayout.Height(30)))
            {
                Application.OpenURL(settings.AssetStoreLink);
            }
            GUILayout.EndVertical();
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
            #endregion

            GUILayout.Space(20);
            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(2));

            #region description 
            GUILayout.Label(settings.AssetDescription, new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                wordWrap = true,
                alignment = TextAnchor.UpperCenter,
                richText = true,
            }, GUILayout.MaxWidth(400));
            #endregion
            
            #region btns
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            GUILayout.BeginVertical();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Documentation", GUILayout.Width(243), GUILayout.Height(30)))
            {
                Application.OpenURL(settings.DocumentationLink);
            }
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Support", GUILayout.Width(120), GUILayout.Height(30)))
            {
                Application.OpenURL(settings.DiscordLink);
            }
            if (GUILayout.Button("Changelog v" + settings.Version, GUILayout.Width(120), GUILayout.Height(30)))
            {
                Application.OpenURL(settings.ChangelogLink);
            }
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
            #endregion
            

            GUILayout.FlexibleSpace();

            bool hidden = EditorPrefs.GetBool(HideKey, false);
            bool toggle = GUILayout.Toggle(hidden, "Do not show again");
            if (toggle != hidden)
                EditorPrefs.SetBool(HideKey, toggle);

            #region made by
            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(2));

            GUILayout.Label("Made by Blueprint Paradox", new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                wordWrap = true,
                alignment = TextAnchor.UpperCenter,
                richText = true,
            }, GUILayout.MaxWidth(400));
            #endregion


            EditorGUILayout.EndVertical();
        }

        // ---------------- RIGHT ----------------

        private void DrawRight()
        {
            EditorGUILayout.BeginVertical();
            rightScroll = EditorGUILayout.BeginScrollView(rightScroll);

            foreach (var group in settings.AssetGroups)
            {
                GUILayout.Label(group.GroupName, EditorStyles.boldLabel);
                GUILayout.Space(5);

                int i = 0;
                while (i < group.Assets.Count)
                {
                    EditorGUILayout.BeginHorizontal();
                    for (int c = 0; c < 3 && i < group.Assets.Count; c++, i++)
                    {
                        DrawAssetCard(group.Assets[i]);
                        GUILayout.Space(10);
                    }
                    EditorGUILayout.EndHorizontal();
                    GUILayout.Space(10);
                }
            }

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        private void DrawAssetCard(AssetInfo asset)
        {
            Rect cardRect = GUILayoutUtility.GetRect(
                CardWidth,
                CardHeight,
                GUILayout.ExpandWidth(false)
            );

            // Background
            GUI.Box(cardRect, GUIContent.none);

            // Hover
            if (cardRect.Contains(Event.current.mousePosition))
            {
                EditorGUI.DrawRect(cardRect, new Color(1f, 1f, 1f, 0.04f));
                EditorGUIUtility.AddCursorRect(cardRect, MouseCursor.Link);
            }

            // Click (whole card)
            if (GUI.Button(cardRect, GUIContent.none, GUIStyle.none))
            {
                Application.OpenURL(
                    AffiliateLinkBuilder.Build(asset.AssetStoreURL, asset.Name, settings.AssetName)
                );
            }

            float padding = 8f;
            float y = cardRect.y + padding;
            float contentWidth = cardRect.width - padding * 2;

            // ---------- IMAGE ----------
            Rect imageRect = new Rect(
                cardRect.x + padding,
                y,
                contentWidth,
                210f
            );

            if (asset.PreviewSprites != null && asset.PreviewSprites.Count > 0)
            {
                int index = previewIndices.TryGetValue(asset, out int i) ? i : 0;
                Texture tex = asset.PreviewSprites[index].texture;

                if (tex != null)
                {
                    GUI.DrawTexture(
                        imageRect,
                        tex,
                        ScaleMode.ScaleToFit,
                        true
                    );
                }
            }

            y += 210f + 6f;

            // ---------- NAME ----------
            Rect nameRect = new Rect(
                cardRect.x + padding,
                y,
                contentWidth,
                20f
            );
            GUI.Label(nameRect, asset.Name, EditorStyles.boldLabel);

            y += 20f;

            // ---------- DESCRIPTION ----------
            Rect descRect = new Rect(
                cardRect.x + padding,
                y,
                contentWidth,
                29f
            );
            GUI.Label(
                descRect,
                Truncate(asset.Description, 180),
                EditorStyles.wordWrappedMiniLabel
            );

            y += 29f + 4f;

            // ---------- STARS ----------
            Rect starsRect = new Rect(
                cardRect.x + padding,
                y,
                contentWidth,
                16f
            );
            GUI.Label(starsRect, GetStars(asset.StarRating), StarStyle);

            y += 20f + 4f;
            Rect downloadRect = new Rect(
                cardRect.x + padding,
                y,
                contentWidth,
                16f
            );
            GUI.Label(downloadRect, "Click to Download", EditorStyles.centeredGreyMiniLabel);
        }

        // ---------------- PREVIEWS ----------------

        private void UpdatePreviews()
        {
            if (settings == null) return;
            if (EditorApplication.timeSinceStartup - lastPreviewTime < PreviewInterval) return;

            lastPreviewTime = EditorApplication.timeSinceStartup;
            bool changed = false;

            foreach (var g in settings.AssetGroups)
            foreach (var a in g.Assets)
            {
                if (a.PreviewSprites.Count <= 1) continue;

                previewIndices[a] =
                    (previewIndices.TryGetValue(a, out int i) ? i + 1 : 0)
                    % a.PreviewSprites.Count;

                changed = true;
            }

            if (changed) Repaint();
        }

        // ---------------- HELPERS ----------------

        private void DrawLink(string label, string url)
        {
            if (!string.IsNullOrEmpty(url) &&
                GUILayout.Button(label, GUILayout.Height(28)))
            {
                Application.OpenURL(url);
            }
        }

        private static string GetStars(int rating)
        {
            rating = Mathf.Clamp(rating, 0, 5);
            return new string('★', rating) + new string('☆', 5 - rating);
        }

        private static string Truncate(string t, int len)
        {
            if (string.IsNullOrEmpty(t)) return "";
            return t.Length > len ? t[..len] + "..." : t;
        }

        public static WelcomeWindowSettings LoadSettingsStatic()
        {
            //string[] g = AssetDatabase.FindAssets("t:WelcomeWindowSettings");
            //if (g.Length == 0) return null;
            //return AssetDatabase.LoadAssetAtPath<WelcomeWindowSettings>(
            //    AssetDatabase.GUIDToAssetPath(g[0]));

            if (settings != null)
                return settings;

            settings = AssetDatabase.LoadAssetAtPath<WelcomeWindowSettings>(SettingsPath);
            return settings;
        }
    }
}
#endif