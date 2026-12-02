using UnityEngine.Splines;
using UnityEngine;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

public class HandView : MonoBehaviour
{
    [SerializeField] private SplineContainer splineContainer;
    private readonly List<CardView> cards = new();  //此处CardView来源于另一个脚本中；
    //List表示一个可以动态添加、删除元素的集合

    public IEnumerator AddCard(CardView cardView)   //向手牌中添加一张卡牌，并触发布局更新
    {
        cards.Add(cardView); //使用Add方法来为列表添加元素，添加的元素的类型为cardView
        yield return UpdateCardPositions(0.15f);
    }

    private IEnumerator UpdateCardPositions(float duration)
    {
        if (cards.Count == 0) yield break;  //这里条件判断是做什么的？
        float cardSpacing = 1f / 10f;   //这里的1f表示的是“整条线条”，1f/10f（0.1f）表示的是0.1条线条的长度
        float firstCardPositions = 0.5f - (cards.Count - 1) * cardSpacing / 2;  //这些数值运算有何含义？
        Spline spline = splineContainer.Spline; //左边的小spline是变量名，大Spline是类名
        for(int i = 0; i < cards.Count; i++)
        {
            float p = firstCardPositions + i * cardSpacing;
            //下一行改过
            Vector3 splinePosition = spline.EvaluatePosition(p); //EvaluatePosition方法：获取样例线条某一点的坐标

            Vector3 forward = spline.EvaluateTangent(p);    //EvaluateTangent方法：获取样例线条的切线方向 
            Vector3 up = spline.EvaluateUpVector(p); //EvaluateUpVector方法：获取样例线条的法线方向
            Quaternion rotation = Quaternion.LookRotation(-up, Vector3.Cross(-up, forward).normalized);
            cards[i].transform.DOMove(splinePosition + /*transform.position可要可不要？*/transform.position + 0.01f * i * Vector3.back, duration);
            cards[i].transform.DORotate(rotation.eulerAngles, duration);
        }
        yield return new WaitForSeconds(duration);      //此处new是何用意
    }
}
