using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "Tiles/Ground Tile")]
public class GroundTile : RuleTile
{
    public TileBase[] connectingTiles;

    public override bool RuleMatch(int neighbor, TileBase other)
    {
        bool isGround = other is GroundTile ||
                        (other != null && connectingTiles != null && connectingTiles.Contains(other));

        if (neighbor == TilingRuleOutput.Neighbor.This)
            return isGround;

        if (neighbor == TilingRuleOutput.Neighbor.NotThis)
            return !isGround;

        return base.RuleMatch(neighbor, other);
    }
}