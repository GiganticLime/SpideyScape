using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Creates itself when the game starts, so no scene has to be edited.
// Shows the wallet panel in the menu and the badge (NFT) panel in the finale.
public class Web3Manager : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void Web3Connect(string objectName);
    [DllImport("__Internal")] private static extern void Web3Claim(string objectName, string contract);
#endif

    private const string ObjectName = "Web3Manager";

    private GameObject panel;
    private TextMeshProUGUI status;
    private Button connectButton, claimButton, explorerButton;
    private string wallet = "";
    private string txHash = "";
    private bool busy, minted;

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
        ShowFor(SceneManager.GetActiveScene());
    }

    private void OnDestroy() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { ShowFor(scene); }

    private void ShowFor(Scene scene)
    {
        bool finale = scene.name == Web3Config.FinaleScene;
        bool menu = scene.name == Web3Config.MenuScene;
        panel.SetActive(finale || menu);

        // The finale scene has no EventSystem, and buttons need one.
        if (finale && FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

#if UNITY_WEBGL && !UNITY_EDITOR
        // Quitting makes no sense in a browser tab and would freeze the game.
        if (menu)
        {
            var exit = GameObject.Find("Exit");
            if (exit != null) exit.SetActive(false);
        }
#endif
        if (!busy && !minted)
        {
            if (wallet == "") SetStatus(finale ? "You finished! Connect a wallet to claim your badge." : "Connect a wallet to earn a badge at the end.");
            else SetStatus("Wallet: " + Short(wallet));
        }
        Refresh();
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
        if (Web3Config.ContractAddress == "")
        {
            OnWeb3Error("No contract address in Web3Config.cs yet.");
            return;
        }
        busy = true;
        SetStatus("Confirm the claim in MetaMask...");
        Refresh();
#if UNITY_WEBGL && !UNITY_EDITOR
        Web3Claim(ObjectName, Web3Config.ContractAddress);
#else
        OnWeb3Error("The wallet only works in the browser (WebGL) build.");
#endif
    }

    private void OpenExplorer() { Application.OpenURL(Web3Config.Explorer + "/tx/" + txHash); }

    // ---------- Called from Web3Bridge.jslib ----------

    public void OnWalletConnected(string address)
    {
        busy = false;
        wallet = address;
        SetStatus("Wallet: " + Short(address));
        Refresh();
    }

    public void OnTransactionSent(string hash)
    {
        txHash = hash;
        SetStatus("Minting... this can take up to a minute.");
        Refresh();
    }

    public void OnMinted(string tokenId)
    {
        busy = false;
        minted = true;
        SetStatus("Badge minted! Token ID: " + tokenId);
        Refresh();
    }

    public void OnWeb3Error(string message)
    {
        busy = false;
        SetStatus(message);
        Refresh();
    }

    // ---------- UI ----------

    private void Refresh()
    {
        bool finale = SceneManager.GetActiveScene().name == Web3Config.FinaleScene;
        connectButton.gameObject.SetActive(wallet == "");
        connectButton.interactable = !busy;
        claimButton.gameObject.SetActive(finale && wallet != "" && !minted);
        claimButton.interactable = !busy;
        explorerButton.gameObject.SetActive(txHash != "");
    }

    private void SetStatus(string text) { status.text = text; }

    private static string Short(string a)
    {
        return a.Length > 12 ? a.Substring(0, 6) + "..." + a.Substring(a.Length - 4) : a;
    }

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
        rect.anchoredPosition = new Vector2(-16, -16);
        rect.sizeDelta = new Vector2(280, 0);
        var layout = panel.GetComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(12, 12, 12, 12);
        layout.spacing = 8;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandHeight = false;
        panel.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        status = MakeText(panel.transform, 16);
        connectButton = MakeButton("Connect Wallet", Connect);
        claimButton = MakeButton("Claim Badge (free NFT)", Claim);
        explorerButton = MakeButton("View on Etherscan", OpenExplorer);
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

    private Button MakeButton(string label, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject(label, typeof(Image), typeof(Button), typeof(LayoutElement));
        go.transform.SetParent(panel.transform, false);
        go.GetComponent<Image>().color = new Color(0.80f, 0.16f, 0.36f);
        go.GetComponent<LayoutElement>().preferredHeight = 38;
        var button = go.GetComponent<Button>();
        // No keyboard focus, so Space (jump) can never press a wallet button.
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(() =>
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            action();
        });
        var text = MakeText(go.transform, 16);
        text.text = label;
        var r = text.rectTransform;
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
        return button;
    }
}
