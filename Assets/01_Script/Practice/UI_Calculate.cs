using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 숫자 두 개를 입력받아 버튼을 누르면 서버에서 계산한 결과를 글자로 보여 주는 계산기 UI
public class UI_Calculate : MonoBehaviour
{
    // 계산 종류. 이름을 소문자로 바꾼 것이 서버의 경로가 된다(add, sub, mul, div)
    private enum OperationType
    {
        Add,
        Sub,
        Mul,
        Div
    }

    // 서버가 돌려주는 {"result": 3} 모양을 읽는 클래스
    [Serializable]
    private class CalculateResult
    {
        public double result;
    }

    // 서버가 실패할 때 돌려주는 {"detail": "..."} 모양을 읽는 클래스
    [Serializable]
    private class ErrorDetail
    {
        public string detail;
    }

    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;
    [SerializeField] private TextMeshProUGUI _resultText;

    private void Start()
    {
        // 버튼마다 계산 종류를 정해 같은 메서드에 잇는다
        _addButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Add));
        _subButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Sub));
        _mulButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Mul));
        _divButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Div));
    }

    private async void OnOperationButtonClick(OperationType type)
    {
        // 입력칸의 글자를 숫자로 바꾼다. 숫자가 아니면 안내하고 끝낸다
        if (!int.TryParse(_number1Input.text, out int number1) || !int.TryParse(_number2Input.text, out int number2))
        {
            _resultText.text = "숫자를 넣어 주세요";
            return;
        }

        // 서버에 계산을 요청하고 답이 올 때까지 기다린다
        _resultText.text = "계산 중...";
        Dictionary<string, string> parameters = new Dictionary<string, string>
        {
            { "number1", number1.ToString() },
            { "number2", number2.ToString() }
        };
        string path = $"/{type.ToString().ToLowerInvariant()}";
        ServerResponse response = await ServerApi.GetAsync(path, parameters);

        // 서버에 닿지 못했으면 안내한다
        if (response.StatusCode == 0)
        {
            _resultText.text = "서버에 연결할 수 없습니다";
            return;
        }

        // 서버가 실패로 답했으면 서버가 보낸 이유를 보여 준다
        if (!response.IsSuccess)
        {
            _resultText.text = JsonUtility.FromJson<ErrorDetail>(response.Body).detail;
            return;
        }

        // 받은 결과를 글자로 보여 준다
        _resultText.text = $"결과: {JsonUtility.FromJson<CalculateResult>(response.Body).result}";
    }
}
