// SPDX-License-Identifier: MIT
pragma solidity ^0.8.24;

import "@openzeppelin/contracts@5.0.2/token/ERC721/ERC721.sol";
import "@openzeppelin/contracts@5.0.2/utils/Base64.sol";
import "@openzeppelin/contracts@5.0.2/utils/Strings.sol";

/// @title Skyline Badges - one free NFT for each level of the game
/// @notice Student project. Badges are free (players only pay the network fee)
///         and are not an investment.
/// @dev Anyone can call claim(). The contract cannot check that the player
///      really finished the level; that would need a trusted server.
contract SkylineLevelBadges is ERC721 {
    using Strings for uint256;

    uint256 public constant LEVELS = 4;
    uint256 public totalMinted;

    /// Which level a badge belongs to: levelOf[tokenId]
    mapping(uint256 => uint256) public levelOf;
    /// Whether a wallet already claimed a level: hasClaimed[wallet][level]
    mapping(address => mapping(uint256 => bool)) public hasClaimed;

    constructor() ERC721("Skyline Badge", "SKYB") {}

    /// Mints the badge for one level (1 to 4). Once per level for each wallet.
    function claim(uint256 level) external returns (uint256 tokenId) {
        require(level >= 1 && level <= LEVELS, "No such level");
        require(!hasClaimed[msg.sender][level], "Badge already claimed");
        hasClaimed[msg.sender][level] = true;
        tokenId = ++totalMinted; // first badge is token ID 1
        levelOf[tokenId] = level;
        _mint(msg.sender, tokenId);
    }

    /// Token IDs a player OWNS RIGHT NOW for levels 1, 2, 3 and 4 (0 = none).
    /// The game uses this to unlock features. If a badge is transferred, the old
    /// owner loses access and the new owner gets it. Free to read. The loop is
    /// fine for a class project; a huge collection would need an indexer.
    function badgesOf(address player) external view returns (uint256[4] memory ids) {
        for (uint256 id = 1; id <= totalMinted; id++) {
            if (_ownerOf(id) == player) ids[levelOf[id] - 1] = id;
        }
    }

    /// The name and picture are stored on the blockchain, so no IPFS is needed.
    function tokenURI(uint256 tokenId) public view override returns (string memory) {
        _requireOwned(tokenId);
        uint256 level = levelOf[tokenId];
        string memory title = string.concat("Skyline Badge - Level ", level.toString());
        string memory svg = string.concat(
            '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 300 300"><rect width="300" height="300" fill="',
            _sky(level),
            '"/><circle cx="215" cy="85" r="35" fill="#ffd166"/>',
            '<path d="M0 300V200h50v-50h50v80h45V120h55v90h40v-40h60v130z" fill="#0b0d1c"/>',
            '<text x="150" y="275" fill="#fff" font-family="sans-serif" font-size="20" text-anchor="middle">',
            title, "</text></svg>"
        );
        string memory json = string.concat(
            '{"name":"', title, " #", tokenId.toString(),
            '","description":"Earned by finishing a level. Unlocks features in the game. Student project.",',
            '"attributes":[{"trait_type":"Level","value":"', level.toString(),
            '"}],"image":"data:image/svg+xml;base64,', Base64.encode(bytes(svg)), '"}'
        );
        return string.concat("data:application/json;base64,", Base64.encode(bytes(json)));
    }

    function _sky(uint256 level) private pure returns (string memory) {
        if (level == 1) return "#6a3fa0";
        if (level == 2) return "#1f6f8b";
        if (level == 3) return "#b23a48";
        return "#1b1f3b";
    }
}
