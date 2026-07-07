using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{
    private TextMeshProUGUI textNumeric;
    private Board board;
    private Vector3 correctPosition;
    private Button tileButton;  // 버튼 참조

    public bool IsCorrected { private set; get; } = false;

    private int numeric;
    public int Numeric
    {
        set
        {
            numeric = value;
            textNumeric.text = numeric.ToString();
        }
        get => numeric;
    }

    public void Setup(Board board, int hideNumeric, int numeric)
    {
        this.board = board;
        textNumeric = GetComponentInChildren<TextMeshProUGUI>();
        tileButton = GetComponentInChildren<Button>(); // 버튼 가져오기
        tileButton.onClick.AddListener(OnTileButtonClicked); // 클릭 이벤트 등록

        Numeric = numeric;
        if (Numeric == hideNumeric)
        {
            GetComponent<UnityEngine.UI.Image>().enabled = false;
            textNumeric.enabled = false;
            tileButton.interactable = false; // 빈칸이면 버튼 비활성화
        }
    }
	public void SetCorrectPosition()
	{
		correctPosition = GetComponent<RectTransform>().localPosition;
	}
    private void OnTileButtonClicked()
    {
        board.IsMoveTile(this);
    }

	public void OnMoveTo(Vector3 end)
	{
		StartCoroutine("MoveTo", end);
	}

	private IEnumerator MoveTo(Vector3 end)
	{
		float	current  = 0;
		float	percent  = 0;
		float	moveTime = 0.1f;
		Vector3	start	 = GetComponent<RectTransform>().localPosition;

		while ( percent < 1 )
		{
			current += Time.deltaTime;
			percent = current / moveTime;

			GetComponent<RectTransform>().localPosition = Vector3.Lerp(start, end, percent);

			yield return null;
		}

        IsCorrected = Vector3.Distance(
            correctPosition,
            GetComponent<RectTransform>().localPosition
        ) < 0.1f;
		board.IsGameOver();
	}
}

