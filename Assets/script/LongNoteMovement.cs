using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LineRenderer))]
public class LongNoteMovement : MonoBehaviour
{
    public static List<LongNoteMovement> ActiveLongNotes = new List<LongNoteMovement>();

    private enum LongNoteState
    {
        Waiting,
        Holding,
        Failed,
        Finished
    }

    [Header("Note Info")]
    public NoteSide side;

    [Header("Movement")]
    public float speed = 3f;
    public Vector2 centerPosition;

    [Header("Hit Ring")]
    public float hitInnerRadius = 1.8f;
    public float hitOuterRadius = 2.2f;

    [Header("Judgement")]
    public float perfectWindow = 0.2f;
    public float goodPadding = 0.4f;

    [Header("Long Note Shape")]
    public float longLength = 5f;
    public float curveAmount = 0f;
    public int curveDirection = 1;
    public int segments = 80;
    public float lineWidth = 0.45f;
    public int sortingOrder = 8;

    [Header("Hold Visual")]
    public float holdStartTrim = 0.05f;

    private LineRenderer lineRenderer;
    private Vector2 headPosition;
    private Vector2 moveDirection;

    private LongNoteState state = LongNoteState.Waiting;

    // 앞에서부터 얼마나 잘랐는지.
    // 이 값은 절대 줄어들지 않음.
    private float visibleStartT = 0f;

    public float HeadDistanceFromCenter
    {
        get { return Vector2.Distance(headPosition, centerPosition); }
    }

    public float HeadFrontDistance
    {
        get { return HeadDistanceFromCenter - lineWidth * 0.5f; }
    }

    public float HitCenterRadius
    {
        get { return (hitInnerRadius + hitOuterRadius) / 2f; }
    }

    public float DistanceToPerfect
    {
        get { return Mathf.Abs(HeadFrontDistance - HitCenterRadius); }
    }

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    private void OnEnable()
    {
        if (!ActiveLongNotes.Contains(this))
        {
            ActiveLongNotes.Add(this);
        }
    }

    private void OnDisable()
    {
        ActiveLongNotes.Remove(this);
    }

    public void Init(
        NoteSide noteSide,
        Vector2 spawnPosition,
        Vector2 center,
        float innerRadius,
        float outerRadius,
        float notePerfectWindow,
        float noteGoodPadding,
        float noteLongLength,
        float noteCurveAmount,
        int noteCurveDirection,
        float noteLineWidth,
        float noteSpeed
    )
    {
        side = noteSide;
        headPosition = spawnPosition;
        centerPosition = center;

        hitInnerRadius = innerRadius;
        hitOuterRadius = outerRadius;

        perfectWindow = notePerfectWindow;
        goodPadding = noteGoodPadding;

        longLength = noteLongLength;
        curveAmount = noteCurveAmount;
        curveDirection = noteCurveDirection;
        lineWidth = noteLineWidth;
        speed = noteSpeed;

        moveDirection = (centerPosition - spawnPosition).normalized;

        state = LongNoteState.Waiting;
        visibleStartT = 0f;

        SetupLineRenderer();
        DrawLongNote();
    }

    private void SetupLineRenderer()
    {
        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
        }

        lineRenderer.useWorldSpace = true;
        lineRenderer.positionCount = segments + 1;

        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;

        lineRenderer.numCapVertices = 10;
        lineRenderer.numCornerVertices = 10;

        lineRenderer.sortingOrder = sortingOrder;

        if (lineRenderer.sharedMaterial == null)
        {
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        }

