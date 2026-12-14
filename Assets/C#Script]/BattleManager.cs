using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Collections; 
using TMPro;
public class BattleManager : MonoBehaviour
{
    public List<ActionData> actionPool; 
    public int playerHP = 120;
    public int enemyHP = 120;
    public int potions = 1;
    public int potionHeal = 30;
    public int enemyDamage = 10; 
    public int choiceCount = 4;
    public Button[] choiceButtons; 
    public TMPro.TMP_Text[] choiceTexts;  
    public GameObject menuPanel;
    public GameObject choicePanel; 

    public int playerMaxHP = 100;
    public int enemyMaxHP = 100;

    public int enemyaction;

    public Slider playerHPBar; 
    public Slider enemyHPBar; 
    public TMP_Text enemyDamageText;
    public TMP_Text playerDamageText;
    public TMP_Text enemyHealText;
    public TMP_Text playerHealText;

    public float enemyGuardRate = 0.5f;  
    public float enemyChargeMultiplier = 2f; 
    float enemyGuardMultiplier = 1f;
    float enemyChargePower = 1f;

    public int enemyHealAmount = 30;
    [Range(0f, 1f)]
    public float enemyHealChance = 0.3f;

    float guardMultiplier = 1f;
    float chargePower = 1f; 

    public Animator pani;
    public Animator wani;
    public Animator papar;
    public Animator wapar;

    public Transform playerBuffArea;
    public Transform enemyBuffArea;
    public GameObject buffIconPrefab;
    public Sprite guardIcon;
    public Sprite chargeIcon; 

    public TMP_Text ResultText;
    public GameObject Result;

    string resultwin = "YOU WIN";
    string resultlose = "YOU LOSE";



     void Start()
    {
        playerHP = playerMaxHP;
        enemyHP = enemyMaxHP;
        playerHPBar.maxValue = playerMaxHP;
        enemyHPBar.maxValue = enemyMaxHP;
        
        UpdateUI();
        ShowMenu();
    }

        void RefreshBuffs()
    {
        ClearBuffs(playerBuffArea);
        ClearBuffs(enemyBuffArea);

        if (guardMultiplier < 1f)      AddBuff(playerBuffArea, guardIcon);
        if (chargePower > 1f)          AddBuff(playerBuffArea, chargeIcon);
        if (enemyGuardMultiplier < 1f) AddBuff(enemyBuffArea, guardIcon);
        if (enemyChargePower > 1f)     AddBuff(enemyBuffArea, chargeIcon);
    }

    void ClearBuffs(Transform area)
    {
        foreach (Transform child in area)
            Destroy(child.gameObject);
    }

    void AddBuff(Transform area, Sprite icon)
    {
        var obj = Instantiate(buffIconPrefab, area);
        obj.GetComponent<Image>().sprite = icon;
    }

        void UpdateUI()
    {
        playerHP = Mathf.Clamp(playerHP, 0, playerMaxHP);
        enemyHP = Mathf.Clamp(enemyHP, 0, enemyMaxHP);

        playerHPBar.value = playerHP;
        enemyHPBar.value = enemyHP;
        RefreshBuffs();
    }

    void Log(string message)
    {
        Debug.Log(message);
    }

    IEnumerator PopDamage(TMP_Text target, string text)
    {
        target.text = text;
        target.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.9f);
        target.gameObject.SetActive(false);
    }

    IEnumerator PopHeal(TMP_Text target, string text)
    {
        target.text = text;
        target.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.9f);
        target.gameObject.SetActive(false);
    }


void ShowMenu()    
{
    menuPanel.SetActive(true);
    choicePanel.SetActive(false);
}

