using System.Runtime.InteropServices;
using UnityEngine;
using System.IO;
using NUnit.Framework;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;
using SysDiag = System.Diagnostics;

public class Q1 : MonoBehaviour
{
    private TMP_InputField ip_input;
    private Button hacking_btn;
    private bool hacked = false;

    private string username = "";
    private System.Collections.Generic.List<string> lines;
    private save_data sData;
    public ChatManager chatManager;

    private TMP_InputField answer;
    private GameObject quiz;
    private CanvasGroup quiz_grp;
    private GameObject loading;
    private CanvasGroup error_msg;
    private GameObject maze;

    private Button connect_btn;
    private TMP_InputField id_input;
    private TMP_InputField pwd_input;
    private Button login_btn;
    private CanvasGroup login_window;
    private CanvasGroup my_computer;
    private CanvasGroup your_computer;
    private Button back_to_login_btn;  
    private CanvasGroup result;

    private Button back_to_chat_btn;

    private Button Opensystem_btn;
    private Button repair_btn;
    private string prismPath;

    private TMP_Text my_name;
    void Start()
    {
        DontDestroyOnLoad(GameObject.Find("MP3"));
        my_name = GameObject.Find("myname")?.GetComponent<TMP_Text>();
        string documents = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
        prismPath = Path.Combine(documents, "Prism", "Q1");

        FolderJsonLoader.LoadStructure(
        $"{Path.Combine(Application.streamingAssetsPath, "computer", "Q1.json")}",
        prismPath
        );

        sData = GameObject.Find("destory")?.GetComponent<save_data>();
        if (sData == null)
        {
            Debug.LogError("save_data 컴포넌트를 찾을 수 없습니다.");
        }
        else
        {
            username = sData.USERNAME;
            my_name.text = username + "의 PC";
            OpenFile();
            Debug.Log("File Lines Count: " + lines.Count);
            for (int i = 0; i < lines.Count; i++)
            {
                Debug.Log("Line " + (i + 1) + ": " + lines[i]);
                if (lines.Count > 0)
                {
                    if (lines[0] == "1")
                    {
                        Debug.Log("정상");
                    }
                    else
                    {
                        Debug.Log("비정상");
                    }
                }
            }
        }

        // answer = GameObject.Find("answer")?.GetComponent<TMP_InputField>();
        // answer.onEndEdit.AddListener(answer_enter);

        id_input = GameObject.Find("id_input")?.GetComponent<TMP_InputField>();
        pwd_input = GameObject.Find("pwd_input")?.GetComponent<TMP_InputField>();
        login_btn = GameObject.Find("login_btn")?.GetComponent<Button>();
        login_btn.onClick.AddListener(login);

        hacking_btn = GameObject.Find("hacking_btn")?.GetComponent<Button>();
        hacking_btn.onClick.AddListener(hack_btn_click);

        back_to_login_btn = GameObject.Find("back_to_login_btn")?.GetComponent<Button>();
        back_to_login_btn.onClick.AddListener(back_to_login);

        back_to_chat_btn = GameObject.Find("back_to_chat_btn")?.GetComponent<Button>();
        back_to_chat_btn.onClick.AddListener(back_to_chat);

        Opensystem_btn = GameObject.Find("Opensystem_btn")?.GetComponent<Button>();
        Opensystem_btn.onClick.AddListener(open_system);

        repair_btn = GameObject.Find("repair_btn")?.GetComponent<Button>();
        repair_btn.onClick.AddListener(repair_system);

        result = GameObject.Find("result")?.GetComponent<CanvasGroup>();


        quiz_grp = GameObject.Find("game")?.GetComponent<CanvasGroup>();
        error_msg = GameObject.Find("error")?.GetComponent<CanvasGroup>();
        login_window = GameObject.Find("login_window")?.GetComponent<CanvasGroup>();
        GameObject.Find("login_window")?.SetActive(false);
        my_computer = GameObject.Find("my_computer")?.GetComponent<CanvasGroup>();
        your_computer = GameObject.Find("your_computer")?.GetComponent<CanvasGroup>();
        GameObject.Find("your_computer")?.SetActive(false);

        maze = GameObject.Find("maze");

        quiz = GameObject.Find("game");
        quiz.SetActive(false);

        loading = GameObject.Find("loading");
        loading.SetActive(false);

        ip_input = GameObject.Find("ip_input")?.GetComponent<TMP_InputField>();
        connect_btn = GameObject.Find("connect_btn")?.GetComponent<Button>();
        connect_btn.onClick.AddListener(connect_btn_click);
        ip_input?.onEndEdit.AddListener(delegate { connect_btn_click(); });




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

    private void connect_btn_click()
    {
        if (ip_input.text == "133.248.10.7" && hacked == false)
        {
            hacked = true;
            Debug.Log("check");
            // StartCoroutine(hacking_delay());
            login_window.gameObject.SetActive(true);
            StartCoroutine(FadeAlpha_CanvasGroup(my_computer, 1f, 1f, 0f));
            StartCoroutine(FadeAlpha_CanvasGroup(login_window, 1f, 0f, 1f));
        }
        else
        {
            Debug.Log("no");
            StartCoroutine(FadeAlpha_CanvasGroup(error_msg, 0.5f, 0f, 1f));
            // 1초뒤 사라지게
            StartCoroutine(FadeAlpha_CanvasGroup(error_msg, 0.5f, 1f, 0f, 0.5f));
        }
    }
    public void answer_enter(string dab)
    {
        // Debug.Log("dd");
        if (dab.ToLower() == "horizon")
        {
            Debug.Log("정답");
            StartCoroutine(FadeAlpha_CanvasGroup(my_computer, 1f, 1f, 0f));
            StartCoroutine(FadeAlpha_CanvasGroup(login_window, 1f, 0f, 1f));
            StartCoroutine(FadeAlpha_CanvasGroup(result, 1f, 0f, 1f));
        }
        else
        {
            Debug.Log("틀림");
        }
    }
    void hack_btn_click()
    {
        StartCoroutine(hacking_delay());
    }
    IEnumerator hacking_delay()
    {
        loading.SetActive(true);
        yield return new WaitForSeconds(5f);
        loading.SetActive(false);
        quiz.SetActive(true);
        StartCoroutine(FadeAlpha_CanvasGroup(quiz_grp, 1f, 0f, 1f));
    }

    IEnumerator FadeAlpha_CanvasGroup(CanvasGroup targetGroup, float duration, float startAlpha, float endAlpha, float delayBeforeStart = 0f)
    {
        if (delayBeforeStart > 0f)
        {
            yield return new WaitForSeconds(delayBeforeStart);
        }

        float elapsed = 0f;

        // 시작 알파 값을 CanvasGroup에 즉시 적용
        targetGroup.alpha = startAlpha;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration; // 0에서 1로 가는 비율

            // t를 사용하여 startAlpha에서 endAlpha로 Lerp
            // Mathf.Clamp01(t)를 사용하여 t가 1을 초과하지 않도록 보장
            targetGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, Mathf.Clamp01(t));

            yield return null; // 다음 프레임까지 대기
        }

