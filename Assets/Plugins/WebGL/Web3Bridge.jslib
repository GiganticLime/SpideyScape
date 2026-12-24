// Connects Unity to MetaMask (window.ethereum) on the network set in Web3Config.cs.
var Web3BridgeLib = {
  $W3: {
    cfg: null, // chainId, chainName, coin, rpc, explorer, contract
    obj: '',
    CLAIM: '0x379607f5', // claim(uint256)
    BADGES: '0xd12c1e28', // badgesOf(address)
    TRANSFER: '0xddf252ad1be2c89b69c2b068fc378daa952ba7f163c4a11628f55a4df523b3ef',
    account: '',
    req: function (method, params) {
      return window.ethereum.request({ method: method, params: params || [] });
    },
    fail: function (obj, e) {
      var m = (e && ((e.data && e.data.message) || e.message)) || 'Something went wrong.';
      if (e && e.code === 4001) m = 'You cancelled it in MetaMask.';
      else if (e && e.code === -32002) m = 'MetaMask is already waiting. Open it to continue.';
      else if (m.indexOf('revert') >= 0) m = 'This wallet already claimed this badge.';
      else if (m.indexOf('insufficient funds') >= 0) m = 'Not enough ' + W3.cfg.coin + ' for the network fee.';
      console.error('[Web3]', e);
      SendMessage(obj, 'OnWeb3Error', m.substring(0, 140));
    },
    useNetwork: function () {
      return W3.req('eth_chainId').then(function (id) {
        if (id === W3.cfg.chainId) return;
        return W3.req('wallet_switchEthereumChain', [{ chainId: W3.cfg.chainId }]).catch(function (e) {
          if (e.code !== 4902) throw e;
          return W3.req('wallet_addEthereumChain', [{
            chainId: W3.cfg.chainId, chainName: W3.cfg.chainName,
            nativeCurrency: { name: W3.cfg.coin, symbol: W3.cfg.coin, decimals: 18 },
            rpcUrls: [W3.cfg.rpc],
            blockExplorerUrls: [W3.cfg.explorer]
          }]);
        }).then(function () {
          return W3.req('eth_chainId');
        }).then(function (now) {
          if (now !== W3.cfg.chainId) throw new Error('Please switch MetaMask to ' + W3.cfg.chainName + '.');
        });
      });
    },
    login: function () {
      if (!window.ethereum) return Promise.reject(new Error('MetaMask not found. Install it and reload.'));
      return W3.req('eth_requestAccounts').then(function (a) {
        W3.account = a[0];
        return W3.useNetwork();
      });
    },
    // Free blockchain read. Works even if the wallet is on another network.
    read: function (data) {
      var call = [{ to: W3.cfg.contract, data: data }, 'latest'];
      return fetch(W3.cfg.rpc, {
        method: 'POST', headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ jsonrpc: '2.0', id: 1, method: 'eth_call', params: call })
      }).then(function (r) { return r.json(); }).then(function (r) {
        if (!r.result) throw new Error('RPC read failed');
        return r.result;
      }).catch(function () {
        return W3.req('eth_chainId').then(function (id) {
          if (id !== W3.cfg.chainId) throw new Error('Wallet is on another network');
          return W3.req('eth_call', call);
        });
      }).then(function (hex) {
        if (!hex || hex.length < 258) throw new Error('No contract found');
        return hex;
      });
    },
    use: function (accounts) {
      W3.account = (accounts && accounts[0]) || '';
      if (W3.account) SendMessage(W3.obj, 'OnWalletConnected', W3.account);
      else SendMessage(W3.obj, 'OnWalletDisconnected');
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

  // Called once at start. If the player connected before, this finds the wallet
  // again without a popup, so owned badges are detected after a page refresh.
  Web3Init: function (objPtr, configPtr) {
    W3.obj = UTF8ToString(objPtr);
    W3.cfg = JSON.parse(UTF8ToString(configPtr));
    // docs/index.html can override any setting, so changing the contract or the
    // network needs no new build.
    var page = window.WEB3_CONFIG || {};
    for (var key in page) if (page[key]) W3.cfg[key] = page[key];
    if (!window.ethereum) return;
    if (window.ethereum.on) window.ethereum.on('accountsChanged', W3.use);
    W3.req('eth_accounts').then(function (a) {
      if (a && a[0]) W3.use(a);
    }).catch(function (e) { console.warn('[Web3]', e); });
  },

  Web3Connect: function (objPtr) {
    var obj = UTF8ToString(objPtr);
    W3.login().then(function () {
      SendMessage(obj, 'OnWalletConnected', W3.account);
    }).catch(function (e) { W3.fail(obj, e); });
  },

  Web3OpenTx: function (hashPtr) {
    window.open(W3.cfg.explorer + '/tx/' + UTF8ToString(hashPtr), '_blank');
  },

  // Reads which badges the connected wallet already has. Free, no popup.
  Web3Badges: function (objPtr) {
    var obj = UTF8ToString(objPtr);
    var who = W3.account;
    if (!W3.cfg.contract || !who) return; // nothing deployed yet
    var data = W3.BADGES + who.substring(2).toLowerCase().padStart(64, '0');
    W3.read(data).then(function (hex) {
      var ids = [who];
      for (var i = 0; i < 4; i++) ids.push(parseInt(hex.substr(2 + i * 64, 64), 16) || 0);
      SendMessage(obj, 'OnBadges', ids.join(','));
    }).catch(function (e) { 
      console.warn('[Web3] Could not read badges', e);
      SendMessage(obj, 'OnBadgesFailed', who);
    });
  },

  Web3Claim: function (objPtr, level) {
    var obj = UTF8ToString(objPtr);
    var contract, who;
    W3.login().then(function () {
      contract = W3.cfg.contract;
      if (!contract) throw new Error('The badge contract is not deployed yet.');
      who = W3.account;
      return W3.req('eth_getCode', [contract, 'latest']);
    }).then(function (code) {
      if (!code || code === '0x') throw new Error('No contract at this address on ' + W3.cfg.chainName + '.');
      var tx = { from: who, to: contract, data: W3.CLAIM + level.toString(16).padStart(64, '0') };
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
      console.log('[Web3] Level', level, 'NFT Token ID:', id, 'Wallet:', who);
      SendMessage(obj, 'OnMinted', who + ',' + level + ',' + id);
    }).catch(function (e) { W3.fail(obj, e); });
  }
};
autoAddDeps(Web3BridgeLib, '$W3');
mergeInto(LibraryManager.library, Web3BridgeLib);
