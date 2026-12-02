using DG.Tweening;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CardViewCreator : Singleton<CardViewCreator>
{
    [SerializeField] private CardView cardViewPrefab;
    public CardView CreateCardView(Card card,Vector3 position,Quaternion rotation)
    {
        CardView cardView = Instantiate(cardViewPrefab, position, rotation);
        //cardView.transform.position = new Vector3(position.x, position.y, 15);
        //cardView.transform.position = new Vector3(position.x, position.y, 15.98202f);
        cardView.transform.localScale = Vector3.zero;   //此处transform指的是什么？
        cardView.transform.DOScale(Vector3.one, 0.15f);
        cardView.Setup(card);
        return cardView;
    }
}
