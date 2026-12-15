
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class CharacterSelectManager : MonoBehaviour
{
    [Header("1P設定")]
    public RectTransform cursor1P;
    public RectTransform[] redPoints = new RectTransform[7];

    [Header("2P設定")]
    public RectTransform cursor2P;
    public RectTransform[] bluePoints = new RectTransform[7];

    [Header("決定マーク")]
    public RectTransform[] marks1P = new RectTransform[2];
    public RectTransform[] marks2P = new RectTransform[2];

    public Vector3 markOffset = new Vector3(25, 25, 0);

    [Header("シーン設定")]
    public string nextSceneName;

    // 現在選択している位置
    private int redIndex = 0;
    private int blueIndex = 0;

    // 選択したキャラクターを記録
    public List<int> player1Selections = new List<int>();
    public List<int> player2Selections = new List<int>();

    private bool player1Finished = false;
    private bool player2Finished = false;

    void Start()
    {
        UpdateCursor1P();
        UpdateCursor2P();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // 1P操作
        if (!player1Finished)
        {
            if (Keyboard.current.aKey.wasPressedThisFrame)
            {
                redIndex = (redIndex + 1) % 7;
                UpdateCursor1P();
            }

            if (Keyboard.current.dKey.wasPressedThisFrame)
            {
                redIndex = (redIndex + 6) % 7;
                UpdateCursor1P();
            }

            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                Select1P();
            }
        }

        // 2P操作
        if (!player2Finished)
        {
            if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
            {
                blueIndex = (blueIndex + 6) % 7;
                UpdateCursor2P();
            }

            if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
            {
                blueIndex = (blueIndex + 1) % 7;
                UpdateCursor2P();
            }

            if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            {
                Select2P();
            }
        }

        // 両方が2体ずつ選んだらSpaceで移動
        if (player1Finished && player2Finished)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                CharacterSelectData.player1Selections =
                    new List<int>(player1Selections);

                CharacterSelectData.player2Selections =
                    new List<int>(player2Selections);

                Debug.Log("1P選択：" + string.Join(",", player1Selections));
                Debug.Log("2P選択：" + string.Join(",", player2Selections));

                SceneManager.LoadScene(nextSceneName);
            }
        }
    }

    // 1Pカーソル移動
    void UpdateCursor1P()
    {
        cursor1P.position = redPoints[redIndex].position;
    }

    // 2Pカーソル移動
    void UpdateCursor2P()
    {
        cursor2P.position = bluePoints[blueIndex].position;
    }

    // 1P決定
    void Select1P()
    {
        // ？を選択した場合
        if (redIndex == 6)
        {
            RandomSelect1P();
            return;
        }

        if (player1Selections.Contains(redIndex))
        {
            return;
        }

        AddSelection1P(redIndex);

        if (player1Selections.Count >= 2)
        {
            Finish1P();
        }
        else
        {
            MoveToNextRed();
        }
    }

    // 2P決定
    void Select2P()
    {
        // ？を選択した場合
        if (blueIndex == 6)
        {
            RandomSelect2P();
            return;
        }

        if (player2Selections.Contains(blueIndex))
        {
            return;
        }

        AddSelection2P(blueIndex);

        if (player2Selections.Count >= 2)
        {
            Finish2P();
        }
        else
        {
            MoveToNextBlue();
        }
    }

    // 1Pのキャラクターを追加
    void AddSelection1P(int index)
    {
        player1Selections.Add(index);

        int markIndex = player1Selections.Count - 1;

        marks1P[markIndex].position =
            redPoints[index].position + markOffset;

        marks1P[markIndex].gameObject.SetActive(true);
    }

    // 2Pのキャラクターを追加
    void AddSelection2P(int index)
    {
        player2Selections.Add(index);

        int markIndex = player2Selections.Count - 1;

        marks2P[markIndex].position =
            bluePoints[index].position + markOffset;

        marks2P[markIndex].gameObject.SetActive(true);
    }

    // 1Pランダム選択
    void RandomSelect1P()
    {
        while (player1Selections.Count < 2)
        {
            List<int> candidates = new List<int>();

            for (int i = 0; i < 6; i++)
            {
                if (!player1Selections.Contains(i))
                {
                    candidates.Add(i);
                }
            }

            if (candidates.Count == 0) break;

            int randomIndex = Random.Range(0, candidates.Count);
            int selected = candidates[randomIndex];

            AddSelection1P(selected);
        }

        Finish1P();

        Debug.Log("1Pランダム選択完了！");
    }

    // 2Pランダム選択
    void RandomSelect2P()
    {
        while (player2Selections.Count < 2)
        {
            List<int> candidates = new List<int>();

            for (int i = 0; i < 6; i++)
            {
                if (!player2Selections.Contains(i))
                {
                    candidates.Add(i);
                }
            }

            if (candidates.Count == 0) break;

            int randomIndex = Random.Range(0, candidates.Count);
            int selected = candidates[randomIndex];

            AddSelection2P(selected);
        }

        Finish2P();

        Debug.Log("2Pランダム選択完了！");
    }

    // 1P選択完了
    void Finish1P()
    {
        player1Finished = true;
        cursor1P.gameObject.SetActive(false);

        Debug.Log("1P選択完了！");
    }

    // 2P選択完了
    void Finish2P()
    {
        player2Finished = true;
        cursor2P.gameObject.SetActive(false);

        Debug.Log("2P選択完了！");
    }

    // 1Pの次の未選択位置へ
    void MoveToNextRed()
    {
        for (int i = 0; i < 7; i++)
        {
            redIndex = (redIndex + 1) % 7;

            if (redIndex == 6 ||
                !player1Selections.Contains(redIndex))
            {
                UpdateCursor1P();
                return;
            }
        }
    }

    // 2Pの次の未選択位置へ
    void MoveToNextBlue()
    {
        for (int i = 0; i < 7; i++)
        {
            blueIndex = (blueIndex + 1) % 7;

            if (blueIndex == 6 ||
                !player2Selections.Contains(blueIndex))
            {
                UpdateCursor2P();
                return;
            }
        }
    }
}