public void ShowChoices()
{
    menuPanel.SetActive(false);  
    choicePanel.SetActive(true);

    var choices = DrawActions(choiceButtons.Length);
    for (int i = 0; i < choiceButtons.Length; i++)
    {
        var action = choices[i];
        choiceTexts[i].text = action.name;
        choiceButtons[i].onClick.RemoveAllListeners();
        choiceButtons[i].onClick.AddListener(() => ExecuteAction(action));
    }
}
    public List<ActionData> DrawActions(int count)
    {
        var pool = new List<ActionData>(actionPool);
        var result = new List<ActionData>();

        for (int n = 0; n < count && pool.Count > 0; n++)
        {
            int total = 0;
            foreach (var a in pool) total += a.weight;

            int r = Random.Range(0, total);
            for (int i = 0; i < pool.Count; i++)
            {
                r -= pool[i].weight;
                if (r < 0)
                {
                    result.Add(pool[i]);
                    pool.RemoveAt(i);
                    break;
                }
            }
        }
        return result;
    }

      public void ExecuteAction(ActionData action)
    {
                int dmg = Mathf.RoundToInt(action.damage * chargePower * enemyGuardMultiplier);
        if (action.damage > 0) chargePower = 1f;

        if (Random.value <= action.successRate)
        {
            Log($"{action.name}！");

            if (dmg > 0)
            {
                enemyHP -= dmg;
                StartCoroutine(PopDamage(enemyDamageText, $"{dmg}!!"));
                 if (dmg < 30)
                {
                    pani.SetTrigger("attack");
                }
                else if (dmg >= 30) 
                pani.SetTrigger("sattack");
            }
    
            if (action.heal > 0)
            {
                playerHP += action.heal;
                StartCoroutine(PopHeal(playerHealText, $"+{action.heal}"));
                papar.SetTrigger("heal");
            }
  
            if (action.guardRate > 0)
            {
                guardMultiplier = 1f - action.guardRate;
                Log("身を守っている");
                papar.SetTrigger("guard");
            }
     
            if (action.chargeMultiplier > 0)
            {
                chargePower = action.chargeMultiplier;
                Log($"力を溜めた（次の攻撃 ×{chargePower}）");
                papar.SetTrigger("charge");
            }
        
            if (action.enemyHeal > 0)
            {
                enemyHP += action.enemyHeal;
                StartCoroutine(PopHeal(enemyHealText, $"+{action.enemyHeal}"));
                if (wapar != null) wapar.SetTrigger("heal");
            }
        }
        else
        {
            Log($"{action.name}は失敗した…");
            StartCoroutine(PopDamage(enemyDamageText, "MISS..."));
        }

        playerHP -= action.selfDamage;
        if (action.selfDamage > 0)
            StartCoroutine(PopDamage(playerDamageText, $"{action.selfDamage}!!"));

        UpdateUI();
        EndPlayerTurn();
    }

    public void UsePotion()
    {
        if (potions <= 0) { Log("回復アイテムがない！"); return; }
        potions--;
        playerHP += potionHeal;
        Log($"回復した！ 残り{potions}個");
         StartCoroutine(PopDamage(playerHealText, $"{potionHeal}")); 
        UpdateUI();
        EndPlayerTurn();
    }

    void EndPlayerTurn()
    {
        menuPanel.SetActive(false);
        choicePanel.SetActive(false);
        if (CheckEnd()) return;
        StartCoroutine(EnemyTurn());
    }

       IEnumerator EnemyTurn()
    {
        yield return new WaitForSeconds(1f);
        enemyGuardMultiplier = 1f; 
        enemyaction = Random.Range(1, 11);

        switch (enemyaction)
        {
            case 1:
            case 2:
            case 3: 
            case 4:
            case 5:
            case 6:
            case 7:
            {
                int dmg = Mathf.RoundToInt(enemyDamage * enemyChargePower * guardMultiplier);
                enemyChargePower = 1f;
                playerHP -= dmg;
                if (wani != null) wani.SetTrigger("attack");
                Log($"敵の攻撃！ {dmg}ダメージ");
                StartCoroutine(PopDamage(playerDamageText, dmg > 0 ? $"{dmg}!!" : "GUARD"));
                break;
            }
            case 8:  
                enemyHP += enemyHealAmount;
                StartCoroutine(PopHeal(enemyHealText, $"+{enemyHealAmount}"));
                if (wapar != null) wapar.SetTrigger("heal");
                Log("敵は回復した");
                break;
            case 9: 
                enemyGuardMultiplier = 1f - enemyGuardRate;
                if (wapar != null) wapar.SetTrigger("guard");
                Log("敵は身を守っている");
                break;
            case 10: 
                enemyChargePower = enemyChargeMultiplier;
                if (wapar != null) wapar.SetTrigger("charge");
                Log("敵は力を溜めている！");
                break;
        }

        guardMultiplier = 1f; 
        UpdateUI();
        if (CheckEnd()) yield break;
        yield return new WaitForSeconds(1f);
        ShowMenu();
    }

    bool CheckEnd()
    {
        if (enemyHP <= 0)
         {
            Result.SetActive(true);
            ResultText.text = resultwin;
             Log("勝利！"); return true;
         }

        if (playerHP <= 0)
         {
            Result.SetActive(true);
             ResultText.text = resultlose;
             Log("敗北…"); return true;
         }

        return false;
    }
}