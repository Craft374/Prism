using UnityEngine;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using SimpleJSON;

// 서버 없이 로컬 파일(accounts.json)로 계정/세이브를 관리한다.
// 기존 서버 버전과 메서드 시그니처가 같아서 호출하는 쪽 코드는 수정할 필요가 없다.
public class web_account : MonoBehaviour
{
    // 맥: ~/Library/Application Support/<회사명>/<제품명>/accounts.json
    string AccountsPath => Path.Combine(Application.persistentDataPath, "accounts.json");

    JSONNode LoadAccounts()
    {
        if (!File.Exists(AccountsPath)) return new JSONObject();
        try
        {
            return JSON.Parse(File.ReadAllText(AccountsPath)) ?? new JSONObject();
        }
        catch (System.Exception ex)
        {
            Debug.LogError("accounts.json 읽기 실패: " + ex.Message);
            return new JSONObject();
        }
    }

    void SaveAccounts(JSONNode data)
    {
        File.WriteAllText(AccountsPath, data.ToString(4));
    }

    bool UserExists(JSONNode data, string username)
    {
        return data[username].IsObject;
    }

    public IEnumerator MainFlow(int mode, string username, string password, System.Action<string> callback)
    {
        // 1 = 로그인, 2 = 계정 생성

        if (mode == 1)
        {
            yield return StartCoroutine(CheckUser(username, (exists) =>
            {
                if (exists)
                {
                    StartCoroutine(Login(username, password, (can_login) =>
                    {
                        if (can_login)
                        {
                            callback?.Invoke("login");
                        }
                        else
                        {
                            callback?.Invoke("wrong_password");
                        }
                    }));
                }
                else
                {
                    callback?.Invoke("no_id");
                }
            }));
        }
        else if (mode == 2)
        {
            yield return StartCoroutine(CheckUser(username, (exists) =>
            {
                if (!exists)
                {
                    StartCoroutine(InitAccount(username, (id) =>
                    {
                        StartCoroutine(SetPassword(username, id, password));
                        StartCoroutine(Login(username, password, (can_login) =>
                        {
                            callback?.Invoke("make_ok");
                        }));
                    }));
                }
                else
                {
                    // Debug.Log("이미 있는 아이디입니다.");
                    callback?.Invoke("isit_id"); // ← 반환값 역할
                }
            }));
        }
    }

    public IEnumerator CheckUser(string username, System.Action<bool> callback)
    {
        var data = LoadAccounts();
        callback(UserExists(data, username));
        yield break;
    }

    public IEnumerator InitAccount(string username, System.Action<string> callback)
    {
        var data = LoadAccounts();
        if (UserExists(data, username))
        {
            Debug.LogError("init_account 실패: 이미 있는 아이디");
            yield break;
        }
        string user_id = System.Guid.NewGuid().ToString();
        var account = new JSONObject();
        account["id"] = user_id;
        account["password_hash"] = "";
        account["save_data"] = "MA=="; // base64("0") → 튜토리얼부터 시작
        data[username] = account;
        SaveAccounts(data);
        callback(user_id);
        yield break;
    }

    public IEnumerator SetPassword(string username, string user_id, string raw_password)
    {
        var data = LoadAccounts();
        if (!UserExists(data, username))
        {
            Debug.LogError("set_password 실패: 없는 아이디");
            yield break;
        }
        data[username]["password_hash"] = Sha256(user_id + raw_password);
        SaveAccounts(data);
        Debug.Log("비밀번호 등록 완료: " + username);
        yield break;
    }

    public IEnumerator Login(string username, string raw_password, System.Action<bool> callback)
    {
        var data = LoadAccounts();
        if (!UserExists(data, username))
        {
            Debug.LogError("user not found");
            callback?.Invoke(false);
            yield break;
        }

        string user_id = data[username]["id"].Value;
        string stored = data[username]["password_hash"].Value;
        string hash = Sha256(user_id + raw_password);

        callback?.Invoke(!string.IsNullOrEmpty(stored) && stored == hash);
        yield break;
    }

    public string Sha256(string input)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }

    public IEnumerator send_data(string username, string save_data)
    {
        var data = LoadAccounts();
        if (!UserExists(data, username))
        {
            Debug.LogError("send_data 실패: 없는 아이디");
            yield break;
        }
        data[username]["save_data"] = save_data;
        SaveAccounts(data);
        Debug.Log("save_data 저장 완료: " + username);
        yield break;
    }

    public IEnumerator get_data(string username, System.Action<string> callback)
    {
        var data = LoadAccounts();
        if (!UserExists(data, username))
        {
            callback?.Invoke(null);
            yield break;
        }

        // save_data 추출 (base64 문자열)
        string save_b64 = data[username]["save_data"].Value;
        if (string.IsNullOrEmpty(save_b64))
        {
            callback?.Invoke(null);
            yield break;
        }

        callback?.Invoke(save_b64);
        yield break;
    }
}
