using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class DialogManager : MonoBehaviour
{
    [Header("UI Redferences")]
    public TextMeshProUGUI dialogText;
    public TextMeshProUGUI nameText;
    public GameObject dialogBox;
    public GameObject nameBox;
    // public GameObject ClueImagePanel;
    // public GameObject skipButton;
    // public Image ClueImagePanel_Image;

    [Header("Dialog Settings")]
    public float TypeDelay = 0.1f;

    public string[] dialogLines; // 대화창에 띄울 대사들
    public Sprite[] dialogSprites; // 대화창에 띄울 이미지들
    public int currentLine; // 현재 대화 위치
    public bool isTyping = false; // 아직 출력 중인지
    private bool isClicked = false;

    [Header("Effects")]
    public Image blackImage;
    public float FadeOutTime = 1f;

    public static DialogManager instance;

    private Coroutine enumerator = null;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // 씬 이동해도 유지
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    void Update()
    {
        if (dialogBox != null && !dialogBox.activeInHierarchy) return;

        if (((Input.GetMouseButtonUp(0) || Input.GetKeyDown(KeyCode.Space)) && !isTyping) || isClicked)
        {
            isClicked = false;
            NextLine();
        }
    }

    public void ShowDialog(Dialogue_Lines nPC_Dialogue_Lines)
    { // 외부에서 대화를 시작시킬떄 이 함수로 대사들을 보내줌, 사람인지 오브젝트인지 bool로 전달받음

        if (enumerator != null) StopCoroutine(enumerator);

        dialogLines = nPC_Dialogue_Lines.lines; // 전달받은 대사로 바꿔주고
        dialogSprites = nPC_Dialogue_Lines.sprites; // 전달받은 스프라이트로 바꿔주고
        TypeDelay = nPC_Dialogue_Lines.typeDelay; // 사람마다 속도가 달라질수있게
        currentLine = 0; // 대화위치 초기화 해주고

        //ClueImagePanel.SetActive(false); // 이미지 패널도 지우고
        dialogText.text = ""; // 이전 대사도 전부 지우고
        

        CheckIfName(); // 대사가 이름인지 확인, 이름일 경우 nameText바꿔주고 current++ 해줌

        //dialogText.text = dialogLines[currentLine]; // 첫번째 대사 띄워주고
        dialogBox.SetActive(true); // 대화상자 활성화해주고
        nameBox.SetActive(nPC_Dialogue_Lines.isPerson); // 사람이면 이름 보이고 오브젝트면 안보이고

        enumerator = StartCoroutine(TypeByword(dialogLines[currentLine]));
    }
    private void NextLine()
    {
        currentLine++;
        if (currentLine >= dialogLines.Length)
        {
            EndDialog();
            return;
        }

        CheckIfName();

        if (enumerator != null) StopCoroutine(enumerator);
        enumerator = StartCoroutine(TypeByword(dialogLines[currentLine]));
    }
    public void EndDialog()
    {
        dialogBox.SetActive(false);
        //ClueImagePanel.SetActive(false);
        //skipButton.SetActive(false);
        enumerator = null;
        //AudioManager.instance.StopDialog();
    }
    public void Skip()
    {
        //AudioManager.instance.StopDialog();
        dialogBox.SetActive(false);
        // ClueImagePanel.SetActive(false);
        // skipButton.SetActive(false);
        dialogLines = null;
        dialogSprites = null;
        currentLine = 0;
        if (blackImage.gameObject.activeInHierarchy)
        {
            //StartCoroutine(Fade.instance.FadeIn());
        }
    }
    private IEnumerator TypeByword(string sentence)
    { // 글자 하나하나씩 출력
        isTyping = true;
        dialogText.text = "";
        bool typing = false;

        int len = sentence.Length;
        for (int i = 0; i < len; i++)
        {
            if (sentence[i] == '\\' && i + 1 < len)
            {
                i++;
                if (sentence[i] == '.')
                { // 0.25초 대기
                    typing = false;
                    //AudioManager.instance.StopDialog();
                    yield return new WaitForSeconds(0.25f);
                }
                else if (sentence[i] == 'l')
                { // 1초 대기
                    typing = false;
                    //AudioManager.instance.StopDialog();
                    yield return new WaitForSeconds(1f);
                }
                else if (sentence[i] == '!')
                { // 입력 대기
                    typing = false;
                    //AudioManager.instance.StopDialog();
                    yield return WaitForPlayerInput();
                }
                // else if (sentence[i] == 'i')
                // { // 이미지 띄우기 or 내리기
                //     int num = sentence[i + 1] - '0';
                //     if (num == 0) ClueImagePanel.SetActive(false);
                //     else
                //     {
                //         ClueImagePanel.SetActive(true);
                //         ClueImagePanel_Image.sprite = dialogSprites[num - 1];
                //     }
                //     i++;
                // }
                else if (sentence[i] == 'b')
                {
                    typing = false;
                    //AudioManager.instance.StopDialog();
                    if (!blackImage.gameObject.activeInHierarchy)
                    {
                        dialogBox.SetActive(false);
                        //yield return StartCoroutine(Fade.instance.FadeOut());
                        dialogBox.SetActive(true);

                    }
                    else
                    {
                        dialogBox.SetActive(false);
                        //yield return StartCoroutine(Fade.instance.FadeIn());
                        dialogBox.SetActive(true);
                    }
                }
                else if (sentence[i] == 'n')
                {
                    nameBox.SetActive(false);
                }
                else if (sentence[i] == 'c')
                {
                    typing = false;
                    //AudioManager.instance.StopDialog();
                    string choiceString = "";
                    if (sentence[i + 1] == '[')
                    {
                        for (i = i + 2; sentence[i] != ']'; i++)
                        {
                            choiceString += sentence[i];
                        }
                    }
                    // 입력으로 \\c[예:3-아니오:5] 이렇게 들어옴

                    string[] choiceParts = choiceString.Split('-'); // 예:3, 아니오:5 이렇게 나뉨
                    string[] choiceTexts = new string[choiceParts.Length]; // choicdParts크기만큼 string배열 생성
                    int[] choiceTargets = new int[choiceParts.Length]; // 똑같이 int배열 생성

                    for (int j = 0; j < choiceParts.Length; j++)
                    {
                        string[] pair = choiceParts[j].Split(':'); // 예, 3 이렇네 나뉨
                        choiceTexts[j] = pair[0]; // 예 는 버튼 text에 사용할것이고
                        choiceTargets[j] = int.Parse(pair[1]); // 3은 넘어갈 부분에 사용할것
                    }
                    //DialogChoiceManager.Instance.ShowChoiceBox(choiceTexts);

                    //yield return DialogChoiceManager.Instance.WaitForPlayerChoice();
                    //int selected = DialogChoiceManager.Instance.GetSelectedChoice();
                    //DialogChoiceManager.Instance.CloseChoiceBox();

                    //currentLine = choiceTargets[selected];
                    StartCoroutine(TypeByword(dialogLines[currentLine]));
                    yield break;
                }
                else if (sentence[i] == 'f')
                {
                    // 입력으로 \\f[HaveAll:3-Else:5] 이렇게 들어옴
                    string condString = "";
                    if (sentence[i + 1] == '[')
                    {
                        for (i = i + 2; sentence[i] != ']'; i++)
                        {
                            condString += sentence[i];
                        }
                    }
                    string[] parts = condString.Split('-');
                    string conditionKey = parts[0].Split(':')[0];
                    int trueTarget = int.Parse(parts[0].Split(':')[1]);

                    int falseTarget = -1;
                    if (parts.Length > 1 && parts[1].StartsWith("Else:"))
                    {
                        falseTarget = int.Parse(parts[1].Split(':')[1]);
                    }

                    Debug.Log(parts);

                    //bool result = ConditionManager.instance.checkCondition(conditionKey);
                    //currentLine = result ? trueTarget : falseTarget;
                    StartCoroutine(TypeByword(dialogLines[currentLine]));
                    yield break;
                }
                else if (sentence[i] == 's')
                {
                    string str = "";
                    if (sentence[i + 1] == '[')
                    {
                        for (i = i + 2; sentence[i] != ']'; i++)
                        {
                            str += sentence[i];
                        }
                    }
                    string[] parts = str.Split('-');
                    // 스크립트 찾기
                    MonoBehaviour script = FindObjectOfType(System.Type.GetType(parts[0])) as MonoBehaviour;
                    if (script != null)
                    {
                        // 실행할 메서드 호출 (예: public void Execute() )
                        script.Invoke(parts[1], 0f); // Execute라는 메서드 호출
                    }
                }
                else if (sentence[i] == 'e') // 대화 종료
                {
                    EndDialog();
                    yield break;
                }
            }
            else
            {
                dialogText.text += sentence[i];
                if (sentence[i] != ' ' && !typing)
                {
                    //AudioManager.instance.StartDialog();
                    typing = true;
                }
                yield return new WaitForSeconds(TypeDelay);
            }
        }
        //AudioManager.instance.StopDialog();
        isTyping = false;
    }
    IEnumerator WaitForPlayerInput()
    {
        while (!Input.GetKeyDown(KeyCode.Space) && !Input.GetButtonDown("Fire1"))
        {
            yield return null;
        }
        yield return null;
    }

    public void CheckIfName()
    { // 현재 대사 위치에 이름이 들어있는지 확인

        if (dialogLines[currentLine].StartsWith("n-"))
        { // 대사가 n-로 시작하면 이름이라는 것

            nameText.text = dialogLines[currentLine].Replace("n-", ""); // nameText 바꿔주고

            currentLine++; // 다음 대사로 넘겨줌
        }
    }
}

///
/// DialogManager는 canvas에다가 넣어두기
/// 전체적으로 관리하는 느낌의 스크립트임
///