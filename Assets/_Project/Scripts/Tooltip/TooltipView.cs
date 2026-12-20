using System.Text;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Renders a TooltipContent. Used for both the hover tooltip and the pinned panel.
public class TooltipView : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subtitleText;   // optional
    [SerializeField] private TMP_Text bodyText;       // optional

    [Header("Stats (two columns)")]
    [SerializeField] private GameObject statsRoot;      // holds both columns, hidden when there are no stat lines
    [SerializeField] private TMP_Text statLabelsText;   // left aligned
    [SerializeField] private TMP_Text statValuesText;   // right aligned

    [Header("Pinned panel only")]
    [SerializeField] private Button actionButton;
    [SerializeField] private TMP_Text actionLabel;

    [Header("Input")]
    [SerializeField] private bool interactive;       // ON for the pinned panel, OFF for the hover tooltip
    [SerializeField] private Button closeButton;     // optional, pinned panel only

    public event Action CloseRequested;
    public RectTransform Rect => (RectTransform)transform;

    private void Awake()
    {
        // The hover tooltip must never catch the mouse and the pinned panel must.
        // Set here, so a duplicated panel can't carry over the wrong CanvasGroup settings.
        var group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();
        group.interactable = interactive;
        group.blocksRaycasts = interactive;

        if (closeButton != null) closeButton.onClick.AddListener(() => CloseRequested?.Invoke());
    }

    public void Show(TooltipContent c)
    {
        gameObject.SetActive(true);

        titleText.text = c.title;
        SetText(subtitleText, c.subtitle);
        SetText(bodyText, c.body);

        bool hasStats = c.lines.Count > 0;
        if (statsRoot != null) statsRoot.SetActive(hasStats);
        if (hasStats) FillStats(c);

        if (actionButton != null)
        {
            actionButton.onClick.RemoveAllListeners();
            bool hasAction = !string.IsNullOrEmpty(c.actionLabel) && c.action != null;
            actionButton.gameObject.SetActive(hasAction);
            if (hasAction)
            {
                actionLabel.text = c.actionLabel;
                actionButton.onClick.AddListener(() => c.action());
            }
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(Rect);   // so the controller can measure the final size
    }

    public void Hide() => gameObject.SetActive(false);

    // One line per stat in each column, so the rows always line up
    private void FillStats(TooltipContent c)
    {
        var labels = new StringBuilder();
        var values = new StringBuilder();

        for (int i = 0; i < c.lines.Count; i++)
        {
            if (i > 0) { labels.Append('\n'); values.Append('\n'); }
            labels.Append(c.lines[i].label);
            values.Append(c.lines[i].value);
        }

        statLabelsText.text = labels.ToString();
        statValuesText.text = values.ToString();
    }

    private static void SetText(TMP_Text text, string value)
    {
        if (text == null) return;
        bool has = !string.IsNullOrEmpty(value);
        text.gameObject.SetActive(has);
        text.text = has ? value : "";
    }

}