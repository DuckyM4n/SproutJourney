using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class TurnFacePlatform : DicePlatform
{
    public float shrinkScale = 0.6f;
    public float duration = 0.2f;

    private Vector3 originalScale;
    private Sequence sinkSequence;
    public override void ActiveRule()
    {
        originalScale = transform.localScale;
        SwitchDice();
        DeactiveTrap();
        if (currentValue == 7)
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

    private void SwitchDice()
    {
        switch(currentValue)
        {
            case 1:
                currentValue = 6;
                break;
            case 2:
                currentValue = 5;
                break;
            case 3:
                currentValue = 4;
                break;
            case 4:
                currentValue = 3;
                break;
            case 5:
                currentValue = 2;
                break;
            case 6:
                currentValue = 1;
                break;
        }
    }    
}
