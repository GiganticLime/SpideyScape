# SpideyScape - Web3 version

A 2D Unity game that runs in the browser. Players who finish it can claim a free NFT badge on the Sepolia test network. Student project, no real money involved.

| Item | Value |
|---|---|
| Live game URL | https://giganticlime.github.io/SpideyScape/ |
| Original team repository | https://github.com/giganticlime/SpideyScape |
| Network | Ethereum Sepolia (chain ID 11155111) |
| Contract address | [0xFbEe17880CDa6491B5Bcf48A32a8bf4998d5cEaF](https://sepolia.etherscan.io/address/0xFbEe17880CDa6491B5Bcf48A32a8bf4998d5cEaF) |
| Deployment transaction hash | [0x950b6d695436914188be09d87dd4d1dcf20a5cabef3b47d684efb94bbd7cf64c](https://sepolia.etherscan.io/tx/0x950b6d695436914188be09d87dd4d1dcf20a5cabef3b47d684efb94bbd7cf64c) |
| NFT name and symbol | Skyline Badge (SKYB) |
| NFT Token ID | 1 |
| Mint transaction hash | [0x75db6c52d2efa2590813f5a7ad70a872aee33aa81b2648bc05df618266fc4b3e](https://sepolia.etherscan.io/tx/0x75db6c52d2efa2590813f5a7ad70a872aee33aa81b2648bc05df618266fc4b3e) |
| Public wallet address | 0x4d93a475d0cA2eA75fA1fdb7E7Ca55370fD04E55 |

## Submission copy
This fork retains the original team repository and its existing GitHub Pages deployment. The Hardhat support is added separately for reproducibility; the existing Sepolia contract was not redeployed by this setup.

## Where things are
- `Contracts/SkylineBadge.sol` - the ERC-721 smart contract
- `Assets/Web3/Web3Manager.cs` - wallet panel and buttons
- `Assets/Web3/Web3Config.cs` - contract address
- `Assets/Plugins/WebGL/Web3Bridge.jslib` - talks to MetaMask

## Known limit
The contract allows one badge per wallet, but it cannot check that the player really finished the game. A real product would need a trusted server for that.

Built with Unity 2023.1.22f1.

## Local Hardhat setup
Download and extract `SpideyScape_Hardhat.zip` into a separate working directory (do not overwrite the live Unity project). Install Node.js 22 LTS and npm. In the extracted Hardhat project directory, run:

```sh
npm install
npm run compile
npm test
npm run deploy:local
```

Six tests cover the ERC-721 interface, mint, duplicate rejection, multiple wallets, metadata and transfer. Tests were prepared but not executed in the restricted environment. To deploy a NEW contract to Sepolia, copy .env.example to .env locally, supply a test-only RPC URL and key, and run npm run deploy:sepolia. Never share or commit a key. Do not redeploy for the existing live game.

## Play and verify
Use the original live game URL, connect a test wallet on Sepolia, play all four levels, claim the NFT at the finale, and inspect the Etherscan transaction. A fresh wallet needs test ETH for gas. The original token ID 1 was minted to the listed team wallet. The achievement is gated by Unity UI, not an on-chain gameplay proof.


## Automated test evidence
GitHub Actions run #1 succeeded on 24 December 2026. Hardhat compiled 13 Solidity files successfully (Paris EVM target), and all six tests passed (665 ms). [View the successful compile and test log](https://github.com/dortmesh-12/SpideyScape/actions/runs/51557055140/job/159342743007#step:6:25). These tests ran on a simulated local blockchain in CI, not on the existing Sepolia deployment.
