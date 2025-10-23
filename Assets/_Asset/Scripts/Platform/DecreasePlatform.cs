using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DecreasePlatform : DicePlatform
{
    public float shrinkScale = 0.6f;
    public float duration = 0.2f;

    private Vector3 originalScale;
    private Sequence sinkSequence;

    public MeshRenderer render;
    public GameObject border;
    public GameObject checkIn;

    public override void ActiveRule()
    {
        originalScale = transform.localScale;
        currentValue--;
        DeactiveTrap();
        if(currentValue == 0)
        {
            DestroyPlatform();
            return;
        }
        float startY = transform.position.y;

        sinkSequence = DOTween.Sequence();
        sinkSequence.Append(transform.DOScale(originalScale * shrinkScale, duration)
                            .SetEase(Ease.InOutQuad))
           .Append(transform.DOScale(originalScale, duration)
                            .SetEase(Ease.OutBack));
        UpdateDiceFace();
    }

    protected override void DestroyPlatform()
    {
        sinkSequence = DOTween.Sequence();
        sinkSequence.Append(transform.DOScale(originalScale * shrinkScale, duration)
                            .SetEase(Ease.InOutQuad))
           .Append(transform.DOScale(originalScale, duration)
                            .SetEase(Ease.OutBack));
        render.enabled = false;
        border.SetActive(true);
        checkIn.SetActive(false);
        //Destroy(gameObject);
    }
}
