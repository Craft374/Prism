using TMPro;
using UnityEngine.UI;
using UnityEngine;
using System.Collections;
using System.IO;

public class test_game : MonoBehaviour
{
    private TMP_InputField ip_input;
    private Button hacking_btn;
    private bool hacked = false;

    private TMP_InputField answer;
    private GameObject quiz;
    private CanvasGroup quiz_grp;
    private GameObject loading;
    private CanvasGroup error_msg;
    
    private GameObject maze;
    private GameObject sliding_puzzle;
    private System.Collections.Generic.List<string> lines;
    void Awake()
    {
        answer = GameObject.Find("answer")?.GetComponent<TMP_InputField>();
        answer.onEndEdit.AddListener(answer_enter);
        quiz_grp = GameObject.Find("game")?.GetComponent<CanvasGroup>();
        error_msg = GameObject.Find("error")?.GetComponent<CanvasGroup>();

        maze = GameObject.Find("maze");
        sliding_puzzle = GameObject.Find("sliding_puzzle");

        quiz = GameObject.Find("game");
        quiz.SetActive(false);

        loading = GameObject.Find("loading");
        loading.SetActive(false);

        
    }
    void Start()
    {
        OpenFile();
        ip_input = GameObject.Find("ip_input")?.GetComponent<TMP_InputField>();
        hacking_btn = GameObject.Find("hack_btn")?.GetComponent<Button>();
        hacking_btn.onClick.AddListener(hack_btn_click);
        ip_input?.onEndEdit.AddListener(delegate { hack_btn_click(); });
    }
    public void answer_enter(string dab)
    {
        Debug.Log("dd");
        if (dab.ToLower() == "horizon")
        {
            Debug.Log("정답");
        }
        else
        {
            Debug.Log("틀림");
        }
    }
    void hack_btn_click()
    {
        if (lines.Contains(ip_input.text) && hacked == false)
        {
            hacked = true;
            Debug.Log("check");
            StartCoroutine(hacking_delay());
        }
        else
        {
            Debug.Log("no");
            StartCoroutine(FadeAlpha_CanvasGroup(error_msg, 0.5f, 0f, 1f));
            // 1초뒤 사라지게
            StartCoroutine(FadeAlpha_CanvasGroup(error_msg, 0.5f, 1f, 0f, 0.5f));
        }
    }
    IEnumerator hacking_delay()
    {
        loading.SetActive(true);
        yield return new WaitForSeconds(5f);
        loading.SetActive(false);
        quiz.SetActive(true);

        int rand = Random.Range(0, 2);
        maze.SetActive(false);
        // if (rand == 0)
        // {
        //     maze.SetActive(false);
        // }
        // else
        // {
        //     sliding_puzzle.SetActive(false);
        // }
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
    
    private void OpenFile()
    {
        // StreamingAssets 폴더 경로
        string dir = Application.streamingAssetsPath;

        // 파일 이름: savedID.txt
        string path = Path.Combine(dir, "ip" + ".txt");
        // 파일 읽기
        if (File.Exists(path))
        {
            string[] linesArray = File.ReadAllLines(path);
            lines = new System.Collections.Generic.List<string>(linesArray);
        }
        for (int i = 0; i < lines.Count; i++)
        {
            Debug.Log("Line " + (i + 1) + ": " + lines[i]);
        }
    }
}
