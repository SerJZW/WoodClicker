using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class Gameplay : MonoBehaviour
{
    [Header("ClickParameters")]
    public static float click = 1;
    public static float costClick = 50;
    public static int levelClick = 1;
    public static float costGoldenClick = 100;

    public static int goldenLevelClick = 0;
    public TMP_Text LevelClickText;
    public TMP_Text CostClickText;
    public TMP_Text ClickPowerText;
    public TMP_Text CostGoldenClickText;
    public GameObject NotEnothImg;
    public GameObject button;
    public GameObject effect;

    [Header("PassiveParameters")]
    public static float passiveIncome = 0;
    public static float costPassiveIncomeFirst = 300;
    public static int levelPassiveIncomeFirst = 0;
    public static float costPassiveIncomeSecond = 1500;
    public static int levelPassiveIncomeSecond = 0;
    public TMP_Text LevelPassiveIncomeFirstText;
    public TMP_Text CostPassiveIncomeFirstText;
    public TMP_Text LevelPassiveIncomeSecondText;
    public TMP_Text CostPassiveIncomeSecondText;

    [Header("EventParameters")]
    public GameObject EventButton;
    public GameObject EventNotion;
    public TMP_Text EventText;
    public static float EventReward = 0;
    #region Click
    public void PowerClick()
    {
        PanelManager.woodCount = PanelManager.woodCount + click;
        PlayerPrefs.SetFloat("wood", PanelManager.woodCount);
        Instantiate(effect, button.GetComponent<RectTransform>().position.normalized, Quaternion.identity);
    }
    public void UpgradeClick()
    {
        if (PanelManager.woodCount < costClick)
        {
            StartCoroutine(NotEnothWood());
        }
        if (PanelManager.woodCount >= costClick)
        {
            PanelManager.woodCount -= costClick;
            PlayerPrefs.SetFloat("wood", PanelManager.woodCount);
            click = click * 2;
            PlayerPrefs.SetFloat("click", click);
            costClick = costClick * 2;
            PlayerPrefs.SetFloat("costclick", costClick);
            levelClick += 1;
            PlayerPrefs.SetInt("levelclick", levelClick);
        }
        IEnumerator NotEnothWood()
        {
            NotEnothImg.SetActive(true);
            yield return new WaitForSeconds(1.5f);
            NotEnothImg.SetActive(false);
        }
    }
    public void ClickGet()
    {
        click = PlayerPrefs.GetFloat("click", click);
        levelClick = PlayerPrefs.GetInt("levelclick", levelClick);
        costClick = PlayerPrefs.GetFloat("costclick", costClick);
        costGoldenClick = PlayerPrefs.GetFloat("gwc", costGoldenClick);
        goldenLevelClick = PlayerPrefs.GetInt("gwl", goldenLevelClick);
    }
    public void GoldenUpgradeClick()
    {
        if (PanelManager.goldenWoodCount < costGoldenClick)
        {
            StartCoroutine(NotEnothWood());
        }
        if (PanelManager.goldenWoodCount >= costGoldenClick)
        {
            PanelManager.goldenWoodCount -= costGoldenClick;
            PlayerPrefs.SetFloat("gw", PanelManager.goldenWoodCount);
            click = click * 4;
            PlayerPrefs.SetFloat("click", click);
            costGoldenClick = costGoldenClick * 2;
            PlayerPrefs.SetFloat("gwc", costGoldenClick);
            goldenLevelClick = goldenLevelClick + 4;
            PlayerPrefs.SetInt("gwl", goldenLevelClick);

        }
        IEnumerator NotEnothWood()
        {
            NotEnothImg.SetActive(true);
            yield return new WaitForSeconds(1.5f);
            NotEnothImg.SetActive(false);
        }
    }
    #endregion
    #region PassiveIncome
    public void PassiveUpgradeOne()
    {
        if (PanelManager.woodCount < costPassiveIncomeFirst)
        {
            StartCoroutine(NotEnothWood());
        }
        if (PanelManager.woodCount >= costPassiveIncomeFirst)
        {
            PanelManager.woodCount -= costPassiveIncomeFirst;
            PlayerPrefs.SetFloat("wood", (float)Math.Round(PanelManager.woodCount, 2));
            passiveIncome = passiveIncome + 0.1f;
            PlayerPrefs.SetFloat("passive1", (float)Math.Round(passiveIncome, 2));
            costPassiveIncomeFirst += 300;
            PlayerPrefs.SetFloat("costpassive1", costPassiveIncomeFirst);
            levelPassiveIncomeFirst += 1;
            PlayerPrefs.SetInt("levelpassive1", levelPassiveIncomeFirst);
        }
    }
    public void PassiveGet()
    {
        passiveIncome = PlayerPrefs.GetFloat("passive1", passiveIncome);
        costPassiveIncomeFirst = PlayerPrefs.GetFloat("costpassive1", costPassiveIncomeFirst);
        levelPassiveIncomeFirst = PlayerPrefs.GetInt("levelpassive1", levelPassiveIncomeFirst);
        costPassiveIncomeSecond = PlayerPrefs.GetFloat("costpassive2", costPassiveIncomeSecond);
        levelPassiveIncomeSecond = PlayerPrefs.GetInt("levelpassive2", levelPassiveIncomeSecond);
    }
    public void PassiveUpgradeSecond()
    {
        if (PanelManager.woodCount < costPassiveIncomeFirst)
        {
            StartCoroutine(NotEnothWood());
        }
        if (PanelManager.woodCount >= costPassiveIncomeSecond)
        {
            PanelManager.woodCount -= costPassiveIncomeSecond;
            PlayerPrefs.SetFloat("wood", (float)Math.Round(PanelManager.woodCount, 2));
            passiveIncome = passiveIncome + 1f;
            PlayerPrefs.SetFloat("passive1", (float)Math.Round(passiveIncome, 2));
            costPassiveIncomeSecond += 1500;
            PlayerPrefs.SetFloat("costpassive2", costPassiveIncomeSecond);
            levelPassiveIncomeSecond += 1;
            PlayerPrefs.SetInt("levelpassive2", levelPassiveIncomeSecond);
        }
    }
    IEnumerator AutoFarm()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            PanelManager.woodCount = (float)Math.Round(PanelManager.woodCount, 2) + (float)Math.Round(passiveIncome, 2);
            PlayerPrefs.SetFloat("wood", (float)Math.Round(PanelManager.woodCount, 2));

        }
    }
    IEnumerator NotEnothWood()
    {
        NotEnothImg.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        NotEnothImg.SetActive(false);
    }
    #endregion
    void Start()
    {
        StartCoroutine(AutoFarm());
        ClickGet();
        PassiveGet();
        StartCoroutine(EventSpawn());
    }

    void Update()
    {
        UpdateParam();
    }
    public void UpdateParam()
    {
        LevelClickText.text = levelClick.ToString();
        this.CostClickText.text = FormatNumbers.FormatNum(costClick);
        this.ClickPowerText.text = FormatNumbers.FormatNum(click);
        this.CostGoldenClickText.text = FormatNumbers.FormatNum(costGoldenClick);
        LevelPassiveIncomeFirstText.text = levelPassiveIncomeFirst.ToString();
        this.CostPassiveIncomeFirstText.text = FormatNumbers.FormatNum(costPassiveIncomeFirst);
        LevelPassiveIncomeSecondText.text = levelPassiveIncomeSecond.ToString();
        this.CostPassiveIncomeSecondText.text = FormatNumbers.FormatNum(costPassiveIncomeSecond);
        
        
    }
    public void EventSpawner()
    {
        StartCoroutine(EventNotions());
        EventButton.SetActive(false);
        EventReward = PanelManager.woodCount * 0.2f;
        EventNotion.SetActive(true);
        this.EventText.text = "Congratulations, you have received " + FormatNumbers.FormatNum(EventReward) + " Wood!";
        PanelManager.woodCount += EventReward;
        PlayerPrefs.SetFloat("wood", PanelManager.woodCount);


    }
    IEnumerator EventSpawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(120f);
            EventButton.SetActive(true);  
        }
    }
   
    IEnumerator EventNotions()
    {
        EventNotion.SetActive(true);
        yield return new WaitForSeconds(3f);
        EventNotion.SetActive(false);
    }

}
