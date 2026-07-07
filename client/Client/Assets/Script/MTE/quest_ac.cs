using UnityEngine;
using System.IO;
using System.Runtime.InteropServices;
using NUnit.Framework;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;
using System.Text;
using System;
using UnityEngine.Networking;
using UnityEngine.Audio;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class quest_ac : MonoBehaviour
{
    private string username = "";
    private System.Collections.Generic.List<string> lines;
    private save_data sData; 
    private Button gogo;
    private Button end;
    private Button obj0;
    private Button obj1;
    private Button obj2;
    private Button obj3;
    private Button obj4;
    private Button obj5;
    private Button obj6;
    public ChatManager chatManager;
    private GameObject complete_msg;
    private GameObject fail_msg;

    private TMP_InputField inin;

    private bool chat_playing = false;
    private bool chat_on = false;

    private string prismPath;
    private string documents;
    public web_account web;
    private AudioSource music;

    private Button logout_btn;

    void Start()
    {

        music = GameObject.Find("MP3").GetComponent<AudioSource>();
        // music.Stop();
        // StartCoroutine(music_swap("DONTHOLDBACK.mp3"));
        DontDestroyOnLoad(music);
        obj0 = GameObject.Find("0").GetComponent<Button>();
        obj0.gameObject.SetActive(false);
        obj1 = GameObject.Find("1").GetComponent<Button>();
        obj1.gameObject.SetActive(false);
        obj2 = GameObject.Find("2").GetComponent<Button>();
        obj2.gameObject.SetActive(false);
        obj3 = GameObject.Find("3").GetComponent<Button>();
        obj3.gameObject.SetActive(false);
        obj4 = GameObject.Find("4").GetComponent<Button>();
        obj4.gameObject.SetActive(false);
        obj5 = GameObject.Find("5").GetComponent<Button>();
        obj5.gameObject.SetActive(false);
        obj6 = GameObject.Find("6").GetComponent<Button>();
        obj6.gameObject.SetActive(false);

        inin = GameObject.Find("inin").GetComponent<TMP_InputField>();

        gogo = GameObject.Find("gogo").GetComponent<Button>();
        gogo.gameObject.SetActive(false);
        end = GameObject.Find("end").GetComponent<Button>();
        end.onClick.AddListener(end_btn);

        complete_msg = GameObject.Find("complete_msg");
        complete_msg.SetActive(false);

        fail_msg = GameObject.Find("fail_msg");
        fail_msg.SetActive(false);
        sData = GameObject.Find("destory")?.GetComponent<save_data>();
        DontDestroyOnLoad(sData);
        logout_btn = GameObject.Find("logout_btn").GetComponent<Button>();
        logout_btn.onClick.AddListener(() =>
        {
            sData.chatting = false;
            chat_playing = false;
            chat_on = false;
            // destroy 파괴
            Destroy(sData.gameObject); 
            Destroy(music.gameObject);
            SceneManager.LoadScene("first");
        });

        if (sData == null)
        {
            Debug.LogError("save_data 컴포넌트를 찾을 수 없습니다.");
            username = "default_user"; // 기본 사용자 이름 설정
            chat_playing = false;
            // chat_playing = true;
        }
        else
        {
            username = sData.USERNAME;
            chat_playing = sData.chatting;
            if (chat_playing == true)
            {
                Debug.Log("이전 채팅 진행중");
            }
        }
        OpenFile();
        Debug.Log("File Lines Count: " + lines.Count);
        for (int i = 0; i < lines.Count; i++)
        {
            Debug.Log("Line " + (i + 1) + ": " + lines[i]);
            if (lines.Count > 0)
            {
                switch (int.Parse(lines[0]))
                {
                    case 0:
                        obj0.gameObject.SetActive(true);
                        obj0.onClick.AddListener(Tutorial);
                        break;
                    case 1:
                        obj1.gameObject.SetActive(true);
                        obj1.onClick.AddListener(Q1);
                        break;
                    case 2:
                        obj2.gameObject.SetActive(true);
                        obj2.onClick.AddListener(Q2);
                        break;
                    case 3:
                        obj3.gameObject.SetActive(true);
                        obj3.onClick.AddListener(Q3);
                        break;
                    case 4:
                        obj4.gameObject.SetActive(true);
                        obj4.onClick.AddListener(Q4);
                        break;
                    case 5:
                        obj5.gameObject.SetActive(true);
                        obj5.onClick.AddListener(Q5);
                        break;
                    case 6:
                        obj6.gameObject.SetActive(true);
                        obj6.onClick.AddListener(Q6);
                        break;
                    default:
                        break;
                }
            }
        }
    }
    IEnumerator delay_btn(GameObject btn, float delay, string scene_name = "")
    {
        yield return new WaitForSeconds(delay);
        // sData.chatting = true;
        btn.SetActive(true);
        gogo.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(scene_name);
        });
    }
    public string Base64Encode(string plainText)
    {
        // 1. 문자열을 바이트 배열로 변환 (일반적으로 UTF8 인코딩 사용)
        byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);
        
        // 2. 바이트 배열을 Base64 문자열로 변환
        return Convert.ToBase64String(plainTextBytes);
    }
    private void end_btn()
    {
        switch (int.Parse(lines[0]))
        {
            case 0:
                documents = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
                prismPath = Path.Combine(documents, "Prism", "Q0");
                if (File.Exists(Path.Combine(prismPath, "Chris_Sub_PC", "Document", "Delete_Me.txt"))==false)
                {
                    StartCoroutine(wait_complete(obj0.gameObject));
                    SaveFile(username, "1");
                    StartCoroutine(web.send_data(username, Base64Encode("1")));
                }
                else
                {
                    StartCoroutine(wait_faile());
                }
                break;
            case 1:
                documents = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
                prismPath = Path.Combine(documents, "Prism", "Q1");
                if (File.Exists(Path.Combine(prismPath, "Philip_PC", "Document", "main_old_Project.txt")) == false && 
                    File.Exists(Path.Combine(prismPath, "Philip_PC", "Downloads", "old_Project_sub.txt")) == false &&
                    File.Exists(Path.Combine(prismPath, "Philip_PC", "Log", "old_Project_backup.txt")) == false)
                {
                    StartCoroutine(wait_complete(obj1.gameObject));
                    SaveFile(username, "2");
                    StartCoroutine(web.send_data(username, Base64Encode("2")));
                }
                else
                {
                    StartCoroutine(wait_faile());
                }
                break;
            case 2:
                documents = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
                prismPath = Path.Combine(documents, "Prism", "Q2");
                string word2 = "White_news_server";
                if (File.Exists(Path.Combine(prismPath, word2, "System", "boot_sequence.txt")) == true && 
                    File.Exists(Path.Combine(prismPath, word2, "System", "kernel_log.txt")) == true &&
                    File.Exists(Path.Combine(prismPath, word2, "System", "system_config.txt")) == true &&
                    File.Exists(Path.Combine(prismPath, word2, "System", "os.txt")) == true &&
                    File.Exists(Path.Combine(prismPath, word2, "System", "system.txt")) == true)
                {
                    StartCoroutine(wait_complete(obj2.gameObject));
                    SaveFile(username, "3");
                    StartCoroutine(web.send_data(username, Base64Encode("3")));
                }
                else
                {
                    StartCoroutine(wait_faile());
                }
                break;
            case 3:
                if (inin.text == "PRISM_IS_NOT_SAFE")
                {
                    StartCoroutine(wait_complete(obj3.gameObject));
                    SaveFile(username, "4");
                    StartCoroutine(web.send_data(username, Base64Encode("4")));
                }
                else
                {
                    StartCoroutine(wait_faile());
                }
                break;
            case 4:
                if (inin.text == "123.345.123.45")
                {
                    StartCoroutine(wait_complete(obj4.gameObject));
                    SaveFile(username, "5");
                    StartCoroutine(web.send_data(username, Base64Encode("5")));
                }
                else
                {
                    StartCoroutine(wait_faile());
                }
                break;
            case 5:
                documents = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
                prismPath = Path.Combine(documents, "Prism", "Q5");
                string word3 = "Blind_Packet_Server";
                if (Directory.Exists(Path.Combine(prismPath, word3, "System")) == false && 
                    File.Exists(Path.Combine(prismPath, word3, "log")) == false &&
                    File.Exists(Path.Combine(prismPath, word3, "Hacking_Tools")) == false &&
                    File.Exists(Path.Combine(prismPath, word3, "Downloads")) == false &&
                    File.Exists(Path.Combine(prismPath, word3, "Document")) == false)
                {
                    StartCoroutine(wait_complete(obj5.gameObject));
                    SaveFile(username, "6");
                    StartCoroutine(web.send_data(username, Base64Encode("6")));
                }
                else
                {
                    StartCoroutine(wait_faile());
                }
                break;
            case 6:
                documents = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
                prismPath = Path.Combine(documents, "Prism", "Q6");
                string word4 = "Alex_PC";
                if (File.Exists(Path.Combine(prismPath, word4, "Programs", "Game", "BlueArchive.program")) == false && 
                    File.Exists(Path.Combine(prismPath, word4, "Programs", "Game", "League-of-Legends.program")) == false &&
                    File.Exists(Path.Combine(prismPath, word4, "Programs", "Game", "Overtale.program")) == false &&
                    File.Exists(Path.Combine(prismPath, word4, "Programs", "Game", "SANABI.program")) == false)
                {
                    StartCoroutine(wait_complete(obj6.gameObject));
                    SaveFile(username, "7");
                    StartCoroutine(web.send_data(username, Base64Encode("7")));
                }
                else
                {
                    StartCoroutine(wait_faile());
                }
                break;
            default:
                break;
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
        else
        {
            lines = new System.Collections.Generic.List<string> { "0" };
        }
    }
    private void Tutorial()
    {
        if (chat_on == false)
        {
            chat_on = true;
            if (chat_playing == false)
            {
                StartCoroutine(music_swap("Revolve.mp3"));
                sData.chatting = true;
                chat_playing = true;
                StartCoroutine(delay_btn(gogo.gameObject, 5f, "q0"));
                chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "Q0.txt"));
                for (int i = 0; i < chatManager.chatList.Count; i++)
                {
                    chatManager.PlayChatByIndex(i);
                }
            }
            else
            {
                Debug.Log("이미 플레이함");
                StartCoroutine(delay_btn(gogo.gameObject, 0f, "q0"));
                chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "Q0_e.txt"));
                for (int i = 0; i < chatManager.chatList.Count; i++)
                {
                    chatManager.PlayChatByIndex(i);
                }
            }
        }

    }
    private void Q1()
    {
        if (chat_on == false)
        {
            chat_on = true;
            if (chat_playing == false)
            {
                StartCoroutine(music_swap("Return.mp3"));
                sData.chatting = true;
                chat_playing = true;
                StartCoroutine(delay_btn(gogo.gameObject, 5f, "q1"));
                chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "Q1.txt"));
                for (int i = 0; i < chatManager.chatList.Count; i++)
                {
                    chatManager.PlayChatByIndex(i);
                }
            }
            else
            {
                StartCoroutine(delay_btn(gogo.gameObject, 0f, "q1"));
                chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "Q1_e.txt"));
                for (int i = 0; i < chatManager.chatList.Count; i++)
                {
                    chatManager.PlayChatByIndex(i);
                }
            }
        }
    }
    private void Q2()
    {
        if (chat_on == false)
        {
            chat_on = true;
            sData.chatting = true;
            if (chat_playing == false)
            {
                StartCoroutine(music_swap("Broken Boy.mp3"));
                StartCoroutine(delay_btn(gogo.gameObject, 5f, "q2"));
                chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "Q2.txt"));
                for (int i = 0; i < chatManager.chatList.Count; i++)
                {
                    chatManager.PlayChatByIndex(i);
                }
            }
            else
            {
                StartCoroutine(delay_btn(gogo.gameObject, 0f, "q2"));
                chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "Q2_e.txt"));
                for (int i = 0; i < chatManager.chatList.Count; i++)
                {
                    chatManager.PlayChatByIndex(i);
                }
            }
        }
    }
    private void Q3()
    {
        if (chat_on == false)
        {
            chat_on = true;
            sData.chatting = true;
            if (chat_playing == false)
            {
                StartCoroutine(music_swap("Payload.mp3"));
                StartCoroutine(delay_btn(gogo.gameObject, 5f, "q3"));
                chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "Q3.txt"));
                for (int i = 0; i < chatManager.chatList.Count; i++)
                {
                    chatManager.PlayChatByIndex(i);
                }
            }
            else
            {
                StartCoroutine(delay_btn(gogo.gameObject, 0f, "q3"));
                chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "Q3_e.txt"));
                for (int i = 0; i < chatManager.chatList.Count; i++)
                {
                    chatManager.PlayChatByIndex(i);
                }
            }
        }
    }
    private void Q4()
    {
        if (chat_on == false)
        {
            chat_on = true;
            sData.chatting = true;

            if (chat_playing == false)
            {
                StartCoroutine(music_swap("Sabotage.mp3"));
                StartCoroutine(delay_btn(gogo.gameObject, 5f, "q4"));
                chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "Q4.txt"));
                for (int i = 0; i < chatManager.chatList.Count; i++)
                {
                    chatManager.PlayChatByIndex(i);
                }
            }
            else
            {
                StartCoroutine(delay_btn(gogo.gameObject, 0f, "q4"));
                chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "Q4_e.txt"));
                for (int i = 0; i < chatManager.chatList.Count; i++)
                {
                    chatManager.PlayChatByIndex(i);
                }
            }
        }
    }
    private void Q5()
    {
        if (chat_on == false)
        {
            chat_on = true;
            sData.chatting = true;
            if (chat_playing == false)
            {
                StartCoroutine(music_swap("Roller Mobster.mp3"));
                StartCoroutine(delay_btn(gogo.gameObject, 5f, "q5"));
                chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "Q5.txt"));
                for (int i = 0; i < chatManager.chatList.Count; i++)
                {
                    chatManager.PlayChatByIndex(i);
                }
            }
            else
            {
                StartCoroutine(delay_btn(gogo.gameObject, 0f, "q5"));
                chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "Q5_e.txt"));
                for (int i = 0; i < chatManager.chatList.Count; i++)
                {
                    chatManager.PlayChatByIndex(i);
                }
            }
        }
    }
    private void Q6()
    {
        if (chat_on == false)
        {
            chat_on = true;
            sData.chatting = true;
            if (chat_playing == false)
            {
                StartCoroutine(music_swap("DONTHOLDBACK.mp3"));
                StartCoroutine(delay_btn(gogo.gameObject, 5f, "q6"));
                chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "Q6.txt"));
                for (int i = 0; i < chatManager.chatList.Count; i++)
                {
                    chatManager.PlayChatByIndex(i);
                }
            }
            else
            {
                StartCoroutine(delay_btn(gogo.gameObject, 0f, "q6"));
                chatManager.LoadFromPath(Path.Combine(Application.streamingAssetsPath, "chat_data", "Q6_e.txt"));
                for (int i = 0; i < chatManager.chatList.Count; i++)
                {
                    chatManager.PlayChatByIndex(i);
                }
            }
        }
    }
    IEnumerator wait_complete(GameObject btn = null)
    {
        complete_msg.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        complete_msg.SetActive(false);
        sData.chatting = false;
        chat_on = false;
        chat_playing = false;
        if (btn != null)
        {
            btn.SetActive(false);
        }
        // chat_position이라는 오브젝트를 찾은뒤 그 자식중에 chat0과 chat1을 제외한 모든 자식을 파괴
        GameObject chat_position = GameObject.Find("chat_position");
        for (int i = chat_position.transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = chat_position.transform.GetChild(i).gameObject;
            if (child.name != "chat0" && child.name != "chat1")
            {
                Destroy(child);
            }
        }
        reload();
    }
    IEnumerator wait_faile()
    {
        fail_msg.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        fail_msg.SetActive(false);
    }
    private void SaveFile(string id, string data)
    {
        // 로컬 세이브 폴더 경로
        string dir = Application.persistentDataPath;

        // 파일 이름: savedID.txt
        string saveDirectory = Path.Combine(dir, "save_data");
        string path = Path.Combine(saveDirectory, id + ".txt");

        if (!Directory.Exists(saveDirectory))
        {
            Directory.CreateDirectory(saveDirectory);
        }

        // 1. 파일이 없으면: 새로 만들고 첫 줄에 비번 저장 → 뒤 코드 실행
        if (!File.Exists(path))
        {
            Debug.Log($"파일이 없어 {path} 를 새로 만듭니다.");

            try
            {
                // 첫 줄: 비밀번호, 둘째 줄: ID (원래 코드 흐름 유지)
                File.WriteAllText(path, data);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"파일 생성 중 오류: {ex.Message}");
            }
            return;
        }
        else
        {
            File.WriteAllText(path, data);
        }
    }
    private void reload()
    {
        OpenFile();
        Debug.Log("File Lines Count: " + lines.Count);
        for (int i = 0; i < lines.Count; i++)
        {
            Debug.Log("Line " + (i + 1) + ": " + lines[i]);
            if (lines.Count > 0)
            {
                switch (int.Parse(lines[0]))
                {
                    case 0:
                        obj0.gameObject.SetActive(true);
                        obj0.onClick.AddListener(Tutorial);
                        break;
                    case 1:
                        obj1.gameObject.SetActive(true);
                        obj1.onClick.AddListener(Q1);
                        break;
                    case 2:
                        obj2.gameObject.SetActive(true);
                        obj2.onClick.AddListener(Q2);
                        break;
                    case 3:
                        obj3.gameObject.SetActive(true);
                        obj3.onClick.AddListener(Q3);
                        break;
                    case 4:
                        obj4.gameObject.SetActive(true);
                        obj4.onClick.AddListener(Q4);
                        break;
                    case 5:
                        obj5.gameObject.SetActive(true);
                        obj5.onClick.AddListener(Q5);
                        break;
                    case 6:
                        obj6.gameObject.SetActive(true);
                        obj6.onClick.AddListener(Q6);
                        break;
                    default:
                        break;
                }
            }
        }
    }
    IEnumerator music_swap(string music_name)
    {
        float originalVolume = music.volume;
        float duration = 1f;
        float t = 0f;

        // 볼륨 0으로 감소
        while (t < duration)
        {
            music.volume = Mathf.Lerp(originalVolume, 0f, t / duration);
            t += Time.deltaTime;
            yield return null;
        }
        music.volume = 0f;

#if UNITY_EDITOR
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Codex_script/MP3/" + music_name);
        if (clip != null)
        {
            music.clip = clip;
            music.resource = clip;
            music.loop = true;
            music.spatialBlend = 0f;
            music.Play();
        }
#else
        string filePath = Path.Combine(Application.streamingAssetsPath, "MP3", music_name);
#if UNITY_ANDROID
        string path = filePath;
#else
        string path = new Uri(filePath).AbsoluteUri;
#endif

        var req = UnityWebRequestMultimedia.GetAudioClip(path, AudioType.MPEG);
        yield return req.SendWebRequest();

        if (req.result == UnityWebRequest.Result.Success)
        {
            AudioClip clip = DownloadHandlerAudioClip.GetContent(req);
            music.clip = clip;
            music.resource = clip;
            music.loop = true;
            music.spatialBlend = 0f;
            music.Play();
        }
#endif

        // 볼륨 증가
        t = 0f;
        while (t < duration)
        {
            music.volume = Mathf.Lerp(0f, originalVolume, t / duration);
            t += Time.deltaTime;
            yield return null;
        }
        music.volume = originalVolume;
    }

}
