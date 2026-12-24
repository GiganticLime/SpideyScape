# SpideyScape - Web3 version

A 2D Unity game that runs in the browser. Players who finish it can claim a free NFT badge on the Sepolia test network. Student project, no real money involved.

| Item | Value |
|---|---|
| Live game URL | https://giganticlime.github.io/SpideyScape/ |
| GitHub repository | https://github.com/giganticlime/SpideyScape |
| Network | Ethereum Sepolia (chain ID 11155111) |
| Contract address | [0xFbEe17880CDa6491B5Bcf48A32a8bf4998d5cEaF](https://sepolia.etherscan.io/address/0xFbEe17880CDa6491B5Bcf48A32a8bf4998d5cEaF) |
| Deployment transaction hash | [0x950b6d695436914188be09d87dd4d1dcf20a5cabef3b47d684efb94bbd7cf64c](https://sepolia.etherscan.io/tx/0x950b6d695436914188be09d87dd4d1dcf20a5cabef3b47d684efb94bbd7cf64c) |
| NFT name and symbol | Skyline Badge (SKYB) |
| NFT Token ID | TODO |
| Mint transaction hash | TODO |
| Public wallet address | 0x4d93a475d0cA2eA75fA1fdb7E7Ca55370fD04E55 |

## Where things are
- `Contracts/SkylineBadge.sol` - the ERC-721 smart contract
- `Assets/Web3/Web3Manager.cs` - wallet panel and buttons
- `Assets/Web3/Web3Config.cs` - contract address
- `Assets/Plugins/WebGL/Web3Bridge.jslib` - talks to MetaMask

## Known limit
The contract allows one badge per wallet, but it cannot check that the player really finished the game. A real product would need a trusted server for that.

Built with Unity 2023.1.22f1.