        if (side == NoteSide.Red)
        {
            lineRenderer.startColor = new Color(1f, 0.1f, 0.1f, 1f);
            lineRenderer.endColor = new Color(1f, 0.1f, 0.1f, 1f);
        }
        else
        {
            lineRenderer.startColor = new Color(0.1f, 0.2f, 1f, 1f);
            lineRenderer.endColor = new Color(0.1f, 0.2f, 1f, 1f);
        }
    }

    private void Update()
    {
        if (state == LongNoteState.Finished) return;

        headPosition += moveDirection * speed * Time.deltaTime;

        if (state == LongNoteState.Waiting)
        {
            if (HeadFrontDistance < hitInnerRadius - goodPadding)
            {
                FailLongNote();
            }
        }
        else if (state == LongNoteState.Holding)
        {
            // 누르고 있는 동안에는 판정선 기준으로 앞부분을 계속 자름
            TrimByBoundary(HitCenterRadius);

            if (!IsHoldKeyPressed())
            {
                FailLongNote();
            }
        }
        else if (state == LongNoteState.Failed)
        {
            // 실패한 뒤에는 중앙을 지나면서 자연스럽게 사라짐
            TrimByBoundary(0f);
        }

        DrawLongNote();

        if (visibleStartT >= 0.99f || lineRenderer.positionCount <= 1)
        {
            FinishLongNote();
        }
    }

    private void TrimByBoundary(float boundaryRadius)
    {
        float headOuterDistance = Vector2.Dot(headPosition - centerPosition, -moveDirection);

        float newStartT = (boundaryRadius - headOuterDistance) / longLength;
        newStartT = Mathf.Clamp01(newStartT);

        if (newStartT > visibleStartT)
        {
            visibleStartT = newStartT;
        }
    }

    private void DrawLongNote()
    {
        if (lineRenderer == null) return;

        if (visibleStartT >= 0.99f)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        List<Vector3> points = new List<Vector3>();

        Vector2 perpendicular = new Vector2(-moveDirection.y, moveDirection.x) * curveDirection;

        // visibleStartT 위치를 첫 점으로 넣어서 바로 잘린 것처럼 보이게 함
        points.Add(GetPointPosition(visibleStartT, perpendicular));

        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;

            if (t <= visibleStartT) continue;

            points.Add(GetPointPosition(t, perpendicular));
        }

        if (points.Count <= 1)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        lineRenderer.positionCount = points.Count;

        for (int i = 0; i < points.Count; i++)
        {
            lineRenderer.SetPosition(i, points[i]);
        }
    }

    private Vector2 GetPointPosition(float t, Vector2 perpendicular)
    {
        Vector2 basePosition = headPosition - moveDirection * longLength * t;
        Vector2 curveOffset = perpendicular * Mathf.Sin(t * Mathf.PI) * curveAmount;

        return basePosition + curveOffset;
    }

    private bool IsHoldKeyPressed()
    {
        if (Keyboard.current == null) return false;

        if (side == NoteSide.Red)
        {
            return Keyboard.current.jKey.isPressed;
        }

        return Keyboard.current.fKey.isPressed;
    }

    public JudgeType GetJudgeType()
    {
        if (state != LongNoteState.Waiting)
        {
            return JudgeType.None;
        }

        float perfectDistance = Mathf.Abs(HeadFrontDistance - HitCenterRadius);

        if (perfectDistance <= perfectWindow)
        {
            return JudgeType.Perfect;
        }

        if (HeadFrontDistance >= hitInnerRadius - goodPadding &&
            HeadFrontDistance <= hitOuterRadius + goodPadding)
        {
            return JudgeType.Good;
        }

        return JudgeType.None;
    }

    public bool StartHold()
    {
        if (state != LongNoteState.Waiting)
        {
            return false;
        }

        JudgeType judgeType = GetJudgeType();

        if (judgeType == JudgeType.None)
        {
            return false;
        }

        state = LongNoteState.Holding;

        // 누르는 순간 바로 앞부분이 조금 사라지게 함
        visibleStartT = Mathf.Max(visibleStartT, holdStartTrim);

        TrimByBoundary(HitCenterRadius);
        DrawLongNote();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.Judge(side, judgeType);
        }

        return true;
    }

    private void FailLongNote()
    {
        if (state == LongNoteState.Failed || state == LongNoteState.Finished)
        {
            return;
        }

        state = LongNoteState.Failed;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.Judge(side, JudgeType.Miss);
        }

        Debug.Log(side + " LONG NOTE FAILED");
    }

    private void FinishLongNote()
    {
        if (state == LongNoteState.Finished) return;

        state = LongNoteState.Finished;
        Destroy(gameObject);
    }

    public static bool TryStartHold(NoteSide inputSide)
    {
        LongNoteMovement targetNote = null;
        float closestDistance = float.MaxValue;

        foreach (LongNoteMovement note in ActiveLongNotes)
        {
            if (note == null) continue;
            if (note.state != LongNoteState.Waiting) continue;
            if (note.side != inputSide) continue;

            float distance = note.DistanceToPerfect;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                targetNote = note;
            }
        }

        if (targetNote == null)
        {
            return false;
        }

        return targetNote.StartHold();
    }
}