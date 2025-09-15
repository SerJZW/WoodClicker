using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class PanelManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject GamePanel;
    public GameObject UpgradePanel;
    public GameObject SettingsPanel;
    public GameObject ExitPanel;
    public GameObject DonatePanel;
    public GameObject RateUsPanel;

    [Header("Buttons")]
    public GameObject DonateButton;
    public GameObject DonatePlusButton;
    public GameObject RateUsButton;
    public GameObject SettingsButton;
    public GameObject ExitButton;
    public GameObject YesButton;
    public GameObject NoButton;
    public GameObject UpgradeButton;
    public GameObject BackButton;
    [Header("Texts")]
    public TMP_Text GoldenWoodCountText;
    public TMP_Text WoodCountText;
    public TMP_Text GoldenWoodDonateText;
    public TMP_Text PassiveIncomeText;
    public TMP_Text OfflineNoticeText;

    [Header("Peremenye")]

    public static float goldenWoodCount = 0;
    public static float woodCount = 0;
    public static float OfflineIncome;
    [Header("Images")]
    public GameObject SuccsesImg;
    public GameObject ThanksForRateImg;
    public GameObject OfflineImg;


    void Start()
    {
       StartGame();
    }
    void Update()
    {
        TextUpdate();
    }
    
    #region Upgrade
    public void UpgradeP()
    {
        GamePanel.SetActive(false);
        UpgradePanel.SetActive(true);
    }

    #endregion
    #region BackButtons
    public void BackB()
    {
        GamePanel.SetActive(true);
        UpgradePanel.SetActive(false);
        DonatePanel.SetActive(false);
        SettingsPanel.SetActive(false);
        RateUsPanel.SetActive(false);
    }
    #endregion
    #region Settings
    public void SettingsP()
    {
        GamePanel.SetActive(false);
        SettingsPanel.SetActive(true);
    }
    public void RestartGame()
    {
        woodCount = 0;
        PlayerPrefs.SetFloat("wood", woodCount);
        Gameplay.levelClick = 1;
        PlayerPrefs.SetInt("levelclick", Gameplay.levelClick);
        Gameplay.costClick = 50;
        PlayerPrefs.SetFloat("costclick", Gameplay.costClick);
        if (Gameplay.goldenLevelClick == 0)
        {
            Gameplay.click = 1;
            PlayerPrefs.SetFloat("click", Gameplay.click);
        }
        else
        {
            Gameplay.click = 1 * Gameplay.goldenLevelClick;
            PlayerPrefs.SetFloat("click", Gameplay.click);
        }
        Gameplay.costPassiveIncomeFirst = 300;
        PlayerPrefs.SetFloat("costpassive1", Gameplay.costPassiveIncomeFirst);
        Gameplay.levelPassiveIncomeFirst = 0;
        PlayerPrefs.SetInt("levelpassive1", Gameplay.levelPassiveIncomeFirst);
        Gameplay.costPassiveIncomeSecond = 1500;
        PlayerPrefs.SetFloat("costpassive2", Gameplay.costPassiveIncomeSecond);
        Gameplay.levelPassiveIncomeSecond = 0;
        PlayerPrefs.SetInt("levelpassive2", Gameplay.levelPassiveIncomeSecond);
        Gameplay.passiveIncome = 0;
        PlayerPrefs.SetFloat("passive1", Gameplay.passiveIncome);
        SettingsPanel.SetActive(false);
        GamePanel.SetActive(true);
    }
    #endregion
    #region Donate
    public void DonateP()
    {
        GamePanel.SetActive(false);
        DonatePanel.SetActive(true);
    }
    public void Buy50Wood()
    {
        StartCoroutine(SuccsesBuy());
        goldenWoodCount += 50;
        PlayerPrefs.SetFloat("gw", goldenWoodCount);
    }
    public void Buy150Wood()
    {
        StartCoroutine(SuccsesBuy());
        goldenWoodCount += 150;
        PlayerPrefs.SetFloat("gw", goldenWoodCount);
    }
    public void Buy300Wood()
    {
        StartCoroutine(SuccsesBuy());
        goldenWoodCount += 300;
        PlayerPrefs.SetFloat("gw", goldenWoodCount);
    }
    IEnumerator SuccsesBuy()
    {
        SuccsesImg.SetActive(true);
        yield return new WaitForSeconds(3);
        SuccsesImg.SetActive(false);
    }
    #endregion
    #region RateUs
    public void RateUsP()
    {
        GamePanel.SetActive(false);
        RateUsPanel.SetActive(true);
    }
    public void RateFacebook()
    {
        Application.OpenURL("https://www.facebook.com/");
        StartCoroutine(ThanksForRate());

    }
    public void RateGoogle()
    {
        Application.OpenURL("https://plus.google.com/");
        StartCoroutine(ThanksForRate());

    }
    public void RateVK()
    {
        Application.OpenURL("https://vk.com/persianaa");
        StartCoroutine(ThanksForRate());

    }
    public void RateTwitter()
    {
        Application.OpenURL("https://twitter.com/");
        StartCoroutine(ThanksForRate());

    }
    IEnumerator ThanksForRate()
    {
        ThanksForRateImg.SetActive(true);
        yield return new WaitForSeconds(3);
        ThanksForRateImg.SetActive(false);
    }
    #endregion
    #region Exit
    public void ExitP()
    {
        ExitPanel.SetActive(true);
    }
    public void YesB()
    {
        Application.Quit();
    }
    public void NoB()
    {
        ExitPanel.SetActive(false);
    }
    #endregion
    #region Offline
    public void TakeIt()
    {
        OfflineImg.SetActive(false);
    }
    #endregion
    #region SartAndUpdateParameters
    void TextUpdate()
    {
        this.GoldenWoodCountText.text = FormatNumbers.FormatNum(goldenWoodCount);
        this.GoldenWoodDonateText.text = FormatNumbers.FormatNum(goldenWoodCount);
        this.WoodCountText.text = FormatNumbers.FormatNum(woodCount);
        PassiveIncomeText.text = Gameplay.passiveIncome.ToString() + " Per/sec";
        Utils.SetDateTime("LastSaveTime", DateTime.UtcNow);
    }
    void StartGame()
    {
        Time.timeScale = 1.0f;
        goldenWoodCount = PlayerPrefs.GetFloat("gw", goldenWoodCount);
        woodCount = PlayerPrefs.GetFloat("wood", (float)Math.Round(woodCount, 2));
        Gameplay.passiveIncome = PlayerPrefs.GetFloat("passive1", Gameplay.passiveIncome);
        DateTime lastSaveTime = Utils.GetDateTime("LastSaveTime", DateTime.UtcNow);
        TimeSpan timePassed = DateTime.UtcNow - lastSaveTime;
        int secondsPassed = (int)timePassed.TotalSeconds;
        OfflineIncome = secondsPassed * Gameplay.passiveIncome;
        if (OfflineIncome == 0)
        {
            OfflineImg.SetActive(false);
        }
        else
        {
            woodCount += secondsPassed * Gameplay.passiveIncome;
            OfflineImg.SetActive(true);
            this.OfflineNoticeText.text = "Congratulations, while you were gone you got " + FormatNumbers.FormatNum(OfflineIncome) + " Wood!";
        }
    }
    #endregion
}
