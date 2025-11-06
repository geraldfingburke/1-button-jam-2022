using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Sprite[] dayOneSprites;
    [SerializeField] private Sprite[] dayTwoSprites;
    [SerializeField] private Sprite[] dayThreeSprites;

    [SerializeField] private Sprite backgroundLogin;
    [SerializeField] private Sprite backgroundTerms;
    [SerializeField] private Sprite backgroundWork;

    [SerializeField] private string[] dayOneDescriptions;
    [SerializeField] private string[] dayTwoDescriptions;
    [SerializeField] private string[] dayThreeDescriptions;

    [SerializeField] private string[] helpString;
    [SerializeField] private string[] termsString;
    [SerializeField] private string[] transitionStrings;

    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image photoImage;
    [SerializeField] private Text descriptionText;
    [SerializeField] private Text termsText;
    [SerializeField] private Text helpText;
    [SerializeField] private Text transitionText;
    [SerializeField] private Image descriptionPanel;
    [SerializeField] private Image transitionImage;

    private float counter;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine("RunGame");
    }

    private void Update()
    {
        counter += Time.deltaTime;
    }

    public IEnumerator RunGame ()
    {
        #region Day1
        for (int i = 0; i < 2; i++) {
            helpString[i] = helpString[i].Replace(";", "\n");
            helpText.text = helpString[i];
            if (i == 1)
            {
                backgroundImage.sprite = backgroundTerms;
                termsString[0] = termsString[0].Replace(";", "\n");
                termsText.text = termsString[0];
            }
            yield return StartCoroutine(WaitForKeyDown(KeyCode.Space));
        }

        yield return StartCoroutine(WaitForKeyDown(KeyCode.Space));

        termsText.text = "";
        helpText.text = "";
        backgroundImage.sprite = backgroundWork;
        descriptionPanel.color = new Color(0,0,0,0.85f);

        yield return new WaitForSeconds(0.1f);

        for (int i = 0; i < 10; i++)
        {
            photoImage.sprite = dayOneSprites[i];
            descriptionText.text = dayOneDescriptions[i];
            photoImage.color = Color.white;
            yield return StartCoroutine(WaitForKeyDownOrTime(KeyCode.Space, 5.0f));
        }

        yield return new WaitForSeconds(3.0f);

        photoImage.color = new Color(1, 1, 1, 0);
        descriptionText.text = "";
        descriptionPanel.color = new Color(0, 0, 0, 0);
        backgroundImage.sprite = backgroundLogin;
        transitionImage.color = Color.black;
        transitionText.text = transitionStrings[0];

        yield return new WaitForSeconds(3.0f);

        transitionImage.color = new Color(0, 0, 0, 0);
        transitionText.text = "";
        #endregion
        #region Day2
        for (int i = 2; i < 4; i++)
        {
            helpString[i] = helpString[i].Replace(";", "\n");
            helpText.text = helpString[i];
            if (i == 3)
            {
                backgroundImage.sprite = backgroundTerms;
                termsString[1] = termsString[1].Replace(";", "\n");
                termsText.text = termsString[1];
            }
            yield return StartCoroutine(WaitForKeyDown(KeyCode.Space));
        }

        yield return StartCoroutine(WaitForKeyDown(KeyCode.Space));

        termsText.text = "";
        helpText.text = "";
        backgroundImage.sprite = backgroundWork;
        descriptionPanel.color = new Color(0, 0, 0, 0.85f);

        yield return new WaitForSeconds(0.1f);

        for (int i = 0; i < 10; i++)
        {
            photoImage.sprite = dayTwoSprites[i];
            descriptionText.text = dayTwoDescriptions[i];
            photoImage.color = Color.white;
            yield return StartCoroutine(WaitForKeyDownOrTime(KeyCode.Space, 5.0f));
        }

        yield return new WaitForSeconds(3.0f);

        photoImage.color = new Color(1, 1, 1, 0);
        descriptionText.text = "";
        descriptionPanel.color = new Color(0, 0, 0, 0);
        backgroundImage.sprite = backgroundLogin;
        transitionImage.color = Color.black;
        transitionText.text = transitionStrings[1];

        yield return new WaitForSeconds(3.0f);

        transitionImage.color = new Color(0, 0, 0, 0);
        transitionText.text = "";
        #endregion
        #region Day3
        for (int i = 4; i < 6; i++)
        {
            helpString[i] = helpString[i].Replace(";", "\n");
            helpText.text = helpString[i];
            if (i == 5)
            {
                backgroundImage.sprite = backgroundTerms;
                termsString[2] = termsString[2].Replace(";", "\n");
                termsText.text = termsString[2];
            }
            yield return StartCoroutine(WaitForKeyDown(KeyCode.Space));
        }

        yield return StartCoroutine(WaitForKeyDown(KeyCode.Space));

        termsText.text = "";
        helpText.text = "";
        backgroundImage.sprite = backgroundWork;
        descriptionPanel.color = new Color(0, 0, 0, 0.85f);

        yield return new WaitForSeconds(0.1f);

        for (int i = 0; i < 8; i++)
        {
            photoImage.sprite = dayThreeSprites[i];
            descriptionText.text = dayThreeDescriptions[i];
            photoImage.color = Color.white;
            yield return StartCoroutine(WaitForKeyDownOrTime(KeyCode.Space, 5.0f));
        }

        yield return new WaitForSeconds(3.0f);

        photoImage.color = new Color(1, 1, 1, 0);
        descriptionText.text = "";
        descriptionPanel.color = new Color(0, 0, 0, 0);
        backgroundImage.sprite = backgroundLogin;
        transitionImage.color = Color.black;
        transitionText.text = transitionStrings[2];

        yield return new WaitForSeconds(3.0f);
        #endregion

    }

    public IEnumerator WaitForKeyDown(KeyCode keyCode)
    {
        while (!Input.GetKeyDown(keyCode))
            yield return null;
    }

    public IEnumerator WaitForKeyDownOrTime(KeyCode keyCode, float time)
    {
        counter = 0.0f;
        while (!Input.GetKeyDown(keyCode) && counter < time)
            yield return null;
    }
}
