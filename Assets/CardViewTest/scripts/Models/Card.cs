using UnityEngine;
public class Card
{
    private readonly CardData data;     //这行代码作用？创建CardData类的对象？

    public string Title => data.name;
    public string Description => data.Description;
    public Sprite Image => data.Image;
    public int Mana {  get;private set; }
    public Card(CardData cardData)    
    {
        data = cardData;
        Mana = cardData.Mana;
    }
}
