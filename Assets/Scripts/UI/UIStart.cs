using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

public class UIStart : MonoBehaviour
{
    [Header("Animation UI")]
    public RectTransform titleImage;
    public RectTransform titleText;
    public float moveSpeed = 800f;

    private bool hasStarted = false;
    private bool hasPressed = false;
    private bool isSettingOpen = false;

    [Header("UI Elements")]
    public GameObject settingPanel;
    public Button playButton;

    private Sequence introSequence;
    private Tween pulseTweenImage;
    private Tween pulseTweenText;

    private void Start()
    {
        AudioManager.instance?.PlayMainMenuBGM();

        settingPanel.SetActive(false);
        playButton.onClick.AddListener(OnPlayButtonClicked);

        AnimateIntro();
    }

    private void AnimateIntro()
    {
        // Tạo CanvasGroup nếu chưa có
        CanvasGroup imageGroup = titleImage.GetComponent<CanvasGroup>();
        CanvasGroup textGroup = titleText.GetComponent<CanvasGroup>();

        if (imageGroup == null) imageGroup = titleImage.gameObject.AddComponent<CanvasGroup>();
        if (textGroup == null) textGroup = titleText.gameObject.AddComponent<CanvasGroup>();

        imageGroup.alpha = 0;
        textGroup.alpha = 0;

        // Vị trí ban đầu bay vào
        titleImage.anchoredPosition += new Vector2(0, 200f);
        titleText.anchoredPosition -= new Vector2(0, 150f);
        titleImage.localScale = Vector3.one * 0.8f;
        titleText.localScale = Vector3.one * 0.8f;

        // Tạo intro sequence
        introSequence = DOTween.Sequence();

        introSequence.Append(imageGroup.DOFade(1, 0.8f))
                     .Join(titleImage.DOAnchorPosY(titleImage.anchoredPosition.y - 200f, 1f).SetEase(Ease.OutBack))
                     .Join(titleImage.DOScale(1f, 0.8f).SetEase(Ease.OutBack))
                     .AppendInterval(0.1f)
                     .Append(textGroup.DOFade(1, 0.8f))
                     .Join(titleText.DOAnchorPosY(titleText.anchoredPosition.y + 150f, 1f).SetEase(Ease.OutBack))
                     .Join(titleText.DOScale(1f, 0.8f).SetEase(Ease.OutBack))
                     .AppendCallback(() =>
                     {
                         hasStarted = true;
                         StartIdleAnimation();
                     });
    }

    private void StartIdleAnimation()
    {
        // Nhịp đập ánh sáng nhẹ nhàng
        pulseTweenImage = titleImage.DOScale(1.05f, 1.5f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);

        pulseTweenText = titleText.DOScale(1.05f, 1.5f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);

        // Màu sáng nhẹ (nếu có Image)
        Image img = titleImage.GetComponent<Image>();
        if (img != null)
        {
            img.DOColor(new Color(1f, 0.9f, 0.8f), 1.5f).SetLoops(-1, LoopType.Yoyo);
        }
    }

    private void OnPlayButtonClicked()
    {
        if (hasStarted && !hasPressed && !isSettingOpen)
        {
            hasPressed = true;
            StopAllTweens();
            AnimateExit();
        }
    }

    private void AnimateExit()
    {
        Sequence exitSeq = DOTween.Sequence();

        // Hiệu ứng thu nhỏ và fade mượt
        exitSeq.Append(titleImage.DOScale(0.8f, 0.5f).SetEase(Ease.InOutSine))
               .Join(titleText.DOScale(0.8f, 0.5f).SetEase(Ease.InOutSine))
               .Join(titleImage.GetComponent<CanvasGroup>().DOFade(0, 0.5f))
               .Join(titleText.GetComponent<CanvasGroup>().DOFade(0, 0.5f))
               .AppendInterval(0.2f)
               .OnComplete(() =>
               {
                   // Tạo hiệu ứng fade đen trước khi vào game
                   var fadePanel = new GameObject("FadePanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                   fadePanel.transform.SetParent(transform.parent, false);
                   var img = fadePanel.GetComponent<Image>();
                   img.color = new Color(0, 0, 0, 0);
                   img.rectTransform.anchorMin = Vector2.zero;
                   img.rectTransform.anchorMax = Vector2.one;
                   img.rectTransform.offsetMin = Vector2.zero;
                   img.rectTransform.offsetMax = Vector2.zero;

                   img.DOFade(1f, 0.6f).OnComplete(() =>
                   {
                       SceneManager.LoadScene("GameScene");
                   });
               });
    }

    private void StopAllTweens()
    {
        pulseTweenImage?.Kill();
        pulseTweenText?.Kill();
        introSequence?.Kill();
    }
}
