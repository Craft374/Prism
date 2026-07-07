using UnityEngine;
using UnityEngine.UI;
using SysDiag = System.Diagnostics;
using System.IO;

public class OpenFinder : MonoBehaviour
{
    public Button openFinderButton;

    void Start()
    {
        Debug.Log(Application.platform.ToString());

        openFinderButton = GetComponent<Button>();
        openFinderButton.onClick.AddListener(OpenDownloads);
                string path = "/Users/jeongwoo/Downloads";

        if (Directory.Exists(path))
        {
            string[] files = Directory.GetFiles(path);
            string[] dirs = Directory.GetDirectories(path);

            Debug.Log("Directories:");
            foreach (var d in dirs)
                Debug.Log(d);

            Debug.Log("Files:");
            foreach (var f in files)
                Debug.Log(f);
        }
        else
        {
            Debug.Log("Path does not exist.");
        }
    }

    public void OpenDownloads()
    {

        if (Application.platform == RuntimePlatform.WindowsPlayer ||
            Application.platform == RuntimePlatform.WindowsEditor)
        {
            SysDiag.Process.Start("explorer.exe", @"C:\Users\jeongwoo\Downloads");
        }
        else if (Application.platform == RuntimePlatform.OSXPlayer ||
                 Application.platform == RuntimePlatform.OSXEditor)
        {
            SysDiag.Process.Start("open", "/Users/jeongwoo/Downloads");
        }
        else
        {
            Debug.Log("This platform is not supported.");
        }
    }
}
