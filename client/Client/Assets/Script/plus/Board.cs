using System.Collections;
using System.Collections.Generic;
using NUnit.Framework.Internal;
using UnityEngine;

public class Board : MonoBehaviour
{
	[SerializeField]
	private	GameObject	tilePrefab;								// 숫자 타일 프리팹
	[SerializeField]
	private	Transform	tilesParent;							// 타일이 배치되는 "Board" 오브젝트의 Transform

	private	List<Tile>	tileList;								// 생성한 타일 정보 저장
	[SerializeField]
	private	Vector2Int	puzzleSize = new Vector2Int(4, 4);		// 4x4 퍼즐
	private	float		neighborTileDistance = 102;				// 인접한 타일 사이의 거리. 별도로 계산할 수도 있다.

	public	Vector3		EmptyTilePosition { set; get; }			// 빈 타일의 위치
	public	int			Playtime { private set; get; } = 0;		// 게임 플레이 시간
	public	int			MoveCount { private set; get; } = 0;	// 이동 횟수

	public Q1 Q1;
	public Q5 Q5;
	private IEnumerator Start()
	{
		tileList = new List<Tile>();

		SpawnTiles();

		UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(tilesParent.GetComponent<RectTransform>());

		// 현재 프레임이 종료될 때까지 대기
		yield return new WaitForEndOfFrame();

		// tileList에 있는 모든 요소의 SetCorrectPosition() 메소드 호출
		tileList.ForEach(x => x.SetCorrectPosition());

		StartCoroutine("OnSuffle");
		// 게임시작과 동시에 플레이시간 초 단위 연산
		// StartCoroutine("CalculatePlaytime");
	}

	private void SpawnTiles()
	{
		for ( int y = 0; y < puzzleSize.y; ++ y )
		{
			for ( int x = 0; x < puzzleSize.x; ++ x )
			{
				GameObject clone = Instantiate(tilePrefab, tilesParent);
				Tile tile = clone.GetComponent<Tile>();

				tile.Setup(this, puzzleSize.x * puzzleSize.y, y * puzzleSize.x + x + 1);

				tileList.Add(tile);
			}
		}
	}

	private IEnumerator OnSuffle()
	{
		bool solvable = false;

		while (!solvable)
		{
			float current = 0;
			float percent = 0;
			float time = 1.5f;

			while (percent < 1)
			{
				current += Time.deltaTime;
				percent = current / time;

				int index = Random.Range(0, tileList.Count);
				tileList[index].transform.SetAsLastSibling();

				yield return null;
			}

			// 리스트 마지막 타일이 항상 빈칸 타일이라고 가정
			EmptyTilePosition = tileList[tileList.Count - 1]
				.GetComponent<RectTransform>().localPosition;

			// 셔플 결과가 풀 수 있는 퍼즐인지 확인
			solvable = IsSolvable();
		}
	}


	public void IsMoveTile(Tile tile)
	{
		if ( Vector3.Distance(EmptyTilePosition, tile.GetComponent<RectTransform>().localPosition) == neighborTileDistance)
		{
			Vector3 goalPosition = EmptyTilePosition;

			EmptyTilePosition = tile.GetComponent<RectTransform>().localPosition;

			tile.OnMoveTo(goalPosition);

			// 타일을 이동할 때마다 이동 횟수 증가
			MoveCount ++;
		}
	}

	public void IsGameOver()
	{
		List<Tile> tiles = tileList.FindAll(x => x.IsCorrected == true);

		Debug.Log("Correct Count : "+tiles.Count);
		if ( tiles.Count == puzzleSize.x * puzzleSize.y - 1 )
		{
			Debug.Log("GameClear");
			Q1?.answer_enter("horizon");
			Q5?.answer_enter("horizon");
		}
	}
	private bool IsSolvable()
	{
		int h = puzzleSize.y;
		int w = puzzleSize.x;
		int n = h * w;

		List<int> seq = new List<int>(n);
		int blankIndex = -1;
		int index = 0;

		// GridLayoutGroup 기준: 자식 순서 = 퍼즐의 위에서 아래, 왼쪽에서 오른쪽
		foreach (Transform child in tilesParent)
		{
			Tile t = child.GetComponent<Tile>();

			// TODO: 여기서 t.Number 를 실제 숫자 프로퍼티 이름으로 바꿔주세요
			int v = t.Numeric;

			// 마지막 번호(예: 16)를 빈칸(0)으로 취급
			if (v == n) v = 0;
			if (v == 0) blankIndex = index;

			seq.Add(v);
			index++;
		}

		int inv = InversionCount(seq);

		int rowFromTop = blankIndex / w;	// 0부터 시작
		int rowFromBottom = h - rowFromTop; // 1부터 시작

		if (w % 2 == 1)
		{
			// 가로 칸 홀수
			return inv % 2 == 0;
		}
		else
		{
			// 가로 칸 짝수
			return (rowFromBottom % 2 == 0 && inv % 2 == 1) ||
				(rowFromBottom % 2 == 1 && inv % 2 == 0);
		}
	}

	private int InversionCount(List<int> seq)
	{
		List<int> a = new List<int>();
		for (int i = 0; i < seq.Count; i++)
		{
			if (seq[i] != 0) a.Add(seq[i]);
		}

		int inv = 0;
		for (int i = 0; i < a.Count; i++)
		{
			for (int j = i + 1; j < a.Count; j++)
			{
				if (a[i] > a[j]) inv++;
			}
		}
		return inv;
	}

}
