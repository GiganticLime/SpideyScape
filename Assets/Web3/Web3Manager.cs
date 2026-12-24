using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Creates itself when the game starts, so no scene has to be edited.
// When a level is won it pauses the game and offers that level's badge (NFT).
// The finale shows all badges and lets the player claim any they skipped.
// Badges are useful: owning the Level N badge unlocks starting at level N+1 from
// the menu, and owning any badge unlocks Badge Boost (press B in a level).
// Ownership is always read from the blockchain, never saved in the browser.
public class Web3Manager : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void Web3Init(string objectName, string config);
    [DllImport("__Internal")] private static extern void Web3Connect(string objectName);
    [DllImport("__Internal")] private static extern void Web3OpenTx(string hash);
    [DllImport("__Internal")] private static extern void Web3Badges(string objectName);
    [DllImport("__Internal")] private static extern void Web3Claim(string objectName, int level);
#endif

    private const string ObjectName = "Web3Manager";
    private const float NoticeSeconds = 6f;

    private GameObject panel;
    private TextMeshProUGUI status, claimLabel, continueLabel;
    private Button connectButton, claimButton, continueButton, explorerButton;
    private readonly Button[] startButtons = new Button[3]; // start at level 2, 3, 4
    private readonly TextMeshProUGUI[] startLabels = new TextMeshProUGUI[3];
    private TextMeshProUGUI boostText;
    private GameObject boostBar;

    private readonly bool[] completed = new bool[4]; // levels won in this session
    private readonly int[] tokenIds = new int[4];    // 0 = no badge yet
    private string wallet = "";
    private string txHash = "";
    private bool busy;

    private int level;           // 1-4 in a level scene, otherwise 0
    private bool won;            // win already handled since this scene loaded
    private bool prompting;      // level won, game paused
    private GameObject winText;  // the level's own "You Win!" text
    private Swinging player;     // the level's player, used by Badge Boost
    private float normalSpeed, normalJump;
    private bool boostOn;
    private float noticeUntil;   // keeps a result visible for a moment during play

    private bool InMenu { get { return SceneManager.GetActiveScene().name == Web3Config.MenuScene; } }
    private bool InFinale { get { return SceneManager.GetActiveScene().name == Web3Config.FinaleScene; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        var go = new GameObject(ObjectName);
        DontDestroyOnLoad(go);
        go.AddComponent<Web3Manager>();
    }

    private void Awake()
    {
        BuildPanel();
        SceneManager.sceneLoaded += OnSceneLoaded;
        EnterScene();
#if UNITY_WEBGL && !UNITY_EDITOR
        Web3Init(ObjectName, "{\"chainId\":\"" + Web3Config.ChainIdHex + "\",\"chainName\":\"" + Web3Config.ChainName +
            "\",\"coin\":\"" + Web3Config.Coin + "\",\"rpc\":\"" + Web3Config.Rpc + "\",\"explorer\":\"" + Web3Config.Explorer +
            "\",\"contract\":\"" + Web3Config.ContractAddress + "\"}");
#endif
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Time.timeScale = 1f;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { EnterScene(); }

    private void EnterScene()
    {
        Time.timeScale = 1f;
        won = false;
        prompting = false;
        winText = null;
        level = System.Array.IndexOf(Web3Config.LevelScenes, SceneManager.GetActiveScene().name) + 1;

        if (level > 0)
        {
            foreach (var text in FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (text.name == "winText") winText = text.gameObject;
        }

        player = level > 0 ? FindFirstObjectByType<Swinging>() : null;
        if (player != null)
        {
            normalSpeed = player.speed;
            normalJump = player.jumpForce;
        }

        // The finale scene has no EventSystem, and buttons need one.
        if (InFinale && FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

#if UNITY_WEBGL && !UNITY_EDITOR
        // Quitting makes no sense in a browser tab and would freeze the game.
        if (InMenu)
        {
            var exit = GameObject.Find("Exit");
            if (exit != null) exit.SetActive(false);
        }
#endif
        if (!busy) ShowSummary();
        Refresh();
        if (InMenu) ReadBadges(); // check ownership again
    }

    private void Update()
    {
        if (player != null && Input.GetKeyDown(KeyCode.B))
        {
            boostOn = !boostOn && BadgeCount() > 0;
            ApplyBoost();
        }

        if (level > 0 && !won && winText != null && winText.activeInHierarchy)
            OnLevelWon();

        // Hide a finished notice during normal play.
        if (panel.activeSelf && !PanelWanted()) Refresh();
    }

    private void OnLevelWon()
    {
        won = true;
        completed[level - 1] = true;
        if (tokenIds[level - 1] != 0) return; // this wallet already has the badge

        prompting = true;
        Time.timeScale = 0f; // also holds the level's own "load next scene" timer
        if (!busy)
            SetStatus("Level " + level + " complete!\n" + (wallet == "" ? "Connect a wallet to claim your badge." : "Claim your badge."));
        Refresh();
    }

    // ---------- What the badges unlock ----------

    private void ApplyBoost()
    {
        bool owner = BadgeCount() > 0;
        if (!owner) boostOn = false;
        boostBar.SetActive(player != null);
        if (player == null) return;
        player.speed = normalSpeed * (boostOn ? Web3Config.BoostSpeed : 1f);
        player.jumpForce = normalJump * (boostOn ? Web3Config.BoostJump : 1f);
        boostText.text = !owner ? "Badge Boost: LOCKED (needs a badge NFT)" : "Badge Boost: " + (boostOn ? "ON" : "OFF") + " (press B)";
    }

    // The badge for level N lets its owner start at level N+1.
    private void StartAt(int startLevel)
    {
        if (tokenIds[startLevel - 2] == 0)
        {
            SetStatus("Locked. You need the Level " + (startLevel - 1) + " badge NFT in your wallet.");
            return;
        }
        SceneManager.LoadScene(Web3Config.LevelScenes[startLevel - 1]);
    }

    private void ReadBadges()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        if (wallet != "") Web3Badges(ObjectName);
#endif
    }

    // ---------- Buttons ----------

    private void Connect()
    {
        busy = true;
        SetStatus("Check MetaMask...");
        Refresh();
#if UNITY_WEBGL && !UNITY_EDITOR
        Web3Connect(ObjectName);
#else
        OnWeb3Error("The wallet only works in the browser (WebGL) build.");
#endif
    }

    private void Claim()
    {
        int target = ClaimableLevel();
        if (target == 0) return;
        busy = true;
        SetStatus("Confirm the Level " + target + " badge in MetaMask...");
        Refresh();
#if UNITY_WEBGL && !UNITY_EDITOR
        Web3Claim(ObjectName, target);
#else
        OnWeb3Error("The wallet only works in the browser (WebGL) build.");
#endif
    }

    private void Continue()
    {
        prompting = false;
        Time.timeScale = 1f; // the level now loads the next scene by itself
        Refresh();
    }

    private void OpenExplorer()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Web3OpenTx(txHash);
#endif
    }

    // ---------- Called from Web3Bridge.jslib ----------

    public void OnWalletConnected(string address)
    {
        if (!SameWallet(address))
        {
            // A different wallet starts locked until its own badges are read.
            System.Array.Clear(tokenIds, 0, tokenIds.Length);
            txHash = "";
        }
        busy = false;
        wallet = address;
        ShowSummary();
        Refresh();
        ReadBadges();
    }

    public void OnWalletDisconnected()
    {
        busy = false;
        wallet = "";
        txHash = "";
        System.Array.Clear(tokenIds, 0, tokenIds.Length);
        ShowSummary();
        Refresh();
    }

    // "wallet,id1,id2,id3,id4", where 0 means this wallet owns no badge for that level
    public void OnBadges(string result)
    {
        var parts = result.Split(',');
        if (parts.Length != 5 || !SameWallet(parts[0])) return; // answer for an old wallet
        for (int i = 0; i < 4; i++) tokenIds[i] = int.Parse(parts[i + 1]);
        if (!busy && Time.unscaledTime >= noticeUntil) ShowSummary();
        Refresh();
    }

    public void OnBadgesFailed(string address)
    {
        if (!SameWallet(address) || busy) return;
        SetStatus("Could not read your badges. Check your internet and reload the page.");
        Refresh();
    }

    public void OnTransactionSent(string hash)
    {
        txHash = hash;
        SetStatus("Minting... this can take up to a minute. You can keep playing.");
        Refresh();
    }

    // "wallet,level,tokenId"
    public void OnMinted(string result)
    {
        var parts = result.Split(',');
        busy = false;
        if (!SameWallet(parts[0])) { ShowSummary(); Refresh(); return; } // wallet was switched
        int mintedLevel = int.Parse(parts[1]);
        tokenIds[mintedLevel - 1] = int.Parse(parts[2]);
        SetStatus("Level " + mintedLevel + " badge minted!\nToken ID: " + parts[2] + "  (" + BadgeCount() + " of 4)");
        noticeUntil = Time.unscaledTime + NoticeSeconds;
        Refresh();
    }

    public void OnWeb3Error(string message)
    {
        busy = false;
        SetStatus(message);
        noticeUntil = Time.unscaledTime + NoticeSeconds;
        Refresh();
    }

    // ---------- State ----------

    private int ClaimableLevel()
    {
        if (prompting) return tokenIds[level - 1] == 0 ? level : 0;
        if (InFinale)
            for (int i = 0; i < 4; i++)
                if (completed[i] && tokenIds[i] == 0) return i + 1;
        return 0;
    }

    private bool SameWallet(string address)
    {
        return string.Equals(wallet, address, System.StringComparison.OrdinalIgnoreCase);
    }

    private int BadgeCount()
    {
        int count = 0;
        foreach (int id in tokenIds) if (id != 0) count++;
        return count;
    }

    private void ShowSummary()
    {
        if (prompting)
            SetStatus("Level " + level + " complete!\n" + (tokenIds[level - 1] != 0 ? "You already have this badge." : "Claim your badge."));
        else if (wallet == "")
            SetStatus(InFinale ? "You finished! Connect a wallet to claim your badges." : "Connect a wallet. Badges unlock level start and Badge Boost.");
        else
        {
            string text = Short(wallet) + "\nBadges: " + BadgeCount() + " of 4";
            if (InFinale || InMenu)
                for (int i = 0; i < 4; i++)
                    text += "\nLevel " + (i + 1) + ": " + (tokenIds[i] != 0 ? "Token ID " + tokenIds[i] : "none");
            SetStatus(text);
        }
    }

    private bool PanelWanted()
    {
        return InMenu || InFinale || prompting || (level > 0 && (busy || Time.unscaledTime < noticeUntil));
    }

    private void Refresh()
    {
        panel.SetActive(PanelWanted());
        bool open = InMenu || InFinale || prompting; // no buttons in the way during play
        int target = ClaimableLevel();

        connectButton.gameObject.SetActive(open && wallet == "");
        connectButton.interactable = !busy;
        claimButton.gameObject.SetActive(wallet != "" && target != 0);
        claimButton.interactable = !busy;
        claimLabel.text = "Claim Level " + target + " Badge";
        continueButton.gameObject.SetActive(prompting);
        continueLabel.text = target == 0 || busy ? "Continue" : "Continue without badge";
        explorerButton.gameObject.SetActive(open && txHash != "");

        for (int i = 0; i < startButtons.Length; i++)
        {
            bool unlocked = tokenIds[i] != 0;
            startButtons[i].gameObject.SetActive(InMenu);
            startButtons[i].image.color = unlocked ? Green : Dark;
            startLabels[i].text = unlocked ? "Start at Level " + (i + 2) : "Level " + (i + 2) + " - LOCKED";
        }
        ApplyBoost();
    }

    private static readonly Color Green = new Color(0.13f, 0.50f, 0.32f);
    private static readonly Color Dark = new Color(0.20f, 0.21f, 0.30f);

    private void SetStatus(string text) { status.text = text; }

    private static string Short(string a)
    {
        return a.Length > 12 ? a.Substring(0, 6) + "..." + a.Substring(a.Length - 4) : a;
    }

    // ---------- UI ----------

    private void BuildPanel()
    {
        var canvasGo = new GameObject("Web3Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960, 600);
        scaler.matchWidthOrHeight = 0.5f;

        panel = new GameObject("Panel", typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        panel.transform.SetParent(canvasGo.transform, false);
        panel.GetComponent<Image>().color = new Color(0.08f, 0.09f, 0.18f, 0.88f);
        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1, 1);
        rect.anchoredPosition = new Vector2(-10, -10);
        rect.sizeDelta = new Vector2(250, 0);
        var layout = panel.GetComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(12, 12, 12, 12);
        layout.spacing = 8;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandHeight = false;
        panel.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        TextMeshProUGUI unused;
        var pink = new Color(0.80f, 0.16f, 0.36f);
        var grey = new Color(0.32f, 0.34f, 0.48f);
        status = MakeText(panel.transform, 16);
        connectButton = MakeButton("Connect Wallet", pink, Connect, out unused);
        claimButton = MakeButton("Claim Badge", pink, Claim, out claimLabel);
        continueButton = MakeButton("Continue", grey, Continue, out continueLabel);
        explorerButton = MakeButton("View transaction", grey, OpenExplorer, out unused);
        for (int i = 0; i < startButtons.Length; i++)
        {
            int startLevel = i + 2;
            startButtons[i] = MakeButton("Start" + startLevel, Dark, () => StartAt(startLevel), out startLabels[i]);
        }

        // Small dark bar at the bottom of a level
        boostBar = new GameObject("BoostBar", typeof(Image));
        boostBar.transform.SetParent(canvasGo.transform, false);
        var barImage = boostBar.GetComponent<Image>();
        barImage.color = panel.GetComponent<Image>().color;
        barImage.raycastTarget = false;
        var bar = boostBar.GetComponent<RectTransform>();
        bar.anchorMin = bar.anchorMax = bar.pivot = new Vector2(0.5f, 0);
        bar.anchoredPosition = new Vector2(0, 6);
        bar.sizeDelta = new Vector2(350, 28);
        boostText = MakeText(boostBar.transform, 15);
        boostText.rectTransform.anchorMin = Vector2.zero;
        boostText.rectTransform.anchorMax = Vector2.one;
        boostText.rectTransform.offsetMin = boostText.rectTransform.offsetMax = Vector2.zero;
    }

    private static TextMeshProUGUI MakeText(Transform parent, float size)
    {
        var go = new GameObject("Text", typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<TextMeshProUGUI>();
        text.fontSize = size;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return text;
    }

    private Button MakeButton(string label, Color color, UnityEngine.Events.UnityAction action, out TextMeshProUGUI text)
    {
        var go = new GameObject(label, typeof(Image), typeof(Button), typeof(LayoutElement));
        go.transform.SetParent(panel.transform, false);
        go.GetComponent<Image>().color = color;
        go.GetComponent<LayoutElement>().preferredHeight = 38;
        var button = go.GetComponent<Button>();
        // No keyboard focus, so Space (jump) can never press a wallet button.
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(() =>
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            action();
        });
        text = MakeText(go.transform, 16);
        text.text = label;
        var r = text.rectTransform;
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
        return button;
    }
}
