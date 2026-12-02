using UnityEngine;

public class CardViewHoverSystem :Singleton<CardViewHoverSystem> //Singleton是什么？为什么后面还要跟着<cardViewHoverSystem>?
{
    [SerializeField] private CardView cardViewHover;
    public void Show(Card card,Vector3 position)
    {
        cardViewHover.gameObject.SetActive(true);   //CardView cardViewHover哪里有gameObject?这个gameObject的引用是哪里来的？
        cardViewHover.Setup(card);
        cardViewHover.transform.position = position;
    }
    public void Hide()
    {
        cardViewHover.gameObject.SetActive(false);  //禁用卡片视图，为什么此处跟上面的cardViewHover.gameObject.SetActive(true);不一样？
    }
}
