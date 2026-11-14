using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using UnityEngine;
using Themes;

public class Board : MonoBehaviour
{
    public static event Action<Piece> OnPieceSelected;
    [SerializeField] private GameObject whiteCellPrefab;
    [SerializeField] private GameObject blackCellPrefab;
    [SerializeField] private GameObject whitePiecePrefab;
    [SerializeField] private GameObject blackPiecePrefab;
    [SerializeField] private Transform firstCell;
    [SerializeField] private Color cellWithMoveColor;
    private Cell[,] _cells = new Cell[8, 8];
    private List<Piece> _blackPieces = new ();
    private List<Piece> _whitePieces = new ();
    private bool _isWhitesTurn = true;
    private const int BoardCols = 8;
    private const int BoardRows = 8;
    private const float CellSize = 1f;
    private Dictionary<Cell, IEnumerator> _runningCellHighlightAnimations = new ();
    private Dictionary<Piece, List<Move>> _options;
    
    private void Start() => GenerateField();

    /// Generates the field cells, and links them respectively to _cells matrix
    private void GenerateField()
    {
        var isWhite = false;
        for (var row = 0; row < BoardRows; row++)
        {
            for (var col = 0; col < BoardCols; col++)
            {
                isWhite = !isWhite;
                if (row == 0 && col == 0) continue;
                var deltaPos = new Vector3(col * CellSize, -row * CellSize, 0);
                GameObject cell = Instantiate(isWhite ? whiteCellPrefab : blackCellPrefab, firstCell.position + deltaPos,
                    Quaternion.identity, transform);
                if (!isWhite) _cells[row, col] = cell.GetComponent<Cell>();
            }
            isWhite = !isWhite;
        }
        InstantiateTestPosition();
    }
    
    /// Instantiating pieces in starting positions
    private void InstantiateDefaultPieces()
    {
        //Instantiating black pieces
        for (var row = 0; row < 3; row++)
        {
            for (var col = 0; col < BoardCols; col++)
            {
                if (_cells[row, col] != null)
                {
                    var piece = Instantiate(blackPiecePrefab, _cells[row, col].transform.position, Quaternion.identity).GetComponent<Piece>();
                    piece.position = new GridPos(row, col);
                    _cells[row, col].piece = piece;
                    _blackPieces.Add(piece);
                }
            }
        }

        //Instantiating white pieces
        for (var row = 5; row < BoardRows; row++)
        {
            for (var col = 0; col < BoardCols; col++)
            {
                if (_cells[row, col] != null)
                {
                    var piece = Instantiate(whitePiecePrefab, _cells[row, col].transform.position, Quaternion.identity).GetComponent<Piece>();
                    piece.position = new GridPos(row, col);
                    _cells[row, col].piece = piece;
                    _whitePieces.Add(piece);
                }
            }
        }
    }

    private void InstantiateTestPosition()
    {
        InstantiateBlackPiece(4, 3);
        InstantiateBlackPiece(2, 5);
        
        //Instantiating white pieces
        for (var row = 5; row < BoardRows; row++)
        {
            for (var col = 0; col < BoardCols; col++)
            {
                if (_cells[row, col] != null)
                {
                    var piece = Instantiate(whitePiecePrefab, _cells[row, col].transform.position, Quaternion.identity).GetComponent<Piece>();
                    piece.position = new GridPos(row, col);
                    _cells[row, col].piece = piece;
                    _whitePieces.Add(piece);
                }
            }
        }
        FindPiecesThatCanMove();
    }

    private void InstantiateBlackPiece(int row, int col)
    {
        if (_cells[row, col] != null)
        {
            var piece = Instantiate(blackPiecePrefab, _cells[row, col].transform.position, Quaternion.identity).GetComponent<Piece>();
            piece.position = new GridPos(row, col);
            _cells[row, col].piece = piece;
            _blackPieces.Add(piece);
        }
    }

    private void OnEnable() =>
        OnPieceSelected += HandleOnPieceSelected;

    private void OnDisable() =>
        OnPieceSelected -= HandleOnPieceSelected;

    private void HandleOnPieceSelected(Piece piece)
    {
        if (!_options.ContainsKey(piece)) return;
        foreach (var cell in _runningCellHighlightAnimations)
        {
            StopCoroutine(cell.Value);
            var transparentColor = cell.Key.highlightSpriteRenderer.color;
            transparentColor.a = 0f;
            cell.Key.highlightSpriteRenderer.color = transparentColor;
        }
        _runningCellHighlightAnimations.Clear();

        foreach (var move in _options[piece])
        {
            var lastCell = move.Path[^1];
            var coroutine = CellHighlightAnimationRoutine(_cells[lastCell.row, lastCell.column]);
            StartCoroutine(coroutine);
            _runningCellHighlightAnimations.Add(_cells[lastCell.row, lastCell.column], coroutine);
        }
    }
    
    public static void RaiseOnPieceSelected(Piece piece) => OnPieceSelected?.Invoke(piece);

