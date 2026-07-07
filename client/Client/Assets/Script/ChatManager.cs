using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.IO;
using Unity.VisualScripting;

public class ChatManager : MonoBehaviour
{
    public GameObject[] chatPrefabs;   
    public Transform chatParent;
    public Transform chatPosition; 

    [System.Serializable]
    public class ChatEntry
    {
        public string text;
        public float delay;
        public int type;
        public float height; 
    }

    public List<ChatEntry> chatList = new List<ChatEntry>();

    // 외부 경로에서 txt 읽기
    public void LoadFromPath(string filePath)
    {
        chatList.Clear();
        if (!File.Exists(filePath)) return;

        string[] lines = File.ReadAllLines(filePath);

        foreach (var rawLine in lines)
        {
            string line = rawLine.Trim();
            if (string.IsNullOrEmpty(line)) continue;

            string[] parts = line.Split(',');
            if (parts.Length < 3) continue;

            string text = parts[0].Trim();

            if (!float.TryParse(parts[1].Trim(), out float delay)) continue;
            if (!int.TryParse(parts[2].Trim(), out int type)) continue;

            float height = 0f;
            if (parts.Length >= 4)
            {
                float.TryParse(parts[3].Trim(), out height);
            }

            chatList.Add(new ChatEntry
            {
                text = text,
                delay = delay,
                type = type,
                height = height
            });
        }
    }


    public void PlayChatByIndex(int idx)
    {
        if (idx < 0 || idx >= chatList.Count) return;
        StartCoroutine(SpawnChat(chatList[idx], idx));
    }

    IEnumerator SpawnChat(ChatEntry entry, int idx)
    {
        yield return new WaitForSeconds(entry.delay);

        int t = entry.type;
        if (t < 0 || t >= chatPrefabs.Length)
        {
            Debug.LogWarning("잘못된 타입: " + t);
            yield break;
        }

        var obj = Instantiate(chatPrefabs[t], chatPosition);
        obj.name = $"chat_{idx}";
        obj.SetActive(true);

        // 텍스트 설정
        TMP_Text tt = obj.GetComponentInChildren<TMP_Text>();
        if (tt != null) tt.text = entry.text;

        // chat(타입)_x 오브젝트 높이 설정
        string childName = $"chat{entry.type}_x";
        Transform target = obj.transform.Find(childName);
        if (target != null)
        {
            RectTransform rt = target.GetComponent<RectTransform>();
            if (rt != null)
            {
                var size = rt.sizeDelta;
                size.y = entry.height;   // txt에서 받은 높이
                // obj의 높이도 같이 조정
                var objRt = obj.GetComponent<RectTransform>();
                objRt.sizeDelta = size;
                rt.sizeDelta = size;
            }
            else
            {
                Debug.LogWarning("RectTransform 없음: " + childName);
            }
        }
        else
        {
            Debug.LogWarning("자식 오브젝트를 못 찾음: " + childName);
        }
    }

    public void PlayCustomChat(string text, float delay, int number, int type = 0)
    {
        StartCoroutine(SpawnCustomChat(text, delay, number, type));
    }

    IEnumerator SpawnCustomChat(string text, float delay, int number, int type = 0)
    {
        yield return new WaitForSeconds(delay);

        var obj = Instantiate(chatPrefabs[type], chatPosition);
        obj.name = $"chat_{number}";

        TMP_Text t = obj.GetComponentInChildren<TMP_Text>();
        if (t != null) t.text = text;
        obj.SetActive(true);
    }
}
