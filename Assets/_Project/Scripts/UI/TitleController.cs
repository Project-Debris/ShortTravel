
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;

public class TitleMenuController : MonoBehaviour
{
    [System.Serializable]
    public class MenuItem
    {
        public GameObject root;
        public TMP_Text text;
        public TMP_Text cursor;
    }

    private enum ConfirmAction
    {
        NewGame,
        Quit
    }

    [Header("Title Menu")]
    [SerializeField] private MenuItem newGame;
    [SerializeField] private MenuItem continueGame;
    [SerializeField] private MenuItem options;
    [SerializeField] private MenuItem credits;
    [SerializeField] private MenuItem quit;

    [Header("Confirm Panel")]
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private TMP_Text confirmMessage;
    [SerializeField] private MenuItem yesButton;
    [SerializeField] private MenuItem noButton;

    [Header("Menu Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = Color.yellow;


    private readonly List<MenuItem> menuItems = new();
    private readonly List<MenuItem> confirmItems = new();

    private int selectedIndex = 0;
    private int confirmIndex = 1;

    private bool isConfirmOpen = false;
    private ConfirmAction currentAction;

    private const string SAVE_KEY = "HasSaveData";

    private bool HasSaveData =>
        PlayerPrefs.GetInt(SAVE_KEY, 0) == 1;//저장된 데이터가 있는지 여부. 저장 시 1로 변경하기

    private void Start()
    {
        confirmPanel.SetActive(false);

        SetupMenu();
        UpdateMenuVisuals();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (isConfirmOpen)
        {
            HandleConfirmInput();
            return;
        }

        HandleMenuInput();
    }

    // 메뉴 초기화
    private void SetupMenu()
    {
        menuItems.Clear();

        if (HasSaveData)
        {
            menuItems.Add(continueGame);
            menuItems.Add(newGame);
        }
        else
        {
            menuItems.Add(newGame);
            menuItems.Add(continueGame);
        }

        menuItems.Add(options);
        menuItems.Add(credits);
        menuItems.Add(quit);

        for (int i = 0; i < menuItems.Count; i++)
        {
            MenuItem item = menuItems[i];

            item.root.SetActive(true);
            item.root.transform.SetSiblingIndex(i);
        }


        selectedIndex = 0;

        confirmItems.Clear();
        confirmItems.Add(yesButton);
        confirmItems.Add(noButton);
    }


    private bool IsItemEnabled(MenuItem item)
    {
        if (item == continueGame)
            return HasSaveData;

        return true;
    }

    // 타이틀 메뉴 입력
    private void HandleMenuInput()
    {
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            MoveSelection(-1);

        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            MoveSelection(1);

        if (Keyboard.current.zKey.wasPressedThisFrame)
            SelectMenu();
    }

    // 메뉴 이동
    private void MoveSelection(int direction)
    {
        int nextIndex = selectedIndex;

        nextIndex += direction;

        if (nextIndex < 0)
            nextIndex = menuItems.Count - 1;

        if (nextIndex >= menuItems.Count)
            nextIndex = 0;
        

        selectedIndex = nextIndex;

        UpdateMenuVisuals();
    }

    // 선택된 메뉴 실행
    private void SelectMenu()
    {
        MenuItem selected = menuItems[selectedIndex];

        if (selected == newGame)
        {
            if (HasSaveData)
            {
                OpenConfirm(
                    "Are you sure you want to overwrite the existing save data?",
                    ConfirmAction.NewGame
                );
            }
            else
            {
                StartNewGame();
            }
        }
        else if (selected == continueGame)
        {
            ContinueGame();
        }
        else if (selected == options)
        {
            // 추후 설정 화면 연결
        }
        else if (selected == credits)
        {
            // 추후 크레딧 화면 연결
        }
        else if (selected == quit)
        {
            OpenConfirm(
                "Are you sure you want to quit the game?",
                ConfirmAction.Quit
            );
        }
    }

    // 확인창 열기
    private void OpenConfirm(string message, ConfirmAction action)
    {
        isConfirmOpen = true;
        currentAction = action;

        confirmMessage.text = message;
        confirmPanel.SetActive(true);

        // 기본 선택은 아니오
        confirmIndex = 1;

        UpdateConfirmVisuals();
    }

    // 확인창 입력
    private void HandleConfirmInput()
    {
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame ||
            Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            confirmIndex = 1 - confirmIndex;
            UpdateConfirmVisuals();
        }

        if (Keyboard.current.zKey.wasPressedThisFrame)
        {
            if (confirmIndex == 0)
                ConfirmYes();
            else
                CloseConfirm();
        }

        if (Keyboard.current.xKey.wasPressedThisFrame ||
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseConfirm();
        }
    }

    // 확인 선택
    private void ConfirmYes()
    {
        ConfirmAction action = currentAction;

        CloseConfirm();

        if (action == ConfirmAction.NewGame)
        {
            StartNewGame();
        }
        else if (action == ConfirmAction.Quit)
        {
            Application.Quit();
        }
    }

    // 선택 확정시 실행될 함수들
    private void StartNewGame()
    {
        PlayerPrefs.SetInt("LoadGame", 0);//이번 실행이 새게임이므로 메인 씬 이동하고 기존 데이터 로드하지 않기
        PlayerPrefs.SetInt("IsFirstSave", 1);//메인씬에서 저장할 때마다 확인: 1이면 기존 데이터를 초기화하기

        PlayerPrefs.Save();

        SceneManager.LoadScene("Main_Level");
    }
    private void ContinueGame()
    {
        if (!HasSaveData)
            return;

        PlayerPrefs.SetInt("LoadGame", 1);//이번 실행이 이어하기이므로 메인 씬 이동하고 기존 데이터 로드하기
        PlayerPrefs.SetInt("IsFirstSave", 0);

        PlayerPrefs.Save();

        SceneManager.LoadScene("Main_Level");
    }

    // 확인창 닫기
    private void CloseConfirm()
    {
        isConfirmOpen = false;
        confirmPanel.SetActive(false);

        UpdateMenuVisuals();
    }

    // 타이틀 메뉴 시각적 갱신
    private void UpdateMenuVisuals()
    {
        for (int i = 0; i < menuItems.Count; i++)
        {
            MenuItem item = menuItems[i];

            bool selected = i == selectedIndex;
            bool enabled = IsItemEnabled(item);

            item.cursor.enabled = selected;

            item.text.color = !enabled ? normalColor : selected ? selectedColor : normalColor;
        }
    }

    // 확인창 시각적 갱신
    private void UpdateConfirmVisuals()
    {
        for (int i = 0; i < confirmItems.Count; i++)
        {
            MenuItem item = confirmItems[i];

            bool selected = i == confirmIndex;

            item.cursor.enabled = selected;

            item.text.color = selected
                ? selectedColor
                : normalColor;
        }
    }
}
