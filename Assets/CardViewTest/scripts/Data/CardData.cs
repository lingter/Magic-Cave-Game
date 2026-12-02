using UnityEngine;

[CreateAssetMenu(menuName ="Data/Card")]    // 这里是干什么的？ ——在unity资源文件夹里创建新资源时，有一个"Data"->"Card"
public class CardData : ScriptableObject        //怎么这里不是MonoBehaviour了？
{
    [field:SerializeField] public string Description { get; private set; }  //为什么用的是[field:SerializeField],而不是[SerializeField]?
    [field:SerializeField] public int Mana { get; private set; }    //花括号里的get和set有什么用？为什么Mana用的是public，而set用的是private,get前面没有任何东西？
    [field:SerializeField]public Sprite Image { get; private set; }
    [field: SerializeField] public string Title { get; private set; }
}
