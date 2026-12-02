using System;
using UnityEngine;
using UnityEngine.InputSystem;   // ← 新增

public class TestSystem : MonoBehaviour
{
    [SerializeField] private HandView handView;
    [SerializeField] private CardData cardData; //这里是什么意思？——为测试时生成的空卡牌引入数据，数据来自脚本CardData，unity编辑器中取名为cardData

    /*void Strat()
    {
        CardView cardView = CardViewCreator.Instance.CreateCardView(transform.position, Quaternion.identity);
        StartCoroutine(handView.AddCard(cardView));
    }*/
    private void Update()
    {   //这里注释的代码是旧版input的代码
        /*if (Input.GetKeyDown(KeyCode.Space))
        {
            Card card = new(cardData);
            Debug.Log("a card");
            CardView cardView = CardViewCreator.Instance.CreateCardView(card,transform.position, Quaternion.identity);
            StartCoroutine(handView.AddCard(cardView));*/
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Card card = new(cardData);
            Debug.Log("a card");
            CardView cardView = CardViewCreator.Instance.CreateCardView(card, transform.position, Quaternion.identity);
            StartCoroutine(handView.AddCard(cardView));
        }
    }
}