    //Go through every piece, if there is at least one that has a capture move:
    //highlight only those that have capture moves, else: highlight every piece
    //1. We need to pre-calculate all possible moves for the pieces
    //2. Check if any of that pieces has a capture move
    //3. Filter those pieces that can make a move
    //4. Wait for Player's action
    //5. Handle player's choice

    private void FindPiecesThatCanMove()
    {
        _options?.Clear();
        _options = new Dictionary<Piece, List<Move>>();
        var foundCaptureMove = false;
        
        // Find capture or simple moves for the current player's pieces
        foreach (Piece piece in _isWhitesTurn ? _whitePieces : _blackPieces)
        {
            List<Move> captureMoves = FindCaptureMoves(piece, piece.position, piece.position, new List<Piece>(), new List<GridPos>(), new List<Move>());
            if (captureMoves.Count > 0) foundCaptureMove = true;
            List<Move> moves = foundCaptureMove? captureMoves : FindSimpleMoves(piece);
            if(moves.Count > 0) _options.Add(piece, moves);
        }
        
        //filtering for only capture moves if at least one was found
        if (foundCaptureMove)
            _options = _options.Where(o => o.Value.Any(m => m.IsCaptureMove)).ToDictionary(o => o.Key, o => o.Value);

        //Debug
        foreach (var key in _options.Keys)
        {
            foreach (Move move in _options[key])
                Debug.Log($"piece:{key.position}, move:{move.Path[^1]}, {move.IsCaptureMove}");
        }
        HighlightCellsWithPossibleMoves(_options.Keys.Select(p => p.position).ToList());
    }

    private void HighlightCellsWithPossibleMoves(List<GridPos> cells)
    {
        foreach (var cell in cells)
        {
            var coroutine = CellHighlightAnimationRoutine(_cells[cell.row, cell.column]);
            StartCoroutine(coroutine);
            _runningCellHighlightAnimations.Add(_cells[cell.row, cell.column], coroutine);
        }
    }

    private IEnumerator CellHighlightAnimationRoutine(Cell cell)
    {
        Color transparentColor = cell.highlightSpriteRenderer.color;
        transparentColor.a = .1f;
        Color normalColor = cell.highlightSpriteRenderer.color;
        normalColor.a = 1f;
        while (true)
        {
            yield return ThemeTools.SetSpriteRendererColor(cell.highlightSpriteRenderer, transparentColor, normalColor, 1f);
            yield return ThemeTools.SetSpriteRendererColor(cell.highlightSpriteRenderer, normalColor, transparentColor, 1f);
        }
    }

    //Returns simple non-capture moves for a piece
    private List<Move> FindSimpleMoves(Piece piece)
    {
        //choosing possible directions based on piece color
        var rowDir = piece.color == Piece.Color.Black ? 1 : -1;
        GridPos[] directions = { new(rowDir, 1), new(rowDir, -1) };
        
        var moves = new List<Move>();
        foreach (GridPos direction in directions)
        {
            var tempPos = piece.position + direction;
            if (piece.isQueen)
                while (tempPos.IsValid() && _cells[tempPos.row, tempPos.column].IsEmpty)
                {
                    moves.Add(new Move(new List<GridPos> { tempPos }, null));
                    tempPos += direction;
                }
            else if (tempPos.IsValid() && _cells[tempPos.row, tempPos.column].IsEmpty)
                moves.Add(new Move(new List<GridPos> { tempPos }, null));
        }
        return moves;
    }

    private List<Move> FindCaptureMoves(Piece piece, GridPos pos, GridPos startPos, List<Piece> captured,
        List<GridPos> path, List<Move> result)
    {
        var found = false;
        GridPos[] directions = { new(1, 1), new(1, -1), new(-1, 1), new(-1, -1) };
        foreach (GridPos direction in directions)
        {
            GridPos enemyPos = pos + direction;
            GridPos landPos = pos + direction * 2;
            if (!landPos.IsValid()) continue;
            Piece enemy = _cells[enemyPos.row, enemyPos.column].piece;
            if(enemy == null || enemy.color == piece.color || captured.Contains(enemy)) continue;
            if (_cells[landPos.row, landPos.column].piece != null && landPos != startPos) continue;
            found = true;
            captured.Add(enemy);
            path.Add(landPos);
            FindCaptureMoves(piece, landPos, startPos, captured, path, result);
            path.RemoveAt(path.Count - 1);
            captured.Remove(enemy);
        }
        if (!found && path.Count > 0)
            result.Add(new Move(new List<GridPos>(path), new List<Piece>(captured)));
        return result;
    }
}

class Move
{
    public List<GridPos> Path;
    public List<Piece> CapturedPieces;
    public bool IsCaptureMove => CapturedPieces?.Count > 0;

    public Move(List<GridPos> path, List<Piece> capturedPieces)
    {
        Path = path;
        CapturedPieces = capturedPieces;
    }
}