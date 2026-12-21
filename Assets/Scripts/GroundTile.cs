using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "Tiles/Ground Tile")]
public class GroundTile : RuleTile
{
    public override bool RuleMatch(int neighbor, TileBase other)
    {
        if (neighbor == TilingRuleOutput.Neighbor.This)
            return other is GroundTile;

        if (neighbor == TilingRuleOutput.Neighbor.NotThis)
            return !(other is GroundTile);

        return base.RuleMatch(neighbor, other);
    }
}