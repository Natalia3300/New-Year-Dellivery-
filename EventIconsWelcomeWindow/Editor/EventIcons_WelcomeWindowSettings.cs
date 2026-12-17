using UnityEngine;
using System.Collections.Generic;

namespace BlueprintParadox.EventIcons.WelcomeWindow
{
    [CreateAssetMenu(
        fileName = "EventIcons_WelcomeWindowSettings",
        menuName = "Blueprint Paradox/Welcome Window/EventIcons Settings")]
    public class WelcomeWindowSettings : ScriptableObject
    {
        [Header("Identity")]
        public string AssetName;
        public string Version;

        [Header("Left Text")]
        public string HeaderText;
        [TextArea] public string AssetDescription;
        [TextArea] public string FeedbackText;

        [Header("Icon")]
        public Sprite AssetIcon;
        public Vector2 IconSize = new(96, 96);

        [Header("Links")]
        public string DocumentationLink;
        public string ChangelogLink;
        public string DiscordLink;
        public string AssetStoreLink;

        [Header("Other Assets")]
        public List<AssetGroup> AssetGroups = new();

        [ContextMenu("Set Defaults")]
        private void SetDefaults()
        {
            HeaderText = string.Format("Welcome to<br>[AssetName]");
            AssetDescription = string.Format("If you have any questions, suggestions, or need help, feel free to reach out using the links below.");
            FeedbackText = string.Format("<size=18><b>Thank you for your support! 🎉</size></b><br>Hello! Please consider leaving a <b>Review</b>.Your feedback helps me continue improving and supporting this tool.");

            DiscordLink = string.Format("https://discord.com/invite/Vrv7cqPJwz");
        }
    }

    [System.Serializable]
    public class AssetGroup
    {
        public string GroupName;
        public List<AssetInfo> Assets = new();
    }

    [System.Serializable]
    public class AssetInfo
    {
        public string Name;
        [TextArea] public string Description;
        public List<Sprite> PreviewSprites = new();
        [Range(0, 5)] public int StarRating;
        public string AssetStoreURL;
    }

    public static class AffiliateLinkBuilder
    {
        private const string CamRef = "1101l4h3BC";

        public static string Build(string url, string clickedAssetName, string assetNameOfWelcomeWindow)
        {
            if (string.IsNullOrEmpty(url)) return "";

            if (url.StartsWith("https://"))
                url = url.Substring(8);

            return
                $"https://prf.hn/click/" +
                $"camref:{CamRef}" +
                $"/pubref:welcomewindow" + $"_in_{assetNameOfWelcomeWindow}" +
                $"/ar:{clickedAssetName}" +
                $"/destination:https://{url}";
        }
    }

}
