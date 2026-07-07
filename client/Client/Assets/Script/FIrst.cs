using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using TMPro; 
using System.Collections;
using System.IO;
using System.Text;
using System;

public class First : MonoBehaviour
{
    private Canvas cvTitle;
    private Canvas cvLogin;
    private Canvas cvJoin;

    private Button btnToLogin;
    private Button btnToJoin;
    private VideoPlayer vid;
    private save_data sData;

    private GameObject btnHome;

    // login
    private TMP_InputField inpId;
    private TMP_InputField inpPw;
    private Button btnLogin;
    private RectTransform bgLogin;
    private string strId;
    private string strPw;
    public web_account web;
    private bool isLogging = false;

    // create account
    private TMP_InputField inpNewId;
    private TMP_InputField inpNewPw;
    private TMP_InputField inpNewPwChk;

    private Button btnJoin;
    private RectTransform bgJoin;
    // 입력 값을 저장할 변수
    private string tmpId;
    private string tmpPw;

    private CanvasGroup login_err_msg;
    private CanvasGroup create_err_msg;

    private TMP_Text login_err_text;
    private TMP_Text create_err_text;

    void Awake()
    {
        login_err_msg = GameObject.Find("login_error_msg")?.GetComponent<CanvasGroup>();
        create_err_msg = GameObject.Find("create_account_error_msg")?.GetComponent<CanvasGroup>();
        login_err_msg.alpha = 0f;
        create_err_msg.alpha = 0f;
        login_err_text = GameObject.Find("login_error_text")?.GetComponent<TMP_Text>();
        create_err_text = GameObject.Find("create_account_error_text")?.GetComponent<TMP_Text>();

        sData = GameObject.Find("destory")?.GetComponent<save_data>();
        cvTitle = GameObject.Find("first")?.GetComponent<Canvas>();
        cvLogin = GameObject.Find("login")?.GetComponent<Canvas>();
        cvJoin = GameObject.Find("create_account_canvas")?.GetComponent<Canvas>();
        cvLogin.enabled = false;
        cvJoin.enabled = false;
        sData.STATE_IDLE = 0;
    }
    void Start()
    {


        btnToLogin = GameObject.Find("login_session_btn")?.GetComponent<Button>();
        btnToJoin = GameObject.Find("make_account_btn_f")?.GetComponent<Button>();
        vid = GameObject.Find("title")?.GetComponent<VideoPlayer>();
    
        vid?.Play();

        btnToLogin.onClick.AddListener(() =>
        {
            cvTitle.enabled = false;
            cvLogin.enabled = true;
            // create_account_canvas.enabled = false;
            SetLogin();
            vid.transform.SetParent(cvLogin.transform, false);
            sData.STATE_IDLE = 1;
            btnHome?.transform.SetParent(cvLogin.transform, false);
        });
        btnToJoin.onClick.AddListener(() =>
        {
            cvTitle.enabled = false;
            cvLogin.enabled = false;
            cvJoin.enabled = true;
            sData.STATE_IDLE = 2;
            SetJoin();
            vid.transform.SetParent(cvJoin.transform, false);
            btnHome?.transform.SetParent(cvJoin.transform, false);
        });
        btnHome = GameObject.Find("home");
        btnHome?.GetComponent<Button>()?.onClick.AddListener(() =>
        {
            cvTitle.enabled = true;
            cvLogin.enabled = false;
            cvJoin.enabled = false;
            vid.transform.SetParent(cvTitle.transform, false);
            // btnHome?.transform.SetParent(cvTitle.transform, false);
            sData.STATE_IDLE = 0;
        });
        // StartCoroutine(web.send_data("ttest", Base64Encode("test\ntest")));
        // Debug.Log("asdasd");
        // StartCoroutine(web.get_data("ttest", (result) =>
        // {
        //     Debug.Log(result);
        //     Debug.Log(Base64Decode(result));
        //     SaveFile("ttest", Base64Decode(result));
        // }));
    }
    private void SetLogin()
    {
        inpId = GameObject.Find("login_id_input")?.GetComponent<TMP_InputField>();
        inpPw = GameObject.Find("login_pwd_input")?.GetComponent<TMP_InputField>();
        btnLogin = GameObject.Find("login_btn")?.GetComponent<Button>();
        bgLogin = GameObject.Find("login_back")?.GetComponent<RectTransform>();
        // 버튼 클릭 이벤트 연결
        btnLogin?.onClick.AddListener(TryLogin);
        inpPw?.onEndEdit.AddListener(OnPwEnd);
    }
    void Update()
    {
        // if (sData.STATE_IDLE == 1)
        // {
        //     if (Input.GetKeyDown(KeyCode.Return)) EndLogin();
        // }
        
    }

