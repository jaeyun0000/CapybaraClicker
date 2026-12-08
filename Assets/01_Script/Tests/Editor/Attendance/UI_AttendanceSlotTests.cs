using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// 출석 칸 UI_AttendanceSlot.SetState가 상태마다 Check와 Highlight를 바르게 켜고 끄는지 확인하는 테스트.
public class UI_AttendanceSlotTests
{
    private const string CheckName = "Check";
    private const string HighlightName = "Highlight";
    private const string CheckField = "_check";
    private const string HighlightField = "_highlight";

    private GameObject _slotObject;
    private GameObject _check;
    private GameObject _highlight;
    private UI_AttendanceSlot _slot;

    [SetUp]
    public void SetUp()
    {
        // 칸 오브젝트와 자식 Check, Highlight를 만든다.
        _slotObject = new GameObject("Slot");
        _slot = _slotObject.AddComponent<UI_AttendanceSlot>();
        _check = new GameObject(CheckName);
        _check.transform.SetParent(_slotObject.transform);
        _highlight = new GameObject(HighlightName);
        _highlight.transform.SetParent(_slotObject.transform);

        // 직렬화 필드에 Check, Highlight를 연결한다.
        SerializedObject serializedSlot = new SerializedObject(_slot);
        serializedSlot.FindProperty(CheckField).objectReferenceValue = _check;
        serializedSlot.FindProperty(HighlightField).objectReferenceValue = _highlight;
        serializedSlot.ApplyModifiedPropertiesWithoutUndo();
    }

    [TearDown]
    public void TearDown()
    {
        // 만든 칸 오브젝트를 지운다. 자식도 함께 지워진다.
        Object.DestroyImmediate(_slotObject);
    }

    // 정상 9
    [Test]
    public void 둘_다_꺼진_칸에_Done을_넘기면_Check만_켜진다()
    {
        // 준비: Check와 Highlight를 모두 끈다.
        _check.SetActive(false);
        _highlight.SetActive(false);

        // 실행: Done을 넘긴다.
        _slot.SetState(SlotState.Done);

        // 확인: Check는 켜지고 Highlight는 꺼져야 한다.
        Assert.That(_check.activeSelf, Is.True);
        Assert.That(_highlight.activeSelf, Is.False);
    }

    // 정상 10
    [Test]
    public void 둘_다_꺼진_칸에_Ready를_넘기면_Highlight만_켜진다()
    {
        // 준비: Check와 Highlight를 모두 끈다.
        _check.SetActive(false);
        _highlight.SetActive(false);

        // 실행: Ready를 넘긴다.
        _slot.SetState(SlotState.Ready);

        // 확인: Highlight는 켜지고 Check는 꺼져야 한다.
        Assert.That(_highlight.activeSelf, Is.True);
        Assert.That(_check.activeSelf, Is.False);
    }

    // 정상 11
    [Test]
    public void 둘_다_켜진_칸에_Wait를_넘기면_둘_다_꺼진다()
    {
        // 준비: Check와 Highlight를 모두 켠다.
        _check.SetActive(true);
        _highlight.SetActive(true);

        // 실행: Wait를 넘긴다.
        _slot.SetState(SlotState.Wait);

        // 확인: 둘 다 꺼져야 한다.
        Assert.That(_check.activeSelf, Is.False);
        Assert.That(_highlight.activeSelf, Is.False);
    }

    // 경계 17
    [Test]
    public void Highlight만_켜진_칸에_Done을_넘기면_Check만_켜진다()
    {
        // 준비: 프리팹 Slot2처럼 Highlight만 켠다.
        _check.SetActive(false);
        _highlight.SetActive(true);

        // 실행: Done을 넘긴다.
        _slot.SetState(SlotState.Done);

        // 확인: Check는 켜지고 Highlight는 꺼져야 한다.
        Assert.That(_check.activeSelf, Is.True);
        Assert.That(_highlight.activeSelf, Is.False);
    }

    // 경계 18
    [Test]
    public void Check만_켜진_칸에_Ready를_넘기면_Highlight만_켜진다()
    {
        // 준비: 프리팹 Slot1처럼 Check만 켠다.
        _check.SetActive(true);
        _highlight.SetActive(false);

        // 실행: Ready를 넘긴다.
        _slot.SetState(SlotState.Ready);

        // 확인: Highlight는 켜지고 Check는 꺼져야 한다.
        Assert.That(_highlight.activeSelf, Is.True);
        Assert.That(_check.activeSelf, Is.False);
    }
}
