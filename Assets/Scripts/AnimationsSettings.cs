using UnityEngine;

[CreateAssetMenu(menuName = "Settings/Animation Settings", fileName = "Animation Settings")]
public class AnimationsSettings : ScriptableObject
{
    public float boardRotationAnimationDuration = .2f;
    public float coolDownAfterMove = .1f;
    [Header("Piece")] 
    public float moveAnimationDuration = .3f;
    public float capturedPieceAlpha = .5f;
    public float pieceDeletionAnimationDuration = .4f;
    [Header("BoardGraphics")] 
    public float cellHighlightPulseMinAlpha = .1f;
    public float cellHighlightPulseMaxAlpha = 1f;
    public float cellHighlightPulseDuration = 1f;
    [Header("UI")] 
    public float coolDownBeforeGameOverPopup = 1f;
}