    private void OnPwEnd(string text) 
    { 
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            // Debug.Log("엔터키 감지됨");
            TryLogin(); 
        }
    }

    private void EndLogin()
    {
        float duration = 0.5f;
        StartCoroutine(TweenH(bgLogin, 0.7f, 0.3f, 0f));
        StartCoroutine(TweenH(inpId.GetComponent<RectTransform>(), duration, 0f));
        StartCoroutine(TweenH(inpPw.GetComponent<RectTransform>(), duration, 0f));
        StartCoroutine(TweenH(GameObject.Find("login_btn")?.GetComponent<RectTransform>(), duration, 0f));
        StartCoroutine(TweenA(GameObject.Find("passwd")?.GetComponent<TMP_Text>(), duration, 0f));
        StartCoroutine(TweenA(GameObject.Find("user_id")?.GetComponent<TMP_Text>(), duration, 0f));
        StartCoroutine(TweenA(GameObject.Find("title_t")?.GetComponent<TMP_Text>(), duration, 0f));
        StartCoroutine(TweenA(GameObject.Find("login_btn_text")?.GetComponent<TMP_Text>(), duration, 0f));
        StartCoroutine(LoadNext(1.1f));
    }

    private void SaveFile(string id, string data)
    {
        // 로컬 세이브 폴더 경로
        string dir = Application.persistentDataPath;

        // 파일 이름: savedID.txt
        string saveDirectory = Path.Combine(dir, "save_data");
        string path = Path.Combine(saveDirectory, id + ".txt");

        // ⚠️ 참고: 실제 저장 전에 폴더가 없으면 생성해야 합니다.
        if (!Directory.Exists(saveDirectory))
        {
            Directory.CreateDirectory(saveDirectory);
        }

        // 폴더가 없으면 만든다 (Editor에서는 가능)
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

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

    public void TryLogin()
    {
        strId = inpId.text;
        strPw = inpPw.text;
        if (strId == "" || strPw == "")
        {
            Debug.LogError("아이디 혹은 비밀번호가 비어있습니다.");
            login_err_text.text = "아이디 혹은 비밀번호가 비어있습니다.";
            StartCoroutine(FadeAlpha_CanvasGroup(login_err_msg, 0.5f, 0f, 1f));
            // 1초뒤 사라지게
            StartCoroutine(FadeAlpha_CanvasGroup(login_err_msg, 0.5f, 1f, 0f, 0.5f));
            return;
        }
        // Debug.Log(raw_PWD);
        // // id틀림
        // StartCoroutine(web_account.MainFlow(1, "testqwdqwdqwdwqd", "qwdkop1", (result) => { Debug.Log("1. 결과: " + result); }));
        // // 비번 틀림
        // StartCoroutine(web_account.MainFlow(1, "test", "qwdkop1", (result) => { Debug.Log("2. 결과: " + result); }));
        // // 로그인 성공
        // StartCoroutine(web_account.MainFlow(1, "test", "qwdkop", (result) => { Debug.Log("3. 결과: " + result); }));

        //실전
        if (isLogging) return;
        if (strId != "" && strPw != "")
        {
            isLogging = true;
            StartCoroutine(web.MainFlow(1, strId, strPw, (result) =>
            {
                if (result == "login")
                {
                    StartCoroutine(web.get_data(strId, (result) =>
                    {
                        string save_text = result == null ? "0" : Base64Decode(result);
                        Debug.Log(save_text);
                        sData.USERNAME = strId;
                        SaveFile(strId, save_text);
                    }));
                    EndLogin();
                }
                else if (result == "wrong_password")
                {
                    Debug.LogError("비밀번호가 틀렸습니다.");
                    login_err_text.text = "비밀번호가 틀렸습니다.";
                    StartCoroutine(FadeAlpha_CanvasGroup(login_err_msg, 0.5f, 0f, 1f));
                    // 1초뒤 사라지게
                    StartCoroutine(FadeAlpha_CanvasGroup(login_err_msg, 0.5f, 1f, 0f, 0.5f));
                    isLogging = false;
                }
                else if (result == "no_id")
                {
                    Debug.LogError("존재하지 않는 아이디입니다.");
                    login_err_text.text = "존재하지 않는 아이디입니다.";
                    StartCoroutine(FadeAlpha_CanvasGroup(login_err_msg, 0.5f, 0f, 1f));
                    // 1초뒤 사라지게
                    StartCoroutine(FadeAlpha_CanvasGroup(login_err_msg, 0.5f, 1f, 0f, 0.5f));
                    isLogging = false;
                }
                Debug.Log("결과: " + result);
            }));
        }
    }
    // RectTransform의 height를 지정된 시간 동안 0으로 부드럽게 줄이는 코루틴
    IEnumerator TweenH(RectTransform rt, float duration, float delayBeforeStart, float height = 0)
    {
        // 1. 지정된 시간만큼 대기 (애니메이션 시작 전)
        if (delayBeforeStart > 0)
        {
            yield return new WaitForSeconds(delayBeforeStart);
        }

        float startHeight = rt.sizeDelta.y;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, Mathf.Lerp(startHeight, height, t));
            yield return null;
        }

        // 최종 높이 0으로 설정
        rt.sizeDelta = new Vector2(rt.sizeDelta.x, height);
    }

    IEnumerator TweenA(TMP_Text targetText, float duration, float delayBeforeStart)
    {
        if (delayBeforeStart > 0)
        {
            yield return new WaitForSeconds(delayBeforeStart);
        }
        // 대상 TMP_Text 컴포넌트의 색상 가져오기
        Color startColor = targetText.color;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration; // 0에서 1로 가는 비율

            // 투명도(Alpha) 값만 시작(1)에서 0으로 Lerp
            startColor.a = Mathf.Lerp(1f, 0f, t);

            // 변경된 색상을 TMP_Text에 적용
            targetText.color = startColor;

            yield return null; // 다음 프레임까지 대기
        }

        // 최종 투명도를 0으로 설정 (정확도를 위해)
        startColor.a = 0f;
        targetText.color = startColor;
    }
    
    IEnumerator LoadNext(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        SceneManager.LoadScene("quest_ac");
    }

    public string Base64Decode(string base64EncodedData)
    {
        // 1. Base64 문자열을 바이트 배열로 디코딩
        byte[] base64EncodedBytes = Convert.FromBase64String(base64EncodedData);

        // 2. 바이트 배열을 원래 문자열로 변환 (인코딩 시 사용한 것과 동일한 인코딩 사용)
        return Encoding.UTF8.GetString(base64EncodedBytes);
    }
    public string Base64Encode(string plainText)
    {
        // 1. 문자열을 바이트 배열로 변환 (일반적으로 UTF8 인코딩 사용)
        byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);
        
        // 2. 바이트 배열을 Base64 문자열로 변환
        return Convert.ToBase64String(plainTextBytes);
    }

    void SetJoin()
    {
        inpNewId = GameObject.Find("id_input")?.GetComponent<TMP_InputField>();
        inpNewPw = GameObject.Find("pwd_first")?.GetComponent<TMP_InputField>();
        inpNewPwChk = GameObject.Find("pwd_recheck")?.GetComponent<TMP_InputField>();
        btnJoin = GameObject.Find("make_account_btn")?.GetComponent<Button>();
        bgJoin = GameObject.Find("create_account_back")?.GetComponent<RectTransform>();

        // 버튼 클릭 이벤트 연결
        btnJoin?.onClick.AddListener(TryJoin);
    }
    private void EndJoin()
    {
        StartCoroutine(TweenH(bgJoin, 1f, 0.8f, 100f));
        StartCoroutine(TweenH(inpNewId.GetComponent<RectTransform>(), 1f, 0f));
        StartCoroutine(TweenH(inpNewPw.GetComponent<RectTransform>(), 1f, 0f));
        StartCoroutine(TweenH(btnJoin.GetComponent<RectTransform>(), 1f, 0f));
        StartCoroutine(TweenA(GameObject.Find("passwd")?.GetComponent<TMP_Text>(), 1f, 0f));
        StartCoroutine(TweenA(GameObject.Find("user_id_create")?.GetComponent<TMP_Text>(), 1f, 0f));
        StartCoroutine(TweenA(GameObject.Find("c_title")?.GetComponent<TMP_Text>(), 1f, 0f));
        // StartCoroutine(FadeOutTextAlpha(GameObject.Find("login_btn_text")?.GetComponent<TMP_Text>(), 1f, 0f));
    }
    public void TryJoin()
    {
        // GetAccount("test_user");
        // 현재 이 코드가 붙어있는 오브젝트 이름 출력
        Debug.Log(gameObject.name);
        if (inpNewId.text != "")
        {
            if (inpNewPw.text == inpNewPwChk.text && inpNewPw.text != "" && inpNewPwChk.text != "")
            {
                Debug.Log($"굿 {inpNewPw.text}, {inpNewPwChk.text}");
                StartCoroutine(web.MainFlow(2,  inpNewId.text, inpNewPwChk.text, (result) =>
                {
                    Debug.Log("결과: " + result);
                    if (result == "isit_id")
                    {
                        Debug.LogError("이미 사용 중이거나 사용할 수 없는 아이디입니다.");
                        create_err_text.text = "이미 사용 중이거나 사용할 수 없는 아이디입니다.";
                        StartCoroutine(FadeAlpha_CanvasGroup(create_err_msg, 0.5f, 0f, 1f));
                        // 1초뒤 사라지게
                        StartCoroutine(FadeAlpha_CanvasGroup(create_err_msg, 0.5f, 1f, 0f, 0.5f));
                    }
                    if (result == "make_ok")
                    {
                        Debug.Log("굿굿");
                        EndJoin();
                        // ExecuteSubsequentCode가 완벽히 끝난후 실행
                        
                        cvTitle.enabled = false;
                        cvLogin.enabled = true;
                        cvJoin.enabled = false;
                        SetLogin();
                        vid.transform.SetParent(cvLogin.transform, false);
                        sData.STATE_IDLE = 1;
                    }
                }));
            }
            else if (inpNewPw.text != "" || inpNewPwChk.text != "")
            {
                Debug.LogError($"비번 틀림 {inpNewPw.text}, {inpNewPwChk.text}");
                create_err_text.text = "비밀번호가 일치하지 않습니다.";
                StartCoroutine(FadeAlpha_CanvasGroup(create_err_msg, 0.5f, 0f, 1f));
                // 1초뒤 사라지게
                StartCoroutine(FadeAlpha_CanvasGroup(create_err_msg, 0.5f, 1f, 0f, 0.5f));
            }
            else
            {
                Debug.LogError("비번 없음");
                create_err_text.text = "비밀번호를 입력해주세요.";
                StartCoroutine(FadeAlpha_CanvasGroup(create_err_msg, 0.5f, 0f, 1f));
                // 1초뒤 사라지게
                StartCoroutine(FadeAlpha_CanvasGroup(create_err_msg, 0.5f, 1f, 0f, 0.5f));
            }
        }
        else
        {
            Debug.LogError("아이디 없음");
            create_err_text.text = "아이디를 입력해주세요.";
            StartCoroutine(FadeAlpha_CanvasGroup(create_err_msg, 0.5f, 0f, 1f));
            StartCoroutine(FadeAlpha_CanvasGroup(create_err_msg, 0.5f, 1f, 0f, 0.5f));
        }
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
 
}