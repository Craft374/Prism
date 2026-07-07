using UnityEngine;

public class save_data : MonoBehaviour
{
    // 상태 영어로
    public int STATE_IDLE = 0;
    public string USERNAME = "";
    public bool chatting = false;
    void Start()
    {
         DontDestroyOnLoad(this);
    }

    public void GetTest(int t)

    {
        STATE_IDLE = t;
    }

    public int SetTest()
    {
        return STATE_IDLE;
    }
}
