// Connects Unity to MetaMask (window.ethereum) on the Sepolia test network.
var Web3BridgeLib = {
  $W3: {
    CHAIN: '0xaa36a7', // Sepolia, 11155111
    CLAIM: '0x4e71d92d', // claim()
    TRANSFER: '0xddf252ad1be2c89b69c2b068fc378daa952ba7f163c4a11628f55a4df523b3ef',
    account: '',
    req: function (method, params) {
      return window.ethereum.request({ method: method, params: params || [] });
    },
    fail: function (obj, e) {
      var m = (e && ((e.data && e.data.message) || e.message)) || 'Something went wrong.';
      if (e && e.code === 4001) m = 'You cancelled it in MetaMask.';
      else if (e && e.code === -32002) m = 'MetaMask is already waiting. Open it to continue.';
      else if (m.indexOf('revert') >= 0) m = 'This wallet already claimed its badge.';
      else if (m.indexOf('insufficient funds') >= 0) m = 'Not enough Sepolia test ETH.';
      console.error('[Web3]', e);
      SendMessage(obj, 'OnWeb3Error', m.substring(0, 140));
    },
    useSepolia: function () {
      return W3.req('eth_chainId').then(function (id) {
        if (id === W3.CHAIN) return;
        return W3.req('wallet_switchEthereumChain', [{ chainId: W3.CHAIN }]).catch(function (e) {
          if (e.code !== 4902) throw e;
          return W3.req('wallet_addEthereumChain', [{
            chainId: W3.CHAIN, chainName: 'Sepolia',
            nativeCurrency: { name: 'Sepolia ETH', symbol: 'ETH', decimals: 18 },
            rpcUrls: ['https://ethereum-sepolia-rpc.publicnode.com'],
            blockExplorerUrls: ['https://sepolia.etherscan.io']
          }]);
        }).then(function () {
          return W3.req('eth_chainId');
        }).then(function (now) {
          if (now !== W3.CHAIN) throw new Error('Please switch MetaMask to Sepolia.');
        });
      });
    },
    login: function () {
      if (!window.ethereum) return Promise.reject(new Error('MetaMask not found. Install it and reload.'));
      return W3.req('eth_requestAccounts').then(function (a) {
        W3.account = a[0];
        return W3.useSepolia();
      });
    },
    wait: function (hash, tries) {
      return W3.req('eth_getTransactionReceipt', [hash]).then(function (r) {
        if (r) return r;
        if (tries <= 0) throw new Error('Still pending. Check it on Etherscan.');
        return new Promise(function (ok) { setTimeout(ok, 3000); }).then(function () {
          return W3.wait(hash, tries - 1);
        });
      });
    }
  },

  Web3Connect: function (objPtr) {
    var obj = UTF8ToString(objPtr);
    W3.login().then(function () {
      SendMessage(obj, 'OnWalletConnected', W3.account);
    }).catch(function (e) { W3.fail(obj, e); });
  },

  Web3Claim: function (objPtr, contractPtr) {
    var obj = UTF8ToString(objPtr);
    var contract = UTF8ToString(contractPtr);
    W3.login().then(function () {
      return W3.req('eth_getCode', [contract, 'latest']);
    }).then(function (code) {
      if (!code || code === '0x') throw new Error('No contract at this address on Sepolia.');
      var tx = { from: W3.account, to: contract, data: W3.CLAIM };
      // Estimate first, so a repeat claim fails here and costs nothing.
      return W3.req('eth_estimateGas', [tx]).then(function (gas) {
        tx.gas = '0x' + Math.ceil(parseInt(gas, 16) * 1.2).toString(16);
        return W3.req('eth_sendTransaction', [tx]);
      });
    }).then(function (hash) {
      console.log('[Web3] Mint transaction hash:', hash);
      SendMessage(obj, 'OnTransactionSent', hash);
      return W3.wait(hash, 100);
    }).then(function (r) {
      if (r.status !== '0x1') throw new Error('The mint failed. Check it on Etherscan.');
      var log = r.logs.filter(function (l) {
        return l.address.toLowerCase() === contract.toLowerCase() && l.topics[0] === W3.TRANSFER;
      })[0];
      var id = String(parseInt(log.topics[3], 16));
      console.log('[Web3] NFT Token ID:', id, 'Wallet:', W3.account);
      SendMessage(obj, 'OnMinted', id);
    }).catch(function (e) { W3.fail(obj, e); });
  }
};
autoAddDeps(Web3BridgeLib, '$W3');
mergeInto(LibraryManager.library, Web3BridgeLib);
