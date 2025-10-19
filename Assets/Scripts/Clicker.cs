using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Clicker : MonoBehaviour
{
    [Header("Animation settings")]
    public Ease ease;
    private int clicks;
    private int clicksPS;

    void Start()
    {
        StartCoroutine(RunEverySecond());
    }
    IEnumerator RunEverySecond()
    {
        while (true)
        {
            clicksPS=0;
            yield return new WaitForSeconds(1f); // wait 1 second
        }
    }

    private void OnMouseDown()
    {
        //print("Clicked");
        clicks++;
        clicksPS++;
        UIManager.instance.UpdateClicks(clicks, clicksPS);
        transform.DOScale(Vector3.one, 0.1f)
            .ChangeStartValue(Vector3.one * 1.5f)
            .SetEase(ease);
    }
}
