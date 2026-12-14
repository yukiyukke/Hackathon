using UnityEngine;
[System.Serializable]
public class ActionData
{
    public string name;  
    public int damage;     
    public int selfDamage;   
    public int heal;    
    [Range(0f, 1f)]
    public float successRate = 1f;
    public int weight = 10;   
    public bool isGuard;
    public bool isCharge;
     [Range(0f, 1f)]
    public float guardRate;
    public float chargeMultiplier;
    public int enemyHeal; 
}