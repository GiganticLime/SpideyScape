# SpideyScape - Web3 version

A 2D Unity platformer that runs in the browser. Finishing a level lets the player mint that level's NFT badge on the Ethereum Sepolia test network, and badges unlock features in the game. Student project.

| Item | Value |
|---|---|
| Live game URL | https://giganticlime.github.io/SpideyScape/ |
| GitHub repository | https://github.com/GiganticLime/SpideyScape |
| Network | Ethereum Sepolia testnet (chain ID 11155111) |
| Contract address | [0x4577b0280e7E14D467b387ce4206f313C3eBb1fa](https://sepolia.etherscan.io/address/0x4577b0280e7E14D467b387ce4206f313C3eBb1fa) |
| Deployment transaction hash | [0xddb591d5df041092ef2ed513630816f1ef7a10452323b269d335fe8cdb206570](https://sepolia.etherscan.io/tx/0xddb591d5df041092ef2ed513630816f1ef7a10452323b269d335fe8cdb206570) |
| NFT name and symbol | Skyline Badge (SKYB) |
| NFT Token IDs | TODO after minting |
| Mint transaction hashes | TODO after minting |
| Public wallet address | 0x4d93a475d0cA2eA75fA1fdb7E7Ca55370fD04E55 |

## What the NFTs do
- **Level start:** owning the Level 1, 2 or 3 badge unlocks starting at Level 2, 3 or 4 from the menu.
- **Badge Boost:** owning any badge unlocks extra speed and jump. Press B in a level.
- A wallet without the badge sees these as LOCKED. Badges are read from the blockchain each time, so this still works after a refresh.

## Controls
A/D move, W jump, hold left click to swing, R restart, B Badge Boost.

## Where things are
- `Contracts/SkylineLevelBadges.sol` - the ERC-721 smart contract (compiler 0.8.24, optimizer 200 runs)
- `Assets/Web3/Web3Manager.cs` - wallet panel, badges and what they unlock
- `Assets/Web3/Web3Config.cs` - network settings
- `Assets/Plugins/WebGL/Web3Bridge.jslib` - talks to MetaMask
- `docs/` - the browser build; `WEB3_CONFIG` in `docs/index.html` holds the contract address and network
- `Contracts/SkylineBadge.sol` - earlier version, tested on Sepolia

## Known limits
The deployed contract unlocks features for the wallet that claimed the badge, even if the badge is transferred later. `Contracts/SkylineLevelBadges_mainnet.sol` is an improved version, not deployed yet, where access moves with the badge.

The contract allows one badge per level for each wallet, but it cannot check that the player really finished the level, and the locks run in the player's browser. A real product would need a trusted server.

Built with Unity 6000.3.11f1.
