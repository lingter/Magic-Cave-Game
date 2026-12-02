using System;
using TMPro;
using UnityEngine;

public class CardView : MonoBehaviour
{
    [SerializeField] private TMP_Text title; //[serializeField]应该是用来在unity里显示用的
    [SerializeField] private TMP_Text Description;
    [SerializeField] private TMP_Text Mana;
    [SerializeField] private SpriteRenderer imageSR;
    [SerializeField] private GameObject wrapper;

    public Card Card { get; private set; }
    public void Setup(Card card)    //这个Setup方法是用来干什么的？在其他脚本里有比较多的引用
    {
        Card = card;
        title.text = card.Title;
        Description.text = card.Description;
        Mana.text=card.Mana.ToString();
        imageSR.sprite = card.Image;
    }
    void OnMouseEnter()
    {
        wrapper.SetActive(false);    //wrapper是什么？
        Vector3 pos = new(transform.position.x,-1,0);    //此处pos只是一个新创建的变量名，与其他无关;
                                                         //但(transform.position.x,-2,0)这三个变量是什么？
        CardViewHoverSystem.Instance.Show(Card, pos);    

    }
    void OnMouseExit()
    {
        CardViewHoverSystem.Instance.Hide();
        wrapper.SetActive(true);
    }
}
