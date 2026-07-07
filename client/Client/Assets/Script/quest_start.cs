using System.Runtime.InteropServices;
using UnityEngine;
using System.IO;
using NUnit.Framework;

public class quest_start : MonoBehaviour
{
    private string username = "";
    private System.Collections.Generic.List<string> lines;
    private save_data sData;
    public ChatManager chatManager;

    void Start()
    {
        FolderJsonLoader.LoadStructure(
        $"{Path.Combine(Application.streamingAssetsPath, "computer", "folder_tree.json")}",
        "/Users/jeongwoo/Documents/_TEST"
        );

        chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "asd.txt"));
        // chatManager.PlayChatByIndex(0);
        // chatManager.PlayChatByIndex(1);
        for (int i = 0; i < chatManager.chatList.Count; i++)
        {
            chatManager.PlayChatByIndex(i);
        }
        // chatManager.PlayCustomChat("Welcome to the game!", 2.0f, 1, 0);

        sData = GameObject.Find("destory")?.GetComponent<save_data>();
        if (sData == null)
        {
            Debug.LogError("save_data 컴포넌트를 찾을 수 없습니다.");
        }
        else
        {
            username = sData.USERNAME;
            OpenFile();
            Debug.Log("File Lines Count: " + lines.Count);
            for (int i = 0; i < lines.Count; i++)
            {
                Debug.Log("Line " + (i + 1) + ": " + lines[i]);
                if (lines.Count > 0)
                {
                    if (lines[0] == "0")
                    {
                        Debug.Log("Tutorial Start");
                    }
                }
            }
        }
    }

    private void OpenFile()
    {
        // 로컬 세이브 폴더 경로
        string dir = Application.persistentDataPath;

        // 파일 이름: savedID.txt
        string saveDirectory = Path.Combine(dir, "save_data");
        string path = Path.Combine(saveDirectory, username + ".txt");
        // 파일 읽기
        if (File.Exists(path))
        {
            string[] linesArray = File.ReadAllLines(path);
            lines = new System.Collections.Generic.List<string>(linesArray);
        }
    }
}
