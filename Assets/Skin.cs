using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "skin" , menuName = "skin")]
public class Skin : ScriptableObject
{
   public  int level = 1;

    public skin_data level_2;
    public skin_data level_3;
    public skin_data level_4;
}

[System.Serializable]
public class skin_data
{
    public int score = 0;

    public Sprite sprite;

    public Sprite Backgrand;
}