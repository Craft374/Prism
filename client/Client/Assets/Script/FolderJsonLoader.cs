using System.IO;
using UnityEngine;
using SimpleJSON;

public class FolderJsonLoader : MonoBehaviour
{
    public string jsonFilePath;     // JSON 파일 경로
    public string targetBasePath;   // 생성할 베이스 경로

    public static void LoadStructure(string jsonPath, string basePath)

    {
        if (!File.Exists(jsonPath))
        {
            Debug.LogError($"JSON 파일 없음: {jsonPath}");
            return;
        }

        string json = File.ReadAllText(jsonPath);
        JSONNode root = JSON.Parse(json);

        if (root == null)
        {
            Debug.LogError("JSON 파싱 실패");
            return;
        }

        CreateStructure(basePath, root);
        Debug.Log("폴더/파일 생성 완료");
    }


    static void CreateStructure(string basePath, JSONNode node)
    {
        string name = node["name"];
        string type = node["type"];
        string current = Path.Combine(basePath, name);

        if (type == "folder")
        {
            Directory.CreateDirectory(current);

            JSONArray children = node["children"].AsArray;
            if (children != null)
            {
                foreach (JSONNode child in children)
                {
                    CreateStructure(current, child);
                }
            }
        }
        else if (type == "file")
        {
            string content = node["content"];
            CreateFile(current, content);
        }
    }

    static void CreateFile(string path, string content)
    {
        if (Directory.Exists(path)) return;

        string dir = Path.GetDirectoryName(path);
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(path, content ?? "");
    }
}
