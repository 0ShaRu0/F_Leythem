using System.Collections.Generic;
using UnityEngine;

public class NoteMovement : MonoBehaviour
{
    public static List<NoteMovement> ActiveNotes = new List<NoteMovement>();

    [Header("Note Info")]
    public NoteSide side;

    [Header("Movement")]
    public float speed = 3f;
    public Vector2 centerPosition;

    [Header("Hit Ring")]
    public float hitInnerRadius = 1.8f;
    public float hitOuterRadius = 2.2f;

    [Header("Judgement")]
    public float perfectWindow = 0.15f;
    public float goodPadding = 0.35f;

    [Header("Destroy")]
    public float destroyAtCenterDistance = 0.15f;

    private Vector2 moveDirection;
    private bool isFinished = false;
    private bool missed = false;

    private float noteRadius = 0.5f;

    public float DistanceFromCenter
    {
        get
        {
            return Vector2.Distance(transform.position, centerPosition);
        }
    }

    public float FrontEdgeDistance
    {
        get
        {
            return DistanceFromCenter - noteRadius;
        }
    }

    public float HitCenterRadius
    {
        get
        {
            return (hitInnerRadius + hitOuterRadius) / 2f;
        }
    }

    public float DistanceToPerfect
    {
        get
        {
            return Mathf.Abs(FrontEdgeDistance - HitCenterRadius);
        }
    }

    private void OnEnable()
    {
        if (!ActiveNotes.Contains(this))
        {
            ActiveNotes.Add(this);
        }
    }

    private void OnDisable()
    {
        ActiveNotes.Remove(this);
    }

    public void Init(
        NoteSide noteSide,
        Vector2 spawnPosition,
        Vector2 center,
        float innerRadius,
        float outerRadius,
        float notePerfectWindow,
        float noteGoodPadding,
        float centerDestroyDistance,
        float noteSpeed
    )
    {
        side = noteSide;
        transform.position = spawnPosition;

        centerPosition = center;
        hitInnerRadius = innerRadius;
        hitOuterRadius = outerRadius;

        perfectWindow = notePerfectWindow;
        goodPadding = noteGoodPadding;

        destroyAtCenterDistance = centerDestroyDistance;
        speed = noteSpeed;

        moveDirection = (centerPosition - spawnPosition).normalized;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            if (side == NoteSide.Red)
            {
                sr.color = Color.red;
            }
            else
            {
                sr.color = Color.blue;
            }

            sr.sortingOrder = 20;

            noteRadius = Mathf.Max(sr.bounds.extents.x, sr.bounds.extents.y);
        }
    }

    private void Update()
    {
        if (isFinished) return;

        transform.position += (Vector3)(moveDirection * speed * Time.deltaTime);

        // GOOD 범위보다 안쪽으로 지나가면 MISS
        if (!missed && FrontEdgeDistance < hitInnerRadius - goodPadding)
        {
            missed = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.Judge(side, JudgeType.Miss);
            }
        }

        // 중앙에 도착하면 삭제
        if (DistanceFromCenter <= destroyAtCenterDistance)
        {
            isFinished = true;
            Destroy(gameObject);
        }
    }

    public JudgeType GetJudgeType()
    {
        if (missed) return JudgeType.None;

        float front = FrontEdgeDistance;
        float perfectDistance = Mathf.Abs(front - HitCenterRadius);

        // PERFECT: 핑크 테두리 중앙에 가까움
        if (perfectDistance <= perfectWindow)
        {
            return JudgeType.Perfect;
        }

        // GOOD: 핑크 테두리 범위 안쪽
        if (front >= hitInnerRadius - goodPadding && front <= hitOuterRadius + goodPadding)
        {
            return JudgeType.Good;
        }

        return JudgeType.None;
    }

    public void Hit(JudgeType judgeType)
    {
        if (isFinished) return;
        if (missed) return;
        if (judgeType == JudgeType.None) return;

        isFinished = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.Judge(side, judgeType);
        }

        Destroy(gameObject);
    }

    public static bool TryHit(NoteSide inputSide)
    {
        NoteMovement targetNote = null;
        float closestDistance = float.MaxValue;

        foreach (NoteMovement note in ActiveNotes)
        {
            if (note == null) continue;
            if (note.side != inputSide) continue;
            if (note.missed) continue;

            float distance = note.DistanceToPerfect;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                targetNote = note;
            }
        }

        if (targetNote == null)
        {
            Debug.Log(inputSide + " 입력했지만 칠 수 있는 노트 없음");
            return false;
        }

        JudgeType judgeType = targetNote.GetJudgeType();

        if (judgeType != JudgeType.None)
        {
            targetNote.Hit(judgeType);
            return true;
        }

        Debug.Log(
            inputSide + " 입력 타이밍 안 맞음 / FrontEdge: "
            + targetNote.FrontEdgeDistance
            + " / Perfect Center: "
            + targetNote.HitCenterRadius
        );

        return false;
    }
}