// Blockchain settings. Everything here is public information.
// NEVER put a private key or recovery phrase in this project.
public static class Web3Config
{
    // WEB3_CONFIG in docs/index.html overrides these network settings, so the
    // contract or network can be changed without a new build.
    public static readonly string ContractAddress = "";

    // Ethereum Sepolia test network (chain ID 11155111)
    public const string ChainIdHex = "0xaa36a7";
    public const string ChainName = "Sepolia";
    public const string Coin = "ETH";
    public const string Rpc = "https://ethereum-sepolia-rpc.publicnode.com";
    public const string Explorer = "https://sepolia.etherscan.io";

    public const string MenuScene = "Menu";
    public const string FinaleScene = "Finale 1";

    // Position in this list = badge number (LevelOne gives badge 1, and so on).
    public static readonly string[] LevelScenes = { "LevelOne", "LevelTwo", "LevelThree", "LevelFour" };

    // Badge Boost: extra speed and jump for badge owners
    public const float BoostSpeed = 1.3f;
    public const float BoostJump = 1.15f;
}
