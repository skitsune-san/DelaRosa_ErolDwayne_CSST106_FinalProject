using System;
using System.Collections;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject mainMenuPanel, settingsPanel, tutorialPanel, inGameMenuPanel;
    public PlacementManager placement;
    public float actionDelay = 0.25f;

    void Start()
    {
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        tutorialPanel.SetActive(false);
        inGameMenuPanel.SetActive(false);
    }

    public void OnStartPressed()
    {
        StartCoroutine(After(() => { mainMenuPanel.SetActive(false); tutorialPanel.SetActive(true); }));
    }

    public void OnSettingsPressed()
    {
        StartCoroutine(After(() => { mainMenuPanel.SetActive(false); settingsPanel.SetActive(true); }));
    }

    public void OnInGameMenuPanelPressed()
    {
        StartCoroutine(After(() => { mainMenuPanel.SetActive(false); inGameMenuPanel.SetActive(true); }));
    }

    public void OnBackPressed()
    {
        StartCoroutine(After(() => { settingsPanel.SetActive(false); mainMenuPanel.SetActive(true); }));
    }

    public void OnTutorialOkPressed()
    {
        StartCoroutine(After(() => { tutorialPanel.SetActive(false); placement.BeginPlacement(); }));
    }

    public void OnExitPressed()
    {
        StartCoroutine(After(() =>
        {
            #if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying = false;
            #else
                        Application.Quit();
            #endif
        }));
    }

    IEnumerator After(Action action)
    {
        yield return new WaitForSecondsRealtime(actionDelay);
        action();
    }
}