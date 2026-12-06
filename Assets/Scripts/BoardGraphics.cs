using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Themes;
using UnityEngine;

public class BoardGraphics : MonoBehaviour
{
    [SerializeField] private AnimationsSettings animationsSettings;
    private Dictionary<Cell, IEnumerator> _runningCellHighlightAnimations = new ();
    private Dictionary<Piece, List<Move>> _validMoves;
    private Cell[,] _cells;
    private List<GridPos> _moveHighlightedCells = new();
    private bool _keepPreviews;
    private bool _gameIsOver;

    private void OnEnable() => Subscribe();

    private void OnDisable() => Unsubscribe();

    #region Events

    private void Subscribe()
    {
        Events.OnCellSelected += HandleOnCellSelected;
        Events.OnCellDeselected += HandleOnCellDeselected;
        Events.OnValidMovesFound += HandleOnValidMovesFound;
        Events.OnCellsInitialized += HandleOnCellsInitialized;
        Events.OnGameOver += HandleOnGameOver;
        Events.OnMoveMade += HandleOnMoveMade;
    }

    private void Unsubscribe()
    {
        Events.OnCellSelected -= HandleOnCellSelected;
        Events.OnCellDeselected -= HandleOnCellDeselected;
        Events.OnValidMovesFound -= HandleOnValidMovesFound;
        Events.OnCellsInitialized -= HandleOnCellsInitialized;
        Events.OnGameOver -= HandleOnGameOver;
        Events.OnMoveMade -= HandleOnMoveMade;
    }

    private void HandleOnCellSelected(Cell cell)
    {
        StopAllHighlightAnimations();

        if (_gameIsOver) return;
        
        //highlighting valid moves for chosen piece
        if (cell.piece != null && _validMoves.ContainsKey(cell.piece))
            foreach (var move in _validMoves[cell.piece])
            {
                var lastCell = move.LandPos;
                if (_runningCellHighlightAnimations.ContainsKey(_cells[lastCell.row, lastCell.column]))
                    continue;
                var coroutine = CellHighlightAnimationRoutine(_cells[lastCell.row, lastCell.column]);
                StartCoroutine(coroutine);
                _runningCellHighlightAnimations.Add(_cells[lastCell.row, lastCell.column], coroutine);
            }
    }

    private void HandleOnCellDeselected()
    {
        //clicked empty black cell
        StopAllHighlightAnimations();
        HighlightCellsWithPossibleMoves(_validMoves.Keys.Select(p => p.position).ToList());
    }

    private void HandleOnValidMovesFound(Dictionary<Piece, List<Move>> validMoves)
    {
        StopAllHighlightAnimations();
        _validMoves = validMoves;
        HighlightCellsWithPossibleMoves(validMoves.Keys.Select(p => p.position).ToList());
    }

    private void HandleOnCellsInitialized(Cell[,] cells) =>
        _cells = cells;

    private void HandleOnGameOver()
    {
        _gameIsOver = true;
        StopAllHighlightAnimations();
    }

    private void HandleOnMoveMade(Move move, bool keepPreviewsForNextMove)
    {
        if (!_keepPreviews && _moveHighlightedCells.Count > 0)
        {
            foreach (var pos in _moveHighlightedCells)
                _cells[pos.row, pos.column].moveHighlight.SetActive(false);
            _moveHighlightedCells.Clear();
        }
        _keepPreviews = keepPreviewsForNextMove;
        _cells[move.StartPos.row, move.StartPos.column].moveHighlight.SetActive(true);
        _cells[move.LandPos.row, move.LandPos.column].moveHighlight.SetActive(true);
        _moveHighlightedCells.Add(move.StartPos);
        _moveHighlightedCells.Add(move.LandPos);
    }
    
    #endregion

    private void StopAllHighlightAnimations()
    {
        foreach (var cell in _runningCellHighlightAnimations)
        {
            StopCoroutine(cell.Value);
            var transparentColor = cell.Key.cellHighlightSpriteRenderer.color;
            transparentColor.a = 0f;
            cell.Key.cellHighlightSpriteRenderer.color = transparentColor;
        }
        _runningCellHighlightAnimations.Clear();
    }
    
    private void HighlightCellsWithPossibleMoves(List<GridPos> cells)
    {
        if (_gameIsOver) return;
        foreach (var cell in cells)
        {
            var coroutine = CellHighlightAnimationRoutine(_cells[cell.row, cell.column]);
            StartCoroutine(coroutine);
            _runningCellHighlightAnimations.Add(_cells[cell.row, cell.column], coroutine);
        }
    }

    private IEnumerator CellHighlightAnimationRoutine(Cell cell)
    {
        if (_gameIsOver) yield break;
        bool addCoolDown = Piece.MovingCount > 0;
        yield return new WaitUntil(() => Piece.MovingCount == 0);
        if (addCoolDown) yield return new WaitForSeconds(animationsSettings.coolDownAfterMove);
        Color transparentColor = cell.cellHighlightSpriteRenderer.color;
        transparentColor.a = animationsSettings.cellHighlightPulseMinAlpha;
        Color normalColor = cell.cellHighlightSpriteRenderer.color;
        normalColor.a = animationsSettings.cellHighlightPulseMaxAlpha;
        while (true)
        {
            yield return ThemeTools.SetSpriteRendererColor(cell.cellHighlightSpriteRenderer, transparentColor, normalColor, animationsSettings.cellHighlightPulseDuration);
            yield return ThemeTools.SetSpriteRendererColor(cell.cellHighlightSpriteRenderer, normalColor, transparentColor, animationsSettings.cellHighlightPulseDuration);
        }
    }
}