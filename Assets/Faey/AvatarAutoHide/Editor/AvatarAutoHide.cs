using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Faey.AvatarAutoHide
{
    [InitializeOnLoad]
    internal static class AvatarAutoHide
    {
        // SETTINGS - edit these, save, then drop a new avatar into the scene.
        // 0 = direct children, 1 = through grandchildren, -1 = all levels.
        private static readonly int MaxDepth = 0;

        private static readonly string[] NamesToHide =
        {
            "SPS",
            "Manuka_underwear_stocking",
        };

        private static readonly bool IgnoreCase = true;
        private static readonly bool PartialMatch = false;
        private static readonly bool HideChildren = true;
        private static readonly bool EnableLogging = false;

        // Find the SDK type once so this file also compiles without the SDK.
        private static readonly Type DescriptorType;

        static AvatarAutoHide()
        {
            foreach (var type in TypeCache.GetTypesDerivedFrom<MonoBehaviour>())
            {
                if (type.FullName != "VRC.SDK3.Avatars.Components.VRCAvatarDescriptor")
                    continue;

                DescriptorType = type;
                ObjectChangeEvents.changesPublished += OnChanges;
                break;
            }
        }

        private static bool CanRun()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode &&
                   PrefabStageUtility.GetCurrentPrefabStage() == null;
        }

        private static void OnChanges(ref ObjectChangeEventStream stream)
        {
            if (!CanRun()) return;

            for (int i = 0; i < stream.length; i++)
            {
                if (stream.GetEventType(i) != ObjectChangeKind.CreateGameObjectHierarchy)
                    continue;

                stream.GetCreateGameObjectHierarchyEvent(i, out var created);
                var root = EditorUtility.InstanceIDToObject(created.instanceId) as GameObject;
                if (root == null || !root.GetComponent(DescriptorType)) continue;

                // Let Unity finish creating the hierarchy before changing visibility.
                EditorApplication.delayCall += () => ProcessAvatar(root);
            }
        }

        private static void ProcessAvatar(GameObject root)
        {
            if (!CanRun() || root == null || !root.scene.IsValid() ||
                !root.scene.isLoaded || EditorSceneManager.IsPreviewScene(root.scene) ||
                !root.GetComponent(DescriptorType)) return;

            Search(root.transform, 0);
        }

        private static void Search(Transform parent, int depth)
        {
            foreach (Transform child in parent)
            {
                if (Matches(child.name))
                {
                    SceneVisibilityManager.instance.Hide(child.gameObject, HideChildren);
                    if (EnableLogging)
                        Debug.Log($"[Avatar Auto Hide] Hidden {child.name} at depth {depth}", child);
                    if (HideChildren) continue;
                }

                if (MaxDepth == -1 || depth < MaxDepth)
                    Search(child, depth + 1);
            }
        }

        private static bool Matches(string name)
        {
            var comparison = IgnoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            foreach (var target in NamesToHide)
            {
                if (string.IsNullOrWhiteSpace(target)) continue;
                if (PartialMatch ? name.IndexOf(target, comparison) >= 0
                                 : string.Equals(name, target, comparison))
                    return true;
            }
            return false;
        }
    }
}
