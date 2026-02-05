using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameManager : MonoBehaviour {
    [Header("경제 & 장비 (밸런스 조절용)")]
    public long likes = 0;
    public long likesPerClick = 10;
    public long likesPerSecond = 5; // <--- 형님 여기서 숫자를 바꿔가며 테스트하세요!
    public string[] upgradeNames = { "중고 똑딱이", "입문용 미러리스", "전설의 DSLR" };
    public long[] upgradeCosts = { 100, 1000, 5000 };
    public int[] upgradePowers = { 5, 50, 250 };
    
    [Header("UI 연결 (Inspector)")]
    public TextMeshProUGUI likesText;
    public Image photoDisplay;
    public Sprite[] stagePhotos; 
    public GameObject[] shopButtons; 
    public TextMeshProUGUI[] shopButtonTexts; 
    public GameObject buffOverlay;
    public Image shutterFlash; // 화면 번쩍용 하얀 이미지

    [Header("효과 & 사운드")]
    public AudioSource audioSource; // 찰칵 소리용

    [Header("SNS 댓글 시스템")]
    public GameObject commentTemplate;
    public Transform commentContent;
    private List<GameObject> activeComments = new List<GameObject>();
    private string[] commentPool = { "오 대전역 노을 미쳤다", "형님 샷 지리네요", "성심당 가고싶다", "나도 대전 갈래", "와 쌈뽕하네!" };

    private float likesAccumulator = 0f; 
    int currentUpgradeIndex = 0;
    bool isBuffActive = false;
    float buffTimer = 0f;

    void Start() {
        UpdateUI();
        ShowCurrentButton();
        if (buffOverlay != null) buffOverlay.SetActive(false);
        if (shutterFlash != null) shutterFlash.color = new Color(1, 1, 1, 0); // 시작할땐 투명하게
        InvokeRepeating("SpawnComment", 2f, 2f);
    }

    void Update() {
        // [치트키] M 키 
        if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.mKey.wasPressedThisFrame) {
            likes += 1000000;
            UpdateUI();
        }

        // 자동 수익 저금통 로직
        float frameGain = likesPerSecond * (isBuffActive ? 5f : 1f) * Time.deltaTime;
        likesAccumulator += frameGain;

        if (likesAccumulator >= 1f) {
            int gain = Mathf.FloorToInt(likesAccumulator);
            likes += gain;
            likesAccumulator -= gain;
            UpdateUI();
        }

        if (isBuffActive) {
            buffTimer -= Time.deltaTime;
            if (buffTimer <= 0) { 
                isBuffActive = false; 
                if(buffOverlay != null) buffOverlay.SetActive(false); 
            }
        }
        MoveComments();
    }

    public void ClickShutter() {
        likes += likesPerClick * (isBuffActive ? 5 : 1);
        UpdateUI();

        // 찰칵 효과 발동!
        StartCoroutine(FlashRoutine());
        if(audioSource != null) audioSource.Play();
    }

    System.Collections.IEnumerator FlashRoutine() {
        if (shutterFlash != null) {
            shutterFlash.color = new Color(1, 1, 1, 0.5f); // 반투명 하얀색
            while (shutterFlash.color.a > 0) {
                float newAlpha = shutterFlash.color.a - (Time.deltaTime * 5f);
                shutterFlash.color = new Color(1, 1, 1, newAlpha);
                yield return null;
            }
        }
    }

    public void BuyUpgrade() {
        if (currentUpgradeIndex >= upgradeCosts.Length) return;

        if (likes >= upgradeCosts[currentUpgradeIndex]) {
            likes -= upgradeCosts[currentUpgradeIndex];
            likesPerSecond += upgradePowers[currentUpgradeIndex];
            currentUpgradeIndex++; 
            ShowCurrentButton();
            UpdateUI();
        }
    }

    void ShowCurrentButton() {
        if (currentUpgradeIndex >= upgradeCosts.Length) {
            if (shopButtons.Length > 0 && shopButtons[0] != null) shopButtons[0].SetActive(false);
            return;
        }
        if (currentUpgradeIndex < stagePhotos.Length && photoDisplay != null && stagePhotos[currentUpgradeIndex] != null) {
            photoDisplay.sprite = stagePhotos[currentUpgradeIndex];
        }
    }

    void UpdateUI() {
        if (likesText != null) likesText.text = "좋아요: " + likes.ToString("N0");
        if (currentUpgradeIndex < upgradeCosts.Length && shopButtonTexts.Length > 0 && shopButtonTexts[0] != null) {
            shopButtonTexts[0].text = upgradeNames[currentUpgradeIndex] + 
                                     "\n(" + upgradeCosts[currentUpgradeIndex].ToString("N0") + ")";
        }
    }

    public void UseWhiskey() {
        if (!isBuffActive) { isBuffActive = true; buffTimer = 10f; if(buffOverlay != null) buffOverlay.SetActive(true); }
    }

    void SpawnComment() {
        if (commentTemplate == null || commentContent == null) return;
        GameObject newComment = Instantiate(commentTemplate, commentContent);
        newComment.GetComponent<TextMeshProUGUI>().text = commentPool[Random.Range(0, commentPool.Length)];
        newComment.SetActive(true);
        activeComments.Add(newComment);
        if (activeComments.Count > 5) { Destroy(activeComments[0]); activeComments.RemoveAt(0); }
    }

    void MoveComments() {
        foreach (var c in activeComments) if(c != null) c.transform.Translate(Vector3.up * 50f * Time.deltaTime);
    }
}