        // 최종 목표 알파 값을 정확하게 설정 (정확도를 위해)
        targetGroup.alpha = endAlpha;
    }    
    private void login()
    {
        if (id_input.text == "alpine" && pwd_input.text == "newhorizon")
        {
            Debug.Log("로그인 성공");
            your_computer.gameObject.SetActive(true);
            login_window.gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("로그인 실패");
        }
    }
    private void back_to_login()
    {
        StartCoroutine(FadeAlpha_CanvasGroup(quiz_grp, 1f, 1f, 0f));
        StartCoroutine(FadeAlpha_CanvasGroup(login_window, 1f, 0f, 1f));
        quiz.SetActive(false);
    }
    private void back_to_chat()
    {
        SceneManager.LoadScene("quest_ac");
    }
    private void open_system()
    {
        if (Application.platform == RuntimePlatform.WindowsPlayer ||
            Application.platform == RuntimePlatform.WindowsEditor)
        {
            SysDiag.Process.Start("explorer.exe", prismPath);
        }
        else if (Application.platform == RuntimePlatform.OSXPlayer ||
                 Application.platform == RuntimePlatform.OSXEditor)
        {
            SysDiag.Process.Start("open", prismPath);
        }
        else
        {
            Debug.Log("This platform is not supported.");
        }
    }
    private void repair_system()
    {
        File.WriteAllText(Path.Combine(prismPath, "Chris_Sub_PC", "System", "boot_sequence.txt"), "가상의 부팅 시퀀스 파일입니다.");
        File.WriteAllText(Path.Combine(prismPath, "Chris_Sub_PC", "System", "kernel_log.txt"), "가상의 커널 로그 파일입니다.");
        File.WriteAllText(Path.Combine(prismPath, "Chris_Sub_PC", "System", "system_config.txt"), "가상의 시스템 설정 파일입니다.");
        File.WriteAllText(Path.Combine(prismPath, "Chris_Sub_PC", "System", "os.txt"), "가상의 os 파일입니다.");
        File.WriteAllText(Path.Combine(prismPath, "Chris_Sub_PC", "System", "system.txt"), "가상의 시스템 파일입니다.");
    }
}
