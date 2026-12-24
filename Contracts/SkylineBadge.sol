// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

import "@openzeppelin/contracts@5.0.2/token/ERC721/ERC721.sol";
import "@openzeppelin/contracts@5.0.2/utils/Base64.sol";
import "@openzeppelin/contracts@5.0.2/utils/Strings.sol";

/// @title Skyline Badge - a free NFT for players who finish the game
/// @notice Student project for the Sepolia TEST network. It has no money value.
/// @dev Anyone can call claim(). The contract cannot check that the player
///      really finished the game; that would need a trusted server.
contract SkylineBadge is ERC721 {
    using Strings for uint256;

    uint256 public totalMinted;
    mapping(address => bool) public hasClaimed;

    constructor() ERC721("Skyline Badge", "SKYB") {}

    /// Mints one badge to the caller. Each wallet can claim once.
    function claim() external returns (uint256 tokenId) {
        require(!hasClaimed[msg.sender], "Badge already claimed");
        hasClaimed[msg.sender] = true;
        tokenId = ++totalMinted; // first badge is token ID 1
        _safeMint(msg.sender, tokenId);
    }

    /// The name and picture are stored on the blockchain, so no IPFS is needed.
    function tokenURI(uint256 tokenId) public view override returns (string memory) {
        _requireOwned(tokenId);
        string memory id = tokenId.toString();
        string memory svg = string.concat(
            '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 300 300">',
            '<rect width="300" height="300" fill="#1b1f3b"/><circle cx="215" cy="85" r="35" fill="#ffd166"/>',
            '<path d="M0 300V200h50v-50h50v80h45V120h55v90h40v-40h60v130z" fill="#0b0d1c"/>',
            '<text x="150" y="275" fill="#fff" font-family="sans-serif" font-size="22" text-anchor="middle">Skyline Badge #',
            id, "</text></svg>"
        );
        string memory json = string.concat(
            '{"name":"Skyline Badge #', id,
            '","description":"Earned by finishing the game. Student project on a test network.",',
            '"image":"data:image/svg+xml;base64,', Base64.encode(bytes(svg)), '"}'
        );
        return string.concat("data:application/json;base64,", Base64.encode(bytes(json)));
    }
}
