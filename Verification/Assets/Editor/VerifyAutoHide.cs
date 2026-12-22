using UnityEditor;
using UnityEngine;
using VRC.SDK3.Avatars.Components;

public static class VerifyAutoHide
{
    static GameObject avatar, other, prefab;
    static int frame;
    static GameObject Add(GameObject parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform);
        return go;
    }

    static GameObject Drop()
    {
        Undo.IncrementCurrentGroup();
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        Undo.RegisterCreatedObjectUndo(go, "Drop");
        Undo.FlushUndoRecordObjects();
        Undo.IncrementCurrentGroup();
        return go;
    }

    public static void Run()
    {
        ObjectChangeEvents.changesPublished += (ref ObjectChangeEventStream stream) => {
            for(int i=0;i<stream.length;i++) Debug.Log("EventFrame " + frame + " " + stream.GetEventType(i));
        };
        var source = new GameObject("Test");
        source.AddComponent<VRCAvatarDescriptor>();
        Add(Add(source, "sps"), "child");
        Add(source, "Manuka_underwear_stocking");
        Add(Add(source,"Nested"),"SPS");
        Add(source,"SPS_other");
        prefab = PrefabUtility.SaveAsPrefabAsset(source,"Assets/Test.prefab");
        Object.DestroyImmediate(source);
        other = new GameObject("Ordinary");
        Add(other,"SPS");
        Undo.RegisterCreatedObjectUndo(other, "Ordinary");
        avatar = Drop();
        EditorApplication.update += Check;
    }

    static void Expect(GameObject root, string path, bool hidden)
    {
        var go = root.transform.Find(path).gameObject;
        if (!go.activeSelf || SceneVisibilityManager.instance.IsHidden(go) != hidden)
            throw new System.Exception("Unexpected visibility " + root.name + "/" + path);
    }

    static void Check()
    {
        try
        {
            if (++frame == 15)
            {
                Expect(avatar,"sps",true);
                Expect(avatar,"sps/child",true);
                Expect(avatar,"Manuka_underwear_stocking",true);
                Expect(avatar,"Nested/SPS",false);
                Expect(avatar,"SPS_other",false);
                Expect(other,"SPS",false);
                SceneVisibilityManager.instance.Show(avatar.transform.Find("sps").gameObject,true);
                Undo.RecordObject(avatar,"Rename");
                avatar.name = "Original";
                other = Drop();
            }
            if (frame == 100)
            {
                Expect(avatar,"sps",false);
                Expect(other,"sps",true);
                Debug.Log("PASS AutoHide");
                EditorApplication.Exit(0);
            }
        }
        catch (System.Exception ex) { Debug.LogException(ex); EditorApplication.Exit(1); }
    }
}
