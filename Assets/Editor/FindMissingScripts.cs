using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

public class FindMissingScripts
{
    [MenuItem("Tools/Find Missing Scripts")]
    public static void FindMissing()
    {
        Scene scene = SceneManager.GetActiveScene();

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            CheckObject(root);
        }
    }

    private static void CheckObject(GameObject obj)
    {
        int missing = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(obj);

        if (missing > 0)
        {
            Debug.LogWarning(
                $"Missing script on: {GetPath(obj.transform)}",
                obj
            );
        }

        foreach (Transform child in obj.transform)
        {
            CheckObject(child.gameObject);
        }
    }

    private static string GetPath(Transform t)
    {
        string path = t.name;

        while (t.parent != null)
        {
            t = t.parent;
            path = t.name + "/" + path;
        }

        return path;
    }